using HighFiveWorld;
using M=SystemMessageId;

/// <summary>The clan halls that are won by force.</summary>
internal static partial class WorldPortChecks
{
    /// <summary>Lets the time pass until the hall has reached a stage.</summary>
    static void Reach(TestWorld t,HallWar w,HallWar.Phase stage,params Seat[] all)
    {
        for(int i=0;i<4*24*21&&w.Stage!=stage;i++)Skip(t,w,900_000);
        Same(stage,w.Stage,"stage");foreach(var s in all){t.W.Activate();s.Turn();}
    }
    static void Skip(TestWorld t,HallWar w,long ms)=>t.Run(ms,(int)Math.Min(ms,60_000));
    /// <summary>Brings the hall to its battle through the staff's order.</summary>
    static void Muster(TestWorld t,HallWar w,params Seat[] all){t.W.Activate();if(w.Stage==HallWar.Phase.REGISTERING)w.Prepare();w.Open();Pass(t,500,all);}
    static Npc Drop(TestWorld t,Npc n,Seat by){t.W.Activate();n.reduceCurrentHp(n.getCurrentHp()+1,by.World,null);Pass(t,3000,by);return n;}
    static void HallWars()
    {
        Add("HallWar","the calendar: registration, deadline, battle, next date; a restart forgets nobody",()=>
        {
            var t=TestWorld.With(typeof(DevastatedCastle));var w=t.Script<DevastatedCastle>();var (a,oaks)=House(t,"Anna","Oaks");var (b,elms)=House(t,"Bert","Elms",3);var (c,firs)=House(t,"Cleo","Firs");
            Pass(t,500,a,b,c);var at=DateTimeOffset.FromUnixTimeMilliseconds(w.NextAt).LocalDateTime;Same(12,at.Hour,"noon");Check(w.NextAt-GameWorld.Millis>12*86400_000L&&w.NextAt-GameWorld.Millis<15*86400_000L,"in two weeks");
            a.Send(ClientPackets.REQUEST_JOIN_SIEGE,34,1,1);Check(w.checkIsAttacker(oaks),"signed up through the window");
            b.Packets.Clear();b.Send(ClientPackets.REQUEST_JOIN_SIEGE,34,1,1);Check(!w.checkIsAttacker(elms)&&Heard(b).Contains("level"),"too low");
            firs.Castle=3;c.Packets.Clear();c.Send(ClientPackets.REQUEST_JOIN_SIEGE,34,1,1);Check(!w.checkIsAttacker(firs)&&Told(c,M.A_CLAN_THAT_OWNS_A_CASTLE_CANNOT_PARTICIPATE_IN_ANOTHER_SIEGE),"lords stay out");
            a.Packets.Clear();a.Send(ClientPackets.REQUEST_JOIN_SIEGE,34,1,1);Check(Told(a,M.YOU_HAVE_ALREADY_REQUESTED_A_CASTLE_SIEGE),"once is enough");
            a.Send(ClientPackets.REQUEST_JOIN_SIEGE,34,1,0);Check(!w.checkIsAttacker(oaks),"withdrawn");a.Send(ClientPackets.REQUEST_JOIN_SIEGE,34,1,1);
            long date=w.NextAt;t=Restart(t,typeof(DevastatedCastle));w=t.Script<DevastatedCastle>();Same(date,w.NextAt,"date");Check(w.Attackers.SequenceEqual([oaks.Id]),"roster");
            Reach(t,w,HallWar.Phase.WAITING);Check(w.NextAt-GameWorld.Millis is >5400_000 and <=7200_000,"two hours before");Reach(t,w,HallWar.Phase.RUNNING);Check(GameWorld.Millis-date is >=0 and <900_001,"on the hour");
            Reach(t,w,HallWar.Phase.REGISTERING);Check(w.NextAt>date&&w.Attackers.Count==0,"next date");
        });
        Add("HallWar","nobody came: called off and planned again; the owner has to fight for its hall",()=>
        {
            var t=TestWorld.With(typeof(DevastatedCastle));var w=t.Script<DevastatedCastle>();var (a,oaks)=House(t,"Anna","Oaks");t.W.Activate();w.Prepare();Pass(t,300,a);Check(Told(a,M.THE_REGISTRATION_TERM_FOR_S1_HAS_ENDED),"announced");
            w.Open();Pass(t,300,a);Check(w.Stage==HallWar.Phase.REGISTERING&&Told(a,M.THE_SIEGE_OF_S1_HAS_BEEN_CANCELED_DUE_TO_LACK_OF_INTEREST),"called off");
            t.W.Activate();w.getHall().Give(oaks);Same(34,oaks.Hideout,"owner");w.Prepare();Check(oaks.Hideout==0&&w.checkIsAttacker(oaks),"gives it up and stands with the attackers");
        });
        Add("HallWar","Devastated Castle belongs to the clan that wounded Gustav the most",()=>
        {
            var t=TestWorld.With(typeof(DevastatedCastle));var w=t.Script<DevastatedCastle>();var (a,oaks)=House(t,"Anna","Oaks");var (b,elms)=House(t,"Bert","Elms");var (c,firs)=House(t,"Cleo","Firs");
            foreach(var s in new[]{a,b})s.Send(ClientPackets.REQUEST_JOIN_SIEGE,34,1,1);Same(0,t.Npcs(35410).Count,"no Gustav in peace");Muster(t,w,a,b,c);
            var g=t.Npc(35410);Check(t.Npcs(35408).Count>0&&t.Npcs(35409).Count>0,"his court");Check(g.isAutoAttackable(a.World),"a foe");
            foreach(var (s,part) in new[]{(a,.3),(b,.5),(c,.15)}){t.W.Activate();s.World.setInvul(true);g.reduceCurrentHp(g.getMaxHp()*part,s.World,null);t.Run(100);}
            Drop(t,g,a);Same(34,elms.Hideout,"most wounds win, strangers do not count");Check(!w.isInProgress()&&w.Attackers.Count==0&&t.Npcs(35410).Count==0,"over");
            b.Packets.Clear();Muster(t,w,a,b,c);Check(elms.Hideout==0&&w.isInProgress(),"the next battle");t.Run(3_700_000,1000);Check(!w.isInProgress()&&elms.Hideout==0,"a draw leaves the hall empty");
        });
        Add("HallWar","Fortress of Resistance needs no registration; Fortress of the Dead waits for the night",()=>
        {
            var t=TestWorld.With(typeof(FortressOfResistance),typeof(FortressOfTheDead));var w=t.Script<FortressOfResistance>();var (a,oaks)=House(t,"Anna","Oaks");
            var herald=Put(t,35382,Giran);Check(!Visit(t,a,herald).Contains("%nextSiege%")&&a.Page().Length>20,"herald tells the date");
            Muster(t,w,a);Check(w.isInProgress(),"begins without anybody");Drop(t,t.Npc(35375),a);Same(21,oaks.Hideout,"Nurka's slayer");
            t.W.Activate();w.getHall().Free();var dead=t.Script<FortressOfTheDead>();t.Until(()=>GameTimeTaskManager.getInstance().getGameTime()/60%24==0,4*3600_000L,10_000);dead.Attackers.Add(oaks.Id);dead.Prepare();
            t.Until(()=>GameTimeTaskManager.getInstance().getGameTime()/60%24==12,4*3600_000L,10_000);dead.Open();Check(!dead.isInProgress(),"not by day");
            Check(t.Until(()=>dead.isInProgress(),3*3600_000L,10_000),"by night");int hour=GameTimeTaskManager.getInstance().getGameTime()/60%24;Check(hour<6,"at "+hour);Drop(t,t.Npc(35629),a);Same(64,oaks.Hideout,"Lidia fell");
        });
        Add("HallWar","Bandit Stronghold: fee, champion, fighters; the last champion standing wins an empty hall",()=>
        {
            var t=TestWorld.With(typeof(BanditStronghold));var w=t.Script<BanditStronghold>();var (a,oaks)=House(t,"Anna","Oaks");var (b,elms)=House(t,"Bert","Elms");var x=new Seat(t,"Xena",60,Giran);Enroll(t,a,x);
            var m=Put(t,35437,Giran);Check(Visit(t,a,m).Contains("no owner"),"first page");string Say(Seat s,string words){t.W.Activate();s.Packets.Clear();var html=w.onEvent(words,m,s.World);return html==null?"":html.EndsWith(".htm")?html:"text:"+html;}
            Same("35437-03.htm",Say(x,"Register wFee"),"leaders only");Same("35437-08.htm",Say(a,"Register wFee"),"no money");Give(a,57,1_000_000);Give(b,57,1_000_000);
            Same("35437-15.htm",Say(a,"Register wFee"),"red flag");Same(800_000L,Has(a,57),"paid");Same("35437-16.htm",Say(b,"Register wFee"),"next flag");Same("35437-05.htm",Say(a,"Register wFee"),"already in");
            Same("35437-01.htm",w.onFirstTalk(m,a.World),"a known face");Same("35437-11.htm",Say(x,"RegisterMember"),"joins, no champion yet");Same("35437-17a.htm",Say(a,"Select_NPC 35430"),"champion");Same("35437-05.htm",Say(x,"RegisterMember"),"joins");
            Check(Say(a,"Select_NPC 99")==""&&Say(x,"Select_NPC 35429")=="35437-09.htm","only what is offered");
            t.W.Activate();w.Prepare();string list=Say(a,"Attackers");Check(list.Contains("Oaks")&&list.Contains("Elms")&&!list.Contains("%clan"),"the roster");
            w.Open();Pass(t,1000,a,b,x);Check(!w.isInProgress(),"five minutes to walk in");Check(DoorData.getInstance().getDoor(22170001)!.isOpen(),"outer gates");Pass(t,301_000,a,b,x);
            Check(w.isInProgress()&&!DoorData.getInstance().getDoor(22170001)!.isOpen(),"begins behind closed gates");Same("35437-02.htm",Say(b,"RegisterMember"),"too late");
            var own=t.Npc(35430);var foe=t.Npc(35428);Check(!own.isAutoAttackable(x.World)||own.Allied!.Contains(x.World.ObjectId),"its own fighters");
            Drop(t,foe,a);Check(oaks.Hideout==35&&!w.isInProgress()&&t.Npcs(35430).Count==0&&w.Attackers.Count==0,"Oaks take it");
        });
        Add("HallWar","Bandit Stronghold: two rounds against an owner, and the trophy of the trial opens the list",()=>
        {
            var t=TestWorld.With(typeof(BanditStronghold));var w=t.Script<BanditStronghold>();var (o,lords)=House(t,"Olga","Lords");var (a,oaks)=House(t,"Anna","Oaks");var (b,elms)=House(t,"Bert","Elms");
            t.W.Activate();w.getHall().Give(lords);w.Prepare();Same(35,lords.Hideout,"the owner stays");var m=Put(t,35437,Giran);
            a.Walk(m);a.Game.ConnectSigns(t.W.Signs,new(),new());string Follow(string link){a.Packets.Clear();a.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,link);return a.Page();}
            Visit(t,a,m);Follow("Script BanditStronghold CheckQuest");Check(Follow("Script").Contains("30 proofs")&&a.World.Q.getQuestState("Q00504_CompetitionForTheBanditStronghold")?.isStarted()==true,"trial taken: "+a.Page());
            t.W.Activate();Same("35437-07.htm",w.onEvent("Register wQuest",m,a.World),"no trophy");Give(a,5009);t.W.Activate();Same("35437-15.htm",w.onEvent("Register wQuest",m,a.World),"let in");Same(0L,Has(a,5009),"handed over");
            Give(b,57,200000);t.W.Activate();Same("35437-16.htm",w.onEvent("Register wFee",m,b.World),"second");w.onEvent("Select_NPC 35432",m,o.World);w.onEvent("Select_NPC 35429",m,a.World);w.onEvent("Select_NPC 35430",m,b.World);
            w.Open();Pass(t,301_000,o,a,b);Same(0,t.Npcs(35432).Count,"the owner waits");Drop(t,t.Npc(35429),b);Check(w.isInProgress()&&!w.Battling&&oaks.Hideout==0,"rest between the rounds");Same(0,t.Npcs(35430).Count,"cleared");
            Pass(t,301_000,o,a,b);Check(w.Battling,"final round");Same(1,t.Npcs(35432).Count,"owner's champion");Drop(t,t.Npc(35432),b);Check(elms.Hideout==35&&lords.Hideout==0,"a new owner");
        });
        Add("HallWar","Wild Beast Reserve takes licences in the hour before the deadline",()=>
        {
            var t=TestWorld.With(typeof(WildBeastReserve));var w=t.Script<WildBeastReserve>();var (a,oaks)=House(t,"Anna","Oaks");var (b,elms)=House(t,"Bert","Elms");var m=Put(t,35627,Giran);Give(a,8293);Give(b,8293);
            string? Say(Seat s,string words){t.W.Activate();return w.onEvent(words,m,s.World);}
            Check(!Say(a,"Register wQuest")!.EndsWith(".htm"),"too early: the date");Same(1L,Has(a,8293),"kept");
            w.Appoint(GameWorld.Millis+5400_000);Check(t.W.Clans.BeastSiegeAt==w.NextAt,"the breeders' trial knows the hour");Same("35627-16.htm",Say(a,"Register wQuest"),"in");Same(0L,Has(a,8293),"handed over");Same("35627-17.htm",Say(b,"Register wQuest"),"in");
            Pass(t,1810_000,a,b);Same(HallWar.Phase.WAITING,w.Stage,"deadline");Check(!Say(a,"RegisterMember")!.Contains("-13"),"closed");
            w.Open();Pass(t,301_000,a,b);Check(w.isInProgress(),"begins");var both=t.Npcs(35618);Same(2,both.Count,"the first champion for those who never chose");Drop(t,both.Single(n=>n.CrestClan==elms.Id),a);Same(63,oaks.Hideout,"won");
        });
        Add("HallWar","Rainbow Springs: decrees, arenas, letters, waters and the broken gourd",()=>
        {
            var t=TestWorld.With(typeof(RainbowSpringsChateau));var w=t.Script<RainbowSpringsChateau>();var (a,oaks)=House(t,"Anna","Oaks",5,5);var (b,elms)=House(t,"Bert","Elms",5,5);var (c,firs)=House(t,"Cleo","Firs",5,5);
            var m=Put(t,35604,Giran);string? Say(Seat s,string words,Npc? n=null){t.W.Activate();return w.onEvent(words,n??m,s.World);}
            Same("35604-05.htm",Say(a,"Register"),"no decree");Give(a,8034,3);Give(b,8034,5);Give(c,8034,10);foreach(var s in new[]{a,b,c})Same("35604-06.htm",Say(s,"Register"),"signed");Same(0L,Has(a,8034),"handed over");Same("35604-10.htm",Say(a,"Register"),"once");
            Same("35604-17.htm",Say(c,"Cancel"),"withdrawn");Same("35604-14.htm",Say(c,"Unregister"),"half back");Same(5L,Has(c,8034),"half");
            t=Restart(t,typeof(RainbowSpringsChateau));w=t.Script<RainbowSpringsChateau>();
            Check(w.Attackers.Count==2,"kept over a restart");
        });
        Add("HallWar","Rainbow Springs: the game itself",()=>
        {
            var t=TestWorld.With(typeof(RainbowSpringsChateau));var w=t.Script<RainbowSpringsChateau>();var (a,oaks)=House(t,"Anna","Oaks",5,5);var (b,elms)=House(t,"Bert","Elms",5,5);
            var m=Put(t,35604,Giran);foreach(var (s,n) in new[]{(a,3),(b,5)}){Give(s,8034,n);t.W.Activate();Same("35604-06.htm",w.onEvent("Register",m,s.World),"signed");}
            t.W.Activate();w.Prepare();Check(w.Accepted.SequenceEqual([elms,oaks]),"the most decrees first");var host=Put(t,35603,Giran);
            var crew=Enumerable.Range(0,4).Select(i=>new Seat(t,"Crew"+i,60,Giran)).ToArray();foreach(var s in crew)Enroll(t,a,s);t.W.Activate();Same("35603-03.htm",w.onEvent("GoToArena",host,a.World),"needs a party");
            Band(0,[a,..crew]);t.W.Activate();Same(null,w.onEvent("GoToArena",host,a.World),"off they go");Pass(t,1000,[a,..crew]);Check(crew.All(s=>s.World.calculateDistance2D(At(153141,-125335,-2214))<400),"their arena");
            t.W.Activate();w.Open();Pass(t,11_000,a,b);Same(2,w.Gourds.Count,"a gourd each");Check(w.Word!=null,"a word");Same(20,t.Npcs(35595).Count,"boxes");
            var yeti=t.Npc(35597);t.W.Activate();Same("35596-01.htm",w.onFirstTalk(yeti,a.World),"their host");Same("35596-06.htm",w.onFirstTalk(yeti,b.World),"not theirs");Check(w.onEvent("seeItem",yeti,a.World)!.Contains(w.Word!),"the word");
            Same("35596-02.htm",w.onEvent("getItem",yeti,a.World),"no letters");foreach(char l in w.Word!)Give(a,RainbowSpringsChateau.Letter(l));t.W.Activate();Same("35596-04.htm",w.onEvent("getItem",yeti,a.World),"a water");
            Same(0L,w.Word!.Sum(l=>Has(a,RainbowSpringsChateau.Letter(l))),"letters used");Same(1L,new[]{8030,8031,8032,8033}.Sum(i=>Has(a,i)),"one water");
            a.Walk(At(yeti.X+20,yeti.Y,yeti.Z));var gourd=w.Gourds[1]!;double hp=gourd.getCurrentHp();void Pour(int skill){t.W.Activate();a.World.setTarget(yeti);w.onSkillSee(yeti,a.World,SkillData.getInstance().getSkill(skill,1)!,[yeti],false);}
            Pour(2240);Same(hp-1000,gourd.getCurrentHp(),"nectar wears it down");var box=t.Npcs(35595)[0];Drop(t,box,a);Same(19,t.Npcs(35595).Count(n=>!n.isDead()),"opened");Check(t.W.Objects.Values.OfType<DroppedItem>().Any(d=>d.getId() is >=8035 and <=8055),"a letter");
            t.W.Activate();gourd.setCurrentHp(900);Pour(2240);Pass(t,500,a,b);Check(oaks.Hideout==62&&!w.isInProgress()&&w.Stage==HallWar.Phase.REGISTERING,"won");Same(0,t.Npcs(35595).Count(n=>!n.isDead()),"cleaned");
            Pass(t,125_000,[a,..crew]);Check(crew.All(s=>s.World.calculateDistance2D(At(153141,-125335,-2214))>5000),"sent home");
        });
        Add("HallWar","headquarters on the battlefield, return to it, and the staff's orders",()=>
        {
            var t=TestWorld.With(typeof(DevastatedCastle));var w=t.Script<DevastatedCastle>();var (a,oaks)=House(t,"Anna","Oaks");var gm=Staff(t,"Gina");
            Order(gm,"chsiege_startSiege 34");Pass(t,300,a,gm);Check(!w.isInProgress()&&Told(a,M.THE_SIEGE_OF_S1_HAS_BEEN_CANCELED_DUE_TO_LACK_OF_INTEREST),"nobody to fight");
            a.Send(ClientPackets.REQUEST_JOIN_SIEGE,34,1,1);Order(gm,"chsiege_startSiege 34");Pass(t,300,a,gm);Check(w.isInProgress(),"staff start it");
            var camp=Spot(ZoneId.HQ,ZoneManager.getInstance().Residence("SiegeZone",34));a.Walk(camp);a.World.setInvul(true);Pass(t,500,a);t.W.Activate();Camps.Around(a.World)!.Camps.Pitch(oaks,a.World,false);Same(1,t.Npcs(35062).Count,"flag");
            a.World.setInvul(false);a.World.doDie(null);a.Turn();a.Send(ClientPackets.REQUEST_RESTART_POINT,4);Pass(t,500,a);Check(!a.Game.Dead&&a.World.calculateDistance2D(camp)<300,"returns there");
            Order(gm,"chsiege_endsSiege 34");Pass(t,500,a,gm);Check(!w.isInProgress()&&t.Npcs(35062).Count==0,"staff end it");
        });
    }
}
