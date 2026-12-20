using System.Security.Cryptography;
using System.Text.Json;
using Asterion.Core;
namespace Asterion.Companion;

public record ActionSpec(string Id,string Label,string Page,string Map,string Action,bool Dangerous,int PressMs,string Evidence,int MinimumPressMs=30,int MaximumPressMs=1500);
public record Catalog(string Version,string Note,List<ActionSpec> Actions);
public record ManualBinding(string Input,int PressMs = 90);
public record DefaultBindingSpec(string Id,string Map,string Action,string Input,string Evidence);
public record DefaultBindingCatalog(string Version,string Note,List<DefaultBindingSpec> Actions);
public record OfficialCatalog(string Version,string Note,Dictionary<string,string> Actions);
public sealed class Config
{
    // Official local telemetry of Star Citizen 5.0+. The passphrase is read from the game's own profile; fill this only to override it.
    public bool Telemetry { get; set; } = true;
    public string TelemetryPassphrase { get; set; } = "";
    public int TelemetryPort { get; set; } = 2942;
    // ask: page changes when you engage, pop-up when attacked. auto: also changes when attacked. alerts: never changes by itself.
    public string CombatMode { get; set; } = "ask";
    // Tablets on the home network. Off until the player turns it on.
    public bool TabletsEnabled { get; set; }
    public int TabletPort { get; set; } = 32148;
    public List<TabletKey> Tablets { get; set; } = [];
    public Dictionary<string,float> PeakSpeeds { get; set; } = [];
    public string StarCitizenPath { get; set; } = "";
    public string Branch { get; set; } = "LIVE";
    public string BindingProfile { get; set; } = "";
    public int Port { get; set; } = 32147;
    // Kept for backwards compatibility with 0.1.x configs. v0.2 auto-links on loopback and does not require manual pairing.
    public string Token { get; set; } = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
    public bool RequirePairing { get; set; } = false;
    public string Accent { get; set; } = "#00C8FA";
    public string Accent2 { get; set; } = "#2B8CFF";
    public string Background { get; set; } = "#061019";
    public string Panel { get; set; } = "#063044";
    public int PanelOpacity { get; set; } = 92;
    public int FontScale { get; set; } = 100;
    public int Radius { get; set; } = 2;
    public int Glow { get; set; } = 32;
    public int QuickColumns { get; set; } = 10;
    public string Density { get; set; } = "comfortable";
    public bool Animations { get; set; } = true;
    public bool ManufacturerColors { get; set; } = false;
    public string Theme { get; set; } = "nebula";
    public string Language { get; set; } = "fr";
    public bool CheckForUpdates { get; set; } = true;
    public string UpdateRepository { get; set; } = "Blazzert77/AsterionEdge";
    // Optional custom feed for future self-hosted distribution. Empty = GitHub Releases.
    public string UpdateFeedUrl { get; set; } = "";
    // Opens the cockpit over iCUE on the XENEON EDGE while the game runs. Off until the player asks for it.
    public bool AutoShow { get; set; }
    // Windows name of the screen to use instead of the XENEON EDGE (for example \\.\DISPLAY2). Empty = found by its shape.
    public string AutoShowScreen { get; set; } = "";
    public bool AutoContext { get; set; } = true;
    public int HoldDuration { get; set; } = 1800;
    public bool StartWithWindows { get; set; }
    public bool RestoreFocusFromIcue { get; set; } = true;
    public bool DebugLogging { get; set; }
    public Dictionary<string,ManualBinding> Overrides { get; set; } = [];
    public int CommandSchema { get; set; }
    public List<LogRule> LogRules { get; set; } = [];
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented=true, Converters={ new System.Text.Json.Serialization.JsonStringEnumConverter() } };
    public static string DataDir { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AsterionEdge");
    public static string FilePath => Path.Combine(DataDir,"config.json");
    public static Config Load()
    {
        Directory.CreateDirectory(DataDir);
        Config c;
        try { c=File.Exists(FilePath)? JsonSerializer.Deserialize<Config>(File.ReadAllText(FilePath),Json) ?? new():new Config(); }
        catch(JsonException)
        {
            // Keep the unreadable file for the user instead of refusing to start.
            try { File.Copy(FilePath,FilePath+".corrupt",true); } catch(IOException) { }
            c=new Config();
        }
        c.StarCitizenPath??=""; c.BindingProfile??=""; c.UpdateRepository??=""; c.UpdateFeedUrl??="";
        c.Overrides??=[]; c.LogRules??=[]; c.PeakSpeeds??=[]; c.Tablets??=[]; c.Tablets.RemoveAll(t=>t==null||string.IsNullOrEmpty(t.Id)||t.Secret==null||t.Secret.Length<32);
        if(c.TabletPort is <1024 or >65535||c.TabletPort==c.Port)c.TabletPort=32148; c.TelemetryPassphrase??="";c.AutoShowScreen??="";
        if(c.TelemetryPort is <1024 or >65535)c.TelemetryPort=2942;
        if(!new[]{"ask","auto","alerts"}.Contains(c.CombatMode))c.CombatMode="ask";
        c.LogRules.RemoveAll(r=>r==null||r.Pattern==null||r.LocalActor==null);
        foreach(var key in c.Overrides.Where(o=>o.Value?.Input==null).Select(o=>o.Key).ToList()) c.Overrides.Remove(key);
        // Before schema 2, "doors" meant unlocking, not opening. Preserve that shortcut under its actual function.
        if(c.CommandSchema<2)
        {
            if(c.Overrides.Remove("doors",out var oldDoorBinding))c.Overrides.TryAdd("doorunlock",oldDoorBinding);
            c.CommandSchema=2;
        }
        // Schema 3: alerts are amber and red. Maker colours (amber for Drake) hid them, so they start off; the setting remains.
        if(c.CommandSchema<3){c.ManufacturerColors=false;c.CommandSchema=3;}
        if(!GameFolders.Branches.Contains(c.Branch,StringComparer.OrdinalIgnoreCase)) c.Branch="LIVE"; else c.Branch=c.Branch.ToUpperInvariant();
        c.Port=Math.Clamp(c.Port,1024,65535); c.HoldDuration=Math.Clamp(c.HoldDuration,1500,3000);
        if((c.Token?.Length??0)<32) c.Token=Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
        static bool Color(string v)=>System.Text.RegularExpressions.Regex.IsMatch(v??"","^#[0-9a-fA-F]{6}$");
        if(!Color(c.Accent))c.Accent="#00C8FA";
        if(!Color(c.Accent2))c.Accent2="#2B8CFF";
        if(!Color(c.Background))c.Background="#061019";
        if(!Color(c.Panel))c.Panel="#063044";
        c.PanelOpacity=Math.Clamp(c.PanelOpacity,60,100);
        c.FontScale=Math.Clamp(c.FontScale,85,120);
        c.Radius=Math.Clamp(c.Radius,0,20);
        c.Glow=Math.Clamp(c.Glow,0,100);
        c.QuickColumns=Math.Clamp(c.QuickColumns,6,12);
        if(!new[]{"compact","comfortable","large"}.Contains(c.Density,StringComparer.OrdinalIgnoreCase))c.Density="comfortable"; else c.Density=c.Density.ToLowerInvariant();
        if(!new[]{"nebula","graphite","tactical","minimal","amber","solar","violet","custom"}.Contains(c.Theme,StringComparer.OrdinalIgnoreCase))c.Theme="nebula"; else c.Theme=c.Theme.ToLowerInvariant();
        if(c.Language!="fr"&&c.Language!="en")c.Language="fr";
        c.Save(); return c;
    }
    public void Save()
    {
        string tmp=FilePath+".tmp"; File.WriteAllText(tmp,JsonSerializer.Serialize(this,Json)); File.Move(tmp,FilePath,true);
    }
}
public sealed class DebugLog
{
    readonly object gate=new();
    public void Write(string message)
    {
        lock(gate) try
        {
            string file=Path.Combine(Config.DataDir,"companion.log");
            if(File.Exists(file)&&new FileInfo(file).Length>1_000_000) File.Move(file,file+".1",true);
            File.AppendAllText(file,$"{DateTimeOffset.Now:O} {message}{Environment.NewLine}");
        } catch(IOException) { }
    }
}
