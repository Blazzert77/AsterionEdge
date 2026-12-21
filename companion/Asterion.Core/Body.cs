using System.Text.RegularExpressions;

namespace Asterion.Core;

/// <summary>
/// The player's body as Game.log reports it: injuries per limb and what is carried.
/// The telemetry has neither. The player's handle is read from the log only to tell their own items from other players';
/// it is kept in memory, never shown, saved or sent.
/// </summary>
public sealed class BodyLog
{
    public static readonly string[] Parts=["head","torso","leftArm","rightArm","leftLeg","rightLeg"];
    static readonly TimeSpan Limit=TimeSpan.FromMilliseconds(40);
    // "<anything> Injury Detected - Left Arm - Tier 2" (English), and the same shape in a translated game.
    static readonly Regex Injury=new(@"Added notification ""[^""]{0,80}?(?:Injury Detected|Blessure d[ée]tect[ée]e)\s*[-–]\s*(?<part>[^""\-–]{2,30}?)\s*[-–]\s*(?:Tier|Niveau|Rang)\s*(?<tier>[1-3])",RegexOptions.CultureInvariant|RegexOptions.IgnoreCase,Limit);
    static readonly Regex MedBed=new(@"<MED BED HEAL>\s*Actor:\s*(?<actor>\S+).*?surgery event Success",RegexOptions.CultureInvariant|RegexOptions.IgnoreCase,Limit);
    static readonly Regex Handle=new(@"(?:\bHandle\[|\bnickname="")(?<h>[A-Za-z0-9_\-]{2,32})",RegexOptions.CultureInvariant,Limit);
    static readonly Regex Attach=new(@"<AttachmentReceived>\s*Player\[(?<p>[^\]]{1,40})\]\s*Attachment\[[^,\]]*,\s*(?<cls>[A-Za-z0-9_]{2,80}),\s*(?<id>\d{1,20})\].*?Port\[(?<port>[A-Za-z0-9_]{2,60})\]",RegexOptions.CultureInvariant,Limit);
    static readonly Regex Store=new(@"<StoreItem>\s*Request\[\d+\]\s*store\s*'[^']*'\s*\[(?<id>\d{1,20})\]",RegexOptions.CultureInvariant,Limit);
    static readonly Regex Carried=new(@"^(weapon_attach_hand_right|wep_stocked_\d+|wep_sidearm|wep_melee|utility_attach_\d+)$",RegexOptions.CultureInvariant,Limit);

    string? handle;
    readonly Dictionary<string,int> injuries=[];
    readonly Dictionary<string,(string Cls,string Id)> carried=[];
    public IReadOnlyDictionary<string,int> Injuries=>injuries;
    public IReadOnlyDictionary<string,(string Cls,string Id)> Items=>carried;

    public void Clear(){injuries.Clear();carried.Clear();}
    /// <summary>Invented, for the simulator only.</summary>
    public void Demo(){Clear();injuries["torso"]=3;injuries["leftArm"]=1;carried["weapon_attach_hand_right"]=("P4-AR","1");carried["wep_stocked_1"]=("P4-AR","1");carried["wep_sidearm"]=("Arclight","2");carried["utility_attach_1"]=("Multitool","3");carried["utility_attach_2"]=("ParaMed","4");}

    static string? PartOf(string text)
    {
        var t=text.Trim().ToLowerInvariant();
        bool left=t.Contains("left")||t.Contains("gauche"),right=t.Contains("right")||t.Contains("droit");
        if(t.Contains("head")||t.Contains("tête")||t.Contains("tete"))return "head";
        if(t.Contains("torso")||t.Contains("chest")||t.Contains("torse")||t.Contains("thorax"))return "torso";
        if(t.Contains("arm")||t.Contains("bras"))return left?"leftArm":right?"rightArm":null;
        if(t.Contains("leg")||t.Contains("jambe"))return left?"leftLeg":right?"rightLeg":null;
        return null;
    }

