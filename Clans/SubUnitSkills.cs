using System.Xml.Linq;
namespace HighFiveQuests;
internal sealed partial class Clan
{
    public Dictionary<int,int> SquadSkills {get;set;}=[];
}
internal static class SubUnitSkills
{
    static readonly XElement Tree=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","Trade","subPledgeSkillTree.xml"));
    public static void Show(Player player)
    {
        if(player.getClan() is not {} clan)return;
        var rows=new List<int>();
        foreach(var s in Tree.Descendants("skill"))
        {
            int id=(int)s.Attribute("skillId")!,level=(int)s.Attribute("skillLevel")!;
            if(clan.Level<(int)s.Attribute("getLevel")!||level!=clan.SquadSkills.GetValueOrDefault(id)+1)continue;
            rows.AddRange([id,level,level,(int)s.Attribute("levelUpSp")!,0,0]);
        }
        if(rows.Count==0)player.sendPacket(SystemMessageId.THERE_ARE_NO_OTHER_SKILLS_TO_LEARN);
        else player.Pending.Add(Wire.Packet(144,3,rows.Count/6,rows.ToArray()));
    }
}
