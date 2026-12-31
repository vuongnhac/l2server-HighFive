namespace HighFiveQuests;
internal sealed partial class Instance
{
    readonly List<Player> party=[];
    readonly List<ScriptScene> sessions=[];
    internal readonly Dictionary<string,int> Tags=[];
    internal List<Player> getAllowed()=>party.ToList();
    internal static long NextHallReset(DateTime now,int hour)
    {
        var next=now.Date.AddHours(hour).AddMinutes(30);
        return new DateTimeOffset(next<=now?next.AddDays(1):next).ToUnixTimeMilliseconds();
    }
    internal void Join(Player member,ScriptScene view)
    {
        if(member.World!=null||view.World!=null)throw new InvalidOperationException("Duplicate entry");
        party.Add(member);sessions.Add(view);
        member.World=view.World=this;
        view.InstanceId=member.P.InstanceId=Id;
        member.P.ReturnPoint=exit;
        member.Dirty=true;
    }
    void LeaveAll()
    {
        foreach(var view in sessions)
        {
            foreach(var n in view.Units.Values.Where(n=>n.InstanceId==Id))n.deleteMe();
            view.ForgetDoors(Id);view.InstanceId=0;view.World=null;
        }
        foreach(var p in party)
        {
            p.P.InstanceId=0;p.World=null;p.P.ReturnPoint=null;
            p.teleToLocation(exit);p.Dirty=true;
        }
    }
    internal Mob? Doorman;
    long? openAt;
    internal Npc SpawnTroop(int id,Location point)
    {
        int oid=sessions.Max(s=>s.NextId);
        foreach(var s in sessions)s.NextId=oid;
        var n=scene.Spawn(id,point,false,0);
        if(n.Body is not {} mob)throw new InvalidDataException($"Missing troop {id}");
        mob.NoRespawn=true;
        foreach(var s in sessions){s.NextId=oid+1;s.Wrap(mob);}
        return n;
    }
    internal void TroopKilled(Npc npc,long now)
    {
        if(status!=0||npc.InstanceId!=Id)return;
        if(npc.Body==Doorman)openAt=now+2000;
        if(npc.Id!=18703)return;
        status=1;
        foreach(var s in sessions)
            foreach(var n in s.Units.Values.Where(n=>n.InstanceId==Id&&n.isMonster()))n.deleteMe();
        foreach(var player in party)
        {
            if(player.getQuestState("Q00693_DefeatingDragonkinRemnants") is {} state&&state.isMemoState(2))
                state.setMemoState(3);
            player.Dirty=true;
        }
        due=now+300000;
    }
    void TickTroops()
    {
        if(openAt==null||sessions.Max(s=>s.Now)<openAt)return;
        openAt=null;
        foreach(var s in sessions)
            foreach(int id in new[]{12240001,12240002})s.getDoor(id)?.openMe();
    }
}

internal abstract class MountedTroop:NpcScript
{
    protected sealed record Hall((int x,int y)[] Points,(int id,int count)[] Groups)
    {
        internal Location Choose()
        {
            int x,y;
            bool inside;
            do
            {
                x=Random.Shared.Next(Points.Min(v=>v.x),Points.Max(v=>v.x)+1);
                y=Random.Shared.Next(Points.Min(v=>v.y),Points.Max(v=>v.y)+1);
                inside=false;
                var a=Points[^1];
                foreach(var b in Points)
                {
                    if((a.y>y)!=(b.y>y)&&x<a.x+(double)(b.x-a.x)*(y-a.y)/(b.y-a.y))inside=!inside;
                    a=b;
                }
            }while(!inside);
            return new(x,y,-10112,Random.Shared.Next(65536));
        }
    }
    readonly int template,difficulty,gate;
    readonly Hall[] halls;
    protected MountedTroop(int template,int difficulty,int gate,params Hall[] halls)
    {
        this.template=template;this.difficulty=difficulty;this.gate=gate;this.halls=halls;
        addStartNpc(32527);addTalkId(32527);addKillId(gate,18703);
    }
    public override string? onEvent(string evt,Npc npc,Player player)
    {
        if(Scene.Globals.DestructionStage(UtcMillis())!=2||evt!="enter"||npc.Id!=32527||player.Group is not {} group||!group.isLeader(player))return null;
        var members=group.getMembers();
        long now=UtcMillis();
        if(members.Count is <2 or >9)return null;
        foreach(var p in members)
        {
            if(p.World!=null||p.isFlying()||p.getLevel()<75||!p.isInsideRadius3D(player,1000)||
               p.getQuestState("Q00693_DefeatingDragonkinRemnants") is not {} q||!q.isStarted()||!q.isMemoState(1)||
               (p!=player&&(p.Session==null||p.Session.World!=null)))return null;
            if(Enumerable.Range(123,4).Any(id=>p.P.InstanceLocks.GetValueOrDefault(id)>now))return "32527-instance-lock.html";
        }
        int count=3+halls.Sum(h=>h.Groups.Sum(g=>g.count));
        if(members.Any(p=>(p==player?Scene:p.Session!).Units.Count+count>512))return null;
        var world=new Instance(player,Scene,template,new(-248567,250117,4336),20);
        foreach(var p in members)
        {
            if(p!=player)world.Join(p,p.Session!);
            var q=p.getQuestState("Q00693_DefeatingDragonkinRemnants")!;
            q.set("difficulty",difficulty);q.set("members",members.Count);q.setMemoState(2);
            p.P.InstanceLocks[template]=now+86400000;
            p.stopAllEffects();p.teleToLocation(new Location(-242754,219982,-10011));p.Dirty=true;
        }
        world.Doorman=world.SpawnTroop(gate,new(-239504,219984,-10112,32767)).Body;
        world.SpawnTroop(18703,new(-238320,219983,-10112));
        foreach(var hall in halls)
            foreach(var (id,amount) in hall.Groups)
                for(int i=0;i<amount;i++)world.SpawnTroop(id,hall.Choose());
        world.SpawnTroop(32602,new(-242754,219982,-10011));
        return "32527-entrance.html";
    }
    public override void onKill(Npc npc,Player killer,bool summon)
    {
        if(killer.World is {} world&&world.getTemplateId()==template)world.TroopKilled(npc,Scene.Now);
    }
}