    /// <summary>Reads one Game.log line. True when what is shown changed.</summary>
    public bool Read(string line)
    {
        if(line.Length>16_384)return false;
        try
        {
            if(line.Contains("CSessionManager::OnClientSpawned",StringComparison.OrdinalIgnoreCase)){bool had=injuries.Count+carried.Count>0;Clear();return had;}
            if(line.Contains("Added notification",StringComparison.Ordinal))
            {
                var m=Injury.Match(line);
                if(m.Success&&PartOf(m.Groups["part"].Value) is {} part){injuries[part]=m.Groups["tier"].Value[0]-'0';return true;}
            }
            if(line.Contains("<MED BED HEAL>",StringComparison.Ordinal))
            {
                var m=MedBed.Match(line);
                if(m.Success&&(handle==null||m.Groups["actor"].Value==handle)){bool had=injuries.Count>0;injuries.Clear();return had;}
                return false;
            }
            if(line.Contains("<AttachmentReceived>",StringComparison.Ordinal))
            {
                var m=Attach.Match(line);
                if(!m.Success||handle==null||m.Groups["p"].Value!=handle)return false;
                string port=m.Groups["port"].Value.ToLowerInvariant();
                if(!Carried.IsMatch(port))return false;
                foreach(var k in carried.Where(x=>x.Value.Id==m.Groups["id"].Value).Select(x=>x.Key).ToList())carried.Remove(k); // moved from another port
                carried[port]=(m.Groups["cls"].Value,m.Groups["id"].Value);return true;
            }
            if(line.Contains("<StoreItem>",StringComparison.Ordinal))
            {
                var m=Store.Match(line);if(!m.Success)return false;
                var gone=carried.Where(x=>x.Value.Id==m.Groups["id"].Value).Select(x=>x.Key).ToList();
                foreach(var k in gone)carried.Remove(k);return gone.Count>0;
            }
            if(handle==null&&(line.Contains("Handle[",StringComparison.Ordinal)||line.Contains("nickname=\"",StringComparison.Ordinal)))
            {
                var m=Handle.Match(line);if(m.Success)handle=m.Groups["h"].Value;
            }
        }
        catch(RegexMatchTimeoutException){}
        return false;
    }

    /// <summary>What the cockpit shows: injuries (part → tier 1-3) and items by place, with a readable name.</summary>
    public object View(Func<string,string?>? name=null)
    {
        string Name(string cls)=>name?.Invoke(cls) ?? Pretty(cls);
        object? At(string port)=>carried.TryGetValue(port,out var x)?Name(x.Cls):null;
        string[] Many(string prefix)=>carried.Where(x=>x.Key.StartsWith(prefix,StringComparison.Ordinal)).OrderBy(x=>x.Key,StringComparer.Ordinal).Select(x=>Name(x.Value.Cls)).ToArray();
        return new{injuries=new Dictionary<string,int>(injuries),hand=At("weapon_attach_hand_right"),primary=Many("wep_stocked_"),sidearm=At("wep_sidearm"),melee=At("wep_melee"),utility=Many("utility_attach_")};
    }
    /// <summary>"behr_rifle_ballistic_01" → "Behr Rifle Ballistic 01" when the game's own name is not known.</summary>
    public static string Pretty(string cls)=>string.Join(' ',cls.Split('_',StringSplitOptions.RemoveEmptyEntries).Select(w=>char.ToUpperInvariant(w[0])+w[1..]));
}

/// <summary>Item names from the game's localization file (global.ini), when one is installed next to the game. Read once, bounded.</summary>
public sealed class ItemNames
{
    readonly Dictionary<string,string> names=new(StringComparer.OrdinalIgnoreCase);
    public int Count=>names.Count;
    public static ItemNames Load(string? branchPath)
    {
        var n=new ItemNames();
        if(string.IsNullOrWhiteSpace(branchPath))return n;
        try
        {
            var root=Path.Combine(branchPath,"data","Localization");
            if(!Directory.Exists(root))return n;
            foreach(var file in Directory.EnumerateFiles(root,"global.ini",SearchOption.AllDirectories).Take(4))
            {
                if(new FileInfo(file).Length>64_000_000)continue;
                foreach(var line in File.ReadLines(file))
                {
                    if(!line.StartsWith("item_Name",StringComparison.OrdinalIgnoreCase))continue;
                    int eq=line.IndexOf('=');if(eq<10)continue;
                    var key=line[9..eq];if(key.EndsWith(",P",StringComparison.Ordinal))key=key[..^2];
                    var value=line[(eq+1)..].Trim();
                    if(value.Length>0&&value.Length<80)n.names.TryAdd(key,value);
                }
                if(n.names.Count>0)break;
            }
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException){}
        return n;
    }
    public string? Find(string cls)=>names.TryGetValue(cls,out var v)?v:null;
}
