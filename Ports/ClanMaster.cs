using System.Xml.Linq;
namespace HighFiveQuests;
internal sealed class ClanMaster:NpcScript
{
    public ClanMaster(){addStartNpc(30026,30031,30037,30066,30070,30109,30115,30120,30154,30174,
		30175,30176,30187,30191,30195,30288,30289,30290,30297,30358,
		30373,30462,30474,30498,30499,30500,30503,30504,30505,30508,
		30511,30512,30513,30520,30525,30565,30594,30595,30676,30677,
		30681,30685,30687,30689,30694,30699,30704,30845,30847,30849,
		30854,30857,30862,30865,30894,30897,30900,30905,30910,30913,
		31269,31272,31276,31279,31285,31288,31314,31317,31321,31324,
		31326,31328,31331,31334,31336,31755,31958,31961,31965,31968,
		31974,31977,31996,32092,32093,32094,32095,32096,32097,32098,
		32145,32146,32147,32150,32153,32154,32157,32158,32160,32171,
		32193,32196,32199,32202,32205,32206,32209,32210,32213,32214,
		32217,32218,32221,32222,32225,32226,32229,32230,32233,32234);addTalkId(Starts.ToArray());}
    static readonly XElement[] skills=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","pledgeSkillTree.xml")).Descendants("skill").ToArray();
    static string? ListSkills(Player p)
    {
        if(!p.isClanLeader())return "NotClanLeader.htm";
        var c=p.Guild!;
        var options=skills.Where(s=>(int)s.Attribute("getLevel")!<=c.Level&&(int)s.Attribute("skillLevel")! == c.PledgeSkills.GetValueOrDefault((int)s.Attribute("skillId")!)+1).ToArray();
        if(options.Length==0)return "NoMoreSkills.htm";
        string[] ranks=["VAGABOND","VASSAL","APPRENTICE","HEIR","KNIGHT","ELDER","BARON","VISCOUNT","COUNT","MARQUIS","DUKE","GRAND_DUKE","DISTINGUISHED_KING","EMPEROR"];
        var fields=new List<object>{2,options.Length};
        foreach(var s in options){
            int level=(int)s.Attribute("skillLevel")!;
            fields.AddRange([(int)s.Attribute("skillId")!,level,level,(int?)s.Attribute("levelUpSp")??0,Array.IndexOf(ranks,s.Element("socialClass")?.Value)]);
        }
        p.Pending.Add(Wire.Packet(144,fields.ToArray()));
        return null;
    }
    public override string onTalk(Npc npc,Player player)=>"9000-01.htm";
    public override string? onEvent(string evt,Npc npc,Player p)
    {
        if(evt.StartsWith("9000-")&&evt.EndsWith(".htm")&&Path.GetFileName(evt)==evt)
        {
            if(!p.isClanLeader()){
                if(evt is "9000-03.htm" or "9000-04.htm" or "9000-05.htm")return evt.Replace(".htm","-no.htm");
                if(evt is "9000-07.htm" or "9000-12a.htm" or "9000-12b.htm" or "9000-13a.htm" or "9000-13b.htm" or "9000-14a.htm" or "9000-14b.htm" or "9000-15.htm")return "9000-07-no.htm";
            }
            return evt;
        }
        if(evt=="learn_clan_skills")return ListSkills(p);
        if(evt is "cancel_clan_leader_change" or "dissolve_clan" or "recover_clan"||evt.StartsWith("change_clan_leader "))
            return p.Clans?.ManageLeadership(p,evt,UtcMillis());
        if(evt.StartsWith("create_clan ",StringComparison.Ordinal))
            return p.Clans?.Create(p,evt[12..])==true?"Clan created.":"Clan creation failed.";
        if(evt=="academy"&&p.isClanLeader()&&p.Guild is {Level:>=5,Academy:false} c){c.Academy=true;return "Academy created.";}
        if(evt.Split(' ')[0] is "create_academy" or "rename_pledge" or "create_royal" or "create_knight" or "assign_subpl_leader")return p.Clans?.ManageUnit(p,evt)==true?"Unit updated.":"Check unit name, rank, officer and reputation.";
        if(evt=="increase_clan_level")
            return p.Guild?.Promote(p)==true?"Clan level increased.":"Check leader, SP and item requirements.";
        return null;
    }
}
