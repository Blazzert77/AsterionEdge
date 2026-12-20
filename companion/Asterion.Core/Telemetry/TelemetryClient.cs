using System.Buffers.Binary;
using System.Net;
using System.Net.Http.Headers;
using System.Xml;
namespace Asterion.Core.Telemetry;

public enum GameLink { Off, Waiting, NoPassphrase, Rejected, Live, Stale }
public sealed record GameAction(string Name,bool Holdable,string Map="");
public sealed class GrpcException(int status,string message):Exception(message){public int Status{get;}=status;}

/// <summary>Finds the passphrase the game stores in the player's own profile (read-only).</summary>
public static class Passphrase
{
    public static string? Find(string branchPath)
    {
        // A passphrase set in user.cfg replaces the one of the options.
        try{string cfg=Path.Combine(branchPath,"user.cfg");if(File.Exists(cfg)&&InConfig(File.ReadAllText(cfg)) is {} set)return set;}catch(Exception e) when(e is IOException or UnauthorizedAccessException){}
        string clients=Path.Combine(branchPath,"USER","Client");
        if(!Directory.Exists(clients))return null;
        try
        {
            var files=Directory.GetDirectories(clients).Select(c=>Path.Combine(c,"Profiles","default","attributes.xml")).Where(File.Exists).OrderByDescending(File.GetLastWriteTimeUtc);
            foreach(var file in files)
            {
                using var stream=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);
                using var reader=new StreamReader(stream);
                if(In(reader.ReadToEnd()) is {} value)return value;
            }
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException){}
        return null;
    }
    public static string? InConfig(string text)
    {
        foreach(var line in text.Split('\n')){int at=line.IndexOf('=');if(at>0&&line[..at].Trim().Equals("server.game.telemetry.passphrase",StringComparison.OrdinalIgnoreCase))return Valid(line[(at+1)..].Trim().Trim('"'));}
        return null;
    }
    public static string? In(string xml)
    {
        try
        {
            using var r=XmlReader.Create(new StringReader(xml),new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=8_000_000});
            while(r.Read())if(r.NodeType==XmlNodeType.Element&&r.Name=="Attr"&&r.GetAttribute("name")=="GameTelemetryPassphrase")return Valid(r.GetAttribute("value"));
        }
        catch(XmlException){}
        return null;
    }
    public static string? Valid(string? value)
    {
        value=value?.Trim();
        return string.IsNullOrEmpty(value)||value.Length>128||value.Any(c=>c is <' ' or >'~')?null:value;
    }
}

/// <summary>Client of the official local service sc.game.telemetry.v1.GameTelemetryService (gRPC over clear-text HTTP/2, 127.0.0.1 only).</summary>
public sealed class TelemetryClient(Func<string?> passphrase,Func<bool> wanted,int port=2942):IDisposable
{
    const string Service="/sc.game.telemetry.v1.GameTelemetryService/";
    readonly HttpClient http=new(new SocketsHttpHandler{UseProxy=false,AllowAutoRedirect=false,UseCookies=false,ConnectTimeout=TimeSpan.FromSeconds(2),EnableMultipleHttp2Connections=true}){Timeout=Timeout.InfiniteTimeSpan};
    long lastFrame;volatile Frame? latest;volatile GameLink state=GameLink.Off;
    volatile IReadOnlyDictionary<string,GameAction> actions=new Dictionary<string,GameAction>();
    public event Action<Frame>? Received;
    public event Action? StateChanged;
    public Frame? Latest=>State==GameLink.Live?latest:null;
    public IReadOnlyDictionary<string,GameAction> Actions=>actions;
    public GameLink State=>state==GameLink.Live&&Environment.TickCount64-Interlocked.Read(ref lastFrame)>5000?GameLink.Stale:state;
    volatile string lastError="";
    /// <summary>Why the last connection failed, for the journal.</summary>
    public string LastError=>lastError;
    public event Action<string>? Failed;
    void Fail(Exception e)
    {
        string text=e is OperationCanceledException?"pas de réponse du jeu":e is GrpcException g?$"gRPC {g.Status} {g.Message}":e.GetType().Name+" "+(e.GetBaseException() is System.Net.Sockets.SocketException s?s.SocketErrorCode.ToString():e.Message);
        if(text==lastError)return;lastError=text;Failed?.Invoke(text);
    }
    public long? SinceLastFrame=>Interlocked.Read(ref lastFrame) is var t&&t==0?null:Environment.TickCount64-t;
    void Set(GameLink value){if(state==value)return;state=value;if(value!=GameLink.Live)latest=null;StateChanged?.Invoke();}

