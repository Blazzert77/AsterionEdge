using System.Diagnostics;
using System.Text.Json;
using Asterion.Core;
using Asterion.Core.Telemetry;
using Binding = Asterion.Core.Binding;
namespace Asterion.Companion;

public sealed class Engine : IDisposable
{
    public readonly Config Config;
    public readonly DebugLog Log=new();
    public readonly object Gate=new();
    public readonly List<ActionSpec> Actions;
    readonly Dictionary<string,DefaultBindingSpec> defaultBindings;
    public const string CurrentVersion = "0.4.4";
    readonly ContextMachine machine=new();
    readonly CommandFeedback feedback=new();
    readonly LogTail tail=new();
    readonly Dictionary<string,string> official;
    readonly CockpitLogic cockpit=new();
    int officialRefusals;bool officialWorks;
    bool keysReady;int missingKeys;readonly HashSet<string> ignored=[];readonly Dictionary<string,int> presses=[];
    public readonly Tablets Tablets;
    public readonly TelemetryClient Telemetry;
    readonly MissionBook missions=new();
    readonly BodyLog body=new();ItemNames? itemNames;
    object? lastShip;
    Frame? shown; Frame? demo; string shipKey=""; long lastPush;
    /// <summary>Raised at most ten times a second with fresh cockpit data.</summary>
    public event Action? CockpitChanged;
    readonly SemaphoreSlim actionLock=new(1,1);
    List<Binding> bindings=[];
    readonly Queue<object> feed=[];
    public bool Running { get; private set; }
    public bool Simulation { get; private set; }
    public string? Ship { get; private set; }
    public string? Location { get; private set; }
    public string? Shard { get; private set; }
    public long? AuecBalance { get; private set; }
    public long? SessionEarnings { get; private set; }
    public long? SessionCashflow { get; private set; }
    public string? ActiveMission { get; private set; }
    public string Build { get; private set; } = "Unavailable";
    public string BindingError { get; private set; } = "";
    public UpdateState Update { get; private set; } = new(false,false,CurrentVersion,"","","");
    public int Clients;
    public event Action? Changed;
    public string BranchPath => Path.Combine(Config.StarCitizenPath,Config.Branch);
    public string LogPath => Path.Combine(BranchPath,"Game.log");
    public string Profile => FindProfile();
    string FindProfile()
    {
        if(!string.IsNullOrWhiteSpace(Config.BindingProfile) && File.Exists(Config.BindingProfile)) return Config.BindingProfile;
        // What the game really uses comes first; an export is only a copy and can be out of date.
        string live=Path.Combine(BranchPath,"USER","Client","0","Profiles","default","actionmaps.xml");
        if(File.Exists(live))return live;
        string mappings=Path.Combine(BranchPath,"USER","Client","0","Controls","Mappings");
        try
        {
            if(Directory.Exists(mappings))
            {
                var exported=Directory.GetFiles(mappings,"layout_*_exported.xml").Where(f=>!Path.GetFileName(f).Equals(KeyProfile.FileName,StringComparison.OrdinalIgnoreCase)).OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault();
                if(exported!=null)return exported;
            }
        }
        catch(IOException) { } catch(UnauthorizedAccessException) { }
        return live;
    }
    public Engine(Config config)
    {
        Config=config;Tablets=new(config,Gate);
        if(string.IsNullOrWhiteSpace(Config.StarCitizenPath))
        {
            // Quick places only; the disks are searched in the background if the game is not there.
            var found=GameFolders.All(false);
            if(found.Count>0){Config.StarCitizenPath=Directory.GetParent(found[0])!.FullName;Config.Branch=Path.GetFileName(found[0]).ToUpperInvariant();Config.Save();}
        }
        Actions=JsonSerializer.Deserialize<Catalog>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Mappings","4.10.json")),Config.Json)!.Actions;
        string defaultsPath=Path.Combine(AppContext.BaseDirectory,"Mappings","4.10-default-keyboard.json");
        defaultBindings=File.Exists(defaultsPath)
            ? JsonSerializer.Deserialize<DefaultBindingCatalog>(File.ReadAllText(defaultsPath),Config.Json)?.Actions.ToDictionary(x=>x.Id,StringComparer.OrdinalIgnoreCase) ?? new(StringComparer.OrdinalIgnoreCase)
            : new(StringComparer.OrdinalIgnoreCase);
        official=JsonSerializer.Deserialize<OfficialCatalog>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Mappings","5.0-official.json")),Config.Json)!.Actions;
        Telemetry=new(()=>Passphrase.Valid(Config.TelemetryPassphrase)??Passphrase.Find(BranchPath),()=>Running&&!Simulation&&Config.Telemetry,Config.TelemetryPort);
        Telemetry.Received+=OnFrame;
        Telemetry.StateChanged+=OnLink;Telemetry.Failed+=text=>Log.Write("Telemetry failed: "+text);
        Log.Write($"--- Asterion {CurrentVersion} on {System.Runtime.InteropServices.RuntimeInformation.OSDescription}");
        Rescan();
    }
    void OnLink()
    {
        lock(Gate)
        {
            var state=Telemetry.State;
            if(state!=GameLink.Live&&!Simulation){shown=null;lastShip=null;cockpit.Reset();shipKey="";}
            officialRefusals=0;officialWorks=false;
            if(state==GameLink.Live)Add("Télémétrie officielle connectée","STAR CITIZEN");
            Log.Write("Telemetry link: "+state);
            if(state==GameLink.Live)PrepareKeys();
        }
        Changed?.Invoke();CockpitChanged?.Invoke();
    }
    public void OnFrame(Frame f)
    {
        bool push,context=false;
        lock(Gate)
        {
            if(Simulation&&!ReferenceEquals(f,demo))return;
            if(f.Vehicle==null&&shown?.Vehicle!=null)lastShip=ShipSnapshot.Of(shown,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
            shown=f;var v=f.Vehicle;string key=v?.ClassName??"";
            if(key!=shipKey)
            {
                ignored.Clear();presses.Clear();shipKey=key;
                
            }
            if(v!=null&&key!=""&&v.HasFlight&&v.Quantum?.State!=QuantumState.Traveling&&!Simulation&&v.Speed>Config.PeakSpeeds.GetValueOrDefault(key)&&v.Speed<3000)Config.PeakSpeeds[key]=v.Speed;
            string alertsBefore=string.Join(",",cockpit.Alerts.Select(a=>a.Id+a.Title));string pageBefore=cockpit.Page;
            cockpit.Update(f);
            var next=v==null?Asterion.Core.Context.ON_FOOT:cockpit.Page=="minage"?Asterion.Core.Context.MINING:cockpit.Page=="salvage"?Asterion.Core.Context.SALVAGE:v.Type is 2 or 3?Asterion.Core.Context.GROUND_VEHICLE:Asterion.Core.Context.FLIGHT;
            if(!Simulation)
            {
                string? ship=v==null?null:v.Name!=""?v.Name:v.ClassName;
                context=machine.Detected!=next||Ship!=ship||machine.Source=="SHIP CHANNEL";
                if(context){if(Ship!=ship)feedback.Reset();machine.Apply(new("telemetry","",next));Ship=ship;}
                if(f.Actor?.Place is {} place)Location=place;
                if(f.Shard is {} shard)Shard=shard;
                if(f.Actor!=null)ActiveMission=f.Actor.Contract?.Title is {Length:>0} title?title:null;
            }
            bool urgent=pageBefore!=cockpit.Page||alertsBefore!=string.Join(",",cockpit.Alerts.Select(a=>a.Id+a.Title));
            long now=Environment.TickCount64;push=urgent||now-lastPush>=100;if(push)lastPush=now;
        }
        if(context)Changed?.Invoke();
        if(push)CockpitChanged?.Invoke();
    }
    string SuggestedPage()
    {
        string page=cockpit.Page;
        if(Config.CombatMode=="alerts"&&page=="combat")return "vol";
        if(Config.CombatMode=="auto"&&page=="vol"&&cockpit.Alerts.Any(a=>a.Kind is "missile" or "attack"))return "combat";
        return page;
    }
    public object Cockpit()
    {
        lock(Gate)
        {
            var f=Simulation?demo:Telemetry.State==GameLink.Live?shown:null;
            return CockpitView.Build(f,Simulation?"Simulation":Running&&NoFolder?"NoFolder":Telemetry.State.ToString(),f==null?"":SuggestedPage(),f==null?[]:cockpit.Alerts,Simulation?265:Config.PeakSpeeds.GetValueOrDefault(shipKey),Telemetry.State==GameLink.Live&&Telemetry.Actions.Count>0,lastShip,missions.Entries,ignored.ToArray(),Kit());
        }
    }
    /// <summary>Injuries and carried items from Game.log, with the game's own item names when a localization file is installed.</summary>
    object Kit(){if(itemNames==null&&body.Items.Count>0&&!Simulation)itemNames=ItemNames.Load(BranchPath);return body.View(c=>itemNames?.Find(c));}
    public void DismissAlert(string id){lock(Gate)cockpit.Dismiss(id);CockpitChanged?.Invoke();}
    public void SetCombatMode(string value)
    {
        if(!new[]{"ask","auto","alerts"}.Contains(value))throw new ArgumentException("Invalid combat mode");
        SaveAppearance(()=>Config.CombatMode=value);
    }
    // The window over iCUE belongs to the Windows part; the engine only carries its state.
    public bool OverlayVisible;public string OverlayError="";
    public event Action<bool>? OverlayAsked;
    public void SetAutoShow(bool on){OverlayError="";SaveAppearance(()=>Config.AutoShow=on);Log.Write("Automatic cockpit: "+on);OverlayAsked?.Invoke(on);}
    public void HideOverlay()=>OverlayAsked?.Invoke(false);
    readonly List<string> screens=[];
    public string[] Screens{get{lock(Gate)return screens.ToArray();}}
    public void Hello(string text){text=Plain(text,120);lock(Gate){screens.Remove(text);screens.Add(text);if(screens.Count>6)screens.RemoveAt(0);}Log.Write("Screen: "+text);}
    int pageErrors;
    public void PageError(string text){if(Interlocked.Increment(ref pageErrors)<=50)Log.Write("ERROR in page: "+Plain(text,400));}
    static string Plain(string text,int max)=>new(text.Take(max).Select(c=>char.IsControl(c)?' ':c).ToArray());
    /// <summary>Colours derived from the one the player picked: accent, background and panels together.</summary>
    public void SetLook(string json)
    {
        using var j=JsonDocument.Parse(json);string accent=RequireColor(j.RootElement.GetProperty("accent").GetString()!,"accent"),background=RequireColor(j.RootElement.GetProperty("background").GetString()!,"background"),panel=RequireColor(j.RootElement.GetProperty("panel").GetString()!,"panel");
        SaveAppearance(()=>{Config.Theme="custom";Config.Accent=accent;Config.Background=background;Config.Panel=panel;Config.ManufacturerColors=false;});
    }
    public string GameProgram="non lancé";
    public string ProfilePath=>Profile;
    public string[] IgnoredNames(){lock(Gate)return ignored.ToArray();}
    public string[] MissingKeyNames(){lock(Gate)return MissingKeys().Select(a=>a.Id).ToArray();}
    public void SetAutoPage(bool on)=>SaveAppearance(()=>Config.AutoContext=on);
    /// <summary>Name of the game's own action when the running game accepts it through the official service.</summary>
    /// <summary>Some game builds answer FAILED to every official action. After three refusals and no success, the keyboard is used alone until the next connection.</summary>
    bool OfficialRefused=>officialRefusals>=3&&!officialWorks;
    GameAction? Official(string id)=>!Simulation&&!OfficialRefused&&Telemetry.State==GameLink.Live&&official.TryGetValue(id,out var name)&&Telemetry.Actions.TryGetValue(name,out var action)?action:null;
    public static List<string> DetectFolders()=>GameFolders.All(true).Select(b=>Directory.GetParent(b)!.FullName).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    /// <summary>The saved folder is missing, or was copied from another PC.</summary>
    public bool NoFolder=>string.IsNullOrWhiteSpace(Config.StarCitizenPath)||!Directory.Exists(BranchPath);
    void UseBranch(string branch)
    {
        string root=Directory.GetParent(branch)!.FullName,name=Path.GetFileName(branch).ToUpperInvariant();
        if(string.Equals(Config.StarCitizenPath,root,StringComparison.OrdinalIgnoreCase)&&Config.Branch==name)return;
        Config.StarCitizenPath=root;Config.Branch=name;Config.BindingProfile="";Config.Save();machine.Reset();feedback.Reset();Ship=null;Location=null;Shard=null;Log.Write("Game folder found: "+name);Rescan();if(!Simulation)RestoreContextFromLog();
    }
    DateTime nextSearch=DateTime.MinValue;bool searching;
    void SearchFolder()
    {
        if(searching||Simulation||!NoFolder||DateTime.UtcNow<nextSearch)return;
        searching=true;nextSearch=DateTime.UtcNow.AddMinutes(2);
        _=Task.Run(()=>{
            try{var found=GameFolders.All(true);lock(Gate)if(found.Count>0&&NoFolder)UseBranch(found[0]);}
            catch(Exception e) when(e is IOException or UnauthorizedAccessException or ArgumentException){Log.Write("Folder search failed: "+e.GetType().Name);}
            finally{searching=false;}
        });
    }
    public void Rescan()
    {
        lock(Gate)
        {
            bindings=[]; BindingError="";
            try { if(File.Exists(Profile)) bindings=Bindings.Parse(File.ReadAllText(Profile)); else BindingError="Profile not found — export or select XML"; }
            catch(Exception e) when(e is IOException or System.Xml.XmlException or UnauthorizedAccessException) { BindingError=e.Message; Log.Write("Bindings unreadable"); }
            Build="Unavailable";
            try { using var j=JsonDocument.Parse(File.ReadAllText(Path.Combine(BranchPath,"build_manifest.id"))); Build=j.RootElement.GetProperty("Data").GetProperty("Version").GetString()??"Unavailable"; }catch(Exception e) when(e is IOException or JsonException or KeyNotFoundException or UnauthorizedAccessException) { }
            PrepareKeys();
        }
        Changed?.Invoke();
    }
    /// <summary>The group an action belongs to in the running game, which moves between patches; the catalog is used until the game has told it.</summary>
    string GameMap(ActionSpec a)=>Telemetry.Actions.TryGetValue(a.Action,out var live)&&live.Map!=""?live.Map:a.Map;
    ActionSpec[] MissingKeys()=>KeyProfile.Wanted.Select(id=>Actions.FirstOrDefault(a=>a.Id==id)).OfType<ActionSpec>().Where(a=>Resolve(a) is {Input:"",Source:"NON LIÉ" or "AUCUN BINDING CLAVIER"}).ToArray();
    /// <summary>
    /// Puts a ready-made profile in the game's import folder, next to the player's own exports, and keeps a copy of the current keys.
    /// The game's files are never changed: the player loads the profile from Options &gt; Keybindings &gt; Control Profiles.
    /// </summary>
    void PrepareKeys()
    {
        keysReady=false;missingKeys=0;
        if(string.IsNullOrWhiteSpace(Config.StarCitizenPath)||!Directory.Exists(BranchPath)||BindingError!=""&&File.Exists(Profile))return;
        var missing=MissingKeys();
        try
        {
            string? own=File.Exists(Profile)?File.ReadAllText(Profile):null;
            missingKeys=missing.Length+(KeyProfile.Outdated(own)?1:0);if(missingKeys==0)return;
            string xml=KeyProfile.Build(own,missing.Select(a=>(GameMap(a),a.Action)),defaultBindings.Values.Select(d=>d.Input));
            string folder=Path.Combine(BranchPath,"USER","Client","0","Controls","Mappings"),file=Path.Combine(folder,KeyProfile.FileName);
            if(!File.Exists(file)||File.ReadAllText(file)!=xml)
            {
                if(own!=null)
                {
                    string saves=Path.Combine(Config.DataDir,"sauvegarde-touches");Directory.CreateDirectory(saves);
                    File.WriteAllText(Path.Combine(saves,$"actionmaps-{Config.Branch}-{DateTime.Now:yyyy-MM-dd-HHmmss}.xml"),own);
                }
                Directory.CreateDirectory(folder);File.WriteAllText(file,xml);Log.Write($"Key profile written: {missing.Length} keys");
            }
            keysReady=true;
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or System.Xml.XmlException){Log.Write("Key profile not written: "+e.GetType().Name);}
    }
    public (string Input,int Press,string Source) Resolve(ActionSpec action)
    {
        if(Config.Overrides.TryGetValue(action.Id,out var manual)&&KeyChord.TryParse(manual.Input,out _))
            return(manual.Input,Math.Clamp(manual.PressMs,action.MinimumPressMs,action.MaximumPressMs),"MANUEL");

        string gameMap=GameMap(action);
        var matches=bindings.Where(b=>(string.Equals(b.Map,action.Map,StringComparison.OrdinalIgnoreCase)||string.Equals(b.Map,gameMap,StringComparison.OrdinalIgnoreCase))
                                      && string.Equals(b.Action,action.Action,StringComparison.OrdinalIgnoreCase)).ToArray();
        var keyboard=matches.Where(b=>b.Status=="BOUND" && (b.Input.StartsWith("kb1_",StringComparison.OrdinalIgnoreCase)||b.Input.StartsWith("mo1_",StringComparison.OrdinalIgnoreCase)))
                            .Select(b=>b.Input).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        if(keyboard.Length==1)return(keyboard[0],action.PressMs,"PROFIL JOUEUR");
        if(keyboard.Length>1)return("",0,"BINDING CLAVIER AMBIGU");
        // The player's profile overrides the keyboard slot (cleared with "kb1_ " or set to a multi-tap/hold variant):
        // sending the 4.10 default key here would trigger whatever the player bound to that key instead.
        var keyboardSlot=matches.Where(b=>string.IsNullOrWhiteSpace(b.Input)||(b.Input.TrimStart().StartsWith("kb1_",StringComparison.OrdinalIgnoreCase)||b.Input.TrimStart().StartsWith("mo1_",StringComparison.OrdinalIgnoreCase))).ToArray();
        if(keyboardSlot.Length>0)
            return("",0,keyboardSlot.Any(b=>b.Status=="UNSUPPORTED ACTIVATION")?"ACTIVATION NON SUPPORTÉE":keyboardSlot.All(b=>b.Status=="UNBOUND")?"DÉLIÉ DANS LE PROFIL":"TOUCHE NON SUPPORTÉE");

        if(defaultBindings.TryGetValue(action.Id,out var fallback)
           && string.Equals(fallback.Map,action.Map,StringComparison.OrdinalIgnoreCase)
           && string.Equals(fallback.Action,action.Action,StringComparison.OrdinalIgnoreCase)
           && KeyChord.TryParse(fallback.Input,out _))
            return(fallback.Input,action.PressMs,"DÉFAUT 4.10");

        return("",0,matches.Length>0?"AUCUN BINDING CLAVIER":"NON LIÉ");
    }
    public object Snapshot()
    {
        lock(Gate) return new {
            protocol=2, running=Running,simulation=Simulation,branch=Config.Branch,build=Build,logFound=File.Exists(LogPath),
            context=machine.Current.ToString(),contextSource=Simulation?"SIMULATION":machine.Source,ship=Ship,location=Location,shard=Shard,
            autoContext=Config.AutoContext,combatMode=Config.CombatMode,autoShow=new { on=Config.AutoShow,visible=OverlayVisible,error=OverlayError },tablets=new { on=Config.TabletsEnabled,known=Config.Tablets.Count },telemetry=Telemetry.State.ToString(),accent=Accent(),theme=Config.Theme,manufacturerColors=Config.ManufacturerColors,language=Config.Language,holdDuration=Config.HoldDuration,clients=Clients,
            appearance=new { theme=Config.Theme,accent=Accent(),accent2=Config.Accent2,background=Config.Background,panel=Config.Panel,panelOpacity=Config.PanelOpacity,fontScale=Config.FontScale,radius=Config.Radius,glow=Config.Glow,quickColumns=Config.QuickColumns,density=Config.Density,animations=Config.Animations,manufacturerColors=Config.ManufacturerColors },
            economy=new { balance=AuecBalance,sessionEarnings=SessionEarnings,sessionCashflow=SessionCashflow,mission=ActiveMission,source=(SessionEarnings.HasValue||SessionCashflow.HasValue)?"GAME.LOG":"UNAVAILABLE",note="Flux observé uniquement — pas un solde ni une comptabilité complète" },
            update=new { checkedRemote=Update.Checked,available=Update.Available,current=Update.CurrentVersion,latest=Update.LatestVersion,url=Update.Url,error=updateError!=""?updateError:Update.Error,step=updateStep,percent=updatePercent },
            contextHint="Le canal du vaisseau indique une présence à bord présumée, pas la prise du siège pilote. Les états des équipements ne sont pas fournis par Game.log.",
            indicators=CommandFeedback.Definitions.Select(d=>new {d.Id,d.On,d.Off,state=feedback.Get(d.Id)}).ToArray(),
            keys=new { ready=keysReady,missing=missingKeys },
            bindingCount=bindings.Count, defaultBindingCount=defaultBindings.Count, bindingError=BindingError,feed=feed.ToArray(),
            actions=Actions.Select(a=>{ var b=Resolve(a);bool direct=Official(a.Id)!=null;return new {a.Id,a.Label,a.Page,a.Dangerous,a.Evidence,a.MinimumPressMs,a.MaximumPressMs,official=direct,bound=direct||b.Input!="",input=b.Input,source=direct?"STAR CITIZEN":b.Source,pressMs=b.Press,stateKnown=false,indicator=CommandFeedback.Definitions.Any(d=>d.Id==a.Id)?feedback.Get(a.Id):null};}).ToArray()
        };
    }
    string Accent()
    {
        if(!Config.ManufacturerColors||Ship==null)return Config.Accent;
        foreach(var p in new Dictionary<string,string>{{"RSI","#72e4d1"},{"Origin","#b0c8ff"},{"Drake","#efaa65"},{"Anvil","#accf83"},{"Aegis","#e97878"},{"Crusader","#b497ee"},{"MISC","#e0c579"},{"Argo","#ff9f56"}})if(Ship.Contains(p.Key,StringComparison.OrdinalIgnoreCase))return p.Value;
        return Config.Accent;
    }
    void Add(string text,string source)
    {
        feed.Enqueue(new { time=DateTimeOffset.Now.ToString("HH:mm:ss"),text,source }); while(feed.Count>5)feed.Dequeue();
    }
    public void Context(string? context)
    {
        lock(Gate)
        {
            Asterion.Core.Context? forced=null;
            if(context!="AUTO")
            {
                if(string.IsNullOrWhiteSpace(context)||!Enum.TryParse<Asterion.Core.Context>(context,false,out var parsed)||!Enum.IsDefined(parsed)||context.Any(char.IsDigit))
                    throw new ArgumentException("Unknown context");
                forced=parsed;
            }
            var before=machine.Current;machine.Force(forced);if(before!=machine.Current)feedback.Reset();
            Add("Context: "+machine.Current,"MANUAL");
        }
        Changed?.Invoke();
    }
    public void Simulate(string scenario)
    {
        lock(Gate)
        {
            feedback.Reset();cockpit.Reset();demo=null;lastShip=null;missions.Clear();body.Clear();if(scenario!="STOP")body.Demo();
            if(scenario=="STOP") { Simulation=false; machine.Reset();Ship=null;Location=null;Shard=null; Add("Simulation ended","SYSTEM"); }
            else
            {
                if(!DemoFrames.Scenarios.Contains(scenario))throw new ArgumentException("Unknown scenario");
                Simulation=true;
                bool aboard=scenario is not ("ON_FOOT" or "EXIT_SHIP" or "HEAT");
                if(aboard)cockpit.Update(DemoFrames.Make("BOARD_SHIP"));
                if(!aboard)lastShip=ShipSnapshot.Of(DemoFrames.Make("BOARD_SHIP"),DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
                missions.Clear();missions.Apply(new("mission_note","",Mission:"Livraison de démonstration",MissionId:"demo-1"),"12:04");missions.Apply(new("mission_objective","Nouvel objectif : Livrer les caisses",MissionId:"demo-1"));
                missions.Apply(new("mission_note","",Mission:"Prime de démonstration",MissionId:"demo-2"),"11:20");missions.Apply(new("mission_complete","",MissionId:"demo-2"));
                demo=DemoFrames.Make(scenario);cockpit.Update(demo);
                machine.Force(aboard?Asterion.Core.Context.FLIGHT:Asterion.Core.Context.ON_FOOT);
                Ship=aboard?"Drake Cutlass Black":null; Location="Area18 · simulated"; Shard="SIM-LOCAL";
                Add(scenario.Replace('_',' '),"SIMULATION");
            }
        }
        Changed?.Invoke();CockpitChanged?.Invoke();
    }
    /// <param name="release">For a key that loads while held, such as decoys: the order ends when this task does.</param>
    public async Task Execute(string id,Task? release=null)
    {
        if(!await actionLock.WaitAsync(0))throw new InvalidOperationException("Another command is pending");
        try
        {
            ActionSpec spec; (string Input,int Press,string Source) b; bool sim;
            lock(Gate) { spec=Actions.SingleOrDefault(a=>a.Id==id)??throw new ArgumentException("Unknown action"); b=Resolve(spec);sim=Simulation;
                // The game ignores its own "toggle locks" order: use the order for the wanted state, as soon as the current one is known.
                if(id=="doorlocks"&&shown?.Vehicle?.DoorsLocked is {} locked&&Actions.FirstOrDefault(a=>a.Id==(locked?"doorunlock":"doorlock")) is {} exact){spec=exact;b=Resolve(exact);} }
            if(sim) { int shots=1;if(release!=null){long from=Environment.TickCount64;await Task.WhenAny(release,Task.Delay(5000));shots+=(int)((Environment.TickCount64-from)/400);}lock(Gate){for(int i=0;i<shots;i++)if(demo!=null)DemoFrames.Press(demo,id);feedback.Sent(id);Add("Test command: "+spec.Label,"SIMULATION · NO INPUT");}Changed?.Invoke();CockpitChanged?.Invoke();return; }
            // The game refuses orders while another window is active, and touching the XENEON EDGE activates iCUE: give it the focus back first.
            bool focused=!Config.RestoreFocusFromIcue||await WindowsInput.FocusGame();
            if(!focused)Log.Write("Focus not restored; foreground is "+WindowsInput.ForegroundName());
            if(Official(spec.Id) is {} action&&await ExecuteOfficial(spec,action,KeyChord.TryParse(b.Input,out _)))return;
            if(!KeyChord.TryParse(b.Input,out var chord))throw new InvalidOperationException("Aucune touche : charge le profil de touches Asterion dans Star Citizen");
            if(!Running)throw new InvalidOperationException("Star Citizen is stopped");
            int? before=Launchers(id);
            bool? stateBefore;int press;lock(Gate){stateBefore=StateOf(id);press=presses[id]=presses.GetValueOrDefault(id)+1;}
            await WindowsInput.Send(chord,b.Press,release);
            lock(Gate){feedback.Sent(id);Add("Command sent: "+spec.Label,"INPUT · STATE UNKNOWN");}
            Log.Write("Command sent: "+spec.Id);if(id is "decoy" or "noise")_=CheckLaunch(id,before);if(stateBefore!=null)_=CheckEffect(id,stateBefore.Value,press);Changed?.Invoke();CockpitChanged?.Invoke();
        }
        finally { actionLock.Release(); }
    }
    int? Launchers(string id){lock(Gate)return id=="decoy"?shown?.Weapons?.Decoys:id=="noise"?shown?.Weapons?.Noises:null;}
    /// <summary>Nothing left the launcher: note the situation, so that the reason can be read in the log.</summary>
    async Task CheckLaunch(string id,int? before)
    {
        await Task.Delay(1500);int? after=Launchers(id);if(before==null||after!=before)return;
        lock(Gate){var v=shown?.Vehicle;Log.Write($"No launch: {id} {before}; mode {v?.Mode}, landed {v?.Landed}, armistice {shown?.Actor?.Armistice}, weapons powered {v?.Power?.Weapons}");}
    }
    bool? StateOf(string id)=>id!="master"&&shown is {} f&&CockpitView.States(f).TryGetValue(id,out var v)?v:null;
    /// <summary>The key went out: did the ship change? If not, the button says so and the log keeps it. Pressing again meanwhile cancels the check.</summary>
    async Task CheckEffect(string id,bool before,int press)
    {
        await Task.Delay(4000);bool? after;
        lock(Gate)
        {
            after=StateOf(id);if(after==null||presses.GetValueOrDefault(id)!=press)return;
            if(after==before)ignored.Add(id);else ignored.Remove(id);
        }
        if(after==before)Log.Write($"No effect: {id}, still {(before?"on":"off")}");CockpitChanged?.Invoke();
    }
    /// <returns>false when the game does not take this action any more: the keyboard binding is then tried.</returns>
    async Task<bool> ExecuteOfficial(ActionSpec spec,GameAction action,bool hasKey)
    {
        int status;string reason;
        try{(status,reason)=await Telemetry.Trigger(action.Name,action.Holdable&&spec.MinimumPressMs>=400?spec.PressMs:null);}
        catch(GrpcException e){Log.Write($"Official action {spec.Id} refused: gRPC {e.Status}");return false;}
        catch(Exception e) when(e is HttpRequestException or IOException or InvalidDataException or OperationCanceledException)
        {
            // The order may have reached the game: sending the key as well could toggle the system twice.
            Log.Write($"Official action {spec.Id}: "+e.GetType().Name);throw new InvalidOperationException("Star Citizen n’a pas confirmé la commande");
        }
        if(status==1)officialWorks=true;else if(status==5)officialRefusals++;
        if(status!=1)Log.Write($"Official action {spec.Id} ({action.Name}): status {status} {reason}");
        switch(status)
        {
            case 1:lock(Gate)Add("Commande acceptée : "+spec.Label,"STAR CITIZEN");Log.Write("Official action accepted: "+spec.Id);Changed?.Invoke();return true;
            case 2 or 6:return false;
            case 3:throw new InvalidOperationException("Impossible d’ici : tu n’es pas au bon poste");
            case 4:throw new InvalidOperationException("Trop rapide, réessaie");
            case 7:throw new InvalidOperationException("Le jeu bloque cette commande (menu ou cinématique)");
            // FAILED: the game did nothing, so the player's own key can safely be pressed instead.
            default:if(hasKey)return false;throw new InvalidOperationException("Le jeu refuse cette commande sans touche : charge le profil de touches Asterion");
        }
    }
    public void SetIndicator(string json)
    {
        using var doc=JsonDocument.Parse(json);var root=doc.RootElement;
        string id=root.GetProperty("id").GetString()??"";var value=root.GetProperty("value");
        bool? active=value.ValueKind==JsonValueKind.Null?null:value.GetBoolean();
        lock(Gate)feedback.Calibrate(id,active);Changed?.Invoke();
    }
    public void ResetIndicators(){lock(Gate)feedback.Reset();Changed?.Invoke();}
    public void ApplyContextEvent(LogEvent e)
    {
        if(!e.Context.HasValue)return;
        lock(Gate)
        {
            if(Telemetry.State==GameLink.Live)return; // The game itself says where we are.
            // Remaining aboard after leaving the pilot seat still calls for the ship dashboard.
            if(e.Kind=="seat_exit"&&Ship!=null)return;
            if(e.Kind=="ship_channel_leave"&&Ship!=null&&!string.Equals(Ship,e.Ship,StringComparison.OrdinalIgnoreCase))return;
            string? ship=e.Context==Asterion.Core.Context.ON_FOOT||e.Context==Asterion.Core.Context.UNKNOWN?null:e.Ship??Ship;
            if(machine.Detected!=e.Context.Value||ship!=Ship||e.Kind=="session")feedback.Reset();
            machine.Apply(e);Ship=ship;
        }
    }
    public void RestoreContextFromLog()
    {
        // Restore context, contracts and what the player carries (the last spawn resets it); never replay rewards or actions.
        try
        {
            using var stream=new FileStream(LogPath,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);
            bool truncated=stream.Length>4_000_000;
            if(truncated)stream.Seek(-4_000_000,SeekOrigin.End);
            using var reader=new StreamReader(stream);if(truncated)reader.ReadLine();
            while(reader.ReadLine() is { } line)
            {
                lock(Gate)body.Read(line);
                var e=GameLog.Parse(line,Config.LogRules);
                if(e?.MissionId!=null)lock(Gate)missions.Apply(e,Clock(line));
                if(e?.Context!=null)ApplyContextEvent(e);
            }
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException){Log.Write("Context history unavailable: "+e.GetType().Name);}
    }
    /// <summary>Local time of a Game.log line, which starts with a UTC timestamp.</summary>
    static string? Clock(string line)=>line.Length>26&&line[0]=='<'&&DateTimeOffset.TryParse(line.AsSpan(1,24),System.Globalization.CultureInfo.InvariantCulture,out var t)?t.ToLocalTime().ToString("HH:mm"):null;
    static string RequireColor(string? value,string field)
    {
        if(!System.Text.RegularExpressions.Regex.IsMatch(value??"","^#[0-9a-fA-F]{6}$"))throw new ArgumentException($"Invalid {field} color");
        return value!.ToUpperInvariant();
    }
    static int RequireInt(string? value,int min,int max,string field)
    {
        if(!int.TryParse(value,out var parsed))throw new ArgumentException($"Invalid {field}");
        return Math.Clamp(parsed,min,max);
    }
    void SaveAppearance(Action change){lock(Gate){change();Config.Save();}Changed?.Invoke();}
    public void SetBinding(string json)
    {
        using var document=JsonDocument.Parse(json);
        var root=document.RootElement;
        string id=root.GetProperty("id").GetString()??"";
        if(!Actions.Any(a=>a.Id==id))throw new ArgumentException("Unknown action");
        string? input=root.GetProperty("input").GetString();
        if(input!=null&&!KeyChord.TryParse(input,out _))throw new ArgumentException("Raccourci invalide. Exemple : kb1_lalt+n");
        int press=90;
        if(input!=null&&(!root.TryGetProperty("pressMs",out var duration)||!duration.TryGetInt32(out press)))throw new ArgumentException("Durée invalide");
        if(press<30||press>1500)throw new ArgumentException("La durée doit être comprise entre 30 et 1500 ms");
        lock(Gate){if(input==null)Config.Overrides.Remove(id);else Config.Overrides[id]=new(input!,press);Config.Save();}
        Changed?.Invoke();
    }
    public void SetAccent(string value)=>SaveAppearance(()=>{Config.Accent=RequireColor(value,"accent");Config.ManufacturerColors=false;});
    public void SetAccent2(string value)=>SaveAppearance(()=>Config.Accent2=RequireColor(value,"secondary accent"));
    public void SetBackground(string value)=>SaveAppearance(()=>Config.Background=RequireColor(value,"background"));
    public void SetPanel(string value)=>SaveAppearance(()=>Config.Panel=RequireColor(value,"panel"));
    public void SetPanelOpacity(string value)=>SaveAppearance(()=>Config.PanelOpacity=RequireInt(value,60,100,"panel opacity"));
    public void SetFontScale(string value)=>SaveAppearance(()=>Config.FontScale=RequireInt(value,85,120,"font scale"));
    public void SetRadius(string value)=>SaveAppearance(()=>Config.Radius=RequireInt(value,0,20,"radius"));
    public void SetGlow(string value)=>SaveAppearance(()=>Config.Glow=RequireInt(value,0,100,"glow"));
    public void SetQuickColumns(string value)=>SaveAppearance(()=>Config.QuickColumns=RequireInt(value,6,12,"quick columns"));
    public void SetDensity(string value)
    {
        value=(value??"").ToLowerInvariant();
        if(!new[]{"compact","comfortable","large"}.Contains(value))throw new ArgumentException("Invalid density");
        SaveAppearance(()=>Config.Density=value);
    }
    public void SetAnimations(bool enabled)=>SaveAppearance(()=>Config.Animations=enabled);
    public void SetTheme(string value)
    {
        value=(value??"").ToLowerInvariant();
        if(!new[]{"nebula","graphite","tactical","minimal","amber","solar","violet"}.Contains(value))throw new ArgumentException("Invalid theme");
        SaveAppearance(()=>
        {
            Config.Theme=value;
            Config.ManufacturerColors=false;
            switch(value)
            {
                case "amber": Config.Accent="#F4A449";Config.Accent2="#BD632B";Config.Background="#150D06";Config.Panel="#42270C";Config.Radius=2;break;
                case "solar": Config.Accent="#E4CF39";Config.Accent2="#A48E27";Config.Background="#111205";Config.Panel="#34330A";Config.Radius=2;break;
                case "violet": Config.Accent="#C669F0";Config.Accent2="#863ADD";Config.Background="#10061B";Config.Panel="#321343";Config.Radius=2;break;
                case "graphite": Config.Accent="#7FC8FF";Config.Accent2="#AFA7FF";Config.Background="#0C0F13";Config.Panel="#151A20";Config.PanelOpacity=96;Config.Radius=6;Config.Glow=18;break;
                case "tactical": Config.Accent="#B3C961";Config.Accent2="#D8AA5B";Config.Background="#07100D";Config.Panel="#29351B";Config.PanelOpacity=94;Config.Radius=4;Config.Glow=22;break;
                case "minimal": Config.Accent="#A8C7E6";Config.Accent2="#7994A8";Config.Background="#0D1117";Config.Panel="#141A20";Config.PanelOpacity=100;Config.Radius=2;Config.Glow=4;break;
                default: Config.Accent="#00C8FA";Config.Accent2="#2B8CFF";Config.Background="#061019";Config.Panel="#063044";Config.PanelOpacity=92;Config.Radius=2;Config.Glow=32;break;
            }
        });
    }
    public void SetManufacturerColors(bool enabled)=>SaveAppearance(()=>Config.ManufacturerColors=enabled);

    public void OpenPage(string path)
    {
        if(!OperatingSystem.IsWindows())return;
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo($"http://127.0.0.1:{Config.Port}{path}"){UseShellExecute=true});
    }
    string updateStep="",updateError="";int updatePercent;DateTime nextUpdateCheck=DateTime.MinValue;
    /// <summary>Raised once the new installer has started: the Companion has to close so that its files can be replaced. It is started again by the installer.</summary>
    public event Action? CloseForUpdate;
    /// <summary>False for the portable version, which is replaced by hand.</summary>
    public bool CanInstall{get;set;}=true;
    public void CheckUpdateNow(){lock(Gate)nextUpdateCheck=DateTime.MinValue;}
    public void InstallUpdate()
    {
        UpdateState update;
        lock(Gate)
        {
            update=Update;if(!update.Available)throw new InvalidOperationException("Tu as déjà la dernière version");
            if(!CanInstall||!OperatingSystem.IsWindows()){OpenUpdate();return;}
            if(updateStep!="")return;
            updateStep="download";updateError="";updatePercent=0;
        }
        Changed?.Invoke();
        _=Task.Run(async()=>{
            try
            {
                string file=await Updater.Download(update,Config.UpdateRepository,p=>{lock(Gate)updatePercent=p;Changed?.Invoke();},CancellationToken.None);
                lock(Gate)updateStep="install";Changed?.Invoke();Log.Write($"Update {update.LatestVersion} downloaded and checked");
                await Task.Delay(700); // Lets the screens show the last step before the link closes.
                using var p=Process.Start(new ProcessStartInfo(file,$"/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /UPDATE=1 \"/APPEXE={Environment.ProcessPath}\""){UseShellExecute=false})??throw new InvalidOperationException("Installateur non lancé");
                CloseForUpdate?.Invoke();
            }
            catch(Exception e) when(e is HttpRequestException or IOException or InvalidOperationException or OperationCanceledException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
            {
                Log.Write("Update failed: "+e.GetType().Name+" "+e.Message);
                lock(Gate){updateStep="";updateError=e is InvalidOperationException?e.Message:"Téléchargement impossible, réessaie plus tard";}Changed?.Invoke();
            }
        });
    }
    public void OpenUpdate()
    {
        string url;
        lock(Gate)url=Update.Available?Update.Url:"";
        if(string.IsNullOrWhiteSpace(url))throw new InvalidOperationException("Aucune mise à jour disponible");
        Process.Start(new ProcessStartInfo(url){UseShellExecute=true});
    }
    public void TestSignal()
    {
        lock(Gate)Add("Windows companion received test signal","POC · NO GAME INPUT");
        Log.Write("POC signal received");Changed?.Invoke();
    }
    public async Task Monitor(CancellationToken cancel)
    {
        _=Task.Run(()=>Telemetry.Run(cancel),CancellationToken.None);
        int tick=0; DateTime bindingTime=default;Updater.Clean();
        while(!cancel.IsCancellationRequested)
        {
            try
            {
                lock(Gate)
                {
                    var processes=Process.GetProcessesByName("StarCitizen"); bool running=processes.Length>0;
                    try
                    {
                        string? exe=processes.Length>0?GameFolders.ProcessPath(processes[0].Id):null;GameProgram=processes.Length==0?"non lancé":exe??"lancé, chemin illisible";
                        if(processes.Length==1&&GameFolders.BranchOf(exe) is {} branch)UseBranch(branch);
                        SearchFolder();
                    }catch(System.ComponentModel.Win32Exception) { }catch(InvalidOperationException) { }
                    finally { foreach(var p in processes)p.Dispose(); }
                    if(running!=Running) { Running=running;feedback.Reset();if(!Simulation){machine.Reset();Ship=null;Location=null;Shard=null;ActiveMission=null;missions.Clear();body.Clear();itemNames=null;lastShip=null;SessionEarnings=running?0:null;SessionCashflow=running?0:null;}Add(running?"Star Citizen démarré":"Star Citizen arrêté","PROCESS");if(running&&!Simulation)RestoreContextFromLog(); }
                    tail.SetPath(LogPath);
                    foreach(var line in tail.Read(++tick%10==0))
                    {
                        if(Simulation||!Running)continue;
                        body.Read(line);
                        var e=GameLog.Parse(line,Config.LogRules); if(e==null)continue;
                        ApplyContextEvent(e);missions.Apply(e,Clock(line));
                        bool live=Telemetry.State==GameLink.Live;
                        if(!live&&!string.IsNullOrWhiteSpace(e.Location))Location=e.Location;
                        if(!string.IsNullOrWhiteSpace(e.Shard))Shard=e.Shard;
                        if(!live&&!string.IsNullOrWhiteSpace(e.Mission))ActiveMission=e.Mission;
                        if(e.Amount.HasValue)
                        {
                            SessionCashflow=(SessionCashflow??0)+e.Amount.Value;
                            if(e.Kind=="award")SessionEarnings=(SessionEarnings??0)+e.Amount.Value;
                        }
                        if(!live&&e.Kind is ("mission_complete" or "mission_abandon"))ActiveMission=null;
                        Add(e.Message,"GAME.LOG");
                    }
                    var timestamp=File.Exists(Profile)?File.GetLastWriteTimeUtc(Profile):default;
                    if(timestamp!=bindingTime){bindingTime=timestamp;Rescan();}
                }
                if(Simulation&&demo is {} frame)OnFrame(frame);
                if(tick%60==0)lock(Gate)Config.Save();
                Changed?.Invoke();
                if(Config.CheckForUpdates && DateTime.UtcNow>=nextUpdateCheck)
                {
                    nextUpdateCheck=DateTime.UtcNow.AddHours(1);
                    var result=await UpdateChecker.CheckGitHub(Config.UpdateRepository,CurrentVersion,cancel);
                    lock(Gate)
                    {
                        bool newlyAvailable=result.Available && (!Update.Available || Update.LatestVersion!=result.LatestVersion);
                        if(result.Error==""||!Update.Available)Update=result;
                        if(newlyAvailable)Add($"Mise à jour disponible : v{result.LatestVersion}","UPDATE");
                    }
                    Changed?.Invoke();
                }
            }
            catch(OperationCanceledException) when(cancel.IsCancellationRequested) { break; }
            catch(Exception e) {Log.Write("Monitor: "+e.GetType().Name+" "+e.Message);}
            try { await Task.Delay(1000,cancel); } catch(OperationCanceledException) { break; }
        }
    }
    public List<Binding> AllBindings(){lock(Gate)return bindings.ToList();}
    public void Dispose(){Telemetry.Dispose();tail.Dispose();actionLock.Dispose();}
}
