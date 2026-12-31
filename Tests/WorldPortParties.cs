using HighFiveWorld;

internal static partial class WorldPortChecks
{
    /// <summary>Open country no zone covers.</summary>
    static readonly Location Steppe=At(-60000,160000,-3000);
    static HighFiveQuests.Party Band(int loot,params Seat[] all)
    {
        var party=new HighFiveQuests.Party(all[0].World.Q,loot);
        foreach(var s in all.Skip(1))party.Members.Add(s.World.Q);
        foreach(var s in all)s.World.Q.Group=party;
        return party;
    }
    static void Alike(int[] expected,int[] actual,string what)=>Check(expected.SequenceEqual(actual),$"{what}: expected {string.Join(',',expected)}, got {string.Join(',',actual)}");
    static Seat[] Crowd(TestWorld t,int level,Location at,params string[] names){var all=names.Select((n,i)=>new Seat(t,n,level,At(at.getX()+i*20,at.getY(),at.getZ()))).ToArray();Pass(t,1000,all);foreach(var s in all)Fit(s);return all;}
    static void Fit(Seat s){s.World.setCurrentHp(99999);s.World.setCurrentMp(99999);}
    static bool Room(Seat s,int id,int seats,int least,int most,int loot,string title)=>s.Send(ClientPackets.REQUEST_PARTY_MATCH_LIST,id,seats,least,most,loot,title);
    static string TextAt(byte[] p,int at)=>System.Text.Encoding.Unicode.GetString(p,at,p.Length-at).Split('\0')[0];
    static Seat[] Duelists(TestWorld t,int level=40){var s=Two(t,level,0,Steppe);s[1].Walk(At(Steppe.getX()+100,Steppe.getY(),Steppe.getZ()));Fit(s[0]);Fit(s[1]);return s;}
    static void Agree(TestWorld t,Seat a,Seat b,bool teams=false)
    {
        a.SendEx(ExClientPackets.REQUEST_DUEL_START,b.World.getName(),teams?1:0);b.SendEx(ExClientPackets.REQUEST_DUAL_ANSWER_START,teams?1:0,0,1);
    }
    static void Parties()
    {
        Add("Rooms","a room is posted, found, filled and passed on when its owner leaves",()=>
        {
            var t=TestWorld.With();var all=Crowd(t,40,Giran,"Anna","Bert","Cara","Dora");var (a,b,c,d)=(all[0],all[1],all[2],all[3]);
            a.Packets.Clear();Room(a,0,3,20,50,1,"Cruma tonight");Check(Said(a,SystemMessageId.YOU_HAVE_CREATED_A_PARTY_ROOM),"made");
            var room=PartyRooms.Of(a.World)!;Same(6,MapRegionData.getInstance().getMapRegion(a.World.X,a.World.Y)!.Board,"Giran on the board");
            Alike([room.Id,3,20,50,1,6],Ints(Last(a,ServerPackets.PARTY_ROOM_INFO)[..25],1),"details");Same("Cruma tonight",TextAt(Last(a,ServerPackets.PARTY_ROOM_INFO),25),"title");
            b.Send(ClientPackets.REQUEST_PARTY_MATCH_CONFIG,0,0,0);var list=Last(b,ServerPackets.LIST_PARTY_WAITING);Alike([1,1,room.Id],Ints(list[..13],1),"one on the list");
            b.Send(ClientPackets.REQUEST_PARTY_MATCH_CONFIG,0,3,1);Alike([0,0],Ints(Last(b,ServerPackets.LIST_PARTY_WAITING),1),"none elsewhere");
            a.SendEx(ExClientPackets.REQUEST_LIST_PARTY_MATCHING_WAITING_ROOM,0,1,80,1);var seek=LastEx(a,ServerPackets.EX_LIST_PARTY_MATCHING_WAITING_ROOM);Alike([1,1],Ints(seek[..8],0),"one looks for company");Same("Bert",TextAt(seek,8),"it is Bert");
            b.Send(ClientPackets.REQUEST_PARTY_MATCH_DETAIL,room.Id);Check(room.Members.Contains(b.World)&&b.GotEx(ServerPackets.EX_PARTY_ROOM_MEMBER),"in");Check(a.GotEx(ServerPackets.EX_MANAGE_PARTY_ROOM_MEMBER)&&Said(a,SystemMessageId.C1_HAS_ENTERED_THE_PARTY_ROOM),"seen");
            a.SendEx(ExClientPackets.REQUEST_ASK_JOIN_PARTY_ROOM,"Cara");Check(c.GotEx(ServerPackets.EX_ASK_JOIN_PARTY_ROOM),"asked");c.SendEx(ExClientPackets.ANSWER_JOIN_PARTY_ROOM,1);Same(3,room.Members.Count,"three");
            d.Packets.Clear();d.Send(ClientPackets.REQUEST_PARTY_MATCH_DETAIL,room.Id);Check(Said(d,SystemMessageId.YOU_DO_NOT_MEET_THE_REQUIREMENTS_TO_ENTER_THAT_PARTY_ROOM)&&PartyRooms.Of(d.World)==null,"full");
            Room(b,room.Id,8,1,80,0,"mine");Same(3,room.Seats,"only the owner changes it");b.Packets.Clear();Room(a,room.Id,5,30,60,3,"Later");b.Turn();Check(room is {Seats:5,Least:30,Loot:3,Title:"Later"}&&Said(b,SystemMessageId.THE_PARTY_ROOM_S_INFORMATION_HAS_BEEN_REVISED),"changed");
            Room(a,room.Id,99,30,60,3,"Later");Room(a,room.Id,2,30,60,3,"Later");Same(5,room.Seats,"sizes that make no sense");
            b.SendEx(ExClientPackets.REQUEST_OUST_FROM_PARTY_ROOM,c.World.ObjectId);Same(3,room.Members.Count,"guests throw nobody out");a.SendEx(ExClientPackets.REQUEST_OUST_FROM_PARTY_ROOM,c.World.ObjectId);
            c.Turn();Check(Said(c,SystemMessageId.YOU_HAVE_BEEN_OUSTED_FROM_THE_PARTY_ROOM)&&c.GotEx(ServerPackets.EX_CLOSE_PARTY_ROOM)&&PartyRooms.Of(c.World)==null,"ousted");
            b.Packets.Clear();a.SendEx(ExClientPackets.REQUEST_WITHDRAW_PARTY_ROOM,room.Id);b.Turn();Check(room.Owner==b.World&&Said(b,SystemMessageId.THE_LEADER_OF_THE_PARTY_ROOM_HAS_CHANGED),"passed on");
            a.SendEx(ExClientPackets.REQUEST_DISMISS_PARTY_ROOM,room.Id);Check(PartyRooms.Of(b.World)==room,"no longer the owner");b.Quit();a.Send(ClientPackets.REQUEST_PARTY_MATCH_CONFIG,0,0,1);Alike([0,0],Ints(Last(a,ServerPackets.LIST_PARTY_WAITING),1),"gone with its last guest");
        });
        Add("Rooms","a leader brings the party along and members cannot browse",()=>
        {
            var t=TestWorld.With();var all=Crowd(t,40,Giran,"Anna","Bert","Cara");var (a,b,c)=(all[0],all[1],all[2]);Band(0,a,b);
            b.Packets.Clear();b.Send(ClientPackets.REQUEST_PARTY_MATCH_CONFIG,0,0,1);Check(Said(b,SystemMessageId.THE_LIST_OF_PARTY_ROOMS_CAN_ONLY_BE_VIEWED_BY_A_PERSON_WHO_IS_NOT_PART_OF_A_PARTY),"not for members");
            Room(b,0,5,1,80,0,"x");Check(PartyRooms.Of(b.World)==null,"members make none");Room(a,0,5,1,80,0,"Us");var room=PartyRooms.Of(a.World)!;Same(2,room.Members.Count,"both");
            a.Packets.Clear();a.SendEx(ExClientPackets.REQUEST_OUST_FROM_PARTY_ROOM,b.World.ObjectId);Check(Said(a,SystemMessageId.YOU_CANNOT_DISMISS_A_PARTY_MEMBER_BY_FORCE)&&room.Members.Count==2,"party stays");
            b.SendEx(ExClientPackets.REQUEST_WITHDRAW_PARTY_ROOM,room.Id);Same(2,room.Members.Count,"nor leaves alone");c.Send(ClientPackets.REQUEST_PARTY_MATCH_DETAIL,room.Id);a.SendEx(ExClientPackets.REQUEST_DISMISS_PARTY_ROOM,room.Id);
            c.Turn();Check(Said(c,SystemMessageId.THE_PARTY_ROOM_HAS_BEEN_DISBANDED)&&PartyRooms.Of(c.World)==null&&PartyRooms.Of(b.World)==null,"disbanded");
        });
        Add("Loot","money is split to the last coin among those near, things go round by turns",()=>
        {
            var t=TestWorld.With();var all=Crowd(t,40,Meadow,"Anna","Bert","Cara","Dora");var (a,b,c,d)=(all[0],all[1],all[2],all[3]);var party=Band(3,all);d.Walk(At(Meadow.getX()+9000,Meadow.getY(),Meadow.getZ()));
            long Money(Seat s)=>s.World.getAdena();var had=all.Select(Money).ToArray();t.W.Activate();Check(PartyLoot.Share(a.World,57,1000,null,a.World),"shared");
            var got=all.Select((s,i)=>Money(s)-had[i]).ToArray();Same(1000L,got.Sum(),"nothing lost");Same(0L,got[3],"too far away");Check(got.Take(3).All(g=>g is 333 or 334),"equal parts");
            for(int i=0;i<6;i++)PartyLoot.Share(a.World,1864,1,null,a.World);
            Check(new[]{a,b,c}.All(s=>s.World.P.Bag.GetValueOrDefault(1864)==2),"two each");Same(0L,d.World.P.Bag.GetValueOrDefault(1864),"not at a distance");
            b.Packets.Clear();party.Distribution=0;PartyLoot.Share(a.World,1865,3,null,a.World);b.Turn();Same(3L,a.World.P.Bag.GetValueOrDefault(1865),"finder keeps");Check(Said(b,SystemMessageId.C1_HAS_OBTAINED_S3_S2),"others are told");
            party.Distribution=1;for(int i=0;i<60;i++)PartyLoot.Share(a.World,1866,1,null,a.World);var spread=new[]{a,b,c}.Select(s=>s.World.P.Bag.GetValueOrDefault(1866)).ToArray();Same(60L,spread.Sum(),"all given");Check(spread.All(n=>n>3),"at random");
            c.World.doDie(null);var before=c.World.getAdena();PartyLoot.Share(a.World,57,100,null,a.World);party.Distribution=3;for(int i=0;i<4;i++)PartyLoot.Share(a.World,1867,1,null,a.World);Same(0L,c.World.P.Bag.GetValueOrDefault(1867),"the dead miss their turn");
        });
        Add("Loot","another way to share needs everyone to agree in fifteen seconds",()=>
        {
            var t=TestWorld.With();var all=Crowd(t,40,Meadow,"Anna","Bert","Cara");var (a,b,c)=(all[0],all[1],all[2]);var party=Band(0,all);
            b.SendEx(ExClientPackets.REQUEST_PARTY_LOOT_MODIFICATION,2);Check(!c.GotEx(ServerPackets.EX_ASK_MODIFY_PARTY_LOOTING),"leader only");a.SendEx(ExClientPackets.REQUEST_PARTY_LOOT_MODIFICATION,9);Check(!c.GotEx(ServerPackets.EX_ASK_MODIFY_PARTY_LOOTING),"known ways only");
            a.SendEx(ExClientPackets.REQUEST_PARTY_LOOT_MODIFICATION,2);Check(b.GotEx(ServerPackets.EX_ASK_MODIFY_PARTY_LOOTING)&&c.GotEx(ServerPackets.EX_ASK_MODIFY_PARTY_LOOTING)&&Said(a,SystemMessageId.REQUESTING_APPROVAL_FOR_CHANGING_PARTY_LOOT_TO_S1),"asked");
            b.SendEx(ExClientPackets.ANSWER_PARTY_LOOT_MODIFICATION,1);b.SendEx(ExClientPackets.ANSWER_PARTY_LOOT_MODIFICATION,1);Same(0,party.Distribution,"one vote each");c.SendEx(ExClientPackets.ANSWER_PARTY_LOOT_MODIFICATION,1);Same(2,party.Distribution,"changed");
            Alike([1,2],Ints(LastEx(b,ServerPackets.EX_SET_PARTY_LOOTING),0),"told");a.SendEx(ExClientPackets.REQUEST_PARTY_LOOT_MODIFICATION,4);b.SendEx(ExClientPackets.ANSWER_PARTY_LOOT_MODIFICATION,0);Alike([0,2],Ints(LastEx(a,ServerPackets.EX_SET_PARTY_LOOTING),0),"refused");
            a.Packets.Clear();a.SendEx(ExClientPackets.REQUEST_PARTY_LOOT_MODIFICATION,4);Pass(t,16000,all);Check(Said(a,SystemMessageId.PARTY_LOOT_CHANGE_WAS_CANCELLED)&&party.Distribution==2,"nobody answered");
            a.Packets.Clear();a.SendEx(ExClientPackets.REQUEST_PARTY_LOOT_MODIFICATION,4);party.Leave(c.World.Q);a.Turn();Check(Said(a,SystemMessageId.PARTY_LOOT_CHANGE_WAS_CANCELLED),"somebody left");b.SendEx(ExClientPackets.ANSWER_PARTY_LOOT_MODIFICATION,1);Same(2,party.Distribution,"too late");
        });
        Add("Duels","two agree, fight to the last point, and get up as they were",()=>
        {
            var t=TestWorld.With();var s=Duelists(t);var (a,b)=(s[0],s[1]);b.World.setCurrentHp(b.World.getMaxHp()*3/4);int hp=(int)b.World.getCurrentHp();
            Check(!b.World.isAutoAttackable(a.World),"peaceful before");Same(null,Duels.Obstacle(a.World),"first");Same(null,Duels.Obstacle(b.World),"second");a.SendEx(ExClientPackets.REQUEST_DUEL_START,"Bert",0);Check(b.GotEx(ServerPackets.EX_DUEL_ASK_START)&&Said(a,SystemMessageId.C1_HAS_BEEN_CHALLENGED_TO_A_DUEL),"asked");
            b.SendEx(ExClientPackets.REQUEST_DUAL_ANSWER_START,0,0,1);Check(a.World.DuelPending&&!a.World.isInDuel(),"soon");a.SendEx(ExClientPackets.REQUEST_DUEL_START,"Bert",0);Check(Said(a,SystemMessageId.YOU_ARE_UNABLE_TO_REQUEST_A_DUEL_AT_THIS_TIME),"not twice");
            Pass(t,8000,a,b);Check(a.World.isInDuel()&&a.World.DuelId==b.World.DuelId&&Said(a,SystemMessageId.LET_THE_DUEL_BEGIN)&&a.GotEx(ServerPackets.EX_DUEL_START),"begun");
            Same((Team.BLUE,Team.RED),(a.World.getTeam(),b.World.getTeam()),"sides");Check(b.World.isAutoAttackable(a.World),"open to blows");
            t.W.Activate();for(int i=0;i<200&&!b.World.Effects.isAffectedBySkill(1160);i++)SkillEffects.Apply(SkillData.getInstance().getSkill(1160,1)!,a.World,b.World,60);bool cursed=b.World.Effects.isAffectedBySkill(1160);
            a.Packets.Clear();b.World.reduceCurrentHp(10,a.World,null);a.Turn();var seen=LastEx(a,ServerPackets.EX_DUEL_UPDATE_USER_INFO);Same("Bert",TextAt(seen,0),"told about the foe");Same((int)b.World.getCurrentHp(),Ints(seen,10)[3],"health");
            b.World.reduceCurrentHp(99999,a.World,null);Check(!b.World.isDead()&&b.World.getCurrentHp()==1&&b.World.isAllSkillsDisabled(),"beaten, not dead");b.World.reduceCurrentHp(50,a.World,null);Same(1,(int)b.World.getCurrentHp(),"left alone");
            Pass(t,2000,a,b);Pass(t,5000,a,b);Check(!a.World.isInDuel()&&!b.World.isInDuel()&&Said(b,SystemMessageId.C1_HAS_WON_THE_DUEL)&&a.GotEx(ServerPackets.EX_DUEL_END),"over");
            /* fighters recover before and after a duel, as everybody does */Check((int)b.World.getCurrentHp()>=hp&&(int)b.World.getCurrentHp()<=hp+b.World.getMaxHp()/20,$"as before: {hp}, now {b.World.getCurrentHp()}");Check(cursed&&!b.World.Effects.isAffectedBySkill(1160),"curses lifted");Check(!b.World.isAllSkillsDisabled()&&b.World.getTeam()==Team.NONE&&!b.World.isAutoAttackable(a.World),"free again");
        });
        Add("Duels","surrender, distance, strangers and the clock end a duel",()=>
        {
            var t=TestWorld.With();var s=Duelists(t);var (a,b)=(s[0],s[1]);void Begin(){Fit(a);Fit(b);a.World.FightUntil=b.World.FightUntil=0;a.Walk(Steppe);b.Walk(At(Steppe.getX()+100,Steppe.getY(),Steppe.getZ()));a.Packets.Clear();b.Packets.Clear();Agree(t,a,b);Pass(t,8000,a,b);Check(a.World.isInDuel()&&b.World.isInDuel(),"begun");}
            Begin();a.SendEx(ExClientPackets.REQUEST_DUEL_SURRENDER);Pass(t,2000,a,b);Pass(t,5000,a,b);var won=b.Packets.Last(p=>p[0]==(byte)ServerPackets.SYSTEM_MESSAGE);Check(Said(b,SystemMessageId.C1_HAS_WON_THE_DUEL)&&!a.World.isInDuel(),"gave up");
            Begin();b.Walk(At(Steppe.getX()+2000,Steppe.getY(),Steppe.getZ()));Pass(t,2000,a,b);Check(Said(a,SystemMessageId.THE_DUEL_HAS_ENDED_IN_A_TIE)&&!a.World.isInDuel()&&!b.World.isInDuel(),"ran away");
            var c=new Seat(t,"Cara",40,Steppe);Begin();b.World.reduceCurrentHp(5,c.World,null);Pass(t,2000,a,b);Check(Said(a,SystemMessageId.THE_DUEL_HAS_ENDED_IN_A_TIE)&&!a.World.isInDuel(),"a stranger");
            Begin();Pass(t,125000,a,b);Pass(t,6000,a,b);Check(Said(a,SystemMessageId.THE_DUEL_HAS_ENDED_IN_A_TIE)&&!a.World.isInDuel()&&!b.World.isInDuel(),"time");
            Begin();b.Quit();Pass(t,2000,a);Check(!a.World.isInDuel()&&a.World.getTeam()==Team.NONE,"foe left the game");
        });
        Add("Duels","nobody is challenged in town, when hurt, far away or against their will",()=>
        {
            var t=TestWorld.With();var town=Two(t,40);town[0].SendEx(ExClientPackets.REQUEST_DUEL_START,"Bert",0);Check(Said(town[0],SystemMessageId.YOU_ARE_UNABLE_TO_REQUEST_A_DUEL_AT_THIS_TIME),"town");
            t=TestWorld.With();var s=Duelists(t);var (a,b)=(s[0],s[1]);void Try(SystemMessageId why){a.Packets.Clear();a.SendEx(ExClientPackets.REQUEST_DUEL_START,"Bert",0);Check(Said(a,why),why.ToString());}
            b.World.setCurrentHp(5);Try(SystemMessageId.C1_CANNOT_DUEL_BECAUSE_C1_S_HP_OR_MP_IS_BELOW_50);b.World.setCurrentHp(9999);b.World.setCurrentMp(9999);b.Walk(At(Steppe.getX()+400,Steppe.getY(),Steppe.getZ()));Try(SystemMessageId.C1_CANNOT_RECEIVE_A_DUEL_CHALLENGE_BECAUSE_C1_IS_TOO_FAR_AWAY);
            b.Walk(Steppe);Try(SystemMessageId.C1_HAS_BEEN_CHALLENGED_TO_A_DUEL);b.SendEx(ExClientPackets.REQUEST_DUAL_ANSWER_START,0,0,0);a.Turn();Check(Said(a,SystemMessageId.C1_HAS_DECLINED_YOUR_CHALLENGE_TO_A_DUEL),"declined");b.SendEx(ExClientPackets.REQUEST_DUAL_ANSWER_START,0,0,1);
            Try(SystemMessageId.C1_HAS_BEEN_CHALLENGED_TO_A_DUEL);Pass(t,16000,a,b);b.SendEx(ExClientPackets.REQUEST_DUAL_ANSWER_START,0,0,1);Check(!a.World.DuelPending&&!b.World.DuelPending,"too late");
            a.Packets.Clear();a.SendEx(ExClientPackets.REQUEST_DUEL_START,"Nobody",0);Check(Said(a,SystemMessageId.THERE_IS_NO_OPPONENT_TO_RECEIVE_YOUR_CHALLENGE_FOR_A_DUEL),"nobody");
        });
        Add("Duels","parties fight in a hall of their own and return to where they stood",()=>
        {
            var t=TestWorld.With();var all=Crowd(t,40,Steppe,"Anna","Bert","Cara","Dora");var (a,b,c,d)=(all[0],all[1],all[2],all[3]);Band(0,a,b);Band(0,c,d);
            b.Packets.Clear();b.SendEx(ExClientPackets.REQUEST_DUEL_START,"Cara",1);Check(!c.GotEx(ServerPackets.EX_DUEL_ASK_START),"leaders only");a.SendEx(ExClientPackets.REQUEST_DUEL_START,"Dora",1);Check(c.GotEx(ServerPackets.EX_DUEL_ASK_START),"their leader is asked");
            c.SendEx(ExClientPackets.REQUEST_DUAL_ANSWER_START,1,0,1);Pass(t,4000,all);foreach(var s in all)s.Turn();var hall=a.World.getWorldInstance()!;Check(hall.getTemplateId() is >=147 and <=150&&all.All(s=>s.World.getWorldInstance()==hall),"in the hall");
            Check(a.World.calculateDistance2D(c.World)>500&&a.World.calculateDistance2D(b.World)<100,"two ends");Check(!hall.getNpcs().Any(n=>n.Present),"empty");Pass(t,24000,all);Check(all.All(s=>s.World.isInDuel()),"begun");Check(hall.getDoors().All(x=>x.isOpen()),"doors");
            t.W.Activate();c.World.reduceCurrentHp(99999,a.World,null);Pass(t,2000,all);Check(a.World.isInDuel()&&c.World.getCurrentHp()==1,"one down");d.World.reduceCurrentHp(99999,b.World,null);Pass(t,2000,all);Pass(t,5000,all);foreach(var s in all)s.Turn();
            Check(all.All(s=>!s.World.isInDuel()&&s.World.InstanceId==0&&Near(s.World,Steppe.getX(),Steppe.getY())),"home");Check(Said(d,SystemMessageId.C1_S_PARTY_HAS_WON_THE_DUEL)&&c.World.getCurrentHp()>1,"healed");
            foreach(var s in all){s.World.FightUntil=0;s.World.setCurrentHp(9999);}Agree(t,a,c,true);Pass(t,4000,all);Pass(t,24000,all);Check(a.World.isInDuel(),"again");
            a.World.Q.Group!.Leave(a.World.Q);Pass(t,1000,all);foreach(var s in all)s.Turn();Check(all.All(s=>!s.World.isInDuel()&&!s.World.DuelPending&&s.World.InstanceId==0),"a leader leaves the party");
        });
    }
}
