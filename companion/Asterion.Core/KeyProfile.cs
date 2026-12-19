using System.Xml;
using System.Xml.Linq;

namespace Asterion.Core;

/// <summary>
/// Builds a control profile the player can load from the game's own "Control Profiles" menu. It holds every binding the
/// player already has, plus a free key for the actions Star Citizen leaves without one. The player's files are only read.
/// </summary>
public static class KeyProfile
{
    public const string FileName="layout_Asterion_exported.xml";
    /// <summary>Catalog ids that need a key, most useful first.</summary>
    public static readonly string[] Wanted=["doors","doorlock","doorunlock","doorlocks","coolersUp","coolersDown","salute","wave","greet","agree","clap","laugh","point","come",
        "limiter","gsafe","esp","gravity","proximity","salvagesizeUp","salvagesizeDown","salvagedisintegrate","panic"];
    // Earlier betas gave these a key although the game already has one on the mouse. The game's own shortcut is put back; null = simply forgotten.
    static readonly Dictionary<string,string?> Restore=new(){["v_toggle_mining_laser_type"]="kb1_lalt+mouse1",["v_salvage_toggle_beam_spacing_axis"]="kb1_lalt+mouse2",["v_salvage_cycle_modifiers_focused"]=null};
    /// <summary>The player's keys still hold a shortcut that an earlier Asterion profile replaced: the new profile has to be loaded once more.</summary>
    public static bool Outdated(string? playerXml)=>playerXml!=null&&Restore.Keys.Any(a=>System.Text.RegularExpressions.Regex.IsMatch(playerXml,$"name=\"{a}\">\\s*<rebind input=\"kb1_r(ctrl|alt)\\+np_"));
    static readonly string[] Pad=["np_1","np_2","np_3","np_4","np_5","np_6","np_7","np_8","np_9","np_0","np_add","np_subtract","np_multiply","np_divide","np_period","np_enter"];
    public static IEnumerable<string> Pool=>new[]{"rctrl","ralt"}.SelectMany(m=>Pad.Select(k=>$"kb1_{m}+{k}"));
    public static string Build(string? playerXml,IEnumerable<(string Map,string Action)> missing,IEnumerable<string> taken)
    {
        XElement? own=null;
        if(!string.IsNullOrWhiteSpace(playerXml))
        {
            using var reader=XmlReader.Create(new StringReader(playerXml),new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=8_000_000});
            var root=XDocument.Load(reader).Root!;own=root.DescendantsAndSelf().FirstOrDefault(x=>x.Element("actionmap")!=null||x.Element("options")!=null);
        }
        foreach(var a in own?.Descendants("action").ToArray()??[])
        {
            if(!Restore.TryGetValue((string?)a.Attribute("name")??"",out var original))continue;
            foreach(var b in a.Elements("rebind").Where(b=>Pool.Contains(((string?)b.Attribute("input")??"").Trim(),StringComparer.OrdinalIgnoreCase)).ToArray())if(original==null)b.Remove();else b.SetAttributeValue("input",original);
            if(!a.Elements("rebind").Any())a.Remove();
        }
        var used=new HashSet<string>(taken,StringComparer.OrdinalIgnoreCase);
        foreach(var b in own?.Descendants("rebind")??[])used.Add(((string?)b.Attribute("input")??"").Trim());
        var free=new Queue<string>(Pool.Where(k=>!used.Contains(k)));
        var result=new XElement("ActionMaps",new XAttribute("version","1"),new XAttribute("optionsVersion","2"),new XAttribute("rebindVersion","2"),new XAttribute("profileName","Asterion"),
            new XElement("CustomisationUIHeader",new XAttribute("label","Asterion"),new XAttribute("description","Tes touches + Asterion Edge"),new XAttribute("image",""),new XElement("devices",new XElement("keyboard",new XAttribute("instance","1")))));
        foreach(var x in own?.Elements().Where(x=>x.Name.LocalName!="CustomisationUIHeader")??[])result.Add(new XElement(x));
        if(!result.Elements("options").Any(x=>(string?)x.Attribute("type")=="keyboard"))result.Add(new XElement("options",new XAttribute("type","keyboard"),new XAttribute("instance","1")));
        if(result.Element("modifiers")==null)result.Add(new XElement("modifiers"));
        foreach(var (map,action) in missing)
        {
            if(!free.TryDequeue(out var key))break;
            var m=result.Elements("actionmap").FirstOrDefault(x=>(string?)x.Attribute("name")==map);if(m==null){m=new XElement("actionmap",new XAttribute("name",map));result.Add(m);}
            var a=m.Elements("action").FirstOrDefault(x=>(string?)x.Attribute("name")==action);if(a==null){a=new XElement("action",new XAttribute("name",action));m.Add(a);}
            a.Add(new XElement("rebind",new XAttribute("input",key)));
        }
        return result+Environment.NewLine;
    }
}