    HttpRequestMessage Request(string method,byte[] body,string secret)
    {
        byte[] framed=new byte[body.Length+5];BinaryPrimitives.WriteInt32BigEndian(framed.AsSpan(1),body.Length);body.CopyTo(framed,5);
        var r=new HttpRequestMessage(HttpMethod.Post,$"http://127.0.0.1:{port}{Service}{method}"){Version=HttpVersion.Version20,VersionPolicy=HttpVersionPolicy.RequestVersionExact,Content=new ByteArrayContent(framed)};
        r.Content.Headers.ContentType=new MediaTypeHeaderValue("application/grpc");
        r.Headers.TryAddWithoutValidation("te","trailers");
        r.Headers.TryAddWithoutValidation("authorization","Bearer "+secret);
        return r;
    }
    static void ThrowOnStatus(HttpResponseHeaders headers)
    {
        if(!headers.TryGetValues("grpc-status",out var values)||!int.TryParse(values.First(),out int status)||status==0)return;
        string text=headers.TryGetValues("grpc-message",out var m)?Uri.UnescapeDataString(m.First()):"";
        throw new GrpcException(status,text);
    }
    static async Task<byte[]?> ReadMessage(Stream s,CancellationToken cancel)
    {
        byte[] head=new byte[5];int n=await s.ReadAtLeastAsync(head,5,false,cancel);
        if(n==0)return null;if(n<5)throw new InvalidDataException("Truncated gRPC frame");
        if(head[0]!=0)throw new InvalidDataException("Compressed gRPC frame");
        int length=BinaryPrimitives.ReadInt32BigEndian(head.AsSpan(1));
        if(length is <0 or >4_000_000)throw new InvalidDataException("gRPC frame too large");
        byte[] body=new byte[length];await s.ReadExactlyAsync(body,cancel);return body;
    }
    async Task<byte[]> Unary(string method,byte[] body,CancellationToken cancel)
    {
        string secret=passphrase()??throw new GrpcException(16,"Passphrase absente");
        using var timeout=CancellationTokenSource.CreateLinkedTokenSource(cancel);timeout.CancelAfter(3000);
        using var request=Request(method,body,secret);
        using var response=await http.SendAsync(request,HttpCompletionOption.ResponseHeadersRead,timeout.Token);
        ThrowOnStatus(response.Headers);
        using var stream=await response.Content.ReadAsStreamAsync(timeout.Token);
        byte[]? message=await ReadMessage(stream,timeout.Token);
        while(await stream.ReadAsync(new byte[256],timeout.Token)>0){}
        ThrowOnStatus(response.TrailingHeaders);
        return message??[];
    }
    async Task LoadActions(CancellationToken cancel)
    {
        try
        {
            var r=new ProtoReader(await Unary("ListTriggerableActions",[],cancel));var found=new Dictionary<string,GameAction>(StringComparer.Ordinal);
            while(r.Next()){if(r.Field!=1){r.Skip();continue;}string name="",map="";bool hold=false;var a=r.Message();while(a.Next())if(a.Field==1)name=a.Text();else if(a.Field==2)map=a.Text();else if(a.Field==3)hold=a.Bool();else a.Skip();if(name!="")found[name]=new(name,hold,map.Length<64&&map.All(c=>c is >='a' and <='z' or >='0' and <='9' or '_')?map:"");}
            actions=found;
        }
        catch(Exception e) when(e is GrpcException or HttpRequestException or InvalidDataException or IOException){actions=new Dictionary<string,GameAction>();}
    }
    /// <summary>Presses one game action. Returns the game's status code (1 = OK) and its explanation.</summary>
    public async Task<(int Status,string Message)> Trigger(string action,int? holdMs,CancellationToken cancel=default)
    {
        int status=0;string text="";var r=new ProtoReader(await Unary("TriggerGameAction",ProtoWriter.TriggerRequest(action,holdMs),cancel));
        while(r.Next())if(r.Field==1)status=r.Int();else if(r.Field==2)text=r.Text();else r.Skip();
        return (status,text);
    }
    public async Task Run(CancellationToken cancel)
    {
        string? refused=null;
        while(!cancel.IsCancellationRequested)
        {
            int pause=2000;
            try
            {
                string? secret=wanted()?passphrase():null;
                if(!wanted())Set(GameLink.Off);
                else if(secret==null)Set(GameLink.NoPassphrase);
                else if(secret==refused)Set(GameLink.Rejected); // Never hammer the game with a passphrase it refused.
                else
                {
                    if(state!=GameLink.Waiting)Set(GameLink.Waiting);
                    refused=null;
                    using var life=CancellationTokenSource.CreateLinkedTokenSource(cancel);
                    using var request=Request("TelemetryStream",[],secret);
                    using var response=await http.SendAsync(request,HttpCompletionOption.ResponseHeadersRead,life.Token);
                    ThrowOnStatus(response.Headers);
                    using var stream=await response.Content.ReadAsStreamAsync(life.Token);
                    Contract? contract=null;bool first=true;
                    while(wanted())
                    {
                        // Bounded wait: a frozen or closed game must not leave the cockpit on old values.
                        life.CancelAfter(15_000);
                        byte[]? message=await ReadMessage(stream,life.Token);if(message==null)break;
                        var frame=FrameDecoder.Decode(message,contract);contract=frame.Actor?.Contract;
                        Interlocked.Exchange(ref lastFrame,Environment.TickCount64);latest=frame;
                        if(first){first=false;lastError="";await LoadActions(life.Token);Set(GameLink.Live);}
                        Received?.Invoke(frame);
                    }
                    ThrowOnStatus(response.TrailingHeaders);
                    Set(GameLink.Waiting);pause=500;
                }
            }
            catch(GrpcException e) when(e.Status==16){Fail(e);refused=passphrase();Set(GameLink.Rejected);}
            catch(GrpcException e) when(e.Status==8){Fail(e);Set(GameLink.Waiting);}
            catch(OperationCanceledException) when(cancel.IsCancellationRequested){break;}
            catch(Exception e) when(e is GrpcException or HttpRequestException or IOException or InvalidDataException or OperationCanceledException){Fail(e);Set(GameLink.Waiting);}
            try{await Task.Delay(pause,cancel);}catch(OperationCanceledException){break;}
        }
        Set(GameLink.Off);
    }
    public void Dispose()=>http.Dispose();
}
