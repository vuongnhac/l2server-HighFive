namespace HighFiveQuests;

/// <summary>The best party of one level range at the Festival of Darkness, for one side.</summary>
internal sealed class FestivalScore
{
    public long At {get;set;}
    public int Score {get;set;}
    public List<string> Members {get;set;}=[];
}
/// <summary>What the world remembers of the Seven Signs between two starts of the server.</summary>
internal sealed class SignsRecord
{
    public const int UNKNOWN=int.MinValue;
    public int Cycle {get;set;}=UNKNOWN;
    public int Period {get;set;}
    /// <summary>The side that won the last competition.</summary>
    public int Winner {get;set;}
    /// <summary>Who holds each seal, by its number.</summary>
    public int[] Owners {get;set;}=new int[4];
    /// <summary>Points from the Festival of Darkness, by side.</summary>
    public int[] Festival {get;set;}=new int[3];
    public int FestivalRound {get;set;}
    /// <summary>Ancient adena collected for the winners of each level range.</summary>
    public int[] Bonuses {get;set;}=new int[5];
    /// <summary>By cycle: the five level ranges of Dusk, then those of Dawn.</summary>
    public Dictionary<int,FestivalScore[]> Scores {get;set;}=[];
}
/// <summary>
/// The contest between Dawn and Dusk (Java SevenSigns). The clock alone decides which period it is; whoever asks first
/// after a change settles what the change means, and the shared world announces it.
/// </summary>
internal sealed class SevenSigns
{
    public const int CABAL_NULL=0,CABAL_DUSK=1,CABAL_DAWN=2;
    public const int SEAL_AVARICE=1,SEAL_GNOSIS=2,SEAL_STRIFE=3;
    public const int PERIOD_COMP_RECRUITING=0,PERIOD_COMPETITION=1,PERIOD_COMP_RESULTS=2,PERIOD_SEAL_VALIDATION=3;
    public const int ORATOR_NPC_ID=31094,PREACHER_NPC_ID=31093;
    /// <summary>Percent of a side that must fight for a seal to keep it, and to take it.</summary>
    internal const int RETAIN=10,CLAIM=35;
    internal DateTime? OverrideTime;
    static readonly DateTime epoch=new(2024,1,1,18,0,0);
    static readonly int[] ends=[15,10080,10095,20160];
    readonly Dictionary<int,Progress> people=[];
    SignsRecord book=new();
    internal SignsRecord Book {get{Settle();return book;}}
    /// <summary>Periods that ended since somebody last looked, the oldest first.</summary>
    internal readonly Queue<int> Ended=new();
    /// <summary>Continues what an earlier run of the server wrote down.</summary>
    internal void Continue(SignsRecord saved)=>book=saved;
    public void Register(int id,Progress progress)=>people[id]=progress;
    DateTime Now=>OverrideTime??DateTime.Now;
    /// <summary>Whether the seals are valid at a moment.</summary>
    internal static bool ValidAt(DateTime at)=>((at-epoch).TotalMinutes%20160+20160)%20160>=10095;

    (int Cycle,int Period,double Minutes) Clock()
    {
        int cycle=(int)Math.Floor((Now-epoch).TotalDays/14);
        double minutes=(Now-epoch.AddDays(cycle*14)).TotalMinutes;
        return (cycle,Array.FindIndex(ends,e=>minutes<e),minutes);
    }
    internal long MillisToChange {get{var (_,period,minutes)=Clock();return (long)((ends[period]-minutes)*60000);}}
    void Settle()
    {
        var (cycle,period,_)=Clock();
        if(book.Cycle==cycle&&book.Period==period)return;
        if(book.Cycle==SignsRecord.UNKNOWN||cycle<book.Cycle||cycle==book.Cycle&&period<book.Period)
        {
            // The first look ever, or a clock that was set back.
            bool known=book.Cycle!=SignsRecord.UNKNOWN;book.Cycle=cycle;book.Period=period;
            if(known)Array.Clear(book.Owners);
            if(period>=PERIOD_COMP_RESULTS)Decide();
            return;
        }
        while(book.Cycle!=cycle||book.Period!=period)Next();
    }
    void Next()
    {
        int over=book.Period;
        switch(over)
        {
            case PERIOD_COMPETITION:Decide();book.Period++;break;
            case PERIOD_SEAL_VALIDATION:
                book.Period=PERIOD_COMP_RECRUITING;book.Cycle++;Array.Clear(book.Festival);Array.Clear(book.Bonuses);book.FestivalRound=0;break;
            default:book.Period++;break;
        }
        Ended.Enqueue(over);
    }
    /// <summary>The competition is over: the winner is written down and the seals change hands.</summary>
    void Decide()
    {
        int ahead=Leader();
        for(int seal=1;seal<=3;seal++)book.Owners[seal]=Heir(book.Owners[seal],ahead,side=>Share(seal,side));
        book.Winner=ahead;
    }
    /// <summary>Whom a seal goes to: the side ahead takes it with 35 percent, whoever holds it keeps it with 10.</summary>
    internal static int Heir(int owner,int ahead,Func<int,int> share)
    {
        if(ahead!=0&&ahead!=owner&&share(ahead)>=CLAIM)return ahead;
        return owner!=0&&share(owner)>=RETAIN?owner:0;
    }
    /// <summary>Percent of a side that fights for a seal.</summary>
    int Share(int seal,int side){int all=Side(side).Count();return all==0?0:(int)MathF.Floor((float)Side(side).Count(p=>p.Seal==seal)/all*100+.5f);}

