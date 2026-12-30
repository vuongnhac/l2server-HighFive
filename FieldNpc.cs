namespace HighFiveQuests;
internal sealed partial class Npc
{
    internal bool Escorted=>following!=null;
    internal void setAutoAttackable(bool value){if(Body!=null){Body.EscortTarget=value;Context?.Out.Add(Body.Info());}}
    internal void setRHandId(int id){if(Body!=null){Body.RightHand=id;Context?.Out.Add(Body.Info());}}
    public void enableMinions(bool enabled)
    {
        set("minions",enabled?1:0);
        if(!enabled)foreach(var slave in getSpawnedMinions())slave.deleteMe();
    }
    public void abortAttack(){Rival=null;clearAggroList();}
    public void abortCast()=>Context?.Casts.RemoveAll(c=>c.Source==this);
    public bool isAttackingNow()=>Body?.Aggro==true||Rival is {Removed:false} other&&!other.isDead();
    public bool isAlikeDead()=>Removed||isDead();
    public void setInvul(bool enabled){if(Body!=null)Body.Invulnerable=enabled;}
    public void MoveHome(Location loc)
    {
        if(Body!=null)Body.Home=Body.Home with{X=loc.X,Y=loc.Y,Z=loc.Z};
        set("newHome",loc);
    }
}
internal sealed partial class ScriptScene
{
    internal List<Npc> HostilesAround(Npc source,int radius)=>Visible().Where(m=>m.Hp>0&&m.T.Hostile&&m.Id!=source.getObjectId())
        .Select(Wrap).Where(n=>!n.Removed&&n.InstanceId==source.InstanceId&&source.calculateDistance3D(n)<=radius).ToList();
    internal record Herb(int Object,int Item,Location At,long Until);
    internal readonly List<Herb> Herbs=[];
    internal void DropHerb(Npc source,int item)
    {
        if(Herbs.Count>=128)return;
        var loc=new Location(source.getX()+Random.Shared.Next(-50,51),source.getY()+Random.Shared.Next(-50,51),source.getZ()+20);
        var herb=new Herb(NextId++,item,loc,Now+60000);
        Herbs.Add(herb);
        Out.Add(Wire.Packet(22,source.getObjectId(),herb.Object,item,loc.X,loc.Y,loc.Z,0,1L,1));
    }
    internal void TickHerbs(Player p)
    {
        foreach(var h in Herbs.ToArray()){
            bool pickup=Now<h.Until&&!p.isDead()&&p.getInstanceId()==0&&LocationUtil.Distance(p.Position,h.At,true)<=80;
            if(!pickup&&Now<h.Until)continue;
            Herbs.Remove(h);Out.Add(Wire.Packet(8,h.Object,0));
            if(pickup){p.Auras.Apply(new Skill(2900+h.Item-14824,1),Now);p.Dirty=true;}
        }
    }
}
