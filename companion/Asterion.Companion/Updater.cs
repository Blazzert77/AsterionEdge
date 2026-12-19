using System.Net.Http.Headers;
using System.Security.Cryptography;
namespace Asterion.Companion;

/// <summary>Downloads the installer published on GitHub and checks it against the fingerprint GitHub gives for that very file.</summary>
public static class Updater
{
    const long MaxSize=400L*1024*1024;
    public static string Folder=>Path.Combine(Config.DataDir,"maj");
    /// <summary>Only an installer published in the releases of the expected repository, with its fingerprint.</summary>
    public static bool Trusted(string repository,string url,string digest)=>
        Uri.TryCreate(url,UriKind.Absolute,out var u)&&u.Scheme=="https"&&u.Host=="github.com"&&u.UserInfo==""&&u.Query==""
        &&u.AbsolutePath.StartsWith($"/{repository}/releases/download/",StringComparison.OrdinalIgnoreCase)
        &&Path.GetFileName(u.AbsolutePath) is var name&&name.StartsWith("AsterionEdge-Setup-",StringComparison.Ordinal)&&name.EndsWith(".exe",StringComparison.Ordinal)
        &&digest.Length==71&&digest.StartsWith("sha256:",StringComparison.Ordinal)&&digest[7..].All(Uri.IsHexDigit);
    public static void Clean(){try{if(Directory.Exists(Folder))Directory.Delete(Folder,true);}catch(Exception e) when(e is IOException or UnauthorizedAccessException){}}
    public static async Task<string> Download(UpdateState update,string repository,Action<int> progress,CancellationToken cancel,HttpMessageHandler? handler=null)
    {
        if(!Trusted(repository,update.File,update.Digest))throw new InvalidOperationException("Installateur introuvable dans cette version");
        Clean();Directory.CreateDirectory(Folder);string target=Path.Combine(Folder,"AsterionEdge-Setup.exe"),part=target+".part";
        using var http=handler==null?new HttpClient():new HttpClient(handler);http.Timeout=TimeSpan.FromMinutes(15);
        http.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("AsterionEdge",update.CurrentVersion));
        using var response=await http.GetAsync(update.File,HttpCompletionOption.ResponseHeadersRead,cancel);response.EnsureSuccessStatusCode();
        long total=response.Content.Headers.ContentLength??0,done=0;if(total>MaxSize)throw new InvalidOperationException("Fichier trop gros");
        using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        await using(var input=await response.Content.ReadAsStreamAsync(cancel))
        await using(var output=File.Create(part))
        {
            var buffer=new byte[81920];int n,last=-1;
            while((n=await input.ReadAsync(buffer,cancel))>0)
            {
                done+=n;if(done>MaxSize)throw new InvalidOperationException("Fichier trop gros");
                hash.AppendData(buffer,0,n);await output.WriteAsync(buffer.AsMemory(0,n),cancel);
                int percent=total>0?(int)(done*100/total):0;if(percent!=last)progress(last=percent);
            }
        }
        if(!string.Equals(Convert.ToHexString(hash.GetHashAndReset()),update.Digest[7..],StringComparison.OrdinalIgnoreCase)){File.Delete(part);throw new InvalidOperationException("Téléchargement incomplet ou modifié, rien n’a été installé");}
        File.Move(part,target,true);return target;
    }
}
