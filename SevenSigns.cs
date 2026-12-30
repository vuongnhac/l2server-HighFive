namespace HighFiveQuests;

internal sealed class SevenSigns
{
    public const int CABAL_NULL=0,CABAL_DUSK=1,CABAL_DAWN=2;
    public const int SEAL_AVARICE=1,SEAL_GNOSIS=2,SEAL_STRIFE=3;
    public const int PERIOD_COMP_RECRUITING=0,PERIOD_COMPETITION=1,PERIOD_COMP_RESULTS=2,PERIOD_SEAL_VALIDATION=3;
    public const int ORATOR_NPC_ID=31094,PREACHER_NPC_ID=31093;
    internal DateTime? OverrideTime;
    static readonly DateTime epoch=new(2024,1,1,18,0,0);
    readonly Dictionary<int,Progress> people=[];
    public void Register(int id,Progress progress)=>people[id]=progress;
    DateTime Now=>OverrideTime??DateTime.Now;
    /// <summary>Whether the seals are valid at a moment.</summary>
    internal static bool ValidAt(DateTime at)=>((at-epoch).TotalMinutes%20160+20160)%20160>=10095;
    int Cycle=>(int)Math.Floor((Now-epoch).TotalDays/14);
    public int getCurrentPeriod()
    {
        double minutes=(Now-epoch.AddDays(Cycle*14)).TotalMinutes;
        return minutes switch{<15=>0,<10080=>1,<10095=>2,_=>3};
    }
    public bool isSealValidationPeriod()=>getCurrentPeriod()==PERIOD_SEAL_VALIDATION;
    public bool isCompetitionPeriod()=>getCurrentPeriod()==PERIOD_COMPETITION;
    public bool Enroll(int id,int side,int seal)
    {
        if(getCurrentPeriod()>1||side is <1 or >2||seal is <1 or >3||
            !people.TryGetValue(id,out var p)||getPlayerCabal(id)!=0)return false;
        p.SignCycle=Cycle;p.Cabal=side;p.Seal=seal;p.SignScore=p.SignStones=0;
        return true;
    }
    public int getPlayerCabal(int id)=>people.TryGetValue(id,out var p)&&p.SignCycle==Cycle?p.Cabal:0;
    public int getPlayerSeal(int id)=>people.TryGetValue(id,out var p)&&p.SignCycle==Cycle?p.Seal:0;
    public bool Deposit(int id,int item,int amount)
    {
        int weight=item switch{6360=>3,6361=>5,6362=>10,_=>0};
        if(!isCompetitionPeriod()||getPlayerCabal(id)==0||weight==0||amount<=0)return false;
        var p=people[id];
        if(p.Bag.GetValueOrDefault(item)<amount||p.SignScore+weight*(long)amount>1000000)return false;
        p.Grant(item,-amount);p.SignScore+=weight*amount;p.SignStones+=amount;return true;
    }
    /// <summary>The number of the competition, from one.</summary>
    internal int Round=>Cycle+1;
    IEnumerable<Progress> Side(int team)=>people.Values.Where(p=>p.SignCycle==Cycle&&p.Cabal==team);
    internal long Score(int team)=>Side(team).Sum(p=>(long)p.SignScore);
    internal int Members(int team)=>Side(team).Count();
    /// <summary>Members of a side who fight for one seal.</summary>
    internal int Choosing(int seal,int team)=>Side(team).Count(p=>p.Seal==seal);
    internal int Stones(int id)=>people.TryGetValue(id,out var p)&&p.SignCycle==Cycle?p.SignStones:0;
    public int getCabalHighestScore()
    {
        long diff=Score(CABAL_DAWN)-Score(CABAL_DUSK);
        return diff>0?CABAL_DAWN:diff<0?CABAL_DUSK:CABAL_NULL;
    }
    public int getSealOwner(int seal)
    {
        if(!isSealValidationPeriod())return 0;
        int side=getCabalHighestScore();
        if(side==0)return 0;
        var team=people.Values.Where(p=>p.SignCycle==Cycle&&p.Cabal==side).ToList();
        return team.Count(p=>p.Seal==seal)*100>=35*team.Count?side:0;
    }
}

internal sealed class SignsPriest:NpcScript
{
    public SignsPriest()=>addStartNpc(Zone.Types.Values.Where(n=>n.Kind is "DawnPriest" or "DuskPriest").Select(n=>n.Id).ToArray());
    static int Side(Npc npc)=>Zone.Types[npc.Id].Kind=="DawnPriest"?2:1;
    public override string onTalk(Npc n,Player p)
    {
        int id=p.getObjectId();
        var signs=Scene.Signs;
        string body=$"Seven Signs — phase {signs.getCurrentPeriod()}<br>";
        if(signs.getPlayerCabal(id)==0&&signs.getCurrentPeriod()<2&&p.classTier()>0)
        {
            if(Side(n)==2)body+="Dawn entry costs a Lord's Certificate or 50,000 Adena.<br>";
            string[] names=["Avarice","Gnosis","Strife"];
            for(int i=1;i<=3;i++)body+=$"<a action=\"bypass Script SignsPriest enroll {i}\">Join for {names[i-1]}</a><br>";
        }
        if(signs.isCompetitionPeriod()&&signs.getPlayerCabal(id)==Side(n))
        {
            body+=$"Contribution {p.P.SignScore}<br>";
            foreach(var item in new[]{6360,6361,6362})
            {
                var count=p.P.Bag.GetValueOrDefault(item);
                if(count>0)body+=$"<a action=\"bypass Script SignsPriest stones {item} {count}\">Deposit {count} stones (item {item})</a><br>";
            }
        }
        return "<html><body>"+body+"</body></html>";
    }
    public override string onEvent(string evt,Npc n,Player p)
    {
        var args=evt.Split(' ');
        if(!Starts.Contains(n.Id))return "Invalid priest.";
        int id=p.getObjectId(),side=Side(n);
        if(args is ["enroll",var seal]&&int.TryParse(seal,out int choice)&&p.classTier()>0)
        {
            int fee=p.P.Bag.GetValueOrDefault(6388)>0?6388:57;
            int count=fee==57?50000:1;
            if(side==2&&p.P.Bag.GetValueOrDefault(fee)<count)return "Insufficient funds.";
            if(Scene.Signs.Enroll(id,side,choice)&&side==2)p.P.Grant(fee,-count);
        }
        else if(args is ["stones",var item,var number]&&int.TryParse(item,out int stone)&&int.TryParse(number,out int amount)
            &&Scene.Signs.getPlayerCabal(id)==side&&!Scene.Signs.Deposit(id,stone,amount))return "Check inventory and contribution limit.";
        return onTalk(n,p);
    }
}
