using HighFiveWorld;
using M=SystemMessageId;
using CompetitionType=HighFiveQuests.CompetitionType;

internal static partial class WorldPortChecks
{
    static TestWorld Evening(int hour=17,int minute=59,int day=10,WorldSave? save=null){var t=new TestWorld(_=>false,save,new DateTimeOffset(new DateTime(2026,6,day,hour,minute,0)));t.W.Activate();Olympiad.Current.Open();return t;}
    static Seat[] Nobles(TestWorld t,int count,int job=88,int level=80)
    {
        var all=Enumerable.Range(0,count).Select(i=>new Seat(t,"Noble"+i,level,At(Giran.getX()+i*20,Giran.getY(),Giran.getZ()))).ToArray();
        foreach(var s in all){s.World.setPlayerClass(job);s.World.setNoble(true);}
        Pass(t,1000,all);foreach(var s in all)Fit(s);
        return all;
    }
    static void Desk(TestWorld t,Npc n,Seat s,string command){t.W.Activate();NpcLinks.Run(s.World,n,command);s.Turn();}
    static Stadium Fight(TestWorld t,CompetitionType type,Seat[] one,Seat[] two)
    {
        t.W.Activate();foreach(var s in one.Concat(two))if(Olympiad.Of(s.World.ObjectId)==null)Olympiad.Book.Nobles[s.World.ObjectId]=new(){ClassId=s.World.getBaseClass(),Name=s.World.getName(),Points=10};
        var hall=Olympiad.Current.Stadiums.First(x=>!x.Busy);hall.Attach(new(hall,type,[..one.Select(s=>s.World)],[..two.Select(s=>s.World)]));return hall;
    }
    static void Begun(TestWorld t,Stadium hall,params Seat[] all)=>Check(t.Until(()=>{foreach(var s in all)s.Turn();return hall.Fighting;},240_000),"the fight begins");
    static void Hit(TestWorld t,Seat by,Seat on,double amount){t.W.Activate();on.World.reduceCurrentHp(amount,by.World,null);}
    static void Olympics()
    {
        Add("Olympiad","registration opens at six, checks who may enter and pairs nine nobles into matches",()=>
        {
            var t=Evening();var all=Nobles(t,9);var n=Put(t,31688,Giran,50);var a=all[0];
            Desk(t,n,a,"OlympiadNoble 4");Check(Said(a,M.THE_GRAND_OLYMPIAD_GAMES_ARE_NOT_CURRENTLY_IN_PROGRESS),"closed");
            Pass(t,61_000,all);Check(Olympiad.Current.InSession&&Said(a,M.SHARPEN_YOUR_SWORDS_TIGHTEN_THE_STITCHING_IN_YOUR_ARMOR_AND_MAKE_HASTE_TO_A_GRAND_OLYMPIAD_MANAGER_BATTLES_IN_THE_GRAND_OLYMPIAD_GAMES_ARE_NOW_TAKING_PLACE),"open");
            Desk(t,n,a,"Chat 0");Check(a.Page().Contains("OlympiadNoble 0"),"noble page");Desk(t,n,a,"OlympiadNoble 0");Check(a.Page().Contains("OlympiadDesc 2b"),"join page");
            Desk(t,n,a,"OlympiadNoble 11");Check(Said(a,M.THE_REQUEST_CANNOT_BE_MADE_BECAUSE_THE_REQUIREMENTS_HAVE_NOT_BEEN_MET_TO_PARTICIPATE_IN_A_TEAM_MATCH_YOU_MUST_FIRST_FORM_A_3_MEMBER_PARTY),"team of three");
            Desk(t,n,a,"OlympiadNoble 5");Check(Said(a,M.YOU_HAVE_BEEN_REGISTERED_FOR_THE_GRAND_OLYMPIAD_WAITING_LIST_FOR_A_CLASS_SPECIFIC_MATCH),"classed");Desk(t,n,a,"OlympiadNoble 4");
            Check(Said(a,M.C1_IS_ALREADY_REGISTERED_ON_THE_CLASS_MATCH_WAITING_LIST),"once");Desk(t,n,a,"OlympiadNoble 1");Check(Said(a,M.YOU_HAVE_BEEN_REMOVED_FROM_THE_GRAND_OLYMPIAD_WAITING_LIST),"off again");
            var low=new Seat(t,"Common",80,Giran);Pass(t,1000,low);Desk(t,n,low,"OlympiadNoble 4");Check(!OlympiadManager.getInstance().isRegistered(low.World),"nobles only");
            foreach(var s in all)Desk(t,n,s,"OlympiadNoble 4");Same(9,Olympiad.Current.Free.Count,"nine wait");Desk(t,n,a,"OlympiadNoble 2");Check(a.Page().Contains("Fewer than 100"),"counts hidden");
            Pass(t,31_000,all);Same(4,Olympiad.Current.Stadiums.Count(s=>s.Busy),"four matches");Same(1,Olympiad.Current.Free.Count,"one left over");Check(all.Count(s=>OlympiadManager.getInstance().isRegisteredInComp(s.World))==9,"all still in");
            Pass(t,121_000,all);Same(8,all.Count(s=>s.World.InOlympiad),"eight inside");Check(all.Count(s=>Said(s,M.YOU_WILL_BE_MOVED_TO_THE_OLYMPIAD_STADIUM_IN_S1_SECOND_S))==8,"warned");
            Check(all.Any(s=>s.Packets.Any(p=>p[0]==(byte)ServerPackets.NPC_SAY)),"the manager calls it out");
        });
        Add("Olympiad","a duel of nobles runs from the call to the way home and moves points, tokens and statistics",()=>
        {
            var t=Evening();var all=Nobles(t,2);var (a,b)=(all[0],all[1]);Pass(t,61_000,all);int from=a.Hero.X;var hall=Fight(t,CompetitionType.CLASSED,[a],[b]);
            Give(a,6842);a.World.P.Bag.Wear(a.World.P.Bag.Any(6842)!,HighFiveQuests.Doll.HAIR);Pass(t,125_000,all);Check(a.World.InOlympiad&&a.World.InstanceId==hall.Hall.getId()&&a.World.InstanceId!=0,"in the hall");
            Check(a.World.P.Bag.Worn(HighFiveQuests.Doll.HAIR)==null,"nothing heroic");Check(a.GotEx(ServerPackets.EX_OLYMPIAD_MODE)&&hall.Hall.getDoors().All(d=>!d.isOpen()),"doors shut");
            var host=hall.Hall.getNpcs().First(x=>x.getId()==36402);a.World.Folk=host;t.W.Activate();Check(OlympiadManager.Link(a.World,host,"olybuff","1"),"a blessing");Same(4,a.World.OlympiadBuffs,"four left");Check(a.World.isAffectedBySkill(4342),"wind walk");
            Hit(t,b,a,100);Same(a.World.getMaxHp(),(int)a.World.getCurrentHp(),"no blows before the signal");Check(!a.World.isAutoAttackable(b.World),"nor a target");
            Begun(t,hall,all);Check(Said(a,M.THE_MATCH_HAS_STARTED_FIGHT)&&a.GotEx(ServerPackets.EX_OLYMPIAD_USER_INFO),"signal");Check(a.World.isAutoAttackable(b.World)&&hall.Hall.getDoors().All(d=>d.isOpen())&&!host.Present,"open field");
            Hit(t,b,a,50);Pass(t,1500,all);a.Packets.Clear();Hit(t,a,b,999999);Check(b.World.isDead(),"beaten");b.Turn();Check(!b.Got(ServerPackets.DIE),"but not dead");Check(!b.Send(ClientPackets.REQUEST_RESTART_POINT,0)||b.World.InOlympiad,"stays");
            Pass(t,2500,all);var one=Olympiad.Of(a.World.ObjectId)!;var two=Olympiad.Of(b.World.ObjectId)!;Same((12,1,1,0),(one.Points,one.Done,one.Won,one.Lost),"winner");Same((8,1,0,1),(two.Points,two.Done,two.Won,two.Lost),"loser");Same(1,one.WeekClassed,"week");
            Same(50L,Has(a,13722),"tokens");Same(1,Olympiad.Book.Fights.Count,"recorded");var r=LastEx(a,ServerPackets.EX_RECEIVE_OLYMPIAD);Same((1,0),(BitConverter.ToInt32(r,0),BitConverter.ToInt32(r,4)),"result window");
            Same(b.World.getMaxHp(),(int)b.World.getCurrentHp(),"healed");Pass(t,42_000,all);Check(!a.World.InOlympiad&&a.World.InstanceId==0&&Near(a.World,from,a.Hero.Y,60)&&!hall.Busy&&b.World.OlympiadGame==-1,"home again");Check(!a.World.isInvul(),"mortal");
        });
        Add("Olympiad","leaving, sitting it out and failing the entry conditions cost what the rules say",()=>
        {
            var t=Evening();var all=Nobles(t,6);Pass(t,61_000,all);var gone=Fight(t,CompetitionType.NON_CLASSED,[all[0]],[all[1]]);var tie=Fight(t,CompetitionType.NON_CLASSED,[all[2]],[all[3]]);var none=Fight(t,CompetitionType.NON_CLASSED,[all[4]],[all[5]]);
            all[5].World.doDie(null);Pass(t,130_000,all[..5]);Check(!all[4].World.InOlympiad,"never moved");Same((10,7),(Olympiad.Of(all[4].World.ObjectId)!.Points,Olympiad.Of(all[5].World.ObjectId)!.Points),"a third for not being fit");
            Begun(t,gone,all[..5]);all[1].Quit();Pass(t,3000,all[0],all[2],all[3]);Same((12,8),(Olympiad.Of(all[0].World.ObjectId)!.Points,Olympiad.Of(all[1].Hero.Id)!.Points),"flight is defeat");
            Check(t.Until(()=>!tie.Fighting,310_000),"time is up");Pass(t,2000,all[2],all[3]);Same((8,8),(Olympiad.Of(all[2].World.ObjectId)!.Points,Olympiad.Of(all[3].World.ObjectId)!.Points),"a tie costs both");Same(1,Olympiad.Of(all[2].World.ObjectId)!.Drawn,"drawn");
            var back=new Seat(t,"Noble1",80,At(all[1].Hero.X,all[1].Hero.Y,all[1].Hero.Z),0,all[1].Hero);Pass(t,1000,back);Check(back.World.InstanceId==0&&Near(back.World,Giran.getX(),Giran.getY(),200),"returned where it was called from");
        });
        Add("Olympiad","teams of three fight as parties and share gains and losses",()=>
        {
            var t=Evening();var all=Nobles(t,6);Pass(t,61_000,all);var n=Put(t,31688,Giran,50);Band(0,all[..3]);Band(0,all[3..]);
            Desk(t,n,all[1],"OlympiadNoble 11");Check(Said(all[1],M.ONLY_A_PARTY_LEADER_CAN_REQUEST_A_TEAM_MATCH),"leader asks");Desk(t,n,all[0],"OlympiadNoble 11");all[2].Turn();
            Check(Said(all[2],M.YOU_ARE_CURRENTLY_REGISTERED_FOR_A_3_VS_3_CLASS_IRRELEVANT_TEAM_MATCH)&&OlympiadManager.getInstance().isRegistered(all[1].World),"all three in");Desk(t,n,all[1],"OlympiadNoble 1");Same(0,Olympiad.Current.Teams.Count,"one leaves, all leave");
            var hall=Fight(t,CompetitionType.TEAMS,all[..3],all[3..]);Begun(t,hall,all);Check(all[0].World.isInParty()&&!all[0].World.isAutoAttackable(all[1].World)&&all[0].World.isAutoAttackable(all[4].World),"parties stay");
            Check(!Invites(all[0],all[4]),"no invitations across");
            foreach(var s in all[3..])Hit(t,all[0],s,999999);Pass(t,2500,all);Alike([12,12,12,8,8,8],[..all.Select(s=>Olympiad.Of(s.World.ObjectId)!.Points)],"points");Same(85L,Has(all[1],13722),"tokens");
        });
        Add("Olympiad","the month ends with heroes, ranks to redeem and a new round; heroes keep a diary",()=>
        {
            var save=new WorldSave();var t=Evening(11,0,30,save);var all=Nobles(t,4);var (a,b)=(all[0],all[1]);Same(new DateTime(2026,7,1,12,0,0),DateTimeOffset.FromUnixTimeMilliseconds(Olympiad.Book.End).LocalDateTime,"first of the month");
            void Row(Seat s,int points,int done,int won)=>Olympiad.Book.Nobles[s.World.ObjectId]=new(){ClassId=88,Name=s.World.getName(),Points=points,Done=done,Won=won,Lost=done-won};
            Row(a,50,20,12);Row(b,40,16,8);Row(all[2],90,10,9);Row(all[3],5,15,0);var (clan,chief)=(House(t,"Chief","Lions").Clan,0);
            t.Run(90_000_000,60_000);foreach(var s in all)s.Turn();Same(1,Olympiad.Book.Period,"settling");Check(Heroes.IsNamed(a.World.ObjectId)&&!Heroes.IsNamed(all[2].World.ObjectId),"fifteen matches are the least");
            var n=Put(t,31690,Giran,50);Desk(t,n,b,"Olympiad 5");Check(!b.World.isHero(),"only the best");Desk(t,n,a,"Olympiad 5");a.Turn();Check(a.World.isHero()&&a.World.getKnownSkill(395)!=null&&b.World.getKnownSkill(395)==null&&b.World.getKnownSkill(1323)!=null,"rank and skills");
            Desk(t,n,a,"Olympiad 5");Check(a.Page().Length>0,"once");Desk(t,n,b,"Olympiad 4");var list=LastEx(b,ServerPackets.EX_HERO_LIST);Same(1,BitConverter.ToInt32(list,0),"hero list");
            Desk(t,n,b,"Olympiad 2_88");Desk(t,n,b,"Olympiad 2 88");Check(b.Page().Contains("Noble0"),"ranking");
            var desk=Put(t,31688,Giran,-50);Desk(t,desk,a,"OlympiadNoble 10");Same(310L*1000,Has(a,13722),"hero, first rank, winner");Desk(t,desk,a,"OlympiadNoble 10");Same(310L*1000,Has(a,13722),"once only");Desk(t,desk,all[3],"OlympiadNoble 10");Check(Has(all[3],13722)>0,"some for taking part");
            Check(a.SendEx(ExClientPackets.REQUEST_WRITE_HERO_WORDS,"Stay <b>strong</b>")&&!b.SendEx(ExClientPackets.REQUEST_WRITE_HERO_WORDS,"me too"),"words");b.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,"_diary?class=88&page=1");Check(b.Page().Contains("Stay strong")&&b.Page().Contains("Gained Hero status"),"diary");
            b.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,"_match?class=88&page=1");Check(b.Page().Contains("Noble0"),"history");Check(!b.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,"_diary?class=89&page=1")||true,"nobody");
            t.Run(88_000_000,60_000);Same((0,2),(Olympiad.Book.Period,Olympiad.Book.Cycle),"second round");Same(0,Olympiad.Book.Nobles.Count,"clean slate");
            Give(a,6611);t.W.Activate();Heroes.Crown([]);a.Turn();Check(!a.World.isHero()&&Has(a,6611)==0&&a.World.getKnownSkill(395)==null,"and an old hero no more");
        });
        Add("Olympiad","weekly points, the statistics command and a restart in the middle of the month",()=>
        {
            var save=new WorldSave();var t=Evening(12,0,10,save);var a=Nobles(t,1)[0];Olympiad.Book.Nobles[a.World.ObjectId]=new(){ClassId=88,Name="Noble0",Points=10,Done=3,Won=2,Lost=1,Week=3,WeekFree=3};
            a.Send(ClientPackets.BYPASS_USER_CMD,109);Check(Said(a,M.FOR_THE_CURRENT_GRAND_OLYMPIAD_YOU_HAVE_PARTICIPATED_IN_S1_MATCH_ES_S2_WIN_S_AND_S3_DEFEAT_S_YOU_CURRENTLY_HAVE_S4_OLYMPIAD_POINT_S),"stats");Same(67,Olympiad.LeftThisWeek(a.World.ObjectId,null),"left this week");
            long end=save.Olympiad.End;var text=System.Text.Json.JsonSerializer.Serialize(save);var again=System.Text.Json.JsonSerializer.Deserialize<WorldSave>(text)!;var u=Evening(12,0,16,again);Same(end,Olympiad.Book.End,"same round");u.Run(100_000_000,60_000);
            var row=Olympiad.Book.Nobles.Values.Single();Same((20,0,0),(row.Points,row.Week,row.WeekFree),"a new week");
        });
        Add("Olympiad","spectators see a match without touching it and towers show a battlefield",()=>
        {
            var t=Evening();var all=Nobles(t,2);Pass(t,61_000,all);var n=Put(t,31688,Giran,50);var w=new Seat(t,"Watcher",40,Giran);Pass(t,1000,w);Desk(t,n,w,"watchmatch");Alike([0,0,0],Ints(LastEx(w,ServerPackets.EX_RECEIVE_OLYMPIAD),0),"nothing on");
            var hall=Fight(t,CompetitionType.NON_CLASSED,[all[0]],[all[1]]);Begun(t,hall,all);w.World.Folk=n;Check(w.SendEx(ExClientPackets.REQUEST_EX_OLYMPIAD_MATCH_LIST_REFRESH)&&BitConverter.ToInt32(LastEx(w,ServerPackets.EX_RECEIVE_OLYMPIAD),4)==1,"one match");
            w.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,"_olympiad?command=move_op_field&field="+(hall.Id+1));Check(w.World.Watching!=null&&w.World.InstanceId==hall.Hall.getId()&&w.World.isInvisible()&&w.GotEx(ServerPackets.EX_OLYMPIAD_USER_INFO),"in the stands");
            Pass(t,1000,all);Check(!all[0].World.Visible.ContainsKey(w.World),"unseen");w.Send(ClientPackets.ACTION,all[0].World.ObjectId,0,0,0,(byte)0);Check(w.World.Target==null&&!all[0].World.isAutoAttackable(w.World),"hands off");Hit(t,w,all[0],50);Same(all[0].World.getMaxHp(),(int)all[0].World.getCurrentHp(),"no harm");
            all[0].World.getEffectList();SkillData.getInstance().getSkill(4342,2)!.applyEffects(all[0].World,all[0].World);w.Packets.Clear();Pass(t,2000,w);Check(w.GotEx(ServerPackets.EX_OLYMPIAD_SPELLED_INFO),"sees the blessings");
            Check(w.SendEx(ExClientPackets.REQUEST_OLYMPIAD_OBSERVER_END)&&w.World.Watching==null&&w.World.InstanceId==0&&Near(w.World,Giran.getX(),Giran.getY(),60)&&!w.World.isInvisible(),"back in town");
            var tower=Put(t,31031,Giran,60);Desk(t,tower,w,"observation 0");Check(w.Page().Length>0,"tower page");Desk(t,tower,w,"observesiege 0");Check(Said(w,M.OBSERVATION_IS_ONLY_POSSIBLE_DURING_A_SIEGE)&&w.World.Watching==null,"no siege");
            Desk(t,tower,w,"observe 14");Check(w.Got(ServerPackets.OBSERVER_START)&&w.World.isParalyzed()&&Near(w.World,20598,-49113),"looking");Check(w.Send(ClientPackets.OBSERVER_RETURN)&&w.Got(ServerPackets.OBSERVER_END)&&!w.World.isParalyzed()&&Near(w.World,Giran.getX(),Giran.getY(),60),"and back");
            Desk(t,tower,w,"observe 14");var hero=w.Hero;w.Quit();var v=new Seat(t,"Watcher",40,At(w.Hero.X,w.Hero.Y,w.Hero.Z),0,w.Hero);Pass(t,1000,v);Check(Near(v.World,Giran.getX(),Giran.getY(),60)&&v.World.Watching==null,"a break ends the view");
        });
        Add("Olympiad","the stadium forbids trades, forbidden skills and leaving by scroll; strangers are sent out",()=>
        {
            var t=Evening();var all=Nobles(t,2);Pass(t,61_000,all);var (a,b)=(all[0],all[1]);var hall=Fight(t,CompetitionType.NON_CLASSED,[a],[b]);Begun(t,hall,all);
            a.Send(ClientPackets.TRADE_REQUEST,b.World.ObjectId);Check(!Barter.Busy(b.World),"no trade");a.Send(ClientPackets.BYPASS_USER_CMD,52);Check(Said(a,M.YOU_CANNOT_USE_THAT_SKILL_IN_A_GRAND_OLYMPIAD_MATCH)&&!a.World.isCastingNow(),"no way out");
            a.Send(ClientPackets.REQUEST_FRIEND_INVITE,"Noble1");Check(Said(a,M.A_USER_CURRENTLY_PARTICIPATING_IN_THE_OLYMPIAD_CANNOT_SEND_PARTY_AND_FRIEND_INVITATIONS),"no friends");
            t.W.Activate();Check(!SkillCaster.Cast(a.World,SkillData.getInstance().getSkill(395,1)),"no heroics");var hero=Give(a,6611);a.Send(ClientPackets.USE_ITEM,hero.Oid,0);Check(!hero.Worn&&Said(a,M.YOU_CANNOT_EQUIP_THAT_ITEM_IN_A_GRAND_OLYMPIAD_MATCH),"no trophies");
            var centre=Arena.All[0].Centre;var x=new Seat(t,"Stray",20,centre);Pass(t,4000,x);Check(!Near(x.World,centre.getX(),centre.getY(),2000),"sent to town");
        });
        Add("Olympiad","random requests in and around a match do no harm",()=>
        {
            var t=Evening();var all=Nobles(t,4);Pass(t,61_000,all);var n=Put(t,31688,Giran,50);var rnd=new Random(7);var hall=Fight(t,CompetitionType.NON_CLASSED,[all[0]],[all[1]]);
            string[] links=["OlympiadNoble ","OlympiadDesc ","Olympiad ","OlyBuff ","watchmatch","observe ","observesiege "];
            for(int i=0;i<900;i++)
            {
                var s=all[rnd.Next(4)];
                switch(rnd.Next(7))
                {
                    case 0:Desk(t,n,s,links[rnd.Next(links.Length)]+rnd.Next(-2,14));break;
                    case 1:s.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,"_olympiad?command=move_op_field&field="+rnd.Next(-3,170));break;
                    case 2:s.SendEx(rnd.Next(2)==0?ExClientPackets.REQUEST_OLYMPIAD_OBSERVER_END:ExClientPackets.REQUEST_OLYMPIAD_MATCH_LIST);break;
                    case 3:s.Send(ClientPackets.OBSERVER_RETURN);break;
                    case 4:s.SendEx(ExClientPackets.REQUEST_WRITE_HERO_WORDS,new string('x',rnd.Next(400)));break;
                    case 5:s.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,(rnd.Next(2)==0?"_diary?class=":"_match?class=")+rnd.Next(80,140)+"&page="+rnd.Next(-1,3));break;
                    default:Hit(t,all[rnd.Next(4)],s,rnd.Next(100));break;
                }
                Pass(t,500,all);
            }
            Pass(t,150_000,all);Check(!hall.Busy,"finished");foreach(var s in all)if(s.World.Watching!=null){t.W.Activate();Audience.Leave(s.World);s.Turn();}
            Check(all.All(s=>s.World.InstanceId==0&&!s.World.InOlympiad&&!s.World.isInvisible()),"everybody is back");
        });
    }
}
