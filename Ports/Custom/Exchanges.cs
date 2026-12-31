using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>Two musicians press musical scores into echo crystals for 200 adena. The score is not used up.</summary>
internal sealed class EchoCrystals:WorldScript
{
    const int COST=200;
    /// <summary>Score to crystal and the pages for success, too little adena and no score.</summary>
    static readonly Dictionary<int,(int Crystal,string Done,string Poor,string Missing)> scores=new()
    {
        [4410]=(4411,"01","02","03"),[4409]=(4412,"04","05","06"),[4408]=(4413,"07","08","09"),[4420]=(4414,"10","11","12"),
        [4421]=(4415,"13","14","15"),[4419]=(4417,"16","05","06"),[4418]=(4416,"17","05","06")
    };
    EchoCrystals(){int[] musicians=[31042,31043];addStartNpc(musicians);addTalkId(musicians);}
    public override string? onEvent(string @event,Npc? npc,Player? player)
    {
        if(npc==null||player==null||!int.TryParse(@event,out int score)||!scores.TryGetValue(score,out var s))return null;
        string page=s.Done;
        if(!hasQuestItems(player,score))page=s.Missing;
        else if(player.getAdena()<COST)page=s.Poor;
        else{takeItems(player,57,COST);giveItems(player,s.Crystal,1);}
        return $"{npc.getId()}-{page}.htm";
    }
    public override string? onTalk(Npc npc,Player talker)=>"1.htm";
}
/// <summary>Guild masters exchange coupons for shadow weapons.</summary>
internal sealed class ShadowWeapons:WorldScript
{
    const int COUPON_D=8869,COUPON_C=8870;
    static readonly int[] masters=[
        30037,30066,30070,30109,30115,30120,30174,30175,30176,30187,30191,30195,30288,30289,30290,30297,30373,30462,30474,30498,
        30499,30500,30503,30504,30505,30508,30511,30512,30513,30594,30595,30676,30677,30681,30685,30687,30689,30694,30699,30704,
        30845,30847,30849,30854,30857,30862,30865,30894,30897,30900,30905,30910,30913,31269,31272,31276,31279,31285,31288,31314,
        31317,31321,31324,31326,31328,31331,31334,31336,31755,31958,31961,31965,31968,31974,31977,31996,32092,32093,32094,32095,
        32096,32097,32098,32193,32196,32199,32202,32205,32206,32209,32210,32213,32214,32217,32218,32221,32222,32225,32226,32229,
        32230,32233,32234];
    ShadowWeapons(){addStartNpc(masters);addTalkId(masters);}
    public override string? onTalk(Npc npc,Player talker)=>(hasQuestItems(talker,COUPON_D),hasQuestItems(talker,COUPON_C)) switch
    {
        (true,true)=>"exchange_both.html",(true,false)=>"exchange_d.html",(false,true)=>"exchange_c.html",_=>"exchange_no.html"
    };
}
