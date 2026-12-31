using System.Globalization;
using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

internal sealed class LotteryRound
{
    public int Number {get;set;}
    public long Ends {get;set;}
    public long Prize {get;set;}
    /// <summary>What is left for the next round.</summary>
    public long Rest {get;set;}
    public bool Finished {get;set;}
    /// <summary>The numbers drawn, bit 0 stands for number 1.</summary>
    public int Drawn {get;set;}
    /// <summary>What one ticket with five, four and three right numbers wins.</summary>
    public long[] Shares {get;set;}=new long[3];
    /// <summary>The numbers of every ticket sold.</summary>
    public List<int> Tickets {get;set;}=[];
}
/// <summary>The weekly lottery (Java LotteryManager and the Loto links of the sellers).</summary>
internal sealed class Lottery
{
    internal const int TICKET=4442;
    const int NUMBERS=20,PICKS=5;
    const long MINUTE=60000,WEEK=7*86400000L;
    static readonly string[] places=["1st","2nd","3th","4th"];
    internal static Lottery Own=>GameWorld.Current.Service<Lottery>();
    static List<LotteryRound> Rounds=>GameWorld.Current.Save.Lottery;
    LotteryRound? round;
    ScheduledFuture? clock,closing;
    internal bool Started=>round!=null;
    internal bool Selling {get;private set;}
    internal LotteryRound? Round=>round;
    /// <summary>The numbers a player has picked so far.</summary>
    sealed class Picks{internal readonly List<int> All=[];}
    internal static int Mask(IEnumerable<int> numbers)=>numbers.Aggregate(0,(m,n)=>m|1<<(n-1));
    internal static IEnumerable<int> Numbers(int mask)=>Enumerable.Range(1,NUMBERS).Where(n=>(mask>>(n-1)&1)!=0);
    static int Right(int a,int b)=>System.Numerics.BitOperations.PopCount((uint)(a&b));
    static int MaskOf(ItemStack ticket)=>ticket.Enchant&0xFFFF|ticket.Kind2<<16;

