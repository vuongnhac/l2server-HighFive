using HighFiveWorld;
using M=SystemMessageId;

/// <summary>The lottery and the monster race.</summary>
internal static partial class WorldPortChecks
{
    static HighFiveQuests.ItemStack[] Slips(Seat s,int id)=>[..Pack(s).Items.Where(i=>i.Id==id)];
    static void Games()
    {
        Add("Lottery","five numbers, the draw on Saturday, shares by right numbers and the rest for the next round",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",40,Giran);var lot=Lottery.Own;lot.Open();var end=DateTimeOffset.FromUnixTimeMilliseconds(lot.Round!.Ends).LocalDateTime;
            Check(end.DayOfWeek==DayOfWeek.Saturday&&end.Hour==19&&lot.Selling,"on sale until Saturday");Same(50000L,lot.Round.Prize,"jackpot");
            var n=Put(t,30990,Giran,40);Check(Visit(t,a,n).Contains("Loto"),"seller");Check(Click(a,n,"Loto 0").Contains("2000"),"price");string page=Click(a,n,"Loto 21");Check(page.Contains("lottoNum01"),"numbers");
            foreach(int i in new[]{1,2,3,4,20,20,17})page=Click(a,n,"Loto "+i);Check(page.Contains("Loto 22"),"five chosen");Check(page.Contains("fore=\"L2UI.lottoNum17a_check\"")&&!page.Contains("fore=\"L2UI.lottoNum20a_check\""),"marked, and one taken back");
            Click(a,n,"Loto 22");Check(Told(a,M.YOU_DO_NOT_HAVE_ENOUGH_ADENA),"no money");Give(a,57,10000);Visit(t,a,n);Click(a,n,"Loto 0");Click(a,n,"Loto 21");foreach(int i in new[]{1,2,3,4,17})Click(a,n,"Loto "+i);Click(a,n,"Loto 22");
            var ticket=Slips(a,4442).Single();Same(8000L,Has(a,57),"paid");Alike([15,1,1],[ticket.Enchant,ticket.Kind1,ticket.Kind2],"what the ticket says");Same(52000L,lot.Round!.Prize,"jackpot grows");
            // Everybody bets on something: the draw decides, the shares follow from it.
            for(int i=0;i<400;i++)lot.Round.Tickets.Add(Lottery.Mask(Enumerable.Range(1,20).OrderBy(_=>Rnd.nextDouble()).Take(5)));
            var sold=lot.Round.Tickets.ToArray();lot.Draw();var r=t.W.Save.Lottery[0];Same(5,Lottery.Numbers(r.Drawn).Count(),"five drawn");Check(!lot.Started&&r.Finished,"closed");
            int Hits(int k)=>sold.Count(x=>System.Numerics.BitOperations.PopCount((uint)(x&r.Drawn))==k);long small=(Hits(1)+Hits(2))*200L,pot=Math.Max(0,r.Prize-small);
            for(int i=0;i<3;i++)Same(Hits(5-i)==0?0L:(long)(pot*new[]{.6,.2,.2}[i]/Hits(5-i)),r.Shares[i],"share "+i);Same(Math.Max(0,r.Prize-small-Enumerable.Range(0,3).Sum(i=>r.Shares[i]*Hits(5-i))),r.Rest,"left over");
            Visit(t,a,n);page=Click(a,n,"Loto 24");Check(page.Contains("Round 1 winning numbers")&&page.Contains("Loto "+ticket.Oid),"results");long before=Has(a,57),won=Lottery.Check(ticket).Prize;
            Click(a,n,"Loto "+ticket.Oid);Same(before+won,Has(a,57),"prize");Same(0,Slips(a,4442).Length,"ticket gone");
            t.Run(61_000);Check(lot.Started&&lot.Round!.Number==2&&lot.Round.Prize==r.Rest,"next round");Check(lot.Round!.Ends-r.Ends==7*86400_000L,"a week later");
            var back=Restart(t);Lottery.Own.Open();Check(Lottery.Own.Round is {Number:2}&&back.W.Save.Lottery.Count==2,"a restart goes on with the round");
        });
        Add("MonsterRace","bets, odds, the run, the prize and the history",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",40,Giran);var b=new Seat(t,"Bert",40,Giran);Give(a,57,100000);Give(b,57,300000);var track=ZoneManager.getInstance().All.First(z=>z.Marks.Contains(ZoneId.MONSTER_TRACK)).getRandomPoint();
            a.Walk(track);b.Walk(track);Pass(t,1000,a,b);var race=MonsterRace.Own;race.Open();Pass(t,300,a,b);Check(Told(a,M.TICKETS_ARE_NOW_AVAILABLE_FOR_MONSTER_RACE_S1),"open");
            var show=Last(a,ServerPackets.MON_RACE_INFO);Same(1+12+8*(8*4+16+4+20+8),show.Length,"packet");Same(-1,BitConverter.ToInt32(show,1),"standing");
            var n=Put(t,30995,track,30);Check(Visit(t,a,n).Contains("BuyTicket"),"manager");Click(a,n,"ShowOdds");Check(Told(a,M.MONSTER_RACE_PAYOUT_INFORMATION_IS_NOT_AVAILABLE_WHILE_TICKETS_ARE_BEING_SOLD),"no odds yet");
            void Bet(Seat s,int lane,int price){Visit(t,s,n);Click(s,n,"BuyTicket 0");Click(s,n,"BuyTicket "+lane);Click(s,n,"BuyTicket 10");Click(s,n,"BuyTicket "+price);Check(Click(s,n,"BuyTicket 20").Contains("Tax"),"summary");Click(s,n,"BuyTicket 21");}
            int win=race.Winner+1,lose=win%8+1;Bet(a,win,15);Bet(b,lose,18);Same(90000L,Has(a,57),"paid");var ticket=Slips(a,4443).Single();Alike([1,win,100],[ticket.Enchant,ticket.Kind1,ticket.Kind2],"ticket");
            Pass(t,901_000,a,b);Check(race.Stage==MonsterRace.Phase.WAITING,"closed");Check(Math.Abs(race.Odds[win-1]-7.7)<1e-9&&race.Odds[lose-1]==1.25,"odds");Visit(t,a,n);Click(a,n,"BuyTicket 0");Check(Told(a,M.MONSTER_RACE_TICKETS_ARE_NO_LONGER_AVAILABLE),"too late");
            Check(Click(a,n,"ShowOdds").Contains("7.7"),"posted");a.Packets.Clear();Pass(t,180_000,a,b);Check(Told(a,M.THEY_RE_OFF)&&race.Stage==MonsterRace.Phase.RUNNING,"off");show=Last(a,ServerPackets.MON_RACE_INFO);
            Pass(t,40_000,a,b);Check(Told(a,M.FIRST_PRIZE_GOES_TO_THE_PLAYER_IN_LANE_S1_SECOND_PRIZE_GOES_TO_THE_PLAYER_IN_LANE_S2),"result");Same(win-1,Enumerable.Range(0,8).MinBy(race.Time),"the quickest wins");
            void Cash(Seat s){Visit(t,s,n);string list=Click(s,n,"ShowTickets");int oid=Slips(s,4443).Single().Oid;Check(list.Contains("ShowTicket "+oid),"listed");Check(Click(s,n,"ShowTicket "+oid).Contains("CalculateWin"),"one ticket");Click(s,n,"CalculateWin "+oid);Same(0,Slips(s,4443).Length,"handed in");}
            Cash(a);Same(167000L,Has(a,57),"7.7 times");Cash(b);Same(201000L,Has(b,57),"a small comfort");Visit(t,a,n);Check(Click(a,n,"ViewHistory").Contains("7.70"),"history");
            Pass(t,100_000,a,b);Check(race.Number==2&&race.Stage==MonsterRace.Phase.BETTING,"the next race");Bet(a,3,11);ticket=Slips(a,4443).Single();
            var again=Restart(t);MonsterRace.Own.Open();Same(3,MonsterRace.Own.Number,"the race cut short is void");Check(again.W.Save.Races.History[1].Odds<0,"refund");
        });
    }
}
