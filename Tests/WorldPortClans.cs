using HighFiveWorld;
using System.Text;
using System.Text.Json;
using Clan=HighFiveQuests.Clan;

internal static partial class WorldPortChecks
{
    /// <summary>A leader with a clan of the given level. Absent members fill it up to the wanted size.</summary>
    static (Seat Chief,Clan Clan) House(TestWorld t,string chief,string name,int level=5,int size=1)
    {
        var s=new Seat(t,chief,80,Giran);Check(t.W.Clans.Create(s.World.Q,name),"clan "+name);var c=s.World.getClan()!;c.Level=level;
        for(int i=1;i<size;i++)t.W.Clans.Load([new Hero(c.Id*50+i,name+i,0,0,0,0,0,0,0,0){Progress=new(){ClanId=c.Id}}]);
        return (s,c);
    }
    static bool Ask(TestWorld t,Seat s,ClientPackets op,params int[] body)
    {
        t.W.Activate();s.Packets.Clear();using var r=new BinaryReader(new MemoryStream(Wire.Packet(0,body)[1..]));return t.W.Clans.Handle(s.World.Q,op,r,GameWorld.Now);
    }
    static void Enroll(TestWorld t,Seat host,Seat guest){Ask(t,host,ClientPackets.REQUEST_JOIN_PLEDGE,guest.World.ObjectId,0);Ask(t,guest,ClientPackets.REQUEST_ANSWER_JOIN_PLEDGE,1);}
    static byte[] Last(Seat s,ServerPackets op){s.Got(op);return s.Packets.Last(p=>p[0]==(byte)op);}
    static byte[] LastEx(Seat s,ServerPackets op){s.GotEx(op);var head=WorldPackets.Extended(op);return s.Packets.Last(p=>p.AsSpan().StartsWith(head))[head.Length..];}
    static bool Holds(byte[] packet,string text)=>packet.AsSpan().IndexOf(Encoding.Unicode.GetBytes(text+"\0"))>=0;
    static int Mask(params HighFiveQuests.ClanAccess[] rights)=>rights.Sum(a=>1<<(int)a);