    internal void Open()
    {
        if(!GeneralConfig.ALLOW_LOTTERY)return;
        var last=Rounds.LastOrDefault();
        if(last is not {Finished:false}){Begin(last?.Number+1??1,last?.Rest??GeneralConfig.ALT_LOTTERY_PRIZE,last?.Ends??GameWorld.Millis);return;}
        round=last;
        if(last.Ends<=GameWorld.Millis+2*MINUTE)Draw();else Run();
    }
    void Begin(int number,long prize,long from)
    {
        // The draw is on a Saturday at seven in the evening, far enough away to sell tickets.
        if(from<GameWorld.Millis-WEEK)from=GameWorld.Millis;
        var at=DateTimeOffset.FromUnixTimeMilliseconds(from).LocalDateTime;var day=at.Date.AddDays(at.DayOfWeek==DayOfWeek.Saturday?7:DayOfWeek.Saturday-at.DayOfWeek).AddHours(19);
        while(new DateTimeOffset(day).ToUnixTimeMilliseconds()<=GameWorld.Millis+12*MINUTE)day=day.AddDays(7);
        round=new(){Number=number,Prize=prize,Rest=prize,Ends=new DateTimeOffset(day).ToUnixTimeMilliseconds()};Rounds.Add(round);GameWorld.Current.SaveRequested=true;
        World.broadcastToAllOnlinePlayers($"Lottery tickets are now available for Lucky Lottery #{number}.");Run();
    }
    void Run()
    {
        long left=round!.Ends-GameWorld.Millis;clock=ThreadPool.schedule(Draw,Math.Max(0,left));
        if(left<=12*MINUTE)return;
        Selling=true;closing=ThreadPool.schedule(()=>{Selling=false;World.broadcastToAllOnlinePlayers(new SystemMessage(M.LOTTERY_TICKET_SALES_HAVE_BEEN_TEMPORARILY_SUSPENDED));},left-10*MINUTE);
    }
    internal void Draw()
    {
        if(round is not {} r)return;
        clock?.cancel(false);closing?.cancel(false);Selling=false;round=null;
        r.Drawn=Mask(Enumerable.Range(1,NUMBERS).OrderBy(_=>Rnd.nextDouble()).Take(PICKS));
        int[] hits=new int[PICKS+1];foreach(int t in r.Tickets)hits[Right(t,r.Drawn)]++;
        long small=(hits[1]+hits[2])*GeneralConfig.ALT_LOTTERY_2_AND_1_NUMBER_PRIZE,pot=Math.Max(0,r.Prize-small),spent=small;
        double[] rates=[GeneralConfig.ALT_LOTTERY_5_NUMBER_RATE,GeneralConfig.ALT_LOTTERY_4_NUMBER_RATE,GeneralConfig.ALT_LOTTERY_3_NUMBER_RATE];
        for(int i=0;i<3;i++){int n=hits[PICKS-i];r.Shares[i]=n==0?0:(long)(pot*rates[i]/n);spent+=r.Shares[i]*n;}
        r.Rest=Math.Max(0,r.Prize-spent);r.Finished=true;r.Tickets.Clear();GameWorld.Current.SaveRequested=true;
        World.broadcastToAllOnlinePlayers(hits[PICKS]>0
            ?new SystemMessage(M.THE_PRIZE_AMOUNT_FOR_THE_WINNER_OF_LOTTERY_S1_IS_S2_ADENA_WE_HAVE_S3_FIRST_PRIZE_WINNERS).addInt(r.Number).addLong(r.Prize).addLong(hits[PICKS])
            :new SystemMessage(M.THE_PRIZE_AMOUNT_FOR_LUCKY_LOTTERY_S1_IS_S2_ADENA_THERE_WAS_NO_FIRST_PRIZE_WINNER_IN_THIS_DRAWING_THEREFORE_THE_JACKPOT_WILL_BE_ADDED_TO_THE_NEXT_DRAWING).addInt(r.Number).addLong(r.Prize));
        clock=ThreadPool.schedule(()=>Begin(r.Number+1,r.Rest,r.Ends),MINUTE);
    }
    /// <summary>The place a ticket has won, 0 for none, and the money for it.</summary>
    internal static (int Place,long Prize) Check(ItemStack ticket)
    {
        if(Rounds.Find(r=>r.Number==ticket.Kind1) is not {Finished:true} r)return (0,0);
        return Right(MaskOf(ticket),r.Drawn) switch{0=>(0,0),5=>(1,r.Shares[0]),4=>(2,r.Shares[1]),3=>(3,r.Shares[2]),_=>(4,GeneralConfig.ALT_LOTTERY_2_AND_1_NUMBER_PRIZE)};
    }
    static bool Over(ItemStack ticket)=>Rounds.Find(r=>r.Number==ticket.Kind1)?.Finished==true;

