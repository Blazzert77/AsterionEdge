using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using Asterion.Core;
namespace Asterion.Companion;

/// <summary>One allowed tablet. The secret only ever travels inside the QR code; afterwards the tablet proves it knows it.</summary>
public sealed class TabletKey
{
    public string Id{get;set;}="";public string Secret{get;set;}="";public string Name{get;set;}="";public DateTimeOffset Created{get;set;}public DateTimeOffset? LastSeen{get;set;}
}
public sealed class Tablets(Config config,object gate)
{
    /// <summary>Set by the test harness only, where the machine has no home network.</summary>
    public static string? TestAddress;
    static readonly TimeSpan Unused=TimeSpan.FromMinutes(15);
    static string Random(int bytes)=>Convert.ToHexString(RandomNumberGenerator.GetBytes(bytes)).ToLowerInvariant();
    void Prune(){config.Tablets.RemoveAll(t=>t.LastSeen==null&&DateTimeOffset.UtcNow-t.Created>Unused);}
    public string New()
    {
        lock(gate)
        {
            config.Tablets.RemoveAll(t=>t.LastSeen==null);
            if(config.Tablets.Count>=8)throw new InvalidOperationException("Huit tablettes au maximum : retires-en une d’abord");
            var key=new TabletKey{Id=Random(4),Secret=Random(16),Name="Tablette",Created=DateTimeOffset.UtcNow};config.Tablets.Add(key);config.Save();return key.Id+"."+key.Secret;
        }
    }
    public void Remove(string id){lock(gate){config.Tablets.RemoveAll(t=>t.Id==id);config.Save();}}
    public bool Allowed(string id){lock(gate)return config.Tablets.Any(t=>t.Id==id);}
    public static string Proof(string secret,string nonce)=>Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret),Encoding.UTF8.GetBytes(nonce))).ToLowerInvariant();
    public bool Check(string id,string nonce,string proof,string name)
    {
        lock(gate)
        {
            Prune();var key=config.Tablets.FirstOrDefault(t=>t.Id==id);
            if(key==null||!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(Proof(key.Secret,nonce)),Encoding.UTF8.GetBytes(proof)))return false;
            key.LastSeen=DateTimeOffset.UtcNow;name=new string(name.Where(c=>char.IsLetterOrDigit(c)||c is ' ' or '-' or '.').Take(40).ToArray()).Trim();if(name!="")key.Name=name;config.Save();return true;
        }
    }
    public object[] List(){lock(gate){Prune();return config.Tablets.Where(t=>t.LastSeen!=null).Select(t=>(object)new{t.Id,t.Name,t.LastSeen}).ToArray();}}
    public static bool Private(IPAddress? ip)
    {
        if(ip==null)return false;if(ip.IsIPv4MappedToIPv6)ip=ip.MapToIPv4();if(IPAddress.IsLoopback(ip)||TestAddress!=null&&ip.ToString()==TestAddress)return true;if(ip.AddressFamily!=AddressFamily.InterNetwork)return false;
        var b=ip.GetAddressBytes();return b[0]==10||b[0]==172&&b[1] is >=16 and <=31||b[0]==192&&b[1]==168;
    }
    /// <summary>Home network addresses of this PC, the one with a router first. VPN and virtual adapters are left out when a real one exists.</summary>
    public static string[] Addresses()
    {
        var found=new List<(string Ip,int Rank)>();
        foreach(var n in NetworkInterface.GetAllNetworkInterfaces())
        {
            if(n.OperationalStatus!=OperationalStatus.Up||n.NetworkInterfaceType is NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel or NetworkInterfaceType.Ppp)continue;
            IPInterfaceProperties p;try{p=n.GetIPProperties();}catch(NetworkInformationException){continue;}
            bool router=p.GatewayAddresses.Any(g=>g.Address.AddressFamily==AddressFamily.InterNetwork&&!g.Address.Equals(IPAddress.Any)&&Private(g.Address));
            string label=(n.Name+" "+n.Description).ToLowerInvariant();bool odd=new[]{"virtual","hyper-v","vethernet","wsl","docker","vpn","wireguard","tap-","tailscale","zerotier"}.Any(label.Contains);
            foreach(var a in p.UnicastAddresses)if(a.Address.AddressFamily==AddressFamily.InterNetwork&&Private(a.Address)&&!IPAddress.IsLoopback(a.Address))found.Add((a.Address.ToString(),(router?0:2)+(odd?1:0)));
        }
        return found.OrderBy(x=>x.Rank).Select(x=>x.Ip).Distinct().ToArray();
    }
}
