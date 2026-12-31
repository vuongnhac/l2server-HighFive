namespace HighFiveQuests;
internal enum CompetitionType {CLASSED,NON_CLASSED,TEAMS}
internal sealed record Participant(Player Actor)
{
    public Player getPlayer()=>Actor;
}
internal abstract partial class Quest
{
    internal bool MatchResults;
    internal readonly HashSet<int> ItemTalk=[];
    protected void addItemTalkId(params int[] ids)=>ItemTalk.UnionWith(ids);
    public virtual string? onItemTalk(Item item,Player player)=>null;
    protected void addOlympiadMatchFinishId()=>MatchResults=true;
    public virtual void onOlympiadMatchFinish(Participant? winner,Participant? loser,CompetitionType type){}
}
internal sealed class OlympiadMatch(Player a,Player b,CompetitionType type)
{
    public static bool Enabled {get;set;}=true;
    bool ended;
    public bool Finish(Player winner)
    {
        if(!Enabled||ended||winner!=a&&winner!=b||a==b||!a.isNoble()||!b.isNoble()||a.getLevel()<75||b.getLevel()<75)return false;
        ended=true;
        Report(winner,winner==a?b:a,type);return true;
    }
    /// <summary>Tells every quest that follows the matches who won.</summary>
    internal static void Report(Player winner,Player loser,CompetitionType type)
    {
        foreach(var script in Quest.All.Where(q=>q.MatchResults))
            script.onOlympiadMatchFinish(new(winner),new(loser),type);
        winner.Dirty=loser.Dirty=true;
    }
}
