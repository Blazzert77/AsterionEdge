using System.Text.RegularExpressions;

namespace Asterion.Core;

/// <summary>
/// Ship holograms: .glb files the player put in %LocalAppData%\AsterionEdge\hologrammes.
/// Asterion never ships them and never copies them anywhere: it only reads that folder on this PC.
/// </summary>
public static class Holograms
{
    public static string Folder=>Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AsterionEdge","hologrammes");
    static readonly Regex Safe=new("^[a-z0-9_]{1,80}$",RegexOptions.CultureInvariant,TimeSpan.FromMilliseconds(40));

    /// <summary>
    /// The model for a ship class as the game names it (DRAK_Cutlass_Black): the exact file first, then shorter names
    /// (drak_cutlass_black_pirate → drak_cutlass_black → drak_cutlass). Never a bare maker name. personnage.glb is the player on foot. null when there is none.
    /// Only plain names are accepted, so no path can leave the folder.
    /// </summary>
    public static string? Find(string folder,string? cls)
    {
        var name=(cls??"").Trim().ToLowerInvariant();
        if(!Safe.IsMatch(name)||!Directory.Exists(folder))return null;
        for(var n=name;;)
        {
            var path=Path.Combine(folder,n+".glb");
            if(File.Exists(path))return path;
            int cut=n.LastIndexOf('_');
            if(cut<=0||!n[..cut].Contains('_'))return null; // stop before a bare maker name
            n=n[..cut];
        }
    }
}
