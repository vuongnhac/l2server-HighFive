using System.Xml.Linq;
namespace HighFiveQuests;
internal sealed class PowerStrikeTrainer:NpcScript
{
    public PowerStrikeTrainer()=>addTalkId(Zone.Types.Values.Where(t=>t.Kind=="Trainer").Select(t=>t.Id).ToArray());
    public override string? onTalk(Npc n,Player p)
    {
        int cost=p.PowerStrikeCost;
        if(cost<=0||p.getLevel()<5||p.P.PowerStrike)return getNoQuestMsg(p);
        return $"<html><body>Power Strike Lv. 1<br>Level 5, {cost} SP<br><a action=\"bypass -h Script PowerStrikeTrainer learn\">Learn Power Strike</a></body></html>";
    }
    public override string? onEvent(string evt,Npc n,Player p)
    {
        int cost=p.PowerStrikeCost;
        if(evt!="learn"||!Talk.Contains(n.Id)||cost<=0||p.getLevel()<5||p.P.PowerStrike||p.P.Sp<cost)return getNoQuestMsg(p);
        p.P.Sp-=cost;p.P.PowerStrike=true;
        p.Pending.Add(WorldPackets.Skills(new Hero(p.getObjectId(),p.Name,0,p.InitialJob,0,0,0,0,0,0){Progress=p.P}));
        return "<html><body>Power Strike Lv. 1 learned.</body></html>";
    }
}
