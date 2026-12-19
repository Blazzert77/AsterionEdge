namespace Asterion.Core.Telemetry;

// Plain picture of one sc.game.telemetry.v1.TelemetryStreamResponse (Star Citizen 5.0 schema).
// Only the fields the cockpit shows are kept. null = the game did not send it.
public enum Lamp { Unknown, Nominal, Off, MinorFlashing, MinorOn, MajorFlashing, MajorOn }
public enum Deploy { Unknown, Retracted, Deploying, Deployed, Retracting }
public enum Locomotion { Unknown, OnFoot, Eva, Seated }
public enum CrewRole { Unknown, Pilot, Gunner, Crew }
public enum OperatorMode { Unknown, Inactive, Flight, Combat, Turret, Missile, Scanning, Mining, Quantum, Refuel, Salvage=11 }
public enum MasterMode { Unknown, Nav, Scm, Stealth }
public enum QuantumState { Unknown, Off, Idle, Aligning, Traveling, Cooldown }
public enum GamePhase { Unknown, FrontEnd, Loading, InGame }

public sealed record Gauge(float Current,float Max)
{
    public float? Ratio=>Max>0?Math.Clamp(Current/Max,0,1):null;
}
public sealed record Toggle(bool Enabled,bool Active);
public sealed class Lamps
{
    public static readonly string[] Ids=["pwr","wpn","thr","shld","cool","qdrv","radr","prox","hit","misl"];
    readonly Lamp[] values=new Lamp[10];
    public Lamp this[string id]{get=>values[Array.IndexOf(Ids,id)];set=>values[Array.IndexOf(Ids,id)]=value;}
    internal void Set(int field,int value){if(field is >=1 and <=10&&Enum.IsDefined((Lamp)value))values[field-1]=(Lamp)value;}
    public static int Severity(Lamp lamp)=>lamp switch{Lamp.MinorFlashing or Lamp.MinorOn=>1,Lamp.MajorFlashing or Lamp.MajorOn=>2,_=>0};
}
public sealed class Power
{
    public bool Powerplants,Engines,Weapons,Coolers,LifeSupport,Gravity,Sensors,ShieldGenerators,ShieldEmitters;
}
public sealed record Weapon(string Name,bool Powered,bool Ready);
public sealed class Quantum
{
    public QuantumState State;public float Spool,Calibration;public string? Destination;public float? EtaSeconds;public double? RemainingMeters;
}
public sealed class Vehicle
{
    public string Name="",ClassName="",Manufacturer="";public int Type;public bool Lights;
    public bool? DoorsOpen,DoorsLocked;public Lamps? Lamps;public Power? Power;
    public float? ShieldLevel,Health;public List<float> ShieldFaces=[];
    public MasterMode? Mode;public bool ModeReady;public Quantum? Quantum;
    // Flight
    public bool HasFlight,Landed,LightAmplification;public Deploy? Gear,Vtol,Transformation;
    public Toggle? Coupled,Esp,Gravity,GSafe,SpeedLimiter,Proximity;
    public float Speed,Hydrogen,RadarAltitude,VerticalSpeed,Heading;public float? QuantumFuel,Altitude,AirDensity;public Gauge? GForce;
    public bool BoostEngaged,BoostCritical;public float? Boost;
}
public sealed class Weapons
{
    public List<Weapon> Items=[];public int? Decoys,Noises;public bool GimbalsLocked;public string Group="";
}
public sealed class Contract
{
    public int Revision;public string Title="",Objective="",Giver="";public int Done,Total;public long? EndsAtUnixMs;
}
public sealed class Actor
{
    public Gauge? Health,Oxygen,Hunger,Thirst,BodyTemperature;public float HeartRate,LocalGravity,Pressure;public int Intoxication;
    public Locomotion Locomotion;public CrewRole Role;public OperatorMode? Mode;public long Uec;public int CrimeStat;
    public bool HasLocation,Armistice;public string? Place,Jurisdiction;
    public bool HasEnvironment,Breathable;public float OutsideTemperature,Radiation;
    public Contract? Contract;
}
public sealed class Frame
{
    public ulong Sequence;public GamePhase Phase;public bool MenuOpen;public string? Shard;public float? Fps,ServerFps,Ping,PacketLoss;public bool HasDebug;
    public Vehicle? Vehicle;public Weapons? Weapons;public Actor? Actor;public List<int> Events=[];
}
