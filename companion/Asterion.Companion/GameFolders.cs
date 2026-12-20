using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
namespace Asterion.Companion;

/// <summary>Finds where Star Citizen is installed, wherever the player put it. Reads only.</summary>
public static partial class GameFolders
{
    public static readonly string[] Branches=["LIVE","PTU","EPTU","HOTFIX","TECH-PREVIEW"];
    [DllImport("kernel32.dll",SetLastError=true)] static extern IntPtr OpenProcess(uint access,bool inherit,int pid);
    [DllImport("kernel32.dll",SetLastError=true,CharSet=CharSet.Unicode)] static extern bool QueryFullProcessImageNameW(IntPtr process,uint flags,StringBuilder name,ref uint size);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr handle);
    [GeneratedRegex(@"[A-Za-z]:(?:\\{1,2}|/)[^""'<>|*?\r\n\t()\[\],;]*?(?:\\{1,2}|/)(?:LIVE|PTU|EPTU|HOTFIX|TECH-PREVIEW)(?![A-Za-z0-9_-])",RegexOptions.IgnoreCase)] private static partial Regex BranchInText();

    /// <summary>Path of a running program. The anti-cheat refuses the usual way (Process.MainModule); Windows still gives the name with limited rights.</summary>
    public static string? ProcessPath(int pid)
    {
        if(!OperatingSystem.IsWindows()){using var p=System.Diagnostics.Process.GetProcessById(pid);return p.MainModule?.FileName;}
        IntPtr h=OpenProcess(0x1000,false,pid);if(h==IntPtr.Zero)return null;
        try{var text=new StringBuilder(1024);uint size=1024;return QueryFullProcessImageNameW(h,0,text,ref size)?text.ToString():null;}finally{CloseHandle(h);}
    }
    /// <summary>...\StarCitizen\LIVE\Bin64\StarCitizen.exe gives ...\StarCitizen\LIVE.</summary>
    public static string? BranchOf(string? exe)
    {
        string? branch=string.IsNullOrEmpty(exe)?null:Path.GetDirectoryName(Path.GetDirectoryName(exe));
        return branch!=null&&Branches.Contains(Path.GetFileName(branch),StringComparer.OrdinalIgnoreCase)?branch:null;
    }
    /// <summary>The game itself has to be there: a backup of the settings also holds a LIVE folder.</summary>
    public static bool IsBranch(string path)=>File.Exists(Path.Combine(path,"Data.p4k"))||File.Exists(Path.Combine(path,"Bin64","StarCitizen.exe"));
    /// <summary>Game folders named in the launcher's log, as it writes the folder of every start.</summary>
    public static IEnumerable<string> InText(string text)=>BranchInText().Matches(text).Select(m=>m.Value.Replace(@"\\",@"\").Replace('/','\\')).Distinct(StringComparer.OrdinalIgnoreCase);
    static IEnumerable<string> FromLauncher()
    {
        string log=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"rsilauncher","logs","log.log");string text;
        try
        {
            using var s=new FileStream(log,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);if(s.Length>4_000_000)s.Seek(-4_000_000,SeekOrigin.End);
            using var r=new StreamReader(s);text=r.ReadToEnd();
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException){return [];}
        return InText(text);
    }
    static readonly string[] Skipped=["Windows","ProgramData","$Recycle.Bin","System Volume Information","Recovery","Users","PerfLogs"];
    /// <summary>Folders holding a game branch, at most three levels below the given folder.</summary>
    public static IEnumerable<string> Scan(string folder,int depth=3)
    {
        string[] children;try{children=Directory.GetDirectories(folder);}catch(Exception e) when(e is IOException or UnauthorizedAccessException){yield break;}
        foreach(var child in children)
        {
            string name=Path.GetFileName(child);
            if(Branches.Contains(name,StringComparer.OrdinalIgnoreCase)){if(IsBranch(child))yield return child;continue;}
            if(depth>0&&!Skipped.Contains(name,StringComparer.OrdinalIgnoreCase))foreach(var found in Scan(child,depth-1))yield return found;
        }
    }
    static DateTime LastPlayed(string branch){try{return File.GetLastWriteTimeUtc(Path.Combine(branch,"Game.log"));}catch(Exception e) when(e is IOException or UnauthorizedAccessException){return default;}}
    public static List<string> Order(IEnumerable<string> branches)=>branches.Distinct(StringComparer.OrdinalIgnoreCase).Where(IsBranch).OrderByDescending(LastPlayed).ToList();
    /// <summary>Every installed branch, the last one played first. The disks are searched only when the launcher does not tell.</summary>
    public static List<string> All(bool searchDisks)
    {
        List<string> found=[];
        string[] drives;try{drives=DriveInfo.GetDrives().Where(d=>d.IsReady&&d.DriveType==DriveType.Fixed).Select(d=>d.RootDirectory.FullName).ToArray();}catch(IOException){drives=[];}
        foreach(var drive in drives)foreach(string relative in new[]{"StarCitizen","Roberts Space Industries/StarCitizen","Program Files/Roberts Space Industries/StarCitizen","Games/StarCitizen","Games/Roberts Space Industries/StarCitizen"})
            foreach(var b in Branches)found.Add(Path.Combine(drive,relative.Replace('/',Path.DirectorySeparatorChar),b));
        found.AddRange(FromLauncher());var list=Order(found);
        return list.Count>0||!searchDisks?list:Order(drives.SelectMany(d=>Scan(d)));
    }
}
