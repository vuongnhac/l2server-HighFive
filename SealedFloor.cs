namespace HighFiveQuests;
internal abstract class SealedFloor:NpcScript
{
    internal readonly int template,gate,cube,boss,seal;
    readonly Location entry,exit,portal;
    protected SealedFloor(int template,int gate,int cube,int boss,int seal,Location entry,Location exit,Location portal)
    {
        this.template=template;this.gate=gate;this.cube=cube;this.boss=boss;this.seal=seal;
        this.entry=entry;this.exit=exit;this.portal=portal;
        addStartNpc(gate,cube);addTalkId(gate,cube);addKillId(boss);
    }
    public override string? onTalk(Npc n,Player p)
    {
        if(n.getId()==cube)
        {
            if(n.getInstanceWorld() is {} floor&&floor.getTemplateId()==template&&floor.containsPlayer(p))floor.ExitFloor(p);
            return null;
        }
        if(n.getId()!=gate)return null;
        if(p.Group is not {} party)return "gk-noparty.htm";
        if(!party.isLeader(p))return "gk-noleader.htm";
        if(p.World is {} current)
        {
            if(current.getTemplateId()==template&&current.containsPlayer(p))p.teleToLocation(entry);
            return null;
        }
        var members=party.getMembers();
        long now=UtcMillis();
        foreach(var m in members)
        {
            if(m.getLevel()<78)return "Every member must be level 78 or higher.";
            if(!LocationUtil.checkIfInRange(500,p,m,true))return "A party member is too far away.";
            if(m.World!=null||m.Session is not {World:null} view||view.Units.Count>510)return "A member cannot enter this instance.";
            if(m.P.InstanceLocks.GetValueOrDefault(template)>now)return "A party member may not re-enter yet.";
            if(!hasItem(m,seal))return "Each party member needs a Seal Breaker.";
        }
        var w=new Instance(p,Scene,template,exit,30);
        foreach(var m in members)
        {
            if(m!=p)w.Join(m,m.Session!);
            takeItems(m,seal,1);m.teleToLocation(entry);m.Dirty=true;
        }
        w.spawnGroup("general");
        return null;
    }
    internal static long Reset(DateTime local)
    {
        var d=local.Date.AddHours(6).AddMinutes(30);
        while(d<=local||d.DayOfWeek is not (DayOfWeek.Wednesday or DayOfWeek.Saturday))d=d.AddDays(1);
        return new DateTimeOffset(d).ToUnixTimeMilliseconds();
    }
    public override void onKill(Npc n,Player p,bool summon)
    {
        if(n.getId()!=boss||n.getInstanceWorld() is not {} w||w.getTemplateId()!=template||!w.isStatus(0))return;
        w.setStatus(1);
        var reset=Reset(DateTime.Now);
        foreach(var m in w.getAllowed()){m.P.InstanceLocks[template]=reset;m.Dirty=true;}
        w.SpawnTroop(cube,portal);w.finishInstance(300);
    }
}
internal sealed partial class Instance
{
    internal void ExitFloor(Player p)
    {
        int index=party.IndexOf(p);
        if(index<0)return;
        var view=sessions[index];
        foreach(var n in view.Units.Values.Where(n=>n.InstanceId==Id))n.Removed=true;
        view.ForgetDoors(Id);view.InstanceId=0;view.World=null;
        sessions.RemoveAt(index);party.RemoveAt(index);
        p.P.InstanceId=0;p.World=null;p.P.ReturnPoint=null;p.teleToLocation(exit);p.Dirty=true;
    }
}
