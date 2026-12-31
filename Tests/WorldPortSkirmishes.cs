using HighFiveQuests;
using HighFiveWorld;
using M=SystemMessageId;

/// <summary>Team vs Team, Deathmatch and Capture the Flag, from the first sign-up to the way home.</summary>
internal static partial class WorldPortChecks
{
    static readonly HighFiveWorld.Location EventDesk=new(83425,148585,-3406);
    static Seat[] Crowd(TestWorld t,int count,int level=85)=>[..Enumerable.Range(0,count).Select(i=>new Seat(t,"Fighter"+(char)('A'+i),level,EventDesk))];
    static string? Sign(TestWorld t,Skirmish e,Seat s,string what="Participate"){t.W.Activate();return e.onEvent(what,t.W.Objects.Values.OfType<HighFiveWorld.Npc>().FirstOrDefault(n=>n.getId() is 70010 or 70011 or 70012),s.World);}
    static void Fell(TestWorld t,Seat who,Seat by){t.W.Activate();who.World.doDie(by.World);who.Turn();by.Turn();}
    static bool Shows(Seat s,string words)=>s.Packets.Any(p=>System.Text.Encoding.Unicode.GetString(p,1,(p.Length-1)&~1).Contains(words)||p.Length>2&&System.Text.Encoding.Unicode.GetString(p,2,(p.Length-2)&~1).Contains(words));
    static void Forget(params Seat[] all){foreach(var s in all){s.Turn();s.Packets.Clear();}}
    /// <summary>Everyone signs up and the event begins; the doors open after the wait.</summary>
    static void Open(TestWorld t,Skirmish e,Seat[] all,int registration)
    {
        t.W.Activate();Check(e.eventStart(null),"starts");Check(!e.eventStart(null),"only once");foreach(var s in all)Same("registration-success.html",Sign(t,e,s),"signs up");
        for(int i=0;i<registration*6;i++)Pass(t,10_000,all);Pass(t,1000,all);foreach(var s in all)Check(s.World.isInInstance()&&s.World.isOnEvent(),"in the arena: "+s.World.getName());
    }
    static void Skirmishes()
    {
        Add("TvT","who may sign up, and too few call it off",()=>
        {
            var t=TestWorld.With(typeof(TvT));var e=t.Script<TvT>();var all=Crowd(t,3);var young=new Seat(t,"Young",40,EventDesk);var gm=Staff(t,"Chief",at:EventDesk);Pass(t,500,[..all,young,gm]);
            Check(Sign(t,e,all[0])==null,"nothing before it opens");Check(Told(gm,"event_start TvT").Contains("started"),"opens");var desk=t.Npc(70010);
            all[0].Packets.Clear();Check(e.onFirstTalk(desk,all[0].World)==null,"a page of its own");all[0].Turn();Check(all[0].Page().Contains("Participate")&&!all[0].Page().Contains('%'),"sign-up page: "+all[0].Page());
            Same("registration-failed.html",Sign(t,e,young),"too young");foreach(var s in all)Same("registration-success.html",Sign(t,e,s),"signed up");Same("registration-failed.html",Sign(t,e,all[0]),"once");
            Check(all[0].World.isRegisteredOnEvent()&&!all[0].World.isOnEvent(),"registered");all[0].Packets.Clear();e.onFirstTalk(desk,all[0].World);all[0].Turn();Check(all[0].Page().Contains("CancelParticipation")&&all[0].Page().Contains('3'),"can take it back");
            Same("registration-canceled.html",Sign(t,e,all[0],"CancelParticipation"),"taken back");Check(!all[0].World.isRegisteredOnEvent(),"free");Same("registration-success.html",Sign(t,e,all[0]),"again");
            all[2].Quit();all[1].Packets.Clear();for(int i=0;i<61;i++)Pass(t,10_000,all[0],all[1]);
            Check(Shows(all[1],"not enough participants"),"called off");Check(!all[0].World.isRegisteredOnEvent()&&!all[0].World.isInInstance(),"nobody is taken");Check(Told(gm,"event_stop TvT").Contains("problem"),"nothing to stop");
            int old=DualboxCheckConfig.DUALBOX_CHECK_MAX_L2EVENT_PARTICIPANTS_PER_IP;
            try
            {
                DualboxCheckConfig.DUALBOX_CHECK_MAX_L2EVENT_PARTICIPANTS_PER_IP=1;all[0].World.Address=all[1].World.Address="10.0.0.5";e.eventStart(null);
                Same("registration-success.html",Sign(t,e,all[0]),"one of the address");Same("registration-ip.html",Sign(t,e,all[1]),"not two");all[1].World.Address="127.0.0.1";gm.World.Address="127.0.0.1";
                Same("registration-success.html",Sign(t,e,all[1]),"here");Same("registration-success.html",Sign(t,e,gm),"as many as you like");e.eventStop();
            }
            finally{DualboxCheckConfig.DUALBOX_CHECK_MAX_L2EVENT_PARTICIPANTS_PER_IP=old;}
        });
        Add("TvT","two sides fight, the dead come back and the better side is paid",()=>
        {
            var t=TestWorld.With(typeof(TvT));var e=t.Script<TvT>();var all=Crowd(t,4);Pass(t,500,all);Open(t,e,all,10);
            var blue=all.Where(s=>s.World.getTeam()==Team.BLUE).ToArray();var red=all.Where(s=>s.World.getTeam()==Team.RED).ToArray();Same(2,blue.Length,"blue");Same(2,red.Length,"red");
            Check(blue[0].World.Q.Group==blue[1].World.Q.Group&&blue[0].World.Q.Group!=null&&red[0].World.Q.Group!=blue[0].World.Q.Group,"a party each");Check(all.All(s=>s.GotEx(ServerPackets.EX_PVP_MATCH_CC_RECORD)),"score list");
            Check(red[0].World.isAutoAttackable(blue[0].World)&&!blue[1].World.isAutoAttackable(blue[0].World),"who is a foe");var helper=t.W.Objects.Values.OfType<HighFiveWorld.Npc>().First(n=>n.getId()==70010&&n.isInInstance());
            Same("manager-buffheal.html",e.onFirstTalk(helper,blue[0].World),"help before the fight");blue[0].World.setCurrentHp(1);t.W.Activate();e.onEvent("BuffHeal",helper,blue[0].World);for(int i=0;i<12;i++)Pass(t,250,all);
            Same(blue[0].World.getMaxHp(),blue[0].World.getCurrentHp(),"healed");Same(7,blue[0].World.Effects.Active.Count(b=>b.getSkill().getId() is >=4322 and <=4331 or 5637 or 5632),"seven buffs");
            var arena=blue[0].World.getWorldInstance()!;Check(!arena.getDoor(24190002)!.isOpen(),"closed");Pass(t,60_000,all);Check(arena.getDoor(24190002)!.isOpen()&&arena.getDoor(24190003)!.isOpen(),"doors open");
            Forget(all);var home=red[0].World.getLocation();foreach(var s in all)s.Walk(At(149500,46722,-3416));Pass(t,500,all);long xp=red[0].World.getExp();Fell(t,red[0],blue[0]);Pass(t,250,all);
            Check(red[0].World.isDead()&&red[0].World.getExp()==xp&&blue[0].World.getPvpKills()==0,"costs nothing and counts for nothing outside");Check(Shows(red[1],"Blue: 1 - Red: 0"),"the score");Check(red[1].GotEx(ServerPackets.EX_PVP_MATCH_CC_RECORD),"the list");
            Pass(t,9000,all);Check(red[0].World.isDead(),"not yet");Pass(t,2000,all);Check(!red[0].World.isDead()&&red[0].World.isInsideRadius2D(At(151536,46722,-3416),200),"back in the own quarters");Check(red[0].World.isAffectedBySkill(100000),"under protection");
            red[0].Walk(At(149500,46722,-3416));Pass(t,500,all);Check(!red[0].World.isAffectedBySkill(100000),"not outside");
            Fell(t,red[1],blue[1]);t.W.Activate();red[1].Send(ClientPackets.REQUEST_RESTART_POINT,0);Pass(t,500,all);Check(!red[1].World.isDead()&&red[1].World.isInInstance(),"at once by the button");red[1].Walk(At(149500,46722,-3416));
            red[0].Walk(At(147447,46722,-3416));Pass(t,1000,all);Check(red[0].World.isInsideRadius2D(At(151536,46722,-3416),200),"sent out of the enemy's quarters: "+red[0].World.getLocation());red[0].Walk(At(149500,46722,-3416));
            Forget(all);for(int i=0;i<113;i++)Pass(t,10_000,all);
            Check(t.Until(()=>blue[0].World.isInvul(),90_000),"over");foreach(var s in all)s.Turn();Check(Shows(red[0],"Team Blue won"),"told");Same(100000L*2,Has(blue[0],57)+Has(blue[1],57),"paid");Same(0L,Has(red[0],57),"not the others");
            Pass(t,8000,all);foreach(var s in all)Check(!s.World.isInInstance()&&s.World.getTeam()==Team.NONE&&!s.World.isRegisteredOnEvent()&&!s.World.isInvul()&&s.World.Q.Group==null&&s.World.isInsideRadius2D(EventDesk,500),"home: "+s.World.getLocation());
            Check(arena.Destroyed&&e.eventStart(null)&&e.eventStop(),"ready for the next");
        });
        Add("TvT","the idle are thrown out and a side without fighters loses",()=>
        {
            var t=TestWorld.With(typeof(TvT));var e=t.Script<TvT>();var all=Crowd(t,4);Pass(t,500,all);Open(t,e,all,10);var blue=all.Where(s=>s.World.getTeam()==Team.BLUE).ToArray();var red=all.Where(s=>s.World.getTeam()==Team.RED).ToArray();
            Pass(t,60_000,all);foreach(var s in blue)s.Walk(At(149500,46722,-3416));red[1].Walk(At(149600,46722,-3416));Forget(all);for(int i=0;i<13;i++)Pass(t,10_000,all);
            Check(Shows(red[0],"marked as inactive")&&!red[0].World.isInInstance()&&!red[0].World.isOnEvent()&&red[0].World.getTeam()==Team.NONE,"thrown out");Check(Shows(blue[0],"kicked for been inactive"),"told");Check(red[1].World.isInInstance(),"the others stay");
            Forget(blue);red[1].Quit();var hero=Stored(red[1]);Pass(t,1000,blue);Check(Shows(blue[0],"Enemy team forfeit"),"nobody left");Pass(t,10_000,blue);Same(100000L,Has(blue[0],57),"paid");Pass(t,8000,blue);Check(!blue[0].World.isInInstance(),"home");
            var again=new Seat(t,"FighterX",85,EventDesk,0,hero);again.Turn();Check(!again.World.isInInstance()&&!again.World.isOnEvent()&&again.World.getTeam()==Team.NONE,"who left is nobody's fighter any more");
        });
        Add("TvT","large sides get a channel, and staff can call it off",()=>
        {
            var t=TestWorld.With(typeof(TvT));var e=t.Script<TvT>();var all=Crowd(t,17);Pass(t,500,all);Open(t,e,all,10);
            var sides=all.GroupBy(s=>s.World.getTeam()).OrderBy(g=>g.Count()).ToArray();Check(sides.Length==2&&sides[0].Count()==8&&sides[1].Count()==9,"eight and nine");
            foreach(var side in sides){Check(side.All(s=>s.World.Q.Group?.Channel is {} c&&c==side.First().World.Q.Group!.Channel),"one channel");Check(side.All(s=>s.World.Q.Group!.Members.Count<=7),"parties of seven");}
            Fell(t,all[0],all.First(s=>s.World.getTeam()!=all[0].World.getTeam()));t.W.Activate();Check(e.eventStop(),"stopped");Pass(t,1000,all);
            foreach(var s in all)Check(!s.World.isInInstance()&&!s.World.isOnEvent()&&!s.World.isDead()&&s.World.getTeam()==Team.NONE&&!s.World.isInvul(),"all home and well");
        });
        Add("Deathmatch","everyone against everyone, and the best is paid",()=>
        {
            var t=TestWorld.With(typeof(Deathmatch));var e=t.Script<Deathmatch>();var all=Crowd(t,4);var low=new Seat(t,"Low",84,EventDesk);Pass(t,500,[..all,low]);t.W.Activate();e.eventStart(null);Same("registration-failed.html",Sign(t,e,low),"85 at least");e.eventStop();Open(t,e,all,1);
            var (a,b,c)=(all[0],all[1],all[2]);Check(a.World.isInvul()&&a.World.isOnSoloEvent(),"held");Pass(t,20_000,all);Check(!a.World.isInvul(),"let go");Check(b.World.isAutoAttackable(a.World)&&c.World.isAutoAttackable(b.World),"all are foes");
            Forget(all);Fell(t,b,a);Fell(t,c,a);Fell(t,a,b);Check(all[3].GotEx(ServerPackets.EX_PVP_MATCH_CC_RECORD),"list");Pass(t,11_000,all);Check(all.All(s=>!s.World.isDead()),"back");
            foreach(var s in new[]{b,c}){t.W.Activate();s.Walk(new HighFiveWorld.Location(s.World.X+150,s.World.Y,s.World.Z));}
            for(int i=0;i<12;i++)Pass(t,10_000,all);Check(!a.World.isInInstance(),"who never moved is out");Check(b.World.isInInstance()&&c.World.isInInstance(),"who moved is not");
            Check(t.Until(()=>b.World.isInvul(),60_000),"over");Same(1000000L,Has(b,57),"the best of those left");Same(0L,Has(c,57),"the others");Pass(t,8000,all);Check(!b.World.isInInstance()&&!b.World.isOnSoloEvent()&&!b.World.isInvul(),"home");
        });
        Add("CtF","flags are taken, lost and captured",()=>
        {
            var t=TestWorld.With(typeof(CtF));var e=t.Script<CtF>();var all=Crowd(t,4);Pass(t,500,all);var swords=all.ToDictionary(s=>s,s=>{var w=Give(s,2);UseIt(s,w);return w;});Pass(t,500,all);Open(t,e,all,10);
            var blue=all.Where(s=>s.World.getTeam()==Team.BLUE).ToArray();var red=all.Where(s=>s.World.getTeam()==Team.RED).ToArray();Pass(t,60_000,all);var (a,b)=(blue[0],red[0]);
            HighFiveWorld.Npc Stand(int id)=>t.Npcs(id).Single();string Ask(Seat s,HighFiveWorld.Npc n){s.Packets.Clear();t.W.Activate();e.onFirstTalk(n,s.World);s.Turn();return s.Page();}
            foreach(var s in all)s.Walk(At(149500,46722,-3416));Pass(t,500,all);Ask(a,Stand(82017));Check(Said(a,M.S1_2)&&Has(a,13534)==0,"too far");Check(Ask(a,Stand(82016)).Contains("Red"),"go and get it");
            a.Walk(Stand(82017));Pass(t,500,all);Forget(all);Ask(a,Stand(82017));Same(13534,Pack(a).Worn(Doll.RHAND)?.Id??0,"the flag in the hands");Same(0,t.Npcs(82017).Count(n=>n.Present),"gone from its place");Pass(t,250,all);Check(Shows(b,"has taken the Red flag"),"everyone knows");
            UseIt(a,swords[a]);Check(Pack(a).Worn(Doll.RHAND)?.Id==13534,"the bag is locked");a.Send(ClientPackets.REQUEST_UN_EQUIP_ITEM,HighFiveQuests.Part.LR_HAND);Check(Pack(a).Worn(Doll.RHAND)?.Id==13534,"it stays");
            Check(!ItemDesk.Destroy(a.World,swords[a].Oid,1)&&Has(a,2)==1,"nothing is destroyed");Fell(t,a,b);Check(Has(a,13534)==0&&swords[a].Worn,"lost, and the sword is back");Check(Stand(82017).Present,"the flag stands again");Pass(t,11_000,all);Check(!a.World.isDead(),"back");
            a.Walk(Stand(82017));Pass(t,500,all);Ask(a,Stand(82017));a.Walk(Stand(82016));Pass(t,500,all);Forget(all);Ask(a,Stand(82016));Pass(t,250,all);Check(Has(a,13534)==0&&swords[a].Worn&&Stand(82017).Present,"captured");Check(Shows(b,"has captured the Red flag")&&Shows(b,"Blue: 1 - Red: 0"),"a point");
            b.Walk(Stand(82016));Pass(t,500,all);Ask(b,Stand(82016));Same(1L,Has(b,13531),"the blue one");Forget(all);b.Walk(At(147447,46722,-3416));Pass(t,1000,all);Check(Has(b,13531)==0&&Stand(82016).Present&&b.World.calculateDistance2D(At(147447,46722,-3416))>1000,"lost in the enemy's quarters");
            Pass(t,5000,all);Check(Shows(a,"enemy has entered your zone")&&Shows(a,"flag returned to your base"),"the blue ones hear of it");
            b.Walk(Stand(82016));Pass(t,500,all);Ask(b,Stand(82016));Same(1L,Has(b,13531),"again");b.Quit();var saved=Stored(b);Same(0L,saved.Progress!.Bag.GetValueOrDefault(13531),"nobody leaves with a flag");Check(Stand(82016).Present,"it is back");
            all=all.Where(s=>s!=b).ToArray();foreach(var s in all)s.Walk(At(149500,46722,-3416));Pass(t,500,all);red[1].Walk(Stand(82016));Pass(t,500,all);Ask(red[1],Stand(82016));Same(1L,Has(red[1],13531),"at the end");
            for(int i=0;i<118;i++)Pass(t,10_000,all);Check(t.Until(()=>a.World.isInvul(),90_000),"over");Same(0L,Has(red[1],13531),"no flag remains");Check(swords[red[1]].Worn&&!red[1].World.Locked,"armed as before");Same(100000L,Has(a,57),"paid");Pass(t,8000,all);Check(all.All(s=>!s.World.isInInstance()),"home");
        });
    }
}
