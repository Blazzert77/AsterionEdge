namespace Asterion.Core.Telemetry;

/// <summary>What the widget receives. States are strings/bools ready to display; null means "the game does not say".</summary>
public static class CockpitView
{
    static double? R(float? v)=>v is {} x&&float.IsFinite(x)?Math.Round(Math.Clamp(x,0,1),3):null;
    static double F(float v,int digits=1)=>float.IsFinite(v)?Math.Round(v,digits):0;
    static bool? Out(Deploy? d)=>d switch{Deploy.Deployed or Deploy.Deploying=>true,Deploy.Retracted or Deploy.Retracting=>false,_=>null};
    static bool Moving(Deploy? d)=>d is Deploy.Deploying or Deploy.Retracting;
    static bool? On(Toggle? t)=>t==null?null:t.Active;
    /// <summary>Real equipment states, keyed by Asterion action id. null = the ship does not have it, or the game did not say.</summary>
    public static Dictionary<string,bool?> States(Frame f)
    {
        var v=f.Vehicle;var w=f.Weapons;var mode=f.Actor?.Mode;if(v==null)return [];
        bool? Is(OperatorMode m)=>mode==null?null:mode==m;
        return new Dictionary<string,bool?>{
                ["doors"]=v.DoorsOpen,["doorlocks"]=v.DoorsLocked,["lights"]=v.Lights,["lightamp"]=v.HasFlight?v.LightAmplification:null,["gear"]=Out(v.Gear),["vtol"]=Out(v.Vtol),
                ["master"]=v.Mode switch{MasterMode.Nav=>true,MasterMode.Scm or MasterMode.Stealth=>false,_=>null},["decoupled"]=v.Coupled==null?null:!v.Coupled.Active,
                ["gsafe"]=On(v.GSafe),["esp"]=On(v.Esp),["gravity"]=On(v.Gravity),["limiter"]=On(v.SpeedLimiter),["proximity"]=On(v.Proximity),["gimbal"]=w==null?null:w.GimbalsLocked,
                ["weapons"]=v.Power?.Weapons,["engines"]=v.Power?.Engines,["shields"]=v.Power?.ShieldGenerators,["coolers"]=v.Power?.Coolers,["power"]=v.Power?.Powerplants,
                ["transform"]=Out(v.Transformation),["miningmode"]=Is(OperatorMode.Mining),["salvagemode"]=Is(OperatorMode.Salvage),["scan"]=Is(OperatorMode.Scanning)};
    }
    public static object Build(Frame? f,string link,string page,IReadOnlyList<Alert> alerts,float peakSpeed,bool actions,object? lastShip=null,IReadOnlyList<MissionEntry>? missions=null,IReadOnlyCollection<string>? ignored=null,object? kit=null)
    {
        var v=f?.Vehicle;var a=f?.Actor;var w=f?.Weapons;
        bool foot=v==null;
        return new{
            link,page,alerts,officialActions=actions,ignored=ignored??[],hasVtol=v==null||!v.HasFlight||v.Vtol!=null,
            phase=f?.Phase.ToString(),shard=f?.Shard,fps=f?.Fps is {} fps?(int?)Math.Round(fps):null,ping=f?.Ping is {} ping?(int?)Math.Round(ping):null,loss=f?.PacketLoss is {} loss?(double?)Math.Round(loss,1):null,serverFps=f?.ServerFps is {} sfps?(int?)Math.Round(sfps):null,debug=f?.HasDebug??false,
            kit,
            lastShip=foot?lastShip:null,missions=missions?.Select(m=>new{m.Id,m.Title,m.State,m.Objective,m.Started}).ToArray()??[],
            ship=v==null?null:new{
                name=v.Name!=""?v.Name:v.ClassName,maker=v.Manufacturer,ground=v.Type is 2 or 3,landed=v.Landed,speed=F(v.Speed,0),peak=F(Math.Max(peakSpeed,v.Speed),0),
                altitude=v.Altitude is {} alt?(double?)F(alt,0):null,radar=F(v.RadarAltitude,0),climb=F(v.VerticalSpeed,0),cls=v.ClassName,air=v.HasFlight?(double?)F(v.AirDensity??0,3):null,group=w?.Group,heading=F(v.Heading,0),g=v.GForce==null?(double?)null:F(v.GForce.Current),
                hydrogen=v.HasFlight?R(v.Hydrogen):null,quantumFuel=R(v.QuantumFuel),boost=R(v.Boost),boostCritical=v.BoostCritical,
                health=R(v.Health),faces=v.ShieldFaces.Select(x=>R(x)??0).ToArray(),shield=R(v.ShieldLevel),
                lamps=v.Lamps==null?null:Lamps.Ids.ToDictionary(id=>id,id=>Lamps.Severity(v.Lamps[id])>0&&CockpitLogic.NormalInTravel(v,id)?"travel":v.Lamps[id] switch{Lamp.Unknown=>"unknown",Lamp.Off=>"off",Lamp.Nominal=>"ok",Lamp.MinorFlashing or Lamp.MinorOn=>"minor",_=>"major"}),
                notes=v.Lamps==null?null:new[]{"pwr","wpn","thr","shld","cool","radr","qdrv"}.ToDictionary(id=>id,id=>CockpitLogic.Explain(v,w,id,a?.Armistice==true)),
                weapons=w?.Items.Select(x=>new{x.Name,state=x.Ready?"ready":x.Powered?"blocked":"off"}).ToArray(),decoys=w?.Decoys,noises=w?.Noises,
                quantum=v.Quantum==null?null:new{state=v.Quantum.State.ToString(),spool=R(v.Quantum.Spool),calibration=R(v.Quantum.Calibration),destination=v.Quantum.Destination,eta=v.Quantum.EtaSeconds is {} eta?(double?)F(eta,0):null,meters=v.Quantum.RemainingMeters}
            },
            // Real equipment states, keyed by Asterion action id.
            states=f==null?[]:States(f),
            powered=v?.Power==null?null:new Dictionary<string,bool>{["pwr"]=v.Power.Powerplants,["radr"]=v.Power.Sensors,["life"]=v.Power.LifeSupport,["grav"]=v.Power.Gravity,["cool"]=v.Power.Coolers},
            moving=new[]{Moving(v?.Gear)?"gear":null,Moving(v?.Vtol)?"vtol":null,v?.Mode!=null&&!v.ModeReady?"master":null}.Where(x=>x!=null).ToArray(),
            body=a==null?null:new{
                health=R(a.Health?.Ratio),oxygen=R(a.Oxygen?.Ratio),hunger=R(a.Hunger?.Ratio),thirst=R(a.Thirst?.Ratio),pulse=F(a.HeartRate,0),temperature=a.BodyTemperature==null?(double?)null:F(a.BodyTemperature.Current),
                outside=a.HasEnvironment?(double?)F(a.OutsideTemperature,0):null,breathable=a.HasEnvironment?(bool?)a.Breathable:null,radiation=a.HasEnvironment?(double?)F(a.Radiation,2):null,drunk=a.Intoxication,pressure=F(a.Pressure,2),gravity=F(a.LocalGravity,2),eva=a.Locomotion==Locomotion.Eva
            },
            place=a?.Place,jurisdiction=a?.Jurisdiction,armistice=a is{HasLocation:true}?(bool?)a.Armistice:null,crime=a?.CrimeStat,uec=a?.Uec,
            role=foot?null:a?.Role.ToString(),mode=a?.Mode?.ToString(),
            contract=a?.Contract==null||a.Contract.Title==""?null:new{title=GameLog.Plain(a.Contract.Title),objective=GameLog.Plain(a.Contract.Objective),giver=a.Contract.Giver,endsAt=a.Contract.EndsAtUnixMs,done=a.Contract.Done,total=a.Contract.Total}
        };
    }
}

