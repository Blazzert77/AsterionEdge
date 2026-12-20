using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Asterion.Core.Telemetry;
namespace Asterion.Companion;

/// <summary>One text file a player can send when something does not work: what Asterion sees, and what it did. Keys, passphrase and Windows name never go in.</summary>
public static partial class Journal
{
    [GeneratedRegex(@"[A-Za-z0-9+/_-]{24,}={0,2}")] private static partial Regex Secret();
    [GeneratedRegex(@"(?i)([\\/]+(?:users|home)[\\/]+)[^\\/\r\n""']+")] private static partial Regex UserFolder();

    /// <summary>Removes the known secrets, anything shaped like one, and the Windows user name.</summary>
    public static string Clean(string text,IEnumerable<string?> secrets)
    {
        foreach(var s in secrets)if(!string.IsNullOrWhiteSpace(s)&&s.Length>2)text=text.Replace(s,"[retiré]",StringComparison.OrdinalIgnoreCase);
        text=UserFolder().Replace(text,"$1[toi]");
        return Secret().Replace(text,m=>m.Value.Any(char.IsDigit)&&m.Value.Any(char.IsLetter)?"[retiré]":m.Value);
    }
    /// <summary>Telemetry options found in the game's profile, without the passphrase itself.</summary>
    public static IEnumerable<string> TelemetryOptions(string xml)
    {
        List<string> found=[];
        try
        {
            using var r=XmlReader.Create(new StringReader(xml),new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null});
            while(r.Read())if(r.NodeType==XmlNodeType.Element&&r.Name=="Attr"&&r.GetAttribute("name") is {} name&&name.Contains("Telemetry",StringComparison.OrdinalIgnoreCase))
                found.Add(name+" = "+(name.Contains("Pass",StringComparison.OrdinalIgnoreCase)?(string.IsNullOrEmpty(r.GetAttribute("value"))?"vide":"présente (valeur non copiée)"):r.GetAttribute("value")));
        }
        catch(XmlException){found.Add("fichier illisible");}
        return found;
    }
    static bool PortOpen(int port)
    {
        try{using var c=new TcpClient();return c.ConnectAsync("127.0.0.1",port).Wait(700)&&c.Connected;}catch(Exception e) when(e is AggregateException or SocketException){return false;}
    }
    static string When(string file){try{return File.Exists(file)?File.GetLastWriteTime(file).ToString("dd/MM/yyyy HH:mm:ss"):"absent";}catch(Exception e) when(e is IOException or UnauthorizedAccessException){return "accès refusé";}}
    static string Read(string file)
    {
        try{using var s=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);using var r=new StreamReader(s);return r.ReadToEnd();}
        catch(Exception e) when(e is IOException or UnauthorizedAccessException){return "";}
    }
    public static string Build(Engine engine)
    {
        var c=engine.Config;var t=engine.Telemetry;var b=new StringBuilder();List<string> causes=[];
        void Title(string s)=>b.AppendLine().AppendLine("== "+s+" ==");void Row(string k,object? v)=>b.AppendLine($"{k,-30}: {v}");
        string branch=engine.BranchPath;bool folder=!engine.NoFolder;
        Title("ASTERION");
        Row("Version",Engine.CurrentVersion);Row("Windows",RuntimeInformation.OSDescription+" "+RuntimeInformation.OSArchitecture);Row("Lancé depuis",AppContext.BaseDirectory);
        Row("Installation",engine.CanInstall?"installateur":"portable");Row("Administrateur",OperatingSystem.IsWindows()?Environment.IsPrivilegedProcess:"—");
        Row("Mise à jour",$"vérifiée : {engine.Update.Checked}, disponible : {engine.Update.Available} {engine.Update.LatestVersion} {engine.Update.Error}");
        Row("Écrans reliés",engine.Clients);foreach(var s in engine.Screens)Row("  écran",s);
        Row("Cockpit automatique",$"{(c.AutoShow?"activé":"coupé")}, visible : {engine.OverlayVisible} {engine.OverlayError}");
        Row("Tablettes",$"{(c.TabletsEnabled?"activées":"coupées")}, {c.Tablets.Count} connue(s), port {c.TabletPort}");

        Title("STAR CITIZEN");
        Row("Jeu lancé",engine.Running);Row("Dossier utilisé",folder?branch:"INTROUVABLE ("+(c.StarCitizenPath==""?"aucun":branch)+")");Row("Version du jeu",engine.Build);
        foreach(var f in GameFolders.All(false))Row("Installation trouvée",f);
        Row("Game.log",When(engine.LogPath));Row("Programme du jeu",engine.GameProgram);
        if(!folder)causes.Add("Le dossier de Star Citizen n'est pas trouvé : fenêtre d'Asterion > Parcourir…");
        if(!engine.Running)causes.Add("Star Citizen n'était pas lancé au moment du journal : refais-le avec le jeu ouvert.");

        Title("TÉLÉMÉTRIE");
        string state=t.State.ToString();Row("Liaison",state);Row("Dernière erreur",t.LastError==""?"aucune":t.LastError);Row("Dernières données",t.SinceLastFrame is {} age?$"il y a {age/1000.0:0.0} s":"jamais reçues");Row("Commandes officielles",t.Actions.Count);
        bool open=PortOpen(c.TelemetryPort);Row($"Port {c.TelemetryPort}",open?"ouvert":"fermé");
        bool pass=false;
        try
        {
            string clients=Path.Combine(branch,"USER","Client");
            if(Directory.Exists(clients))foreach(var dir in Directory.GetDirectories(clients))
            {
                string file=Path.Combine(dir,"Profiles","default","attributes.xml");Row($"Profil {Path.GetFileName(dir)}",When(file));
                foreach(var line in TelemetryOptions(Read(file))){Row("  option",line);pass|=line.Contains("présente");}
            }
            else Row("Profils",folder?"dossier USER absent":"—");
            foreach(var line in Read(Path.Combine(branch,"user.cfg")).Split('\n').Where(l=>l.Contains("telemetry",StringComparison.OrdinalIgnoreCase)))Row("user.cfg",line.Contains("pass",StringComparison.OrdinalIgnoreCase)?"passphrase présente (valeur non copiée)":line.Trim());
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException){Row("Profils",e.GetType().Name);}
        if(folder&&state=="NoPassphrase")causes.Add("Aucune passphrase dans le profil du jeu : active « Game Telemetry », puis ferme les options.");
        if(state=="Rejected")causes.Add("Le jeu refuse la passphrase : « Regenerate » dans les options de télémétrie.");
        if(engine.Running&&pass&&!open)causes.Add($"Passphrase trouvée, mais le jeu n'écoute pas sur le port {c.TelemetryPort} : « Game Telemetry » est sans doute sur No, ou le jeu n'a pas été relancé.");

        Title("TOUCHES");
        var missing=engine.MissingKeyNames();Row("Profil de touches",When(engine.ProfilePath));Row("Erreur de lecture",engine.BindingError==""?"aucune":engine.BindingError);Row("Profil Asterion écrit",When(Path.Combine(branch,"USER","Client","0","Controls","Mappings",Asterion.Core.KeyProfile.FileName)));
        Row("Touches à charger",missing.Length==0?"aucune":missing.Length+" ("+string.Join(", ",missing)+")");Row("Sans effet en jeu",string.Join(", ",engine.IgnoredNames()));
        if(missing.Length>0&&folder)causes.Add("Le profil de touches Asterion n'est pas chargé dans le jeu : certains boutons ne marcheront pas.");

        string logs=string.Concat(new[]{".1",""}.Select(x=>Read(Path.Combine(Config.DataDir,"companion.log"+x))));var lines=logs.Split('\n');
        var errors=lines.Where(l=>l.Contains("ERROR",StringComparison.Ordinal)||l.Contains("failed",StringComparison.OrdinalIgnoreCase)).TakeLast(40).ToArray();
        Title("ERREURS ("+errors.Length+" dernières)");foreach(var l in errors)b.AppendLine(l.TrimEnd());if(errors.Length==0)b.AppendLine("aucune");
        Title("HISTORIQUE (400 dernières lignes)");foreach(var l in lines.TakeLast(400))b.AppendLine(l.TrimEnd());

        var head=new StringBuilder().AppendLine($"JOURNAL ASTERION EDGE · {DateTime.Now:dd/MM/yyyy HH:mm:ss}").AppendLine("À envoyer à la personne qui t'aide. Sans mot de passe, sans clé, sans ton nom Windows.").AppendLine().AppendLine("== CE QUI SEMBLE BLOQUER ==");
        foreach(var x in causes)head.AppendLine("- "+x);if(causes.Count==0)head.AppendLine("Rien d'anormal trouvé.");
        List<string?> secrets=[c.Token,c.TelemetryPassphrase,Passphrase.Find(branch),..c.Tablets.SelectMany(x=>new[]{x.Secret,x.Id})];
        return Clean(head.ToString()+b,secrets).Replace("\r\n","\n").Replace("\n","\r\n");
    }
    /// <summary>In Asterion's own folder, never on the desktop. The last five are kept.</summary>
    public static string Folder=>Path.Combine(Config.DataDir,"journaux");
    /// <summary>The same folder, written so that it can be pasted in Windows + R and does not show the Windows name.</summary>
    public static string ShortFolder
    {
        get{string local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);return local!=""&&Folder.StartsWith(local,StringComparison.OrdinalIgnoreCase)?"%LocalAppData%"+Folder[local.Length..]:Folder;}
    }
    public static string Write(Engine engine)
    {
        string text=Build(engine);
        try
        {
            Directory.CreateDirectory(Folder);string file=Path.Combine(Folder,$"Asterion-journal-{Engine.CurrentVersion}-{DateTime.Now:yyyy-MM-dd-HHmmss}.txt");
            File.WriteAllText(file,text,new UTF8Encoding(true));
            foreach(var old in new DirectoryInfo(Folder).GetFiles("Asterion-journal-*.txt").OrderByDescending(f=>f.LastWriteTimeUtc).Skip(5))old.Delete();
            return file;
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException){throw new InvalidOperationException("Impossible d’écrire le journal dans "+ShortFolder);}
    }
    public static void OpenFolder()
    {
        if(!OperatingSystem.IsWindows())return;
        var last=Directory.Exists(Folder)?new DirectoryInfo(Folder).GetFiles("Asterion-journal-*.txt").OrderByDescending(f=>f.LastWriteTimeUtc).FirstOrDefault():null;
        Directory.CreateDirectory(Folder);
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("explorer.exe",last==null?$"\"{Folder}\"":$"/select,\"{last.FullName}\""){UseShellExecute=false});
    }
}
