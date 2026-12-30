namespace HighFiveQuests;
internal sealed class TerritoryWarSuperClassLoader
{
    readonly Dictionary<int,TerritoryWarSuperClass> sides=[],defense=[],classes=[];
    public TerritoryWarSuperClassLoader(IEnumerable<Quest> scripts)
    {
        foreach(var rule in scripts.OfType<TerritoryWarSuperClass>().OrderBy(q=>q.Id))
        {
            if(rule.Id is >=717 and <=725)sides.Add(rule.TERRITORY_ID,rule);
            if(rule.Id is >=729 and <=733)defense.Add(rule.Id,rule);
            if(rule.Id is >=734 and <=738)
                foreach(int id in rule.CLASS_IDS)classes[id]=rule;
        }
    }
    public IReadOnlyDictionary<int,TerritoryWarSuperClass> getForTheSakeScripts()=>sides;
    public IReadOnlyDictionary<int,TerritoryWarSuperClass> getProtectTheScripts()=>defense;
    public IReadOnlyDictionary<int,TerritoryWarSuperClass> getKillTheScripts()=>classes;
    public void Enter(Player player,int side)
    {
        if(side is <81 or >89)throw new ArgumentOutOfRangeException(nameof(side));
        player.P.War.Side=side;
        var quest=sides[side];
        quest.getQuestState(player,true)!.startQuest();
    }
    public void Leave(Player player)
    {
        if(sides.TryGetValue(player.P.War.Side,out var quest))quest.getQuestState(player,false)?.exitQuest(false);
        foreach(var rule in defense.Values)rule.getQuestState(player,false)?.exitQuest(false);
        player.Clans?.Battle.Release(player);player.P.War.Side=0;player.P.War.Destroyed.Clear();
    }
    public void Death(Player killer,Player victim)
    {
        if(killer==victim||victim.getLevel()<61||killer.P.War.Side==victim.P.War.Side||
           killer.P.War.Side is <81 or >89||victim.P.War.Side is <81 or >89)return;
        var rule=classes.GetValueOrDefault(victim.getClassId());
        if(rule==null)return;
        foreach(var member in (killer.Group?.getMembers()??[killer]).Distinct())
        {
            if(member.P.War.Side is <81 or >89||member.P.War.Side==victim.P.War.Side||
                member.getInstanceId()!=killer.getInstanceId()||
                LocationUtil.Distance(killer.Position,member.Position,false)>2000)continue;
            rule.Credit(member);
        }
        TerritoryWarSuperClass.Honor(killer);
        TerritoryWarSuperClass.Mercenary(killer,false);
        victim.Clans?.Battle.Release(victim);
        killer.P.War.Points++;
    }
}
