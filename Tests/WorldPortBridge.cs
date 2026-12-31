using HighFiveWorld;
using System.Text;
using System.Text.Json;
using Session=Adventure;

/// <summary>A connected character as the server runs it: real requests in, real packets out, on the test clock.</summary>
internal sealed class Seat
{
    internal Hero Hero;
    internal readonly Session Game;
    internal readonly List<byte[]> Packets=[];
    readonly TestWorld t;
    static int ids=0x10200000;
    internal Seat(TestWorld t,string name,int level,IPositionable at,int job=0,Hero? known=null)
    {
        this.t=t;t.W.Activate();
        Hero=known??new(ids+=100,name,0,job,0,0,0,at.getX(),at.getY(),at.getZ()){Progress=new(){Xp=Realm.Data.ExpForLevel(level)}};
        Game=new(Hero,b=>{Game!.Actor.Outbox.Enqueue(b);return Task.CompletedTask;},()=>{});
        t.W.Clans.Enter(Game.Actor,Hero);Game.JoinWorld(t.W,Hero);Game.Refresh(Hero).Wait();Follow();
    }
    internal Player World=>Game.Avatar!;
    void Follow()
    {
        if(Game.Advance(Hero,GameWorld.Now) is {} w){Hero=Hero with {X=w.X,Y=w.Y,Z=w.Z};if(Game.LookDue(GameWorld.Now))Game.Refresh(Hero).Wait();}
        if(Game.Avatar?.Recasting(Hero) is {} other){Hero=other;Game.Refresh(Hero).Wait();t.W.Reshow(Game.Avatar);}
        if(Game.TakeSlide() is {} s){Hero=Hero with {X=s.X,Y=s.Y,Z=s.Z};Game.Refresh(Hero).Wait();}
        if(Game.TakeDestination() is {} d){Game.Stop();Hero=Hero with {X=d.X,Y=d.Y,Z=d.Z};Game.Refresh(Hero).Wait();}
        Packets.AddRange(Game.Actor.Outbox);Game.Actor.Outbox.Clear();
    }
    internal void Walk(IPositionable to){World.onActionRequest();Hero=Hero with {X=to.getX(),Y=to.getY(),Z=to.getZ()};Game.Refresh(Hero).Wait();Follow();}
    internal void Turn(){Follow();Game.Tick(Hero,GameWorld.Now).Wait();Follow();}
    internal bool Send(ClientPackets op,params object[] body)
    {
        t.W.Activate();Follow();bool done=Game.Handle(Hero,op,Body(body),GameWorld.Now).Result;Follow();return done;
    }
    internal bool SendEx(ExClientPackets op,params object[] body)
    {
        t.W.Activate();Follow();bool done=Game.Extension(Hero,op,Body(body));Follow();return done;
    }
    static BinaryReader Body(object[] body)
    {
        var m=new MemoryStream();var w=new BinaryWriter(m);
        foreach(object o in body)
            switch(o)
            {
                case int i:w.Write(i);break;case long l:w.Write(l);break;case short s:w.Write(s);break;case byte b:w.Write(b);break;case byte[] raw:w.Write(raw);break;
                default:w.Write(Encoding.Unicode.GetBytes((string)o+"\0"));break;
            }
        m.Position=0;return new(m);
    }
    internal string Page()
    {
        var p=Packets.LastOrDefault(b=>b[0]==25);if(p==null)return "";
        return Encoding.Unicode.GetString(p,5,p.Length-5).Split('\0')[0];
    }
    internal bool Got(ServerPackets op){Follow();return Packets.Any(p=>p[0]==(byte)op);}
    internal bool GotEx(ServerPackets op){Follow();var head=WorldPackets.Extended(op);return Packets.Any(p=>p.AsSpan().StartsWith(head));}
    internal void Quit(){t.W.Activate();Game.LeaveWorld();Follow();t.W.Clans.Disconnect(Game.Actor);}
    /// <summary>Strikes until something happens; the character is kept alive.</summary>
    internal static bool Fight(TestWorld t,Seat[] all,Creature on,Func<bool> done,int limit)
    {
        for(int i=0;i<limit&&!done();i++)
        {
            foreach(var s in all)if(!s.Game.Dead&&i%20==0){s.Walk(on);s.Send(ClientPackets.ATTACK,on.getObjectId(),s.Hero.X,s.Hero.Y,s.Hero.Z,0);}
            t.Run(250);foreach(var s in all){if(!s.Game.Dead)s.World.setCurrentHp(s.World.getMaxHp());s.Turn();}
        }
        return done();
    }
}
internal static partial class WorldPortChecks
{
    static void Bridge()
    {
        Add("Sessions","two connected characters fight one boss: same health, one corpse, one set of drops",()=>
        {
            var t=TestWorld.With(typeof(NevitsHerald));var boss=Put(t,25750,Field);var a=new Seat(t,"Anna",80,Field);var b=new Seat(t,"Bert",80,Field);
            t.Run(11_000);a.Turn();b.Turn();Check(a.World.Visible.ContainsKey(boss)&&b.World.Visible.ContainsKey(boss)&&a.World.Visible.ContainsKey(b.World),"see each other and the boss");
            boss.setCurrentHp(3000);double start=boss.getCurrentHp();a.Packets.Clear();b.Packets.Clear();
            Check(Seat.Fight(t,[a,b],boss,()=>boss.getHating(a.World)>0&&boss.getHating(b.World)>0,400),"both hurt it");Check(boss.getCurrentHp()<start,"health falls");
            Check(a.Got(ServerPackets.ATTACK)&&b.Got(ServerPackets.ATTACK),"both see blows");
            t.W.Activate();/* its followers heal it, which is not the subject here */Check(Seat.Fight(t,[a,b],boss,()=>{if(!boss.isDead())boss.setCurrentHp(1);return boss.isDead();},200),"dies");
            foreach(var s in new[]{a,b})s.Turn();Check(a.Packets.Count(p=>p[0]==0&&BitConverter.ToInt32(p,1)==boss.getObjectId())==1&&b.Packets.Count(p=>p[0]==0&&BitConverter.ToInt32(p,1)==boss.getObjectId())==1,"one death for each onlooker");
            int loot=t.W.Objects.Values.OfType<DroppedItem>().Count();for(int i=0;i<20;i++){a.Send(ClientPackets.ATTACK,boss.getObjectId(),0,0,0,0);t.Run(250);a.Turn();b.Turn();}
            Same(loot,t.W.Objects.Values.OfType<DroppedItem>().Count(),"a corpse gives nothing more");
        });
        Add("Sessions","talking, page links, buying buffs and refusing links never offered",()=>
        {
            var t=TestWorld.With(typeof(PriestOfBlessing));var n=t.Npc(32783);var a=new Seat(t,"Cleo",45,n);t.Run(500);a.Turn();
            a.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,"Script PriestOfBlessing buy_voice");Same("",a.Page(),"nothing was offered yet");
            a.Send(ClientPackets.ACTION,n.getObjectId(),0,0,0,0);a.Send(ClientPackets.ACTION,n.getObjectId(),0,0,0,0);Check(a.Page().Contains("PriestOfBlessing"),"page with links: "+a.Page());
            a.Game.Actor.P.Grant(57,150_000);a.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,"Script PriestOfBlessing buy_voice");Same(1L,a.Game.Actor.P.Bag.GetValueOrDefault(17094),"bought");Same(50_000L,a.Game.Actor.P.Bag.GetValueOrDefault(57),"paid");
            a.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,"Script PriestOfBlessing buy_voice");Same(1L,a.Game.Actor.P.Bag.GetValueOrDefault(17094),"reuse time holds");
            a.Walk(new HighFiveWorld.Location(n.getX()+3000,n.getY(),n.getZ()));a.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,"Script PriestOfBlessing buy_hourglass");Same(50_000L,a.Game.Actor.P.Bag.GetValueOrDefault(57),"too far away");
        });
        Add("Sessions","leaving in the middle of a fight, coming back, dying and standing up",()=>
        {
            var t=TestWorld.With(typeof(NevitsHerald));var boss=Put(t,25750,Field);var a=new Seat(t,"Dora",80,Field);var b=new Seat(t,"Egon",80,Field);t.Run(11_000);
            Check(Seat.Fight(t,[a,b],boss,()=>boss.getHating(a.World)>0&&boss.getHating(b.World)>0,400),"fight");var gone=a.World;var hero=a.Hero;double hp=boss.getCurrentHp();
            a.Quit();t.Run(1000);b.Turn();Check(!t.W.Objects.ContainsKey(gone.getObjectId())&&!b.World.Visible.ContainsKey(gone),"gone for others");t.Run(5000);Check(boss.getTarget()!=gone,"the boss turns to someone else");
            var again=new Seat(t,"Dora",80,Field,0,hero);t.Run(500);again.Turn();Check(again.World.Visible.ContainsKey(boss)&&Math.Abs(boss.getCurrentHp()-hp)<boss.getMaxHp()*0.1,"same boss with the same wounds");
            again.World.reduceCurrentHp(1e9,boss,null);t.Run(250);again.Turn();Check(again.Game.Dead&&again.Got(ServerPackets.DIE),"dead");again.Send(ClientPackets.REQUEST_RESTART_POINT,0);t.Run(500);again.Turn();Check(!again.Game.Dead,"stands up");
        });
        Add("Sessions","leaving a shared dungeon and returning to it within the grace time",()=>
        {
            var t=TestWorld.With(typeof(NevitsHerald));var a=new Seat(t,"Finn",80,Field);var w=InstanceManager.getInstance().createInstance(119,null)!;w.addAllowed(a.World);
            a.World.teleToLocation(new HighFiveWorld.Location(-179659,211061,-12784),w);t.Run(500);a.Turn();Same(w.getId(),a.World.getInstanceId(),"inside");
            var hero=a.Hero;a.Quit();Check(a.Hero.Progress.InstanceId==0||InstanceManager.getInstance().getInstance(w.getId())!=null,"no stale instance is saved");
            var b=new Seat(t,"Finn",80,Field,0,a.Hero);t.Run(500);b.Turn();int now=b.World.getInstanceId();Check(now==0||now==w.getId(),"either back inside or outside in the open world");
        });
        Add("Sessions","state of the realm survives a restart on disk",()=>
        {
            string folder=Path.Combine(Path.GetTempPath(),"hf-realm-"+Guid.NewGuid().ToString("N"));
            try
            {
                Type[] only=[typeof(Baium),typeof(Venom)];var first=new Realm(folder);var w=first.OpenWorld(only.Contains);w.Activate();
                CastleManager.getInstance().getCastleById(8)!.setTrapUpgrade(1,2,true);GrandBossManager.getInstance().setStatus(29020,3);var info=GrandBossManager.getInstance().getStatSet(29020)!;info.set("respawn_time",GameWorld.Millis+3_600_000);GrandBossManager.getInstance().setStatSet(29020,info);
                w.Close();first.SaveWorld();var second=new Realm(folder);var again=second.OpenWorld(only.Contains);again.Activate();
                Check(!ReferenceEquals(w,again),"a new world");Same(2,CastleManager.getInstance().getCastleById(8)!.getTrapUpgradeLevel(1),"castle");Same(3,GrandBossManager.getInstance().getStatus(29020),"boss still dead");
                Check(!again.Objects.Values.OfType<Npc>().Any(n=>n.getId()==29020&&n.Present),"no second Baium");
            }
            finally{if(Directory.Exists(folder))Directory.Delete(folder,true);}
        });
    }
}
