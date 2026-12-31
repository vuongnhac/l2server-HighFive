using HighFiveWorld;
using M=SystemMessageId;
using Clan=HighFiveQuests.Clan;
using HallBid=HighFiveWorld.HallBid;

internal static partial class WorldPortChecks
{
    const int HOUR=3600000,WEEK=168*HOUR;
    /// <summary>Goes to somebody, talks, and follows the links of the pages as the client does.</summary>
    static string Visit(TestWorld t,Seat s,Npc n){s.Walk(n);t.Run(1000);s.Turn();s.Packets.Clear();s.Send(ClientPackets.ACTION,n.ObjectId,n.X,n.Y,n.Z,(byte)0);if(s.Page()=="")s.Send(ClientPackets.ACTION,n.ObjectId,n.X,n.Y,n.Z,(byte)0);return s.Page();}
    static string Click(Seat s,Npc n,string link){s.Packets.Clear();s.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,$"npc_{n.ObjectId}_{link}");return s.Page();}
    static readonly HighFiveWorld.Location Gludio=new(-14767,122955,-3120),Topaz=new(-16159,123728,-3102);
    static ClanHall HallOf(int id)=>ClanHallTable.getInstance().Get(id)!;
    static void Residences()
    {
        Add("Halls","every attendant in the world stands at the residence it serves",()=>
        {
            var t=new TestWorld();var seen=new HashSet<string>();
            foreach(var n in t.W.Objects.Values.OfType<Npc>().Where(n=>Stewards.Kinds.Contains(n.T.Kind)).ToArray())
            {
                seen.Add(n.T.Kind);
                if(n.T.Kind is "ClanHallManager")Check(ClanHallTable.getInstance().Beside(n)!=null,$"hall of {n.getId()} at {n.X} {n.Y}");
                if(n.T.Kind is "ClanHallDoorman")Check(ClanHallTable.getInstance().getNearbyClanHall(n.X,n.Y,500)!=null,$"hall of doorman {n.getId()} at {n.X} {n.Y}");
                if(n.T.Kind.EndsWith("Doorman")&&n.T.Kind!="ClanHallDoorman")Check(HtmCache.getInstance().contains($"data/html/doorman/{n.getId()}.htm"),"page of "+n.getId());
            }
            foreach(var kind in Stewards.Kinds)Check(seen.Contains(kind),"somebody of kind "+kind);
            Same(38,HallAuctions.Own.All.Count,"free halls on offer");
            foreach(var h in ClanHallTable.getInstance().Everything)
            {
                Check(h.getName()!=""&&h.getLocation()!=""&&h.getDesc()!="","described "+h.getId());
                if(h.Contested){Check(HallAuctions.Own.Get(h.getId())==null,"not sold "+h.getId());continue;}
                Check(h.getLease()>0&&h.Doors.Any(),"rent and doors "+h.getId());
                for(int level=1;level<=2;level++)Check(HtmCache.getInstance().contains($"data/html/clanHallManager/tele{h.getLocation()}{level}.htm"),"ways from "+h.getLocation());
            }
        });
        Add("Halls","auction: bid, raise, step back, win, and the loser's tenth",()=>
        {
            var t=TestWorld.With();ClanHallTable.getInstance().Open();var desk=HallAuctions.Own;desk.Open();
            var (a,ca)=House(t,"Anna","Oaks",2);var (b,cb)=House(t,"Bert","Elms",2);var (c,cc)=House(t,"Cora","Ashes",1);const long rich=100000000;
            foreach(var x in new[]{ca,cb,cc})x.getWarehouse().Put(57,rich);
            var n=Put(t,30767,Gludio);
            Check(Visit(t,a,n).Contains("_list"),"greeting");Check(Click(a,n,"list").Contains("Moonstone Hall")&&a.Page().Contains("_bidding 22"),"list");
            Check(Click(a,n,"bidding 22").Contains("20000000")&&a.Page().Contains("NPC Clan")&&a.Page().Contains("500000"),"facts");
            Check(Click(a,n,"bid1 22").Contains($"_bid 22 $bidprice")&&a.Page().Contains(rich.ToString()),"bid page");
            Click(a,n,"bid 22 19999999");Check(Said(a,M.YOUR_BID_PRICE_MUST_BE_HIGHER_THAN_THE_MINIMUM_PRICE_CURRENTLY_BEING_BID),"below the floor");
            Click(a,n,"bid 22 200000000");Check(Said(a,M.THERE_IS_NOT_ENOUGH_ADENA_IN_THE_CLAN_HALL_WAREHOUSE),"more than there is");Same(rich,ca.getWarehouse().getAdena(),"untouched");
            Click(a,n,"bid 22 20000000");Check(Said(a,M.YOUR_BID_HAS_BEEN_SUCCESSFULLY_PLACED),"placed");Same(rich-20000000,ca.getWarehouse().getAdena(),"paid");
            Visit(t,a,n);Click(a,n,"list");Click(a,n,"bidding 23");Click(a,n,"bid1 23");Check(Said(a,M.SINCE_YOU_HAVE_ALREADY_SUBMITTED_A_BID_YOU_ARE_NOT_ALLOWED_TO_PARTICIPATE_IN_ANOTHER_AUCTION_AT_THIS_TIME),"one at a time");
            Visit(t,c,n);Click(c,n,"list");Click(c,n,"bidding 22");Click(c,n,"bid1 22");Check(Said(c,M.ONLY_A_CLAN_LEADER_WHOSE_CLAN_IS_OF_LEVEL_2_OR_HIGHER_IS_ALLOWED_TO_PARTICIPATE_IN_A_CLAN_HALL_AUCTION),"clan too small");
            Visit(t,b,n);Click(b,n,"list");Click(b,n,"bidding 22");Click(b,n,"bid1 22");Click(b,n,"bid 22 30000000");
            Visit(t,a,n);Check(Click(a,n,"selectedItems").Contains("20000000"),"own bid shown");Check(Click(a,n,"rebid").Contains("_bid1 22"),"raise");Click(a,n,"bid1 22");Click(a,n,"bid 22 35000000");Same(rich-35000000,ca.getWarehouse().getAdena(),"only the difference");
            Same(ca.Id,desk.Get(22)!.Best!.Clan,"highest");
            // Bert steps back and bids again.
            Visit(t,b,n);Click(b,n,"selectedItems");Check(Click(b,n,"cancelBid").Contains("27000000"),"nine tenths");Click(b,n,"doCancelBid");Check(Said(b,M.YOU_HAVE_CANCELED_YOUR_BID),"cancelled");Same(rich-3000000,cb.getWarehouse().getAdena(),"a tenth lost");
            Visit(t,b,n);Click(b,n,"list");Click(b,n,"bidding 22");Click(b,n,"bid1 22");Click(b,n,"bid 22 21000000");
            b.Walk(Topaz);t.Run(1000);b.Turn();long before=ca.getWarehouse().getAdena();a.Packets.Clear();b.Packets.Clear();
            t.Run(WEEK,HOUR);a.Turn();b.Turn();
            Same(22,ca.Hideout,"won");Check(Said(a,M.THE_CLAN_HALL_WHICH_WAS_PUT_UP_FOR_AUCTION_HAS_BEEN_AWARDED_TO_S1_CLAN),"told");Check(desk.Get(22)==null,"no longer on offer");
            Same(rich-3000000-2100000,cb.getWarehouse().getAdena(),"the loser gets nine tenths back");Same(before-500000,ca.getWarehouse().getAdena(),"first rent");Check(HallOf(22).getPaid(),"paid");
            Check(desk.Get(23)!.Ends>GameWorld.Millis,"halls nobody wants stay on offer");
        });
        Add("Halls","rent: a week each, reminders, and the hall is lost after another week",()=>
        {
            var t=TestWorld.With();ClanHallTable.getInstance().Open();HallAuctions.Own.Open();var (a,c)=House(t,"Anna","Oaks");c.getWarehouse().Put(57,1200000);var h=HallOf(24);
            HallAuctions.Own.Cancel(HallAuctions.Own.Get(24)!);h.Give(c);t.Run(1000);Same(700000L,c.getWarehouse().getAdena(),"on taking it");
            t.Run(WEEK,HOUR);Same(200000L,c.getWarehouse().getAdena(),"after a week");a.Turn();a.Packets.Clear();
            t.Run(WEEK,HOUR);a.Turn();Check(!h.getPaid()&&Said(a,M.PAYMENT_FOR_YOUR_CLAN_HALL_HAS_NOT_BEEN_MADE_PLEASE_MAKE_PAYMENT_TO_YOUR_CLAN_WAREHOUSE_BY_S1_TOMORROW),"reminded");Same(24,c.Hideout,"still theirs");
            a.Quit();a=new Seat(t,"Anna",80,Giran,0,a.Hero);Check(Said(a,M.PAYMENT_FOR_YOUR_CLAN_HALL_HAS_NOT_BEEN_MADE_PLEASE_MAKE_PAYMENT_TO_YOUR_CLAN_WAREHOUSE_BY_S1_TOMORROW),"reminded on entering");
            c.getWarehouse().Put(57,400000);t.Run(25*HOUR,HOUR);Check(h.getPaid(),"paid late");Same(100000L,c.getWarehouse().getAdena(),"late rent");
            a.Turn();a.Packets.Clear();t.Run(2*WEEK+HOUR,HOUR);a.Turn();Same(0,c.Hideout,"revoked");Check(Said(a,M.THE_CLAN_HALL_FEE_IS_ONE_WEEK_OVERDUE_THEREFORE_THE_CLAN_HALL_OWNERSHIP_HAS_BEEN_REVOKED),"told");
            Check(HallAuctions.Own.Get(24)!=null,"on offer again");
        });
        Add("Halls","the manager rents out equipment, and it works",()=>
        {
            var t=TestWorld.With();ClanHallTable.getInstance().Open();var (a,c)=House(t,"Anna","Oaks");var b=new Seat(t,"Bert",44,Giran);var d=new Seat(t,"Dora",44,Giran);Enroll(t,a,b);
            var n=Put(t,35384,Topaz);var h=ClanHallTable.getInstance().Beside(n)!;int id=h.getId();c.getWarehouse().Put(57,5000000);h.Give(c);t.Run(1000);
            d.Packets.Clear();d.Walk(n);t.Run(1000);d.Turn();Check(d.Got(ServerPackets.AGIT_DECO_INFO),"strangers see the furniture");Check(!Visit(t,d,n).Contains("_manage"),"but are sent away");
            Check(Visit(t,a,n).Contains("_manage"),"the lord is greeted");a.World.P.Grant(57,1000000);long purse=Has(a,57);
            Click(a,n,"manage");Check(Click(a,n,"manage recovery").Contains("edit_hp 80")&&a.Page().Contains("edit_hp 260")&&!a.Page().Contains("edit_hp 300")&&a.Page().Contains("none"),"offers of grade 2");
            Check(Click(a,n,"manage recovery edit_hp 80").Contains("1000</font>Adena /1 Day"),"price");a.Packets.Clear();Click(a,n,"manage recovery hp 80");Check(a.Got(ServerPackets.AGIT_DECO_INFO),"furniture appears");
            Same(purse-1000,Has(a,57),"from the purse");Same(80,h.Rent.Level(ClanHall.FUNC_RESTORE_HP),"rented");
            var look=Last(a,ServerPackets.AGIT_DECO_INFO);Same(id,BitConverter.ToInt32(look,1),"hall");Same(17,look.Length,"length");Same((byte)1,look[5],"fireplace");
            // At home wounds close faster by that much.
            double Heal(){a.World.setCurrentHp(1);a.World.Recover(0,0);a.World.setCurrentHp(1);double sum=0;for(int i=0;i<20;i++){double was=a.World.getCurrentHp();a.World.Recover(0,0);sum+=a.World.getCurrentHp()-was;}return sum;}
            t.W.Activate();double home=Heal();h.Rent.Remove(ClanHall.FUNC_RESTORE_HP);double plain=Heal();Check(Math.Abs(home/plain-1.8)<.1,$"eighty per cent more: {home} {plain}");
            Visit(t,a,n);Click(a,n,"manage");Click(a,n,"manage other");Check(a.Page().Contains("edit_item 3"),"production from grade 2 on");Click(a,n,"manage other edit_support 3");Click(a,n,"manage other support 3");
            Visit(t,a,n);Click(a,n,"functions");Check(Click(a,n,"functions support").Contains("_support 4342 2"),"magic");n.setCurrentMp(n.getMaxMp());Click(a,n,"support 4342 2");
            Pass(t,6000,a);Check(a.World.isAffectedBySkill(4342),"cast");Check(!a.World.isAffectedBySkill(4346),"only that");
            Visit(t,a,n);Click(a,n,"manage");Click(a,n,"manage other");Click(a,n,"manage other edit_tele 1");Click(a,n,"manage other tele 1");Same(1,h.Rent.Level(ClanHall.FUNC_TELEPORT),"mirror");
            Visit(t,a,n);Click(a,n,"functions");Check(Click(a,n,"functions tele").Contains("_goto 1"),"ways");var from=(a.World.X,a.World.Y);Click(a,n,"goto 1");a.Turn();Check(from!=(a.World.X,a.World.Y),"gone");
            // A member without the right may do nothing of this.
            Visit(t,b,n);Check(!Click(b,n,"manage").Contains("recovery")&&!Click(b,n,"functions").Contains("item_creation"),"no right");
            // Renewed from the warehouse as long as it pays.
            long box=c.getWarehouse().getAdena();t.Run(25*HOUR,HOUR);Same(box-7000,c.getWarehouse().getAdena(),"a day of magic");c.Vault.Remove(57);t.Run(25*HOUR,HOUR);Same(0,h.Rent.Level(ClanHall.FUNC_SUPPORT),"stopped");Same(1,h.Rent.Level(ClanHall.FUNC_TELEPORT),"paid for a week");
            // Saved and taken up again.
            var again=new TestWorld(_=>false,Reload(t.W.Save));Same(1,HallOf(id).Rent.Level(ClanHall.FUNC_TELEPORT),"kept");
        });
        Add("Halls","a clan member who died goes home and gets experience back",()=>
        {
            var t=TestWorld.With();ClanHallTable.getInstance().Open();var (a,c)=House(t,"Anna","Oaks");c.getWarehouse().Put(57,5000000);var h=HallOf(24);h.Give(c);t.Run(1000);
            a.World.P.Grant(57,1000000);h.Rent.Set(a.World,ClanHall.FUNC_RESTORE_EXP,25,1,WEEK,true);a.Walk(Giran);a.Turn();long full=a.World.P.Xp;
            a.World.P.XpBeforeDeath=full;a.World.P.Xp=full-1000000;a.World.doDie(null);a.World.P.XpBeforeDeath=full;long less=a.World.P.Xp,rest=a.World.P.XpBeforeDeath-less;
            Pass(t,6000,a);a.Send(ClientPackets.REQUEST_RESTART_POINT,1);a.Turn();Check(!a.World.isDead(),"up again");
            Check(Math.Abs(a.World.P.Xp-less-rest*.25)<=1,$"a quarter: {a.World.P.Xp-less} of {rest}");Check(h.getZone().isInsideZone(a.World)||ClanHallTable.getInstance().getNearbyClanHall(a.World.X,a.World.Y,1000)==h,"at home");
        });
        Add("Halls","doors: the gatekeeper, the gate itself, strangers",()=>
        {
            var t=TestWorld.With();ClanHallTable.getInstance().Open();var (a,c)=House(t,"Anna","Oaks");var d=new Seat(t,"Dora",44,Giran);
            var n=Put(t,35385,new HighFiveWorld.Location(-15882,123788,-3115));var h=ClanHallTable.getInstance().Beside(n)!;
            Check(Visit(t,a,n).Contains(h.getName()),"no owner yet");c.getWarehouse().Put(57,5000000);h.Give(c);t.Run(1000);
            Check(Visit(t,d,n).Contains("Oaks")&&!d.Page().Contains("open_doors"),"stranger");Check(Visit(t,a,n).Contains("open_doors"),"owner");
            Click(a,n,"open_doors");Check(h.Doors.All(x=>x.isOpen()),"open");Visit(t,a,n);Click(a,n,"close_doors");Check(h.Doors.All(x=>!x.isOpen()),"shut");
            var gate=h.Doors.First();a.Walk(gate);t.Run(1000);a.Turn();a.Send(ClientPackets.ACTION,gate.ObjectId,0,0,0,(byte)0);a.Send(ClientPackets.ACTION,gate.ObjectId,0,0,0,(byte)0);
            Check(a.Got(ServerPackets.CONFIRM_DLG),"asked");a.Send(ClientPackets.DLG_ANSWER,(int)M.WOULD_YOU_LIKE_TO_OPEN_THE_GATE,1,0);Check(gate.isOpen(),"opened");
            d.Walk(gate);t.Run(1000);d.Turn();d.Send(ClientPackets.ACTION,gate.ObjectId,0,0,0,(byte)0);d.Send(ClientPackets.ACTION,gate.ObjectId,0,0,0,(byte)0);Check(!d.Got(ServerPackets.CONFIRM_DLG),"not for strangers");
            // Outsiders are shown the way out.
            var m=Put(t,35384,Topaz);d.Walk(h.getZone() is var z?Topaz:Topaz);t.Run(1000);d.Turn();a.Walk(Topaz);t.Run(1000);a.Turn();bool guest=h.getZone().isInsideZone(d.World);
            Visit(t,a,m);Click(a,m,"banish_foreigner list");Click(a,m,"banish_foreigner banish");d.Turn();Check(guest&&!h.getZone().isInsideZone(d.World)&&h.getZone().isInsideZone(a.World),"banished");
        });
        Add("Halls","the owner sells: deposit, price less a tenth, and a week's wait after calling it off",()=>
        {
            var t=TestWorld.With();ClanHallTable.getInstance().Open();HallAuctions.Own.Open();var desk=HallAuctions.Own;var (a,ca)=House(t,"Anna","Oaks");var (b,cb)=House(t,"Bert","Elms",3);
            ca.getWarehouse().Put(57,100000000);cb.getWarehouse().Put(57,100000000);var h=HallOf(24);desk.Cancel(desk.Get(24)!);h.Give(ca);t.Run(1000);var n=Put(t,30767,Gludio);
            Visit(t,a,n);Check(Click(a,n,"selectedItems").Contains("_sale"),"own hall");Check(Click(a,n,"sale").Contains("1000000"),"deposit");Click(a,n,"sale2");
            long money=ca.getWarehouse().getAdena();Check(Click(a,n,"auction 3 5000000 Nice <view>").Contains("Nice view")&&a.Page().Contains("5000000"),"summary");Click(a,n,"confirmAuction");
            Same(money-1000000,ca.getWarehouse().getAdena(),"deposit paid");Same(0L,desk.Get(24)!.Ends%HOUR,"ends on the hour");
            Visit(t,b,n);Click(b,n,"list");Click(b,n,"list 3");if(!b.Page().Contains("_bidding 24"))Click(b,n,"list 2");if(!b.Page().Contains("_bidding 24"))Click(b,n,"list 1");Check(Click(b,n,"bidding 24").Contains("Nice view")&&b.Page().Contains("Oaks"),"on offer");
            Click(b,n,"bid1 24");Click(b,n,"bid 24 6000000");t.Run(73*HOUR,HOUR);
            Same(24,cb.Hideout,"new owner");Same(0,ca.Hideout,"old owner");Same(money+5400000,ca.getWarehouse().getAdena(),"price less a tenth, deposit back");Check(h.getPaid(),"rent of the new owner");
            Visit(t,b,n);Click(b,n,"selectedItems");Click(b,n,"sale");Click(b,n,"sale2");Click(b,n,"auction 7 9000000 Again");Click(b,n,"confirmAuction");Visit(t,b,n);Check(Click(b,n,"selectedItems").Contains("_cancelAuction"),"for sale");
            Click(b,n,"cancelAuction");Click(b,n,"doCancelAuction");Check(desk.Get(24)==null,"called off");Visit(t,b,n);Click(b,n,"selectedItems");Click(b,n,"sale");Check(Said(b,M.IT_HAS_NOT_YET_BEEN_SEVEN_DAYS_SINCE_CANCELING_AN_AUCTION),"wait");
        });
        Add("Halls","the foreman of a fortress: equipment, doors, report, outsiders",()=>
        {
            var t=TestWorld.With();var fort=FortManager.getInstance().getFortById(101)!;var n=Put(t,35658,new HighFiveWorld.Location(-53273,156650,-1896));Check(n.getFort()==fort,"foreman of the first fortress");var (a,c)=House(t,"Anna","Oaks");var d=new Seat(t,"Dora",44,Giran);
            Check(!Visit(t,a,n).Contains("_manage"),"not theirs");c.Fort=101;fort.Watch();a.World.P.Grant(57,1000000);
            Check(Visit(t,a,n).Contains("_manage"),"the lord is greeted: "+a.Page());Check(Click(a,n,"receive_report")!="","report");
            Visit(t,a,n);Click(a,n,"manage");Check(Click(a,n,"manage recovery").Contains("edit_hp 400"),"offers");Click(a,n,"manage recovery edit_mp 50");Click(a,n,"manage recovery mp 50");Same(50,fort.Rent.Level(Fort.FUNC_RESTORE_MP),"rented");
            t.Run(25*HOUR,HOUR);Same(0,fort.Rent.Level(Fort.FUNC_RESTORE_MP),"the empty warehouse pays nothing");
            Check(!Visit(t,d,n).Contains("_manage"),"stranger");
        });
    }
    static WorldSave Reload(WorldSave s)=>System.Text.Json.JsonSerializer.Deserialize<WorldSave>(System.Text.Json.JsonSerializer.Serialize(s))!;
}
