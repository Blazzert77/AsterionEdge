namespace Asterion.Core.Telemetry;

public sealed record Alert(string Id,string Kind,int Severity,string Title,string Detail);

/// <summary>Turns frames into alerts and a suggested page. It only changes what is displayed: it never sends a game action.</summary>
public sealed class CockpitLogic(Func<long>? clock=null)
{
    readonly Func<long> now=clock??(()=>Environment.TickCount64);
    readonly Dictionary<string,long> since=[];readonly HashSet<string> dismissed=[];readonly Dictionary<int,bool> armed=[];
    string vehicle="";long combatUntil,hitUntil;bool combat;OperatorMode? previous;bool downed;
    public IReadOnlyList<Alert> Alerts{get;private set;}=[];
    public string Page{get;private set;}="vol";
    public static readonly (string Lamp,string Name)[] Systems=[("pwr","GÉNÉRATEUR"),("wpn","ARMES"),("thr","MOTEURS"),("shld","BOUCLIERS"),("cool","REFROIDISSEMENT"),("radr","RADAR"),("qdrv","QUANTUM")];
    public static string FaceName(int index,int count)=>count switch{1=>"",2=>index==0?" AVANT":" ARRIÈRE",4=>new[]{" AVANT"," ARRIÈRE"," GAUCHE"," DROIT"}[index],_=>" "+(index+1)};
    public void Reset(){since.Clear();dismissed.Clear();armed.Clear();vehicle="";combat=false;previous=null;downed=false;combatUntil=hitUntil=0;Alerts=[];}
    public void Dismiss(string id){if(Alerts.Any(a=>a.Id==id)){dismissed.Add(id);Alerts=Alerts.Where(a=>a.Id!=id).ToArray();}}
    /// <summary>True once the cause has lasted long enough; forgets the dismissal when the cause disappears.</summary>
    bool Lasting(string id,bool cause,int ms)
    {
        if(!cause){since.Remove(id);dismissed.Remove(id);return false;}
        since.TryAdd(id,now());return now()-since[id]>=ms;
    }
    public void Update(Frame f)
    {
        var found=new List<Alert>();
        void Raise(bool cause,string id,string kind,int severity,string title,string detail,int ms=0){if(Lasting(id,cause,ms)&&!dismissed.Contains(id))found.Add(new(id,kind,severity,title,detail));}
        var v=f.Vehicle;var a=f.Actor;long t=now();
        string current=v==null?"":v.ClassName+"|"+v.Name;
        if(current!=vehicle){vehicle=current;armed.Clear();since.Clear();dismissed.Clear();hitUntil=0;}
        if(v!=null)
        {
            var l=v.Lamps;int misl=l==null?0:Lamps.Severity(l["misl"]);
            Raise(misl>0,"missile","missile",4,misl==2?"MISSILE EN APPROCHE":"MENACE MISSILE","");
            if(v.Health is {} health)Raise(health<.3f,"hull","hull",3,"VAISSEAU EN PERDITION",$"Il reste {Math.Round(health*100)} % de santé.",500);
            bool shieldsOn=v.Power?.ShieldGenerators!=false;string down="";
            for(int i=0;i<v.ShieldFaces.Count;i++)
            {
                if(v.ShieldFaces[i]>.3f)armed[i]=true;               // a face must have been up before it can fall
                if(!shieldsOn)armed.Remove(i);
                if(shieldsOn&&armed.GetValueOrDefault(i)&&v.ShieldFaces[i]<=.05f)down+=(down==""?"":",")+FaceName(i,v.ShieldFaces.Count);
            }
            if(l!=null&&Lamps.Severity(l["hit"])>0)hitUntil=t+6000;
            bool hit=t<hitUntil;
            Raise(hit||down!="","attack","attack",2,down==""?"TU PRENDS DES TIRS":down.Contains(',')?"BOUCLIERS TOMBÉS":"BOUCLIER"+down+" TOMBÉ",hit?"Tu combats ou tu fuis ?":"");
            if(l!=null)foreach(var (lamp,name) in Systems)
            {
                int s=Lamps.Severity(l[lamp]);
                if(lamp=="shld"&&(hit||down!=""))s=0;                // already told by the attack alert
                Raise(s>0,"sys-"+lamp,"system",1,name+(s==2?" : ÉTAT CRITIQUE":" EN DÉFAUT"),"",1500);
            }
        }
        else if(a!=null)
        {
            foreach(int e in f.Events){if(e==6)downed=true;else if(e is 1 or 2 or 5)downed=false;}
            Raise(downed,"downed","body",4,"TU ES À TERRE","");
            if(a.Oxygen?.Ratio is {} o)Raise(o<.2f,"oxygen","body",3,"OXYGÈNE BAS",$"Il reste {Math.Round(o*100)} %.",500);
            if(a.Health?.Ratio is {} h)Raise(h<.25f&&!downed,"health","body",3,"SANTÉ CRITIQUE",$"Il reste {Math.Round(h*100)} %.",500);
        }
        Alerts=found.OrderByDescending(x=>x.Severity).ToArray();

        // Page: combat only when the pilot moves INTO a gun/missile/turret mode, not merely because the seat starts in one.
        var mode=a?.Mode;bool fighting=mode is OperatorMode.Combat or OperatorMode.Missile or OperatorMode.Turret;
        if(v==null||a?.Locomotion is Locomotion.OnFoot or Locomotion.Eva){combat=false;previous=null;Page="pied";return;}
        bool known=previous is not (null or OperatorMode.Unknown or OperatorMode.Inactive);
        if(fighting&&known&&previous is not (OperatorMode.Combat or OperatorMode.Missile or OperatorMode.Turret))combat=true;
        if(fighting)combatUntil=t+8000;else if(t>combatUntil)combat=false;
        previous=mode??previous;
        Page=mode==OperatorMode.Mining?"minage":mode==OperatorMode.Salvage?"salvage":combat?"combat":"vol";
    }
}

/// <summary>
/// The game does not send the power allocation. This follows the orders sent from the cockpit, as a gap from the balanced
/// state (0). It stays unknown until a balance, minimum or maximum order gives a starting point.
/// </summary>
public sealed class PowerEstimate
{
    public const int Range=3;
    readonly Dictionary<string,int?> values=new(){["weapons"]=null,["engines"]=null,["shields"]=null,["coolers"]=null};
    public IReadOnlyDictionary<string,int?> Values=>values;
    public void Reset(){foreach(var k in values.Keys.ToArray())values[k]=null;}
    public void Sent(string id)
    {
        if(id=="balance"){foreach(var k in new[]{"weapons","engines","shields"})values[k]=0;return;}
        string? alias=id switch{"pw"=>"weaponsMax","pt"=>"enginesMax","ps"=>"shieldsMax",_=>id};
        foreach(var k in values.Keys.ToArray())
        {
            if(alias==k+"Max")values[k]=Range;else if(alias==k+"Min")values[k]=-Range;
            else if(alias==k+"Up"&&values[k] is {} u)values[k]=Math.Min(Range,u+1);
            else if(alias==k+"Down"&&values[k] is {} d)values[k]=Math.Max(-Range,d-1);
        }
    }
}