    // The seller
    internal bool Link(Player p,Npc npc,string rest)
    {
        _=int.TryParse(rest,out int value);var picks=p.getScript<Picks>()??p.addScript(new Picks());
        bool Closed()
        {
            if(!Started)p.sendPacket(M.LOTTERY_TICKETS_ARE_NOT_CURRENTLY_BEING_SOLD);else if(!Selling)p.sendPacket(M.TICKETS_FOR_THE_CURRENT_LOTTERY_ARE_NO_LONGER_AVAILABLE);else return false;
            return true;
        }
        string file;string result="";
        switch(value)
        {
            case <0:return false;
            case 0:picks.All.Clear();file="-1";break;
            case <=21:
                if(Closed())return true;
                if(!picks.All.Remove(value)&&picks.All.Count<PICKS&&value<=NUMBERS)picks.All.Add(value);
                file="-5";break;
            case 22:
                if(Closed())return true;
                if(picks.All.Count<PICKS)return false;
                if(p.getAdena()<GeneralConfig.ALT_LOTTERY_TICKET_PRICE){p.sendPacket(M.YOU_DO_NOT_HAVE_ENOUGH_ADENA);return true;}
                if(p.P.Bag.Used()>=p.getInventoryLimit()){p.sendPacket(M.YOUR_INVENTORY_IS_FULL);return true;}
                if(!p.reduceAdena(ItemProcessType.FEE,GeneralConfig.ALT_LOTTERY_TICKET_PRICE,npc,true))return true;
                int mask=Mask(picks.All);round!.Prize+=GeneralConfig.ALT_LOTTERY_TICKET_PRICE;round.Tickets.Add(mask);picks.All.Clear();GameWorld.Current.SaveRequested=true;
                var made=ItemStack.Make(TICKET,1);made.Kind1=round.Number;made.Enchant=mask&0xFFFF;made.Kind2=mask>>16;p.P.Bag.Put(made);p.Changed();
                p.sendPacket(new SystemMessage(M.YOU_HAVE_EARNED_S1).addItemName(TICKET));file="-6";break;
            case 23:file="-3";break;
            case 24:file="-4";result=Results(p,npc);break;
            case 25:file="-2";break;
            default:
                if(p.P.Bag.Find(value) is not {Id:TICKET} ticket||!Over(ticket))return true;
                long won=Check(ticket).Prize;p.P.Bag.Take(ticket,1);p.Changed();p.sendPacket(new SystemMessage(M.S1_HAS_DISAPPEARED).addItemName(TICKET));
                if(won>0)p.addAdena(ItemProcessType.REWARD,won,npc,true);
                return true;
        }
        var html=new NpcHtmlMessage(npc.ObjectId);html.setFile(p,$"data/html/default/{npc.getId()}{file}.htm");
        if(file=="-5")
        {
            foreach(int n in picks.All)html.replace($"fore=\"L2UI.lottoNum{n:00}\" back=\"L2UI.lottoNum{n:00}a_check\"",$"fore=\"L2UI.lottoNum{n:00}a_check\" back=\"L2UI.lottoNum{n:00}\"");
            if(picks.All.Count==PICKS)html.replace("0\">Return","22\">Your lucky numbers have been selected above.");
        }
        var shown=round??Rounds.LastOrDefault();
        string Rate(double r)=>(r*100).ToString("0.0##",CultureInfo.InvariantCulture);
        foreach(var (key,text) in new (string,object)[]{("%result%",result),("%objectId%",npc.ObjectId),("%race%",shown?.Number??1),("%adena%",shown?.Prize??GeneralConfig.ALT_LOTTERY_PRIZE),("%ticket_price%",GeneralConfig.ALT_LOTTERY_TICKET_PRICE),
            ("%prize5%",Rate(GeneralConfig.ALT_LOTTERY_5_NUMBER_RATE)),("%prize4%",Rate(GeneralConfig.ALT_LOTTERY_4_NUMBER_RATE)),("%prize3%",Rate(GeneralConfig.ALT_LOTTERY_3_NUMBER_RATE)),("%prize2%",GeneralConfig.ALT_LOTTERY_2_AND_1_NUMBER_PRIZE),
            ("%enddate%",DateTimeOffset.FromUnixTimeMilliseconds(shown?.Ends??GameWorld.Millis).LocalDateTime.ToString("MMM d, yyyy",CultureInfo.InvariantCulture))})html.replace(key,text);
        p.sendPacket(html);p.sendPacket(ActionFailed.STATIC_PACKET);return true;
    }
    static string Results(Player p,Npc npc)
    {
        string text="";
        foreach(var i in p.P.Bag.Items.Where(i=>i.Id==TICKET&&Over(i)))
        {
            var (place,prize)=Check(i);
            text+=$"<a action=\"bypass -h npc_{npc.ObjectId}_Loto {i.Oid}\">{i.Kind1} Event Number {string.Join(' ',Numbers(MaskOf(i)))} {(place>0?$"- {places[place-1]} Prize {prize}a.":"")}</a><br>";
        }
        if(text=="")text="There has been no winning lottery ticket.<br>";
        if(Rounds.LastOrDefault(r=>r.Finished) is {} r)
            text=$"Round {r.Number} winning numbers: {string.Join(' ',Numbers(r.Drawn))}<br>Total jackpot: {r.Prize} adena<br>1st Prize: {r.Shares[0]} adena<br>2nd Prize: {r.Shares[1]} adena<br>3rd Prize: {r.Shares[2]} adena<br>4th Prize: {GeneralConfig.ALT_LOTTERY_2_AND_1_NUMBER_PRIZE} adena<br><br>"+text;
        return text;
    }
}
/// <summary>First and second count from 0, both are -1 and the odds negative for a race that never took place.</summary>
internal sealed class RaceResult{public int First {get;set;} public int Second {get;set;} public double Odds {get;set;}}
internal sealed class RaceRecord
{
    public List<RaceResult> History {get;set;}=[];
    public long[] Bets {get;set;}=new long[8];
}
/// <summary>The monster race of Dion: eighteen minutes to bet, then eight monsters run (Java MonsterRaceManager and RaceManager).</summary>
internal sealed class MonsterRace
{
    internal enum Phase {BETTING,WAITING,RUNNING,OVER}
    internal const int TICKET=4443,LANES=8;
    const int SEGMENTS=20,FIRST_RACER=31003,RACERS=24,CYCLE=1200;
    static readonly int[] prices=[100,500,1000,5000,10000,20000,50000,100000];
    internal static MonsterRace Own=>GameWorld.Current.Service<MonsterRace>();
    static RaceRecord Book=>GameWorld.Current.Save.Races;
    readonly (int Oid,Species Kind)[] racers=new (int,Species)[LANES];
    readonly int[][] speeds=[..Enumerable.Range(0,LANES).Select(_=>new int[SEGMENTS])];
    readonly double[] odds=new double[LANES];
    int first,second,tick=-1;
    internal Phase Stage {get;private set;}=Phase.OVER;
    internal int Number=>Book.History.Count+1;
    internal int Winner=>first;
    internal IReadOnlyList<double> Odds=>odds;
    bool open;
    sealed class Choice{internal int Lane,Price;}

