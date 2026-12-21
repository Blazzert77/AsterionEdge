using System.Net;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Asterion.Core;
namespace Asterion.Companion;

public sealed class Api(Engine engine)
{
    WebApplication? app,lan;readonly SemaphoreSlim lanGate=new(1,1);int lanClients;string lanError="",lastOrigin="?";
    static readonly string[] WidgetFiles=["index.html","boot.js","style.css","cockpit.css","cockpit.js","app.js","tablet.css","tablet.js","icon.svg","three.bundle.js","hologram.js"];
    static string Base(string folder,string file)=>Path.Combine(AppContext.BaseDirectory,folder,file);
    const string AppleHead="""<meta name="apple-mobile-web-app-capable" content="yes"><meta name="apple-mobile-web-app-title" content="Asterion"><meta name="apple-mobile-web-app-status-bar-style" content="black"><link rel="apple-touch-icon" href="icon.png">""";
    static string Mime(string file)=>Path.GetExtension(file) switch{".css"=>"text/css",".js"=>"text/javascript",".svg"=>"image/svg+xml",".png"=>"image/png",".apk"=>"application/vnd.android.package-archive",_=>"text/html; charset=utf-8"};
    static bool TokenEquals(string a,string b)=>CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a),Encoding.UTF8.GetBytes(b));
    public async Task Start(CancellationToken cancel)
    {
        var builder=WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(k=>{k.Listen(IPAddress.Loopback,engine.Config.Port);k.Limits.MaxRequestBodySize=16384;});
        app=builder.Build();
        app.Use(async(ctx,next)=>{
            if(ctx.Request.Host.Host!="127.0.0.1" && ctx.Request.Host.Host!="localhost"){ctx.Response.StatusCode=403;return;}
            ctx.Response.Headers.CacheControl="no-store";
            ctx.Response.Headers.XContentTypeOptions="nosniff";
            await next(ctx);
        });
        app.UseWebSockets(new(){KeepAliveInterval=TimeSpan.FromSeconds(15)});
        app.MapGet("/health",()=>Results.Json(new{protocol=2,status="ok",name="Asterion Edge",autoLink=!engine.Config.RequirePairing}));
        app.MapGet("/state",(HttpContext c)=>Authorized(c)?Results.Json(engine.Snapshot(),Config.Json):Results.Unauthorized());
        app.MapGet("/cockpit",(HttpContext c)=>Authorized(c)?Results.Json(engine.Cockpit(),Config.Json):Results.Unauthorized());
        app.MapPost("/action",async(HttpContext c)=>{
            if(!Authorized(c))return Results.Unauthorized();
            try {
                var j=await JsonDocument.ParseAsync(c.Request.Body,cancellationToken:c.RequestAborted);
                string id=j.RootElement.GetProperty("id").GetString()??"";
                if(engine.Actions.Any(a=>a.Id==id&&a.Dangerous))return Results.Json(new{error="Hold confirmation requires WebSocket"},statusCode:409);
                await engine.Execute(id);return Results.Json(new{ok=true});
            }catch(Exception e) when(e is JsonException or KeyNotFoundException or ArgumentException or InvalidOperationException){return Results.Json(new{error=e.Message},statusCode:400);}
        });
        app.Map("/events",(HttpContext c)=>Socket(c,false));
        app.MapGet("/hologram/{cls}",(HttpContext c,string cls)=>Hologram(c,cls));
        foreach(var file in WidgetFiles)app.MapGet(file=="index.html"?"/":"/"+file,()=>Results.File(Base("widget",file),Mime(file)));
        // Page used on this PC only, to connect a tablet.
        app.MapGet("/tablet",()=>Results.File(Base("tablet","connect.html"),Mime("connect.html")));
        app.MapGet("/tablet/state",()=>Results.Json(TabletState(),Config.Json));
        app.MapPost("/tablet/enable",(Delegate)((HttpContext c)=>TabletOrder(c,async j=>{bool on=j.GetProperty("on").GetBoolean();lock(engine.Gate){engine.Config.TabletsEnabled=on;engine.Config.Save();}await ApplyLan();return TabletState();})));
        app.MapPost("/tablet/new",(Delegate)((HttpContext c)=>TabletOrder(c,j=>{
            if(lan==null)throw new InvalidOperationException("Active d’abord les tablettes");
            string ip=j.GetProperty("ip").GetString()??"";if(!Tablets.Addresses().Contains(ip))throw new ArgumentException("Adresse inconnue");
            string url=$"http://{ip}:{engine.Config.TabletPort}/#k={engine.Tablets.New()}";return Task.FromResult<object>(new{url,svg=QrCode.Svg(url)});})));
        app.MapPost("/tablet/remove",(Delegate)((HttpContext c)=>TabletOrder(c,j=>{engine.Tablets.Remove(j.GetProperty("id").GetString()??"");return Task.FromResult(TabletState());})));
        await app.StartAsync(cancel);
        await ApplyLan();
        engine.Log.Write($"Local API started on 127.0.0.1:{engine.Config.Port}; auto-link={!engine.Config.RequirePairing}");
    }
    object TabletState()=>new{enabled=engine.Config.TabletsEnabled,listening=lan!=null,error=lanError,port=engine.Config.TabletPort,addresses=Tablets.Addresses(),connected=lanClients,tablets=engine.Tablets.List(),apk=File.Exists(Base("tablet","asterion-edge-tablette.apk"))};
    /// <summary>Orders of the tablet page: only from that page itself, never from another web site open in a browser.</summary>
    async Task<IResult> TabletOrder(HttpContext c,Func<JsonElement,Task<object>> run)
    {
        if(c.Request.Headers.Origin.ToString()!=$"http://{c.Request.Host}"||c.Request.ContentType?.StartsWith("application/json")!=true)return Results.StatusCode(403);
        try{using var j=await JsonDocument.ParseAsync(c.Request.Body,cancellationToken:c.RequestAborted);return Results.Json(await run(j.RootElement),Config.Json);}
        catch(Exception e) when(e is JsonException or KeyNotFoundException or ArgumentException or InvalidOperationException){return Results.Json(new{error=e.Message},statusCode:400);}
    }
    /// <summary>Opens or closes the home-network door, following the player's choice.</summary>
    async Task ApplyLan()
    {
        await lanGate.WaitAsync();
        try
        {
            if(!engine.Config.TabletsEnabled){if(lan!=null){var old=lan;lan=null;await old.StopAsync(new CancellationTokenSource(1500).Token);await old.DisposeAsync();engine.Log.Write("Tablet access closed");}lanError="";return;}
            if(lan!=null)return;
            var builder=WebApplication.CreateSlimBuilder();builder.Logging.ClearProviders();
            builder.WebHost.ConfigureKestrel(k=>{k.Listen(IPAddress.Any,engine.Config.TabletPort);k.Limits.MaxRequestBodySize=0;k.Limits.MaxConcurrentConnections=64;k.Limits.MaxConcurrentUpgradedConnections=8;});
            var site=builder.Build();
            site.Use(async(ctx,next)=>{
                // Home network only, and only when addressed by this PC's own address: no other site can borrow the tablet's browser.
                string host=ctx.Request.Host.Host;
                if(!Tablets.Private(ctx.Connection.RemoteIpAddress)||!IPAddress.TryParse(host,out var asked)||!asked.Equals(ctx.Connection.LocalIpAddress is {IsIPv4MappedToIPv6:true} m?m.MapToIPv4():ctx.Connection.LocalIpAddress)){ctx.Response.StatusCode=403;return;}
                ctx.Response.Headers.CacheControl="no-store";ctx.Response.Headers.XContentTypeOptions="nosniff";ctx.Response.Headers.XFrameOptions="DENY";ctx.Response.Headers["Referrer-Policy"]="same-origin";
                await next(ctx);
            });
            site.UseWebSockets(new(){KeepAliveInterval=TimeSpan.FromSeconds(15)});
            site.MapGet("/",async()=>Results.Content((await File.ReadAllTextAsync(Base("widget","index.html"))).Replace("<html lang=\"fr\">","<html lang=\"fr\" data-tablet=\"1\">").Replace("</head>",AppleHead+"</head>"),Mime("index.html")));
            foreach(var file in WidgetFiles.Skip(1))site.MapGet("/"+file,()=>Results.File(Base("widget",file),Mime(file)));
            site.MapGet("/icon.png",()=>Results.File(Base("tablet","icon.png"),"image/png"));
            site.MapGet("/asterion-edge-tablette.apk",()=>File.Exists(Base("tablet","asterion-edge-tablette.apk"))?Results.File(Base("tablet","asterion-edge-tablette.apk"),Mime(".apk"),"asterion-edge-tablette.apk"):Results.NotFound());
            site.Map("/events",(HttpContext c)=>Socket(c,true));
            site.MapGet("/hologram/{cls}",(HttpContext c,string cls)=>Hologram(c,cls));
            try{await site.StartAsync();lan=site;lanError="";engine.Log.Write($"Tablet access open on port {engine.Config.TabletPort}");}
            catch(IOException e){await site.DisposeAsync();lanError="Port "+engine.Config.TabletPort+" déjà utilisé sur ce PC";engine.Log.Write("Tablet access not opened: "+e.Message);}
        }
        finally{lanGate.Release();}
    }
    /// <summary>The player's own hologram for a ship class, read from %LocalAppData%\AsterionEdge\hologrammes. 404 when there is none:
    /// the cockpit then draws Asterion's own model. Never readable by a web site opened in a browser.</summary>
    IResult Hologram(HttpContext c,string cls)
    {
        string origin=c.Request.Headers.Origin.ToString();
        if(Uri.TryCreate(origin,UriKind.Absolute,out var site)&&(site.Scheme is "http" or "https")&&!site.IsLoopback&&origin!=$"http://{c.Request.Host}")return Results.StatusCode(403);
        if(origin!="")c.Response.Headers.AccessControlAllowOrigin=origin;
        var path=Holograms.Find(Holograms.Folder,cls);
        return path==null?Results.NotFound():Results.File(path,"model/gltf-binary");
    }
    bool Authorized(HttpContext c)=>!engine.Config.RequirePairing || TokenEquals(c.Request.Headers.Authorization.ToString(),"Bearer "+engine.Config.Token);
    async Task Socket(HttpContext ctx,bool tablet)
    {
        string origin=ctx.Request.Headers.Origin.ToString();
        if(tablet){if(origin!=$"http://{ctx.Request.Host}"){engine.Log.Write($"Tablet request refused: origin {(origin.Length>80?origin[..80]:origin)} for {ctx.Request.Host}");ctx.Response.StatusCode=403;return;}}
        // A web site open in a browser of this PC must not be able to press buttons; the iCUE widget has no such origin.
        else if(Uri.TryCreate(origin,UriKind.Absolute,out var site)&&(site.Scheme is "http" or "https")&&!site.IsLoopback){engine.Log.Write("Request refused from a web site: "+site.Host);ctx.Response.StatusCode=403;return;}
        else if(origin!=lastOrigin){lastOrigin=origin;engine.Log.Write("Widget origin: "+(origin==""?"none":origin.Length>120?origin[..120]:origin));}
        if(!ctx.WebSockets.IsWebSocketRequest){ctx.Response.StatusCode=400;return;}
        using var ws=await ctx.WebSockets.AcceptWebSocketAsync();
        using var life=CancellationTokenSource.CreateLinkedTokenSource(ctx.RequestAborted);
        string client=Guid.NewGuid().ToString("N");var hold=new HoldGate();
        bool registered=false;Action? handler=null,cockpit=null;Task? send=null;int cockpitQueued=0;object cockpitTick=new();
        var queue=Channel.CreateBounded<object>(new BoundedChannelOptions(64){FullMode=BoundedChannelFullMode.DropOldest,SingleReader=true},dropped=>{if(ReferenceEquals(dropped,cockpitTick))Volatile.Write(ref cockpitQueued,0);});
        string tabletId="";TaskCompletionSource? charge=null;Task? charging=null;
        try
        {
            if(tablet)
            {
                life.CancelAfter(TimeSpan.FromSeconds(8));string nonce=Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
                await ws.SendAsync(JsonSerializer.SerializeToUtf8Bytes(new{type="challenge",nonce},Config.Json),WebSocketMessageType.Text,true,life.Token);
                using var hello=await Receive(ws,life.Token);string Text(string name)=>hello!.RootElement.TryGetProperty(name,out var v)&&v.ValueKind==JsonValueKind.String?v.GetString()??"":"";
                if(hello==null||!engine.Tablets.Check(Text("key"),nonce,Text("proof"),Text("name")))
                {await Task.Delay(800,life.Token);await ws.CloseAsync(WebSocketCloseStatus.PolicyViolation,"Unknown tablet",CancellationToken.None);engine.Log.Write("Tablet refused");return;}
                tabletId=Text("key");life.CancelAfter(Timeout.Infinite);Interlocked.Increment(ref lanClients);engine.Log.Write("Tablet connected");
            }
            else if(engine.Config.RequirePairing)
            {
                life.CancelAfter(TimeSpan.FromSeconds(5));
                using var hello=await Receive(ws,life.Token);
                if(hello==null||hello.RootElement.GetProperty("type").GetString()!="auth"||!TokenEquals(hello.RootElement.GetProperty("token").GetString()??"",engine.Config.Token))
                {await ws.CloseAsync(WebSocketCloseStatus.PolicyViolation,"Pairing token required",CancellationToken.None);return;}
                life.CancelAfter(Timeout.Infinite);
            }

            Interlocked.Increment(ref engine.Clients);registered=true;
            send=Task.Run(async()=>{await foreach(var queued in queue.Reader.ReadAllAsync(life.Token)){object item=queued;if(ReferenceEquals(queued,cockpitTick)){Volatile.Write(ref cockpitQueued,0);item=new{type="cockpit",cockpit=engine.Cockpit()};}await ws.SendAsync(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(item,Config.Json)),WebSocketMessageType.Text,true,life.Token);}},life.Token);
            handler=()=>queue.Writer.TryWrite(new{type="state",state=engine.Snapshot()}); engine.Changed+=handler;handler();
            // One pending cockpit update at most, serialized when sent: a slow widget gets the latest values, never a backlog.
            cockpit=()=>{if(Interlocked.Exchange(ref cockpitQueued,1)==0)queue.Writer.TryWrite(cockpitTick);};engine.CockpitChanged+=cockpit;cockpit();
            long last=0;
            while(ws.State==WebSocketState.Open&&!life.IsCancellationRequested)
            {
                using var document=await Receive(ws,life.Token);if(document==null)break;
                if(tablet&&!engine.Tablets.Allowed(tabletId)){await ws.CloseAsync(WebSocketCloseStatus.PolicyViolation,"Unknown tablet",CancellationToken.None);break;}
                string requestId="",info="";
                try
                {
                    var j=document.RootElement;string type=j.GetProperty("type").GetString()??"";
                    requestId=j.TryGetProperty("requestId",out var rid)?rid.GetString()??"":"";
                    string id=j.TryGetProperty("id",out var value)?value.GetString()??"":"";
                    switch(type)
                    {
                        case "auth":
                            if(engine.Config.RequirePairing&&!TokenEquals(j.TryGetProperty("token",out var tok)?tok.GetString()??"":"",engine.Config.Token))throw new InvalidOperationException("Pairing token rejected");
                            break;
                        case "holdBegin": if(!engine.Actions.Any(a=>a.Id==id&&a.Dangerous))throw new ArgumentException("Unknown guarded action");hold.Begin(client,id);break;
                        case "holdPulse": hold.Pulse(client);break;
                        case "holdCancel": hold.Cancel(client);break;
                        case "action":
                            long elapsed=Environment.TickCount64-last;
                            if(elapsed<200&&engine.Actions.Any(a=>a.Id==id&&a.Dangerous))throw new InvalidOperationException("Please wait");
                            if(elapsed<60)await Task.Delay((int)(60-elapsed),life.Token); // Quick taps are spaced out, never dropped.
                            last=Environment.TickCount64;
                            if(engine.Actions.Any(a=>a.Id==id&&a.Dangerous)&&!hold.Commit(client,id,engine.Config.HoldDuration))throw new InvalidOperationException("Hold interrupted or too short");
                            await engine.Execute(id);break;
                        case "charge":
                        {
                            // The key stays down while the finger does. Answered when it is released.
                            if(id is not ("decoy" or "noise" or "ping" or "brake"))throw new ArgumentException("Unknown charge");
                            if(charging is {IsCompleted:false})throw new InvalidOperationException("Please wait");
                            charge=new(TaskCreationOptions.RunContinuationsAsynchronously);var release=charge.Task;string reply=requestId;requestId="";
                            charging=Task.Run(async()=>{string? error=null;try{await engine.Execute(id,release);}catch(Exception e) when(e is ArgumentException or InvalidOperationException){error=e.Message;}if(reply!="")queue.Writer.TryWrite(error==null?new{type="ack",requestId=reply,ok=true}:new{type="ack",requestId=reply,ok=false,error});});
                            break;
                        }
                        case "chargeEnd":charge?.TrySetResult();break;
                        case "indicator": engine.SetIndicator(id);break;
                        case "resetIndicators": engine.ResetIndicators();break;
                        case "binding": engine.SetBinding(id);break;
                        case "context": engine.Context(id);break;
                        case "accent": engine.SetAccent(id);break;
                        case "accent2": engine.SetAccent2(id);break;
                        case "background": engine.SetBackground(id);break;
                        case "panel": engine.SetPanel(id);break;
                        case "panelOpacity": engine.SetPanelOpacity(id);break;
                        case "fontScale": engine.SetFontScale(id);break;
                        case "radius": engine.SetRadius(id);break;
                        case "glow": engine.SetGlow(id);break;
                        case "quickColumns": engine.SetQuickColumns(id);break;
                        case "density": engine.SetDensity(id);break;
                        case "animations": engine.SetAnimations(id=="1"||id.Equals("true",StringComparison.OrdinalIgnoreCase));break;
                        case "theme": engine.SetTheme(id);break;
                        case "manufacturerColors": engine.SetManufacturerColors(id=="1"||id.Equals("true",StringComparison.OrdinalIgnoreCase));break;
                        case "dismissAlert": engine.DismissAlert(id);break;
                        case "combatMode": engine.SetCombatMode(id);break;
                        case "autoShow": if(tablet)throw new InvalidOperationException("À faire sur le PC");engine.SetAutoShow(id=="1");break;
                        case "hideOverlay" when !tablet: engine.HideOverlay();break;
                        case "look": engine.SetLook(id);break;
                        case "hello": engine.Hello((tablet?"tablette · ":"")+id);break;
                        case "pageError": engine.PageError(id);break;
                        case "journal": Journal.Write(engine);info=Journal.ShortFolder;break;
                        case "openJournal": Journal.OpenFolder();break;
                        case "checkUpdate": engine.CheckUpdateNow();break;
                        case "autoPage": engine.SetAutoPage(id=="1");break;
                        case "simulate": if(!engine.Simulation)throw new InvalidOperationException("Simulation inactive");engine.Simulate(id);break;
                        case "openTablet" when tablet:throw new InvalidOperationException("À faire sur le PC");
                        // "openUpdate" comes from pages older than 0.4.4, where the settings button opened GitHub.
                        case "openUpdate" or "installUpdate": engine.InstallUpdate();break;
                        case "openTablet": engine.OpenPage("/tablet");break;
                        case "test": engine.TestSignal();break;
                        case "ping":queue.Writer.TryWrite(new{type="pong"});break;
                        default:throw new ArgumentException("Unknown message type");
                    }
                    if(requestId!="")queue.Writer.TryWrite(new{type="ack",requestId,ok=true,info});
                }
                catch(Exception e) when(e is ArgumentException or InvalidOperationException or KeyNotFoundException or JsonException)
                {if(requestId!="")queue.Writer.TryWrite(new{type="ack",requestId,ok=false,error=e.Message});}
            }
        }
        catch(Exception e) when(e is WebSocketException or OperationCanceledException or JsonException or KeyNotFoundException or InvalidOperationException) {engine.Log.Write("Widget connection closed: "+e.GetType().Name);}
        finally
        {
            charge?.TrySetResult();if(tabletId!=""&&registered)Interlocked.Decrement(ref lanClients);
            hold.Cancel(client);if(handler!=null)engine.Changed-=handler;if(cockpit!=null)engine.CockpitChanged-=cockpit;
            if(registered)Interlocked.Decrement(ref engine.Clients);
            life.Cancel();queue.Writer.TryComplete();if(send!=null)try{await send;}catch{ }
        }
    }
    static async Task<JsonDocument?> Receive(WebSocket ws,CancellationToken cancel)
    {
        byte[] buffer=new byte[8192];int used=0;
        while(true)
        {
            var r=await ws.ReceiveAsync(buffer.AsMemory(used),cancel);
            if(r.MessageType==WebSocketMessageType.Close)return null;
            if(r.MessageType!=WebSocketMessageType.Text)throw new JsonException("Text only");
            used+=r.Count;if(used>=buffer.Length)throw new JsonException("Message too large");
            if(r.EndOfMessage)return JsonDocument.Parse(buffer.AsMemory(0,used));
        }
    }
    public async Task Stop(){if(lan!=null)await lan.StopAsync();if(app!=null)await app.StopAsync();}
}
