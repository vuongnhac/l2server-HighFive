using System.Xml.Linq;
namespace HighFiveQuests;

internal static class Penitent
{
    internal const int Pet=12564;
    public const int Manacles=4425;
    static readonly Dictionary<int,long> Levels=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","12564_Sin_Eater.xml"))
        .Descendants("stat").ToDictionary(row=>(int)row.Attribute("level")!,
            row=>(long)row.Elements("set").Single(s=>(string?)s.Attribute("name")=="exp").Attribute("val")!);

    public static void Toggle(Player actor,ScriptScene scene)
    {
        if(actor.hasSummon())
        {
            if(actor.Summon!.Id!=Pet)return;
            actor.Summon.deleteMe();
            actor.Summon=null;
            return;
        }
        if(actor.P.Bag.GetValueOrDefault(Manacles)<1)return;
        var unit=scene.Spawn(Pet,actor.Position,true,0);
        if(unit.Removed)return;
        if(actor.P.PenitentLevel==0)actor.P.PenitentLevel=actor.getLevel();
        unit.Owner=actor;
        unit.setRunning();
        unit.setIntentionFollow(actor);
        actor.Summon=unit;
    }
    public static long Award(Player actor,long amount)
    {
        var progress=actor.P;
        if(!actor.hasSummon()||actor.Summon!.Id!=Pet||actor.Summon.InstanceId!=actor.getInstanceId()
            ||progress.Bag.GetValueOrDefault(Manacles)<1)return amount;
        progress.PenitentXp+=amount;
        while(Levels.TryGetValue(progress.PenitentLevel,out long next))
        {
            long cost=next-Levels.GetValueOrDefault(progress.PenitentLevel-1);
            if(cost<=0||progress.PenitentXp<cost)break;
            progress.PenitentXp-=cost;
            progress.PenitentLevel++;
        }
        return 0;
    }
}