    static void Clans()
    {
        Add("Clan","the window lists every member, and answers about one",()=>
        {
            var t=TestWorld.With();var (a,c)=House(t,"Anna","Oaks",5,3);var b=new Seat(t,"Bert",44,Giran);Enroll(t,a,b);Check(b.World.getClan()==c,"joined");
            a.Send(ClientPackets.REQUEST_PLEDGE_MEMBER_LIST);var list=Last(a,ServerPackets.PLEDGE_SHOW_MEMBER_LIST_ALL);
            foreach(var name in new[]{"Oaks","Anna","Bert","Oaks1","Oaks2"})Check(Holds(list,name),"lists "+name);
            a.SendEx(ExClientPackets.REQUEST_PLEDGE_MEMBER_INFO,0,"Bert");var info=LastEx(a,ServerPackets.PLEDGE_RECEIVE_MEMBER_INFO);Check(Holds(info,"Bert")&&Holds(info,"Oaks"),"one member");
            a.Packets.Clear();a.SendEx(ExClientPackets.REQUEST_PLEDGE_MEMBER_INFO,0,"Nobody");Check(!a.GotEx(ServerPackets.PLEDGE_RECEIVE_MEMBER_INFO),"no such member");
            var stranger=new Seat(t,"Cora",40,Giran);stranger.Send(ClientPackets.REQUEST_PLEDGE_MEMBER_LIST);Check(!stranger.Got(ServerPackets.PLEDGE_SHOW_MEMBER_LIST_ALL),"not for outsiders");
            stranger.Send(ClientPackets.REQUEST_PLEDGE_INFO,c.Id);Check(Holds(Last(stranger,ServerPackets.PLEDGE_INFO),"Oaks"),"its name is public");
            b.Quit();a.Send(ClientPackets.REQUEST_PLEDGE_MEMBER_LIST);Check(Holds(Last(a,ServerPackets.PLEDGE_SHOW_MEMBER_LIST_ALL),"Bert"),"absent members stay on the list");
        });
        Add("Clan","crests: size, level and right are checked, the picture comes back as sent and is shown over the head",()=>
        {
            var t=TestWorld.With();var (a,c)=House(t,"Anna","Oaks",2);var b=new Seat(t,"Bert",44,Giran);Enroll(t,a,b);var art=Enumerable.Range(0,256).Select(i=>(byte)(i*7)).ToArray();
            a.Send(ClientPackets.REQUEST_SET_PLEDGE_CREST,256,art);Same(0,c.CrestId,"level too low");c.Level=3;
            b.Send(ClientPackets.REQUEST_SET_PLEDGE_CREST,256,art);Same(0,c.CrestId,"no right");
            a.Send(ClientPackets.REQUEST_SET_PLEDGE_CREST,257,new byte[257]);Same(0,c.CrestId,"too large");
            a.Send(ClientPackets.REQUEST_SET_PLEDGE_CREST,256,new byte[4]);Same(0,c.CrestId,"shorter than it says");a.Send(ClientPackets.REQUEST_SET_PLEDGE_CREST,-5);Same(0,c.CrestId,"negative size");
            a.Send(ClientPackets.REQUEST_SET_PLEDGE_CREST,256,art);int id=c.CrestId;Check(id>0,"stored");
            b.Send(ClientPackets.REQUEST_PLEDGE_CREST,id);var got=Last(b,ServerPackets.PLEDGE_CREST);Same(id,BitConverter.ToInt32(got,1),"id");Check(got[9..].SequenceEqual(art),"same picture");
            Check(b.World.Appearance(a.World).First().AsSpan().IndexOf(BitConverter.GetBytes(id))>0,"on the member");
            a.Send(ClientPackets.REQUEST_SET_PLEDGE_CREST,3,new byte[]{1,2,3});Check(c.CrestId>id&&c.Crests.Count==1,"a new number, the old picture is gone");
            a.SendEx(ExClientPackets.REQUEST_EX_SET_PLEDGE_CREST_LARGE,2176,new byte[2176]);Check(c.CrestLargeId>c.CrestId,"large");
            b.SendEx(ExClientPackets.REQUEST_EX_PLEDGE_CREST_LARGE,c.CrestLargeId);Same(2176,BitConverter.ToInt32(LastEx(b,ServerPackets.EX_PLEDGE_EMBLEM),8),"large size");
            a.Send(ClientPackets.REQUEST_SET_PLEDGE_CREST,0);Same(0,c.CrestId,"deleted");
        });
        Add("Clan","ranks give exactly the rights the leader ticked",()=>
        {
            var t=TestWorld.With();var (a,c)=House(t,"Anna","Oaks");var b=new Seat(t,"Bert",44,Giran);var d=new Seat(t,"Dora",44,Giran);Enroll(t,a,b);Enroll(t,a,d);
            Check(!b.World.hasAccess(HighFiveQuests.ClanAccess.ASSIGN_TITLE)&&a.World.hasAccess(HighFiveQuests.ClanAccess.CASTLE_MANAGE_FUNCTIONS),"nothing at first, the leader everything");
            b.Send(ClientPackets.REQUEST_PLEDGE_POWER,5,2,-1);Check(c.Powers.Count==0,"a member cannot give rights");
            a.Send(ClientPackets.REQUEST_PLEDGE_POWER,3,2,Mask(HighFiveQuests.ClanAccess.ASSIGN_TITLE,HighFiveQuests.ClanAccess.INVITE_MEMBER));
            b.SendEx(ExClientPackets.REQUEST_PLEDGE_SET_MEMBER_POWER_GRADE,"Bert",3);Same(0,b.World.P.ClanRank,"not by oneself");
            a.SendEx(ExClientPackets.REQUEST_PLEDGE_SET_MEMBER_POWER_GRADE,"Bert",12);Same(0,b.World.P.ClanRank,"no such rank");
            a.SendEx(ExClientPackets.REQUEST_PLEDGE_SET_MEMBER_POWER_GRADE,"Bert",3);Same(3,b.World.P.ClanRank,"rank");
            Check(b.World.hasAccess(HighFiveQuests.ClanAccess.ASSIGN_TITLE)&&!b.World.hasAccess(HighFiveQuests.ClanAccess.REMOVE_MEMBER)&&!d.World.hasAccess(HighFiveQuests.ClanAccess.ASSIGN_TITLE),"only what was given");
            a.SendEx(ExClientPackets.REQUEST_PLEDGE_MEMBER_POWER_INFO,0,"Bert");Same(3,BitConverter.ToInt32(LastEx(a,ServerPackets.PLEDGE_RECEIVE_POWER_INFO),0),"shown");
            a.Send(ClientPackets.REQUEST_PLEDGE_POWER,9,2,-1);Same(Mask(HighFiveQuests.ClanAccess.ACCESS_WAREHOUSE,HighFiveQuests.ClanAccess.HALL_OPEN_DOOR,HighFiveQuests.ClanAccess.HALL_FUNCTIONS,HighFiveQuests.ClanAccess.CASTLE_OPEN_DOOR,HighFiveQuests.ClanAccess.CASTLE_FUNCTIONS),c.Powers[9],"the lowest rank stays limited");
            var e=new Seat(t,"Egon",44,Giran);Enroll(t,b,e);Check(e.World.getClan()==c,"the right to invite works");var f=new Seat(t,"Finn",44,Giran);Enroll(t,d,f);Check(f.World.getClan()==null,"and is missing elsewhere");
            b.Send(ClientPackets.REQUEST_GIVE_NICK_NAME,"Dora","Swift");Same("Swift",d.World.P.Title,"title");
            b.Send(ClientPackets.REQUEST_GIVE_NICK_NAME,"Dora","12345678901234567");Same("Swift",d.World.P.Title,"too long");
            d.Send(ClientPackets.REQUEST_GIVE_NICK_NAME,"Bert","Slow");Same("",b.World.P.Title,"no right");
            d.World.P.Noble=true;d.Send(ClientPackets.REQUEST_GIVE_NICK_NAME,"Dora","Noble one");Same("Noble one",d.World.P.Title,"nobles name themselves");
        });
        Add("Clan","two members of different units change places",()=>
        {
            var t=TestWorld.With();var (a,c)=House(t,"Anna","Oaks",6);var b=new Seat(t,"Bert",44,Giran);var d=new Seat(t,"Dora",44,Giran);Enroll(t,a,b);Enroll(t,a,d);c.Units[100]=new("Royal",0);d.World.P.ClanUnitId=100;
            void Swap(Seat who,string one,int unit,string two)=>who.SendEx(ExClientPackets.REQUEST_PLEDGE_REORGANIZE_MEMBER,1,one,unit,two);
            Swap(b,"Bert",100,"Dora");Same(0,b.World.P.ClanUnitId,"no right");Swap(a,"Anna",100,"Dora");Same(100,d.World.P.ClanUnitId,"the leader stays");Swap(a,"Bert",200,"Dora");Same(0,b.World.P.ClanUnitId,"not where the other one is");
            Swap(a,"Bert",100,"Dora");Check(b.World.P.ClanUnitId==100&&d.World.P.ClanUnitId==0,"changed");
            a.Packets.Clear();a.Send(ClientPackets.REQUEST_PLEDGE_MEMBER_LIST);Check(Holds(LastEx(a,ServerPackets.PLEDGE_RECEIVE_SUB_PLEDGE_CREATED),"Royal")&&Holds(Last(a,ServerPackets.PLEDGE_SHOW_MEMBER_LIST_ADD),"Bert"),"the list shows the unit");
        });
        Add("Channel","a party of the command channel can be looked into, others cannot",()=>
        {
            var t=TestWorld.With();var s=new[]{"Anna","Bert","Cora","Dora"}.Select(n=>new Seat(t,n,60,Giran)).ToArray();var teams=new[]{0,2}.Select(i=>{var p=new HighFiveQuests.Party(s[i].World.Q,0);p.Members.Add(s[i+1].World.Q);s[i].World.Q.Group=s[i+1].World.Q.Group=p;return p;}).ToArray();
            s[0].SendEx(ExClientPackets.REQUEST_EX_MPCC_SHOW_PARTY_MEMBERS_INFO,s[2].World.ObjectId);Check(!s[0].GotEx(ServerPackets.EX_MPCC_SHOW_PARTY_MEMBER_INFO),"no channel");
            var channel=new HighFiveQuests.CommandChannel();foreach(var p in teams)channel.Join(p);s[0].SendEx(ExClientPackets.REQUEST_EX_MPCC_SHOW_PARTY_MEMBERS_INFO,s[2].World.ObjectId);var list=LastEx(s[0],ServerPackets.EX_MPCC_SHOW_PARTY_MEMBER_INFO);Check(BitConverter.ToInt32(list,0)==2&&Holds(list,"Cora")&&Holds(list,"Dora"),"members");
        });
        Add("Clan","sending a member away and leaving both cost a day",()=>
        {
            var t=TestWorld.With();var (a,c)=House(t,"Anna","Oaks",5,2);var b=new Seat(t,"Bert",44,Giran);var d=new Seat(t,"Dora",44,Giran);Enroll(t,a,b);Enroll(t,a,d);
            b.Send(ClientPackets.REQUEST_OUST_PLEDGE_MEMBER,"Dora");Check(d.World.getClan()==c,"no right");a.Send(ClientPackets.REQUEST_OUST_PLEDGE_MEMBER,"Anna");Check(a.World.getClan()==c,"not oneself");
            Ask(t,d,ClientPackets.REQUEST_WITHDRAWAL_PLEDGE);Check(d.World.getClan()==null&&d.World.P.NoClanUntil>0&&c.NoMembersUntil==0,"left");Enroll(t,a,d);Check(d.World.getClan()==null,"must wait");
            d.World.P.NoClanUntil=0;Enroll(t,a,d);Check(d.World.getClan()==c,"a day later");
            a.Send(ClientPackets.REQUEST_OUST_PLEDGE_MEMBER,"Dora");Check(d.World.getClan()==null&&d.World.P.ClanId==0&&c.NoMembersUntil>0,"sent away");
            var e=new Seat(t,"Egon",44,Giran);Enroll(t,a,e);Check(e.World.getClan()==null,"the clan must wait too");c.NoMembersUntil=0;Enroll(t,a,e);Check(e.World.getClan()==c,"until the day is over");
            int size=t.W.Clans.CountMembers(c.Id);a.Send(ClientPackets.REQUEST_OUST_PLEDGE_MEMBER,"Oaks1");Same(size-1,t.W.Clans.CountMembers(c.Id),"an absent member can be sent away");
        });
        Add("Clan","war needs fifteen members and level three; two declarations let the sides strike each other",()=>
        {
            var t=TestWorld.With();var (a,c)=House(t,"Anna","Oaks",3,14);var (b,foe)=House(t,"Bert","Elms",3,15);
            a.Send(ClientPackets.REQUEST_START_PLEDGE_WAR,"Elms");Same(0,c.Wars.Count,"fourteen are too few");t.W.Clans.Load([new Hero(77,"Last",0,0,0,0,0,0,0,0){Progress=new(){ClanId=c.Id}}]);
            a.Send(ClientPackets.REQUEST_START_PLEDGE_WAR,"Oaks");a.Send(ClientPackets.REQUEST_START_PLEDGE_WAR,"Nobody");Same(0,c.Wars.Count,"neither itself nor nobody");
            a.Send(ClientPackets.REQUEST_START_PLEDGE_WAR,"Elms");Check(c.Wars.Contains(foe.Id)&&foe.Wars.Count==0,"one side");b.Turn();Check(Said(b,SystemMessageId.S1_HAS_DECLARED_A_CLAN_WAR),"the other side hears");
            Check((b.World.getRelation(a.World)&RelationChanged.RELATION_1SIDED_WAR)!=0&&(b.World.getRelation(a.World)&RelationChanged.RELATION_MUTUAL_WAR)==0,"one fist");
            b.Send(ClientPackets.REQUEST_START_PLEDGE_WAR,"Oaks");Check((b.World.getRelation(a.World)&RelationChanged.RELATION_MUTUAL_WAR)!=0,"two fists");
            Check(!b.World.isAutoAttackable(a.World),"a town protects");var field=new HighFiveWorld.Location(-84000,120000,-3000);foreach(var s in new[]{a,b})s.Walk(field);t.Run(500);t.W.Activate();Check(b.World.isAutoAttackable(a.World)&&a.World.isAutoAttackable(b.World),"enemies in the field");
            a.SendEx(ExClientPackets.REQUEST_PLEDGE_WAR_LIST,0,0);var list=LastEx(a,ServerPackets.PLEDGE_RECEIVE_WAR_LIST);Same(1,BitConverter.ToInt32(list,8),"one war");Check(Holds(list,"Elms"),"with them");
            a.Send(ClientPackets.REQUEST_STOP_PLEDGE_WAR,"Elms");Check(c.Wars.Count==0&&foe.Wars.Contains(c.Id),"only its own declaration ends");Check(!b.World.isAutoAttackable(a.World),"no longer open enemies");
        });
        Add("Alliance","three clans at most, one crest for all, leaving and dismissal cost a day",()=>
        {
            var t=TestWorld.With();var (a,c)=House(t,"Anna","Oaks");var (b,two)=House(t,"Bert","Elms");var (d,three)=House(t,"Dora","Firs");var (e,four)=House(t,"Egon","Pines");
            void Ally(Seat s,int yes=1){a.Send(ClientPackets.REQUEST_JOIN_ALLY,s.World.ObjectId);s.Send(ClientPackets.REQUEST_ANSWER_JOIN_ALLY,yes);}
            Ally(b);Same(0,two.AllyId,"no alliance yet");c.createAlly(a.World.Q,"Forest");Same(c.Id,c.AllyId,"founded");Ally(b,0);Same(0,two.AllyId,"declined");
            b.Send(ClientPackets.REQUEST_ANSWER_JOIN_ALLY,1);Same(0,two.AllyId,"nothing was asked");Ally(b);Check(two.AllyId==c.Id&&two.AllianceName=="Forest","joined");
            a.Send(ClientPackets.REQUEST_SET_ALLY_CREST,192,new byte[192]);Check(c.AllyCrestId>0&&two.AllyCrestId==c.AllyCrestId,"shared crest");b.Send(ClientPackets.REQUEST_SET_ALLY_CREST,0);Check(c.AllyCrestId>0,"only the leader changes it");
            Ally(d);Same(c.Id,three.AllyId,"third");Same(c.AllyCrestId,three.AllyCrestId,"crest for the third");Ally(e);Same(0,four.AllyId,"no fourth");
            b.Send(ClientPackets.REQUEST_ALLY_INFO);var info=Last(b,ServerPackets.ALLIANCE_INFO);Check(new[]{"Forest","Oaks","Elms","Firs"}.All(x=>Holds(info,x)),"information");
            a.Send(ClientPackets.ALLY_LEAVE);Same(c.Id,c.AllyId,"the leader stays");b.Send(ClientPackets.ALLY_LEAVE);Check(two.AllyId==0&&two.AllyCrestId==0,"left");Ally(b);Same(0,two.AllyId,"a day to wait");
            two.createAlly(b.World.Q,"Grove");Same(two.Id,two.AllyId,"but may found its own");
            b.Send(ClientPackets.ALLY_DISMISS,"Firs");Same(c.Id,three.AllyId,"another alliance's clan");a.Send(ClientPackets.ALLY_DISMISS,"Firs");Same(0,three.AllyId,"dismissed");Ally(e);Same(0,four.AllyId,"the alliance waits a day");
            c.AllianceCooldown=0;Ally(e);Same(c.Id,four.AllyId,"then takes the next");e.Send(ClientPackets.REQUEST_DISMISS_ALLY);Same(c.Id,c.AllyId,"not by a member");
            a.Send(ClientPackets.REQUEST_DISMISS_ALLY);Check(c.AllyId==0&&four.AllyId==0&&c.Crests.Count==0,"dissolved");c.createAlly(a.World.Q,"Again");Same(0,c.AllyId,"no new one today");
        });
        Add("Alliance","a clan at war with the leader is not taken in, nor war declared on an ally",()=>
        {
            var t=TestWorld.With();var (a,c)=House(t,"Anna","Oaks",5,15);var (b,two)=House(t,"Bert","Elms",5,15);c.createAlly(a.World.Q,"Forest");
            b.Send(ClientPackets.REQUEST_START_PLEDGE_WAR,"Oaks");Check(two.Wars.Contains(c.Id),"war");a.Send(ClientPackets.REQUEST_JOIN_ALLY,b.World.ObjectId);b.Send(ClientPackets.REQUEST_ANSWER_JOIN_ALLY,1);Same(0,two.AllyId,"refused");
            b.Send(ClientPackets.REQUEST_STOP_PLEDGE_WAR,"Oaks");a.Send(ClientPackets.REQUEST_JOIN_ALLY,b.World.ObjectId);b.Send(ClientPackets.REQUEST_ANSWER_JOIN_ALLY,1);Same(c.Id,two.AllyId,"in peace");
            b.Send(ClientPackets.REQUEST_START_PLEDGE_WAR,"Oaks");Same(0,two.Wars.Count,"no war between allies");
        });
        Add("Siege","registration follows the date, the level and the owner's word",()=>
        {
            var t=TestWorld.With();var (a,own)=House(t,"Anna","Oaks");own.Castle=3;var (b,two)=House(t,"Bert","Elms",4);var (d,three)=House(t,"Dora","Firs");var s=t.W.Clans.getCastleById(3)!.getSiege();
            void Sign(Seat who,int attack,int join=1,int castle=3)=>who.Send(ClientPackets.REQUEST_JOIN_SIEGE,castle,attack,join);
            Sign(d,1);Same(0,s.Attackers.Count,"no date");int now=(int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();s.NextUnix=now+3600;Sign(d,1);Same(0,s.Attackers.Count,"too late");
            s.NextUnix=now+3*86400;Sign(b,1);Same(0,s.Attackers.Count,"level four");two.Level=5;Sign(b,1);Check(s.Attackers.Contains(two.Id),"attacker");Sign(b,0);Check(!s.Volunteers.Contains(two.Id),"one side only");
            Sign(a,1);Check(!s.Attackers.Contains(own.Id),"the owner defends anyway");Sign(d,0);Check(s.Volunteers.Contains(three.Id)&&s.Defenders.Count==0,"waiting");
            var other=t.W.Clans.getCastleById(5)!.getSiege();other.NextUnix=s.NextUnix;Sign(d,1,1,5);Same(0,other.Attackers.Count,"one siege a day");
            b.Send(ClientPackets.REQUEST_SIEGE_ATTACKER_LIST,3);Check(Holds(Last(b,ServerPackets.CASTLE_SIEGE_ATTACKER_LIST),"Elms"),"attackers");b.Send(ClientPackets.REQUEST_CONFIRM_SIEGE_WAITING_LIST,3,three.Id,1);Same(0,s.Defenders.Count,"not for the attacker to say");
            a.Send(ClientPackets.REQUEST_CONFIRM_SIEGE_WAITING_LIST,3,three.Id,1);Check(s.Defenders.Contains(three.Id)&&s.Volunteers.Count==0,"accepted");var list=Last(a,ServerPackets.CASTLE_SIEGE_DEFENDER_LIST);Check(Holds(list,"Oaks")&&Holds(list,"Firs"),"defenders");
            Check(CastleManager.getInstance().getCastleById(3)!.getSiege().checkIsDefender(three),"and counts as one");a.Send(ClientPackets.REQUEST_CONFIRM_SIEGE_WAITING_LIST,3,three.Id,0);Same(0,s.Defenders.Count,"turned away");Sign(b,1,0);Same(0,s.Attackers.Count,"withdrawn");
        });
        Add("Clan","ranks, crests, wars and penalties are saved",()=>
        {
            var t=TestWorld.With();var (a,c)=House(t,"Anna","Oaks");var b=new Seat(t,"Bert",44,Giran);Enroll(t,a,b);
            a.Send(ClientPackets.REQUEST_SET_PLEDGE_CREST,3,new byte[]{1,2,3});a.Send(ClientPackets.REQUEST_PLEDGE_POWER,3,2,8);a.SendEx(ExClientPackets.REQUEST_PLEDGE_SET_MEMBER_POWER_GRADE,"Bert",3);c.Wars.Add(5);c.NoMembersUntil=99;c.AllianceBan=HighFiveQuests.AllyBan.Left;
            var back=JsonSerializer.Deserialize<Hero[]>(JsonSerializer.Serialize(new[]{a.Hero,b.Hero}))!;var reg=new HighFiveQuests.ClanRegistry();reg.Load(back);var again=reg.Get(c.Id)!;
            Check(!ReferenceEquals(again,c)&&reg.CrestData(c.CrestId)!.SequenceEqual(new byte[]{1,2,3}),"crest");Check(again.CrestId==c.CrestId&&again.Wars.Contains(5)&&again.NoMembersUntil==99&&again.AllianceBan==HighFiveQuests.AllyBan.Left,"state");
            Check(again.Allows(b.World.ObjectId,back[1].Progress,HighFiveQuests.ClanAccess.ACCESS_WAREHOUSE)&&!again.Allows(b.World.ObjectId,back[1].Progress,HighFiveQuests.ClanAccess.CHANGE_CREST),"rights");Same("Bert",reg.Members(again).Single(m=>m.Id==b.World.ObjectId).Name,"names of the absent");
        });
        for(int i=1;i<=2;i++){int seed=i;Add("ClanStorm","random clan requests from four clans never break the state, seed "+seed,()=>ClanStorm(seed));}
    }
    /// <summary>Clan, alliance and siege requests with values that are often right, and the rules that must hold after each.</summary>
    static void ClanStorm(int seed)
    {
        var t=TestWorld.With();var rng=new Random(seed);string[] houses=["Oaks","Elms","Firs","Pines"],people=["Anna","Bert","Dora","Egon"];
        var chiefs=houses.Select((h,i)=>House(t,people[i],h,5,15)).ToArray();var guests=chiefs.Select((h,i)=>{var g=new Seat(t,"Guest"+i,60,Giran);Enroll(t,h.Chief,g);return g;}).ToArray();
        Seat[] all=[..chiefs.Select(x=>x.Chief),..guests];string[] names=[..houses,..people,"Guest0","Guest1","Oaks3","Firs7","zz"];var clans=chiefs.Select(x=>x.Clan).ToArray();
        for(int i=1;i<=9;i++)t.W.Clans.getCastleById(i)!.getSiege().NextUnix=(int)DateTimeOffset.UtcNow.ToUnixTimeSeconds()+(3+i%2)*86400;
        int joined=0,wars=0,pictures=0,signed=0;clans[0].Castle=1;
        ClientPackets[] ops=[ClientPackets.REQUEST_PLEDGE_INFO,ClientPackets.REQUEST_PLEDGE_MEMBER_LIST,ClientPackets.REQUEST_PLEDGE_CREST,ClientPackets.REQUEST_ALLY_CREST,ClientPackets.REQUEST_SET_PLEDGE_CREST,ClientPackets.REQUEST_GIVE_NICK_NAME,ClientPackets.REQUEST_OUST_PLEDGE_MEMBER,
            ClientPackets.REQUEST_START_PLEDGE_WAR,ClientPackets.REQUEST_STOP_PLEDGE_WAR,ClientPackets.REQUEST_PLEDGE_POWER,ClientPackets.REQUEST_JOIN_ALLY,ClientPackets.REQUEST_ANSWER_JOIN_ALLY,ClientPackets.ALLY_LEAVE,ClientPackets.ALLY_DISMISS,ClientPackets.REQUEST_DISMISS_ALLY,
            ClientPackets.REQUEST_SET_ALLY_CREST,ClientPackets.REQUEST_ALLY_INFO,ClientPackets.REQUEST_SIEGE_ATTACKER_LIST,ClientPackets.REQUEST_SIEGE_DEFENDER_LIST,ClientPackets.REQUEST_JOIN_SIEGE,ClientPackets.REQUEST_CONFIRM_SIEGE_WAITING_LIST];
        ExClientPackets[] extra=[ExClientPackets.REQUEST_EX_PLEDGE_CREST_LARGE,ExClientPackets.REQUEST_EX_SET_PLEDGE_CREST_LARGE,ExClientPackets.REQUEST_PLEDGE_POWER_GRADE_LIST,ExClientPackets.REQUEST_PLEDGE_MEMBER_POWER_INFO,ExClientPackets.REQUEST_PLEDGE_MEMBER_INFO,
            ExClientPackets.REQUEST_PLEDGE_SET_MEMBER_POWER_GRADE,ExClientPackets.REQUEST_PLEDGE_REORGANIZE_MEMBER,ExClientPackets.REQUEST_PLEDGE_WAR_LIST];
        for(int i=0;i<6000;i++)
        {
            if(i%50==0)foreach(var c in clans){c.AllianceCooldown=0;c.NoMembersUntil=0;}
            if(i%40==0&&clans[rng.Next(4)] is var young&&young.AllyId==0)young.createAlly(chiefs[Array.IndexOf(clans,young)].Chief.World.Q,"Ally"+i);
            if(i%30==0){var h=chiefs[rng.Next(4)].Chief;var o=chiefs[rng.Next(4)].Chief;h.Send(ClientPackets.REQUEST_JOIN_ALLY,o.World.ObjectId);if(o.World.getClan()!.AllyId==0){o.Send(ClientPackets.REQUEST_ANSWER_JOIN_ALLY,1);if(o.World.getClan()!.AllyId!=0)joined++;}}
            var who=all[rng.Next(3)==0?rng.Next(8):rng.Next(4)];string Name()=>names[rng.Next(names.Length)];
            int Number()=>rng.Next(6) switch{0=>rng.Next(int.MinValue,int.MaxValue),1=>clans[rng.Next(4)].Id,2=>all[rng.Next(8)].World.ObjectId,3=>rng.Next(2),_=>rng.Next(-1,11)};
            try
            {
                if(rng.Next(4)==0)
                {
                    var x=extra[rng.Next(extra.Length)];int n=rng.Next(20);
                    who.SendEx(x,x switch{ExClientPackets.REQUEST_EX_SET_PLEDGE_CREST_LARGE=>[n,new byte[n]],ExClientPackets.REQUEST_PLEDGE_SET_MEMBER_POWER_GRADE=>[Name(),Number()],ExClientPackets.REQUEST_PLEDGE_REORGANIZE_MEMBER=>[1,Name(),Number(),Name()],
                        ExClientPackets.REQUEST_PLEDGE_MEMBER_INFO or ExClientPackets.REQUEST_PLEDGE_MEMBER_POWER_INFO=>[0,Name()],_=>[Number(),Number()]});
                }
                else
                {
                    var op=ops[rng.Next(ops.Length)];int n=rng.Next(20);
                    who.Send(op,op switch{ClientPackets.REQUEST_SET_PLEDGE_CREST or ClientPackets.REQUEST_SET_ALLY_CREST=>[n,new byte[rng.Next(5)==0?n/2:n]],ClientPackets.REQUEST_GIVE_NICK_NAME=>[Name(),Name()],
                        ClientPackets.REQUEST_OUST_PLEDGE_MEMBER or ClientPackets.REQUEST_START_PLEDGE_WAR or ClientPackets.REQUEST_STOP_PLEDGE_WAR or ClientPackets.ALLY_DISMISS=>[Name()],ClientPackets.REQUEST_JOIN_SIEGE=>[rng.Next(0,11),rng.Next(2),rng.Next(2)],_=>[Number(),Number(),Number()]});
                }
            }
            catch(Exception ex) when(ex is EndOfStreamException||ex.InnerException is EndOfStreamException){}
            wars+=clans.Sum(c=>c.Wars.Count);pictures+=clans.Sum(c=>c.Crests.Count);
            for(int k=0;k<4;k++)Check(chiefs[k].Chief.World.getClan()==clans[k]&&clans[k].Founder==chiefs[k].Chief.World.ObjectId,"leaders keep their clans");
            foreach(var c in clans)
            {
                Check(!c.Wars.Contains(c.Id)&&c.Wars.Count<=30,"wars");Check(c.Crests.Count<=3&&(c.CrestId==0||c.Crests.ContainsKey(c.CrestId))&&(c.CrestLargeId==0||c.Crests.ContainsKey(c.CrestLargeId)),"crests");
                if(c.AllyId==0){Check(c.AllyCrestId==0&&c.AllianceName==null,"nothing left of an alliance");continue;}
                var head=clans.Single(x=>x.Id==c.AllyId);Check(head.AllyId==head.Id&&head.AllianceName==c.AllianceName&&head.AllyCrestId==c.AllyCrestId,"allies agree with their leader");Check(clans.Count(x=>x.AllyId==c.AllyId)<=3,"three clans");
                // Two ordinary members may have been at war before both joined: only the leader is asked.
                Check(!head.Wars.Contains(c.Id)&&!c.Wars.Contains(head.Id),"no war with the leading clan");
            }
            for(int k=1;k<=9;k++)
            {
                var s=t.W.Clans.getCastleById(k)!.getSiege();signed+=s.Attackers.Count;
                Check(!s.Attackers.Overlaps(s.Defenders)&&!s.Attackers.Overlaps(s.Volunteers)&&!s.Defenders.Overlaps(s.Volunteers)&&!s.Attackers.Concat(s.Defenders).Concat(s.Volunteers).Contains(clans[0].Id),"one side each, a lord elsewhere never");
            }
            foreach(var g in guests)Check((g.World.getClan()?.Id??0)==g.World.P.ClanId,"membership");
        }
        Check(joined>5&&wars>0&&pictures>0&&signed>0,$"the storm reached every rule: {joined} {wars} {pictures} {signed}");
    }
}