    internal void Open()
    {
        if(!GeneralConfig.ALLOW_RACE)return;
        // A race cut short by a shutdown is void, its tickets are refunded in full.
        if(Book.Bets.Any(b=>b>0))Record(new(){First=-1,Second=-1,Odds=-1});
        open=true;ThreadPool.scheduleAtFixedRate(Second,0,1000);
    }
    static void Record(RaceResult r){Book.History.Add(r);Array.Clear(Book.Bets);GameWorld.Current.SaveRequested=true;}
    static void Tell(params ServerPacket[] all)
    {
        foreach(var p in ZoneManager.getInstance().All.Where(z=>z.Marks.Contains(ZoneId.MONSTER_TRACK)).SelectMany(z=>z.getPlayersInside()).Distinct().ToArray())foreach(var packet in all)p.sendPacket(packet);
    }
    SystemMessage About(M id)=>new SystemMessage(id).addInt(Number);
    void Second()
    {
        tick=(tick+1)%(CYCLE+1);
        switch(tick)
        {
            case 0:Prepare();Stage=Phase.BETTING;Tell(Field(-1,0),About(M.TICKETS_ARE_NOW_AVAILABLE_FOR_MONSTER_RACE_S1));break;
            case 300 or 600 or 840:Tell(About(M.NOW_SELLING_TICKETS_FOR_MONSTER_RACE_S1),new SystemMessage(M.TICKET_SALES_FOR_THE_MONSTER_RACE_WILL_END_IN_S1_MINUTE_S).addInt(tick==300?10:tick==600?5:1));break;
            case <900 when tick%30==0:Tell(About(M.TICKETS_ARE_NOW_AVAILABLE_FOR_MONSTER_RACE_S1));break;
            case 900:
                Stage=Phase.WAITING;long all=Book.Bets.Sum();
                for(int i=0;i<LANES;i++)odds[i]=Book.Bets[i]==0?0:Math.Max(1.25,all*.7/Book.Bets[i]);
                Tell(About(M.TICKETS_ARE_NOW_AVAILABLE_FOR_MONSTER_RACE_S1),About(M.TICKETS_SALES_ARE_CLOSED_FOR_MONSTER_RACE_S1_ODDS_ARE_POSTED));break;
            case 960 or 1020:Tell(new SystemMessage(M.MONSTER_RACE_S2_WILL_BEGIN_IN_S1_MINUTE_S).addInt(tick==960?2:1).addInt(Number));break;
            case 1050:Tell(About(M.MONSTER_RACE_S1_WILL_BEGIN_IN_30_SECONDS));break;
            case 1070:Tell(About(M.MONSTER_RACE_S1_IS_ABOUT_TO_BEGIN_COUNTDOWN_IN_FIVE_SECONDS));break;
            case >=1075 and <1080:Tell(new SystemMessage(M.THE_RACE_WILL_BEGIN_IN_S1_SECOND_S).addInt(1080-tick));break;
            case 1080:Stage=Phase.RUNNING;Tell(new SystemMessage(M.THEY_RE_OFF),new PlaySound(1,"S_Race",0,0,0,0,0),new PlaySound(0,"ItemSound2.race_start",0,0,0,0,0),Field(0,15322));break;
            case 1085:Tell(Field(13765,-1));break;
            case 1115:
                Stage=Phase.OVER;
                Tell(new SystemMessage(M.FIRST_PRIZE_GOES_TO_THE_PLAYER_IN_LANE_S1_SECOND_PRIZE_GOES_TO_THE_PLAYER_IN_LANE_S2).addInt(first+1).addInt(second+1),About(M.MONSTER_RACE_S1_IS_FINISHED));
                Record(new(){First=first,Second=second,Odds=odds[first]});break;
            case 1140:Tell([..racers.Select(r=>new RawPacket(Wire.Packet((int)ServerPackets.DELETE_OBJECT,r.Oid,0)))]);break;
        }
    }
    /// <summary>Draws the runners and how fast each is on every part of the track.</summary>
    void Prepare()
    {
        int[] ids=[..Enumerable.Range(FIRST_RACER,RACERS).OrderBy(_=>Rnd.nextDouble()).Take(LANES)];
        for(int i=0;i<LANES;i++)
        {
            racers[i]=(GameWorld.Current.NextId(),Zone.Types[ids[i]]);
            for(int j=0;j<SEGMENTS;j++)speeds[i][j]=j==SEGMENTS-1?100:Rnd.get(60)+65;
        }
        int[] order=[..Enumerable.Range(0,LANES).OrderBy(Time)];first=order[0];second=order[1];
    }
    internal double Time(int lane)=>speeds[lane].Sum(v=>1d/v);
    RawPacket Field(int a,int b)=>new(Wired.Plain(ServerPackets.MON_RACE_INFO,[a,b,LANES,..Enumerable.Range(0,LANES).SelectMany(i=>(object[])
        [racers[i].Oid,racers[i].Kind.Id+1000000,14107,181875+58*(7-i),-3566,12080,181875+58*(7-i),-3566,(double)racers[i].Kind.Height,(double)racers[i].Kind.Radius,120,..speeds[i].Select(v=>(object)(byte)(a==0?v:0)),0,0])]));