    public int getCurrentPeriod(){Settle();return book.Period;}
    public bool isSealValidationPeriod()=>getCurrentPeriod()==PERIOD_SEAL_VALIDATION;
    public bool isCompetitionPeriod()=>getCurrentPeriod()==PERIOD_COMPETITION;
    public bool isCompResultsPeriod()=>getCurrentPeriod()==PERIOD_COMP_RESULTS;
    public int getPreviousWinner(){Settle();return book.Winner;}
    int Cycle{get{Settle();return book.Cycle;}}
    /// <summary>The number of the competition, from one.</summary>
    internal int Round=>Cycle+1;

    // Members
    Progress? Member(int id)=>people.TryGetValue(id,out var p)&&p.SignCycle==Cycle?p:null;
    public bool Enroll(int id,int side,int seal)
    {
        if(getCurrentPeriod()>PERIOD_COMPETITION||side is <1 or >2||seal is <1 or >3||!people.TryGetValue(id,out var p)||getPlayerCabal(id)!=0)return false;
        p.SignCycle=Cycle;p.Cabal=side;p.Seal=seal;p.SignScore=0;
        return true;
    }
    public int getPlayerCabal(int id)=>Member(id)?.Cabal??0;
    public int getPlayerSeal(int id)=>Member(id)?.Seal??0;
    internal int Contributed(int id)=>Member(id)?.SignScore??0;
    /// <summary>Whether somebody ever took part.</summary>
    internal bool Known(int id)=>people.TryGetValue(id,out var p)&&p.SignCycle!=-1;
    internal static int Worth(int stone)=>stone switch{6360=>3,6361=>5,6362=>10,_=>0};
    /// <summary>Hands in seal stones. Each is worth as much ancient adena, should the side win.</summary>
    public bool Deposit(int id,int item,int amount)
    {
        int weight=Worth(item);
        if(!isCompetitionPeriod()||getPlayerCabal(id)==0||weight==0||amount<=0)return false;
        var p=people[id];
        if(p.Bag.GetValueOrDefault(item)<amount||p.SignScore+weight*(long)amount>HighFiveWorld.FeatureConfig.ALT_MAXIMUM_PLAYER_CONTRIB)return false;
        p.Grant(item,-amount);p.SignScore+=weight*amount;p.SignStones+=amount;p.SignAdena+=weight*amount;return true;
    }
    internal int Stones(int id)=>people.GetValueOrDefault(id)?.SignStones??0;
    /// <summary>Ancient adena waiting for somebody. It stays until it is fetched, also into later competitions.</summary>
    internal int Waiting(int id)=>people.GetValueOrDefault(id)?.SignAdena??0;
    internal int Fetch(int id)
    {
        if(!people.TryGetValue(id,out var p))return 0;
        int due=p.SignAdena;p.SignAdena=p.SignStones=0;return due;
    }

    // Scores
    IEnumerable<Progress> Side(int team)=>people.Values.Where(p=>p.SignCycle==book.Cycle&&p.Cabal==team);
    internal long Score(int team){Settle();return Side(team).Sum(p=>(long)p.SignScore);}
    internal int Festival(int team){Settle();return team==0?0:book.Festival[team];}
    internal int Members(int team){Settle();return Side(team).Count();}
    /// <summary>Members of a side who fight for one seal.</summary>
    internal int Choosing(int seal,int team){Settle();return Side(team).Count(p=>p.Seal==seal);}
    /// <summary>Part of the 500 points for seal stones a side has.</summary>
    internal int StonePoints(int team){Settle();return Stoned(team);}
    int Stoned(int team)
    {
        float all=Side(CABAL_DAWN).Sum(p=>(long)p.SignScore)+Side(CABAL_DUSK).Sum(p=>(long)p.SignScore);
        return (int)MathF.Floor(Side(team).Sum(p=>(long)p.SignScore)/(all==0?1:all)*500+.5f);
    }
    internal int Points(int team){Settle();return Stoned(team)+book.Festival[team];}
    int Leader()
    {
        int diff=Stoned(CABAL_DAWN)+book.Festival[CABAL_DAWN]-Stoned(CABAL_DUSK)-book.Festival[CABAL_DUSK];
        return diff>0?CABAL_DAWN:diff<0?CABAL_DUSK:CABAL_NULL;
    }
    public int getCabalHighestScore(){Settle();return Leader();}
    public int getSealOwner(int seal){Settle();return book.Owners[seal];}
    /// <summary>A party beat the best of the other side. What one side gains the other loses, if it has as much.</summary>
    internal void Celebrate(int side,int points)
    {
        Settle();int other=3-side;book.Festival[side]+=points;
        if(book.Festival[other]>=points)book.Festival[other]-=points;
    }
    /// <summary>The best scores of this cycle: the ranges of Dusk, then those of Dawn.</summary>
    internal FestivalScore[] Scores
    {
        get
        {
            Settle();
            if(!book.Scores.TryGetValue(book.Cycle,out var all))book.Scores[book.Cycle]=all=[..Enumerable.Range(0,10).Select(_=>new FestivalScore())];
            return all;
        }
    }
}
