using HighFiveQuests;
using static Wire;

namespace HighFiveQuests;

internal enum Intention { ACTIVE, ATTACK, CAST, MOVE_TO, IDLE }
internal sealed class SpawnPoint(Npc npc)
{
    public Location getLocation()=>npc.Body is {} m?new(m.Home.X,m.Home.Y,m.Home.Z,m.Home.Heading):npc.getLocation();
    public int getX()=>getLocation().X;
    public int getY()=>getLocation().Y;
    public int getZ()=>getLocation().Z;
    public int getHeading()=>getLocation().Heading;
    public int getRespawnDelay()=>npc.Body?.Home.Delay??0;
    public void startRespawn(){if(npc.Body is {} m){m.NoRespawn=false;if(m.Home.Delay<=0)m.Home=m.Home with{Delay=60000};}}
    public void stopRespawn(){if(npc.Body is {} m)m.NoRespawn=true;}
    public void setLocation(Location loc)
    {
        if(npc.Body is {} m)m.Home=m.Home with{X=loc.X,Y=loc.Y,Z=loc.Z,Heading=loc.Heading};
    }
}
internal sealed partial class Npc
{
    SpawnPoint? point;
    public bool isInsideRadius2D(int x,int y,int z,int range)=>double.Hypot(getX()-x,getY()-y)<=range;
    public bool isInsideRadius2D(Location l,int range)=>isInsideRadius2D(l.X,l.Y,l.Z,range);
    public SpawnPoint getSpawn()=>point??=new(this);
    public string getName()=>Body?.T.Name??Zone.Types.GetValueOrDefault(Id)?.Name??"";
    public bool isDecayed()=>Removed;
    public void setDisplayEffect(int state)=>Context?.Out.Add(Packets.ExChangeNpcState(getObjectId(),state));
    public Npc getAI()=>this;
    public Intention getIntention()=>isCastingNow()?Intention.CAST:Body?.Aggro==true?Intention.ATTACK:Goal!=null?Intention.MOVE_TO:Intention.ACTIVE;
    public void setIntentionActive(){Goal=null;if(Body!=null)Body.Aggro=false;}
    public void stopHating(Player p)=>setIntentionActive();
    public void teleToLocation(SpawnPoint home,bool offset)=>teleToLocation(home.getLocation(),offset);
    public void teleToLocation(Location loc,bool offset=false)=>teleToLocation(loc.X,loc.Y,loc.Z);
    public void teleToLocation(int x,int y,int z)
    {
        if(Body==null||Removed)return;
        Goal=null;Body.X=x;Body.Y=y;Body.Z=z;
        Context?.Out.Add(Packets.TeleportToLocation(Body.Id,x,y,z,Body.Home.Heading));
    }
    public bool doDie(object? killer)
    {
        if(isDead()||Body==null)return false;
        Body.Hp=0;Body.Aggro=false;
        Context?.Out.Add(Packet(0,getObjectId(),new int[7]));
        Removed=true;
        return true;
    }
    public double calculateDistance2D(SpawnPoint home)=>LocationUtil.Distance(getLocation(),home.getLocation(),false);
    Location? Goal;
    long lastMove;
    public void setIntentionMoveTo(Location dest)
    {
        if(Body==null||isDead())return;
        Goal=dest;lastMove=Context?.Now??0;
        Context?.Out.Add(Packet(47,Body.Id,dest.X,dest.Y,dest.Z,Body.X,Body.Y,Body.Z));
    }
    Player? following;
    internal Action<Npc>? Arrival;
    public void FaceUnit(Npc other)
    {
        if(Body==null)return;
        int heading=(int)(Math.Atan2(other.getY()-getY(),other.getX()-getX())*32768/Math.PI)&65535;
        Body.Home=Body.Home with{Heading=heading};
    }
    public void setWalking(){if(Body!=null)Body.Running=false;}
    public void setIntentionFollow(Player actor)
    {
        following=actor; if(Body!=null)Body.Aggro=false;
        lastMove=Context?.Now??0;
        Goal=null;
    }
    /// <summary>Where a script told this unit to go, handed over once.</summary>
    internal Location? TakeGoal(){var to=Goal;Goal=null;return to;}
    internal bool TakeEscort(){bool was=following!=null;following=null;return was;}
    public void stopFollow(){following=null;Goal=null;}
    public void Advance(long now)
    {
        if(Body==null||isDead())return;
        if(following is {} escort)
        {
            if(escort.getInstanceId()!=InstanceId||escort.isDead()){stopFollow();return;}
            var point=escort.Position;
            if(calculateDistance3D(point)<=60){Goal=null;lastMove=now;Arrival?.Invoke(this);return;}
            if(Goal==null||LocationUtil.Distance(Goal,point,true)>35)
            {
                Goal=point;
                Context?.Out.Add(Packet(47,Body.Id,point.X,point.Y,point.Z,Body.X,Body.Y,Body.Z));
            }
        }
        if(Goal==null){ContinueRoute(now);return;}
        if(Body.Aggro||Body.Rooted){Goal=null;return;}
        var distance=calculateDistance3D(Goal);
        var travel=(Body.Running?Body.T.Run:Body.T.Walk)*Math.Max(0,now-lastMove)/1000d;
        lastMove=now;
        if(travel>=distance){Body.X=Goal.X;Body.Y=Goal.Y;Body.Z=Goal.Z;Goal=null;Arrival?.Invoke(this);ContinueRoute(now);return;}
        int Step(int current,int end)=>(int)Math.Round(current+(end-current)*travel/distance);
        Body.X=Step(Body.X,Goal.X);Body.Y=Step(Body.Y,Goal.Y);Body.Z=Step(Body.Z,Goal.Z);
    }
}