    // The race manager
    internal bool Link(Player p,Npc npc,string verb,string rest)
    {
        bool Back(M? why=null){if(why is {} m)p.sendPacket(m);npc.showChatWindow(p,0);return true;}
        bool Page(int n,params (string,object)[] says)
        {
            var html=new NpcHtmlMessage(npc.ObjectId);html.setFile(p,$"data/html/default/{npc.getId()}-{n}.htm");
            foreach(var (k,v) in says)html.replace(k,v);
            html.replace("%objectId%",npc.ObjectId);p.sendPacket(html);p.sendPacket(ActionFailed.STATIC_PACKET);return true;
        }
        (string,object)[] Names()=>[..Enumerable.Range(0,LANES).Select(i=>("Mob"+(i+1),(object)racers[i].Kind.Name))];
        string Two(double v)=>v.ToString("0.00",CultureInfo.InvariantCulture);
        _=int.TryParse(rest,out int val);
        switch(verb)
        {
            case "buyticket":
                if(!open||Stage!=Phase.BETTING)return Back(M.MONSTER_RACE_TICKETS_ARE_NO_LONGER_AVAILABLE);
                var mine=p.getScript<Choice>()??p.addScript(new Choice());
                if(val==0)mine.Lane=mine.Price=0;
                if(val==10&&mine.Lane==0||val==20&&mine.Lane==0&&mine.Price==0)val=0;
                if(val<0||val>21)return false;
                if(val<10)
                {
                    if(val>LANES)return false;
                    if(val>0)mine.Lane=val;
                    return Page(2,[..Names(),("No1",val==0?"":val),("1race",Number)]);
                }
                if(mine.Lane==0||val>=20&&mine.Price==0)return true;
                string name=racers[mine.Lane-1].Kind.Name;
                if(val<20)
                {
                    if(val-10>prices.Length)return false;
                    if(val>10)mine.Price=val-10;
                    return Page(3,("0place",mine.Lane),("Mob1",name),("0adena",val==10?"":prices[val-11]),("1race",Number));
                }
                int price=prices[mine.Price-1];
                if(val==20)return Page(4,("0place",mine.Lane),("Mob1",name),("0adena",price),("0tax",0),("0total",price),("1race",Number));
                if(p.P.Bag.Used()>=p.getInventoryLimit()){p.sendPacket(M.YOUR_INVENTORY_IS_FULL);return true;}
                if(!p.reduceAdena(ItemProcessType.FEE,price,npc,true))return true;
                var ticket=ItemStack.Make(TICKET,1);ticket.Enchant=Number;ticket.Kind1=mine.Lane;ticket.Kind2=price/100;p.P.Bag.Put(ticket);p.Changed();
                p.sendPacket(new SystemMessage(M.ACQUIRED_S1_S2).addInt(Number).addItemName(TICKET));
                Book.Bets[mine.Lane-1]+=price;GameWorld.Current.SaveRequested=true;mine.Lane=mine.Price=0;return Back();
            case "showodds":
                if(!open||Stage==Phase.BETTING)return Back(M.MONSTER_RACE_PAYOUT_INFORMATION_IS_NOT_AVAILABLE_WHILE_TICKETS_ARE_BEING_SOLD);
                return Page(5,[..Names(),..odds.Select((o,i)=>("Odd"+(i+1),(object)(o>0?o.ToString("0.0",CultureInfo.InvariantCulture):"&$804;"))),("1race",Number)]);
            case "showinfo":return !open||Page(6,Names());
            case "showtickets":
                if(!open)return Back();
                return Page(7,("%tickets%",string.Concat(p.P.Bag.Items.Where(i=>i.Id==TICKET&&i.Enchant!=Number).Select(i=>
                    $"<tr><td><a action=\"bypass -h npc_{npc.ObjectId}_ShowTicket {i.Oid}\">{i.Enchant} Race Number</a></td><td align=right><font color=\"LEVEL\">{i.Kind1}</font> Number</td><td align=right><font color=\"LEVEL\">{i.Kind2*100}</font> Adena</td></tr>"))));
            case "showticket" or "calculatewin":
                if(!open||p.P.Bag.Find(val) is not {Id:TICKET} held||Book.History.ElementAtOrDefault(held.Enchant-1) is not {} race)return Back();
                int bet=held.Kind2*100;double rate=race.Odds<0?1:held.Kind1==race.First+1?race.Odds:.01;
                if(verb=="showticket")return Page(8,("%raceId%",held.Enchant),("%lane%",held.Kind1),("%bet%",bet),("%firstLane%",race.Odds<0?"-":race.First+1),("%odd%",Two(rate)),("%ticketObjectId%",held.Oid));
                p.P.Bag.Take(held,1);p.Changed();p.sendPacket(new SystemMessage(M.S1_HAS_DISAPPEARED).addItemName(TICKET));p.addAdena(ItemProcessType.REWARD,(int)(bet*rate),npc,true);return Back();
            case "viewhistory":
                if(!open)return Back();
                return Page(9,("%infos%",string.Concat(Book.History.Select((h,i)=>(h,i)).Reverse().Take(7).Select(x=>x.h.Odds<0
                    ?$"<tr><td><font color=\"LEVEL\">{x.i+1}</font> th</td><td>-</td><td>-</td><td align=right><font color=00ffff>Refund</font></td></tr>"
                    :$"<tr><td><font color=\"LEVEL\">{x.i+1}</font> th</td><td><font color=\"LEVEL\">{x.h.First+1}</font> Lane </td><td><font color=\"LEVEL\">{x.h.Second+1}</font> Lane</td><td align=right><font color=00ffff>{Two(x.h.Odds)}</font> Times</td></tr>"))));
        }
        return false;
    }
}
