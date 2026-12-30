namespace HighFiveQuests;

internal sealed partial class Clan
{
    public bool Academy {get;set;}
}
internal sealed partial class ClanRegistry
{
    internal Player? Find(int id)=>online.GetValueOrDefault(id);
    internal bool Sponsor(Player leader,int mode,string first,string second)
    {
        if(!leader.isClanLeader()||leader.Guild is not {Academy:true} clan)return false;
        Player? Lookup(string name)=>clan.Online.Values.FirstOrDefault(p=>p.Name.Equals(name,StringComparison.OrdinalIgnoreCase));
        var trainee=Lookup(first);
        var sponsor=Lookup(second);
        if(trainee==null||sponsor==null||trainee==sponsor)return false;
        if(sponsor.P.AcademyMember)(trainee,sponsor)=(sponsor,trainee);
        if(!trainee.P.AcademyMember||sponsor.P.AcademyMember)return false;
        if(mode==0)
        {
            if(trainee.P.Sponsor!=sponsor.getObjectId())return false;
            Unpair(trainee);
        }
        else
        {
            if(mode!=1||trainee.P.Sponsor!=0||sponsor.P.Apprentice!=0)return false;
            trainee.P.Sponsor=sponsor.getObjectId();
            sponsor.P.Apprentice=trainee.getObjectId();
        }
        return true;
    }
    void Unpair(Player p)
    {
        if(roster.TryGetValue(p.P.Sponsor,out var sponsor))sponsor.Apprentice=0;
        if(roster.TryGetValue(p.P.Apprentice,out var trainee))trainee.Sponsor=0;
        p.P.Apprentice=p.P.Sponsor=0;
    }
    static bool AcademyEligible(Player p,Clan c)=>c.Academy&&p.getLevel()<40&&p.classTier()<2;
}