/// <summary>What the cockpit last knew of the ship, kept when the player leaves the controls: the game then stops sending it.</summary>
public static class ShipSnapshot
{
    public static object? Of(Frame f,long unixMs)
    {
        var v=f.Vehicle;if(v==null)return null;
        return new{at=unixMs,name=v.Name!=""?v.Name:v.ClassName,health=v.Health,faces=v.ShieldFaces.ToArray(),hydrogen=v.HasFlight?(float?)v.Hydrogen:null,quantumFuel=v.QuantumFuel,doorsOpen=v.DoorsOpen,doorsLocked=v.DoorsLocked,lights=v.Lights,powered=v.Power?.Powerplants,engines=v.Power?.Engines,landed=v.Landed,place=f.Actor?.Place,
            lamps=v.Lamps==null?null:Lamps.Ids.ToDictionary(id=>id,id=>v.Lamps[id] switch{Lamp.Unknown=>"unknown",Lamp.Off=>"off",Lamp.Nominal=>"ok",Lamp.MinorFlashing or Lamp.MinorOn=>"minor",_=>"major"})};
    }
}

/// <summary>Invented frames for the simulator only. They are never used while Star Citizen data is shown.</summary>
public static class DemoFrames
{
    public static readonly string[] Scenarios=["ON_FOOT","BOARD_SHIP","COMBAT","EXIT_SHIP","MISSILE","ATTACK","DAMAGE","QUANTUM","HEAT"];
    public static Frame Make(string scenario)
    {
        var actor=new Actor{Health=new(92,100),Oxygen=new(87,100),Hunger=new(64,100),Thirst=new(21,100),BodyTemperature=new(37.1f,42),HeartRate=84,LocalGravity=.4f,Pressure=.3f,Locomotion=Locomotion.OnFoot,Uec=1_284_500,HasLocation=true,Place="Calliope",Jurisdiction="microTech",HasEnvironment=true,OutsideTemperature=-42,Breathable=false,Contract=new(){Title="Livraison de démonstration",Objective="Livrer les caisses",Giver="Covalex",Done=1,Total=3}};
        var f=new Frame{Phase=GamePhase.InGame,Actor=actor,Shard="SIMULATION",Fps=72,ServerFps=29,Ping=34,HasDebug=true};
        if(scenario=="HEAT"){actor.OutsideTemperature=58;actor.Breathable=true;return f;}
        if(scenario is "ON_FOOT" or "EXIT_SHIP")return f;
        bool hurt=scenario is "COMBAT" or "ATTACK" or "MISSILE";
        actor.Locomotion=Locomotion.Seated;actor.Role=CrewRole.Pilot;actor.Mode=scenario=="COMBAT"?OperatorMode.Combat:OperatorMode.Flight;actor.Place="Orbite de microTech";
        var lamps=new Lamps();foreach(var id in Lamps.Ids)lamps[id]=Lamp.Nominal;
        if(scenario=="DAMAGE")lamps["radr"]=Lamp.MinorOn;
        if(hurt){lamps["hit"]=Lamp.MajorFlashing;lamps["wpn"]=Lamp.MinorOn;lamps["radr"]=Lamp.MinorOn;lamps["shld"]=Lamp.MajorOn;}
        if(scenario=="MISSILE")lamps["misl"]=Lamp.MajorFlashing;
        f.Vehicle=new(){Name="Drake Cutlass Black",ClassName="DRAK_Cutlass_Black",Manufacturer="Drake Interplanetary",Type=1,Lights=true,DoorsOpen=false,DoorsLocked=true,Lamps=lamps,
            Power=new(){Powerplants=true,Engines=true,Weapons=true,Coolers=true,LifeSupport=true,Gravity=true,Sensors=true,ShieldGenerators=true,ShieldEmitters=true},
            ShieldLevel=hurt?.5f:1,ShieldFaces=hurt?[.71f,.02f,.44f,.9f]:[1,1,1,1],Health=hurt?.83f:1,Mode=scenario=="QUANTUM"?MasterMode.Nav:MasterMode.Scm,ModeReady=true,HasFlight=true,Gear=Deploy.Retracted,Vtol=Deploy.Retracted,
            Coupled=new(true,true),Esp=new(true,true),Gravity=new(true,true),GSafe=new(true,true),SpeedLimiter=new(true,false),Proximity=new(true,true),
            Speed=hurt?218:164,Hydrogen=hurt?.61f:.78f,QuantumFuel=scenario=="QUANTUM"?.52f:.64f,Altitude=12400,AirDensity=.12f,RadarAltitude=11800,VerticalSpeed=-4,Heading=274,GForce=new(hurt?6.2f:1.1f,8),Boost=hurt?.22f:1,
            Quantum=new(){State=scenario=="QUANTUM"?QuantumState.Traveling:QuantumState.Idle,Destination=scenario=="QUANTUM"?"Port Tressler":null,EtaSeconds=scenario=="QUANTUM"?102:null,RemainingMeters=scenario=="QUANTUM"?18.6e9:null}};
        f.Weapons=new(){Decoys=hurt?22:24,Noises=hurt?7:8,Items=[new("CF-337 Panther",true,true),new("CF-337 Panther",true,true),new("CF-227 Badger",true,true),new("CF-227 Badger",!hurt,!hurt)]};
        return f;
    }
    public static void Press(Frame f,string id)
    {
        var v=f.Vehicle;if(v==null)return;
        static Toggle Flip(Toggle? t)=>new(true,!(t?.Active??false));
        switch(id)
        {
            case "doors":v.DoorsOpen=!v.DoorsOpen;break;case "doorlocks":v.DoorsLocked=!v.DoorsLocked;break;case "lights":v.Lights=!v.Lights;break;case "lightamp":v.LightAmplification=!v.LightAmplification;break;
            case "gear":v.Gear=v.Gear==Deploy.Deployed?Deploy.Retracted:Deploy.Deployed;break;case "vtol":v.Vtol=v.Vtol==Deploy.Deployed?Deploy.Retracted:Deploy.Deployed;break;
            case "master":v.Mode=v.Mode==MasterMode.Nav?MasterMode.Scm:MasterMode.Nav;break;case "decoupled":v.Coupled=Flip(v.Coupled);break;case "gsafe":v.GSafe=Flip(v.GSafe);break;case "esp":v.Esp=Flip(v.Esp);break;
            case "gravity":v.Gravity=Flip(v.Gravity);break;case "limiter":v.SpeedLimiter=Flip(v.SpeedLimiter);break;case "proximity":v.Proximity=Flip(v.Proximity);break;
            case "weapons":v.Power!.Weapons=!v.Power.Weapons;break;case "engines":v.Power!.Engines=!v.Power.Engines;break;case "shields":v.Power!.ShieldGenerators=!v.Power.ShieldGenerators;break;
            case "decoy" when f.Weapons?.Decoys>0:f.Weapons.Decoys--;break;case "noise" when f.Weapons?.Noises>0:f.Weapons.Noises--;break;
        }
    }
}
