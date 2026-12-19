namespace Asterion.Core.Telemetry;

/// <summary>Reads the field numbers published in CIG's api.proto / types.proto for schema v1.</summary>
public static class FrameDecoder
{
    public static Frame Decode(ReadOnlySpan<byte> message,Contract? previousContract=null)
    {
        var f=new Frame();var r=new ProtoReader(message);
        while(r.Next())switch(r.Field)
        {
            case 1:{var h=r.Message();while(h.Next())if(h.Field==1)f.Sequence=h.Varint();else h.Skip();break;}
            case 3:{var v=r.Message();while(v.Next())if(v.Field==2)f.Vehicle=ReadVehicle(v.Message());else v.Skip();break;}
            case 4:f.Weapons=ReadWeapons(r.Message());break;
            case 5:{var e=r.Message();while(e.Next()){if(e.Field!=1){e.Skip();continue;}int type=0;var g=e.Message();while(g.Next())if(g.Field==1)type=g.Int();else g.Skip();f.Events.Add(type);}break;}
            case 6:f.Actor=ReadActor(r.Message(),previousContract);break;
            case 9:ReadGame(r.Message(),f);break;
            default:r.Skip();break;
        }
        return f;
    }
    static Gauge ReadGauge(ProtoReader r){float c=0,m=0;while(r.Next())if(r.Field==1)c=r.Float();else if(r.Field==2)m=r.Float();else r.Skip();return new(c,m);}
    static Toggle ReadToggle(ProtoReader r){bool e=false,a=false;while(r.Next())if(r.Field==1)e=r.Bool();else if(r.Field==2)a=r.Bool();else r.Skip();return new(e,a);}
    static string ReadPlace(ProtoReader r){string id="",name="";while(r.Next())if(r.Field==1)id=r.Text();else if(r.Field==2)name=r.Text();else r.Skip();return name!=""?name:id;}
    static void ReadGame(ProtoReader r,Frame f)
    {
        while(r.Next())switch(r.Field)
        {
            case 1:f.Phase=(GamePhase)r.Int();break;
            case 2:f.MenuOpen=r.Bool();break;
            case 5:{f.HasDebug=true;var d=r.Message();string? id=null,name=null;while(d.Next())switch(d.Field){case 1:f.Fps=d.Float();break;case 7:{var n=d.Message();f.Ping=0;f.PacketLoss=0;while(n.Next())if(n.Field==1)f.Ping=n.Float();else if(n.Field==2)f.PacketLoss=n.Float();else n.Skip();break;}case 8:{var sv=d.Message();f.ServerFps=0;while(sv.Next())if(sv.Field==1)f.ServerFps=sv.Float();else sv.Skip();break;}case 10:id=d.Text();break;case 11:name=d.Text();break;default:d.Skip();break;}f.Shard=string.IsNullOrEmpty(name)?id:name;break;}
            default:r.Skip();break;
        }
    }
    static Vehicle ReadVehicle(ProtoReader r)
    {
        var v=new Vehicle();
        while(r.Next())switch(r.Field)
        {
            case 1:v.Name=r.Text();break;
            case 2:v.ClassName=r.Text();break;
            case 3:v.Manufacturer=r.Text();break;
            case 4:v.Type=r.Int();break;
            case 5:v.Lights=r.Bool();break;
            case 6:{var d=r.Message();int open=0,locked=0;while(d.Next())if(d.Field==1)open=d.Int();else if(d.Field==2)locked=d.Int();else d.Skip();
                v.DoorsOpen=open switch{1=>true,2=>false,_=>null};v.DoorsLocked=locked switch{1=>false,2=>true,_=>null};break;}
            case 7:{var l=r.Message();v.Lamps=new();while(l.Next())if(l.Field is >=1 and <=10){int field=l.Field;v.Lamps.Set(field,l.Int());}else l.Skip();break;}
            case 8:v.HasFlight=true;ReadFlight(r.Message(),v);break;
            case 9:{var p=r.Message();var w=new Power();while(p.Next())switch(p.Field){case 1:w.Powerplants=p.Bool();break;case 2:w.Engines=p.Bool();break;case 3:w.Weapons=p.Bool();break;case 4:w.Coolers=p.Bool();break;case 5:w.LifeSupport=p.Bool();break;case 6:w.Gravity=p.Bool();break;case 7:w.Sensors=p.Bool();break;case 8:w.ShieldGenerators=p.Bool();break;case 9:w.ShieldEmitters=p.Bool();break;default:p.Skip();break;}v.Power=w;break;}
            case 10:{var s=r.Message();v.ShieldLevel=0;while(s.Next())if(s.Field==1)v.ShieldLevel=s.Float();else if(s.Field==2)s.Floats(v.ShieldFaces);else s.Skip();break;}
            case 11:v.Health=r.Float();break;
            case 12:{var m=r.Message();v.Mode=MasterMode.Unknown;while(m.Next())if(m.Field==1)v.Mode=(MasterMode)m.Int();else if(m.Field==2)v.ModeReady=m.Bool();else m.Skip();break;}
            case 13:{var q=r.Message();var t=new Quantum();while(q.Next())switch(q.Field){case 1:t.State=(QuantumState)q.Int();break;case 2:t.Spool=q.Float();break;case 3:t.Calibration=q.Float();break;case 4:t.Destination=ReadPlace(q.Message());break;case 5:t.EtaSeconds=q.Float();break;case 6:t.RemainingMeters=q.Double();break;default:q.Skip();break;}v.Quantum=t;break;}
            default:r.Skip();break;
        }
        return v;
    }
    static void ReadFlight(ProtoReader r,Vehicle v)
    {
        while(r.Next())switch(r.Field)
        {
            case 1:{var s=r.Message();while(s.Next())switch(s.Field){case 1:v.Landed=s.Bool();break;case 2:v.Gear=(Deploy)s.Int();break;case 3:v.Vtol=(Deploy)s.Int();break;case 4:v.Transformation=(Deploy)s.Int();break;default:s.Skip();break;}break;}
            case 2:{var s=r.Message();while(s.Next())switch(s.Field){case 1:v.Coupled=ReadToggle(s.Message());break;case 2:v.Esp=ReadToggle(s.Message());break;case 3:v.Gravity=ReadToggle(s.Message());break;case 4:v.GSafe=ReadToggle(s.Message());break;case 7:v.SpeedLimiter=ReadToggle(s.Message());break;case 8:v.Proximity=ReadToggle(s.Message());break;case 19:v.LightAmplification=s.Bool();break;default:s.Skip();break;}break;}
            case 3:{var i=r.Message();while(i.Next())switch(i.Field)
                {
                    case 1:v.Speed=i.Float();break;case 2:v.Hydrogen=i.Float();break;case 3:v.QuantumFuel=i.Float();break;case 4:v.GForce=ReadGauge(i.Message());break;
                    case 5:{var b=i.Message();v.Boost=0;while(b.Next())switch(b.Field){case 1:v.BoostEngaged=b.Bool();break;case 3:v.Boost=b.Float();break;case 4:v.BoostCritical=b.Bool();break;default:b.Skip();break;}break;}
                    case 6:v.Altitude=i.Float();break;case 7:v.RadarAltitude=i.Float();break;case 8:v.VerticalSpeed=i.Float();break;case 9:v.AirDensity=i.Float();break;case 10:v.Heading=i.Float();break;default:i.Skip();break;
                }break;}
            default:r.Skip();break;
        }
    }
    static Weapons ReadWeapons(ProtoReader r)
    {
        var w=new Weapons();
        while(r.Next())switch(r.Field)
        {
            case 1:{var s=r.Message();while(s.Next())if(s.Field==8)w.GimbalsLocked=s.Bool();else s.Skip();break;}
            case 3:w.Group=r.Text();break;
            case 4:{var i=r.Message();string name="";bool powered=false,ready=false;while(i.Next())switch(i.Field){case 1:name=i.Text();break;case 2:powered=i.Bool();break;case 3:ready=i.Bool();break;default:i.Skip();break;}w.Items.Add(new(name,powered,ready));break;}
            case 5:{var c=r.Message();int type=0,amount=0;while(c.Next())if(c.Field==1)type=c.Int();else if(c.Field==2)amount=c.Int();else c.Skip();
                if(type==1)w.Decoys=(w.Decoys??0)+amount;else if(type==2)w.Noises=(w.Noises??0)+amount;break;}
            default:r.Skip();break;
        }
        return w;
    }
    static Actor ReadActor(ProtoReader r,Contract? previous)
    {
        var a=new Actor();
        while(r.Next())switch(r.Field)
        {
            case 1:{var v=r.Message();while(v.Next())switch(v.Field){case 1:a.Health=ReadGauge(v.Message());break;case 2:a.Oxygen=ReadGauge(v.Message());break;case 3:a.Hunger=ReadGauge(v.Message());break;case 4:a.Thirst=ReadGauge(v.Message());break;case 5:a.BodyTemperature=ReadGauge(v.Message());break;case 7:a.HeartRate=v.Float();break;case 8:a.LocalGravity=v.Float();break;case 9:a.Pressure=v.Float();break;case 10:a.Intoxication=v.Int();break;default:v.Skip();break;}break;}
            case 2:{var s=r.Message();while(s.Next())switch(s.Field)
                {
                    case 1:a.Locomotion=(Locomotion)s.Int();break;case 2:a.Role=(CrewRole)s.Int();break;case 4:a.Uec=s.Long();break;case 5:a.Mode=(OperatorMode)s.Int();break;
                    case 6:{a.HasLocation=true;var l=s.Message();while(l.Next())switch(l.Field){case 1:a.Place=ReadPlace(l.Message());break;case 2:a.Jurisdiction=ReadPlace(l.Message());break;case 3:a.Armistice=l.Bool();break;default:l.Skip();break;}break;}
                    case 7:a.Contract=ReadContract(s.Message(),previous);break;case 8:a.CrimeStat=s.Int();break;
                    // Field 9 (player handle) is deliberately not read: the cockpit does not need it.
                    default:s.Skip();break;
                }break;}
            case 3:{a.HasEnvironment=true;var e=r.Message();while(e.Next())switch(e.Field){case 1:a.OutsideTemperature=e.Float();break;case 2:a.Radiation=e.Float();break;case 3:a.Breathable=e.Bool();break;default:e.Skip();break;}break;}
            default:r.Skip();break;
        }
        return a;
    }
    static Contract ReadContract(ProtoReader r,Contract? previous)
    {
        int revision=0;Contract? details=null;
        while(r.Next())switch(r.Field)
        {
            case 1:revision=r.Int();break;
            case 2:{var d=r.Message();details=new();while(d.Next())switch(d.Field){case 2:details.Title=d.Text();break;case 3:details.Giver=d.Text();break;case 4:{var o=d.Message();while(o.Next())if(o.Field==1)details.Objective=o.Text();else o.Skip();break;}case 5:details.Done=d.Int();break;case 6:details.Total=d.Int();break;case 7:details.EndsAtUnixMs=d.Long();break;default:d.Skip();break;}break;}
            default:r.Skip();break;
        }
        // The game sends the details once per revision only: keep the last ones received.
        details??=previous??new();details.Revision=revision;return details;
    }
}
