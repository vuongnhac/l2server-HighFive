namespace HighFiveQuests;

internal static class GameClock
{
    public static bool Night(DateTime local)=>local.Hour%4==0;
    public static bool Exchange(DateTime local)=>local.Hour>=20;
}
internal record MinionHolder(int Id)
{
    public int getId()=>Id;
}
internal sealed partial class Npc
{
    public IEnumerable<MinionHolder> Minions(string group)
    {
        if(Body==null)yield break;
        foreach(var (id,count) in Body.T.Packs.GetValueOrDefault(group)??[])
            for(int i=0;i<count;i++)yield return new(id);
    }
    public void RemoveMinions()
    {
        if(Context==null)return;
        foreach(var n in Context.Units.Values)
            if(n.Summoner==this||n.Body?.Home.Leader==getObjectId())n.deleteMe();
    }
    public void setSeeThroughSilentMove(bool value){if(Body!=null)Body.DetectSilent=value;}
    public void setUndying(bool value){if(Body!=null)Body.Undying=value;}
    public void setShowSummonAnimation(bool value){if(Body!=null)Body.ShowSummon=value;}
    public void setLethalable(bool value){if(Body!=null)Body.Lethalable=value;}
    public void setRandomWalking(bool value){if(Body!=null)Body.RandomWalking=value;}
    public void setOnKillDelay(int delay){if(Body!=null)Body.KillDelay=Math.Max(0,delay);}
}
internal abstract partial class Quest
{
    protected Npc addMinion(Npc owner,int id)
    {
        var n=addSpawn(owner,id,owner.getLocation(),true,0);
        if(n.Body is {} unit)
        {
            unit.Home=unit.Home with{Leader=owner.getObjectId()};
            unit.NoRespawn=true;
        }
        return n;
    }
}

internal sealed class ExQuestNpcLogList(int questId)
{
    readonly List<(int Id,int Count)> entries=[];
    public void addNpc(int id,int count)=>entries.Add((id,count));
    public byte[] Encode()
    {
        List<object> fields=[questId,checked((byte)entries.Count)];
        foreach(var (id,count) in entries)fields.AddRange([id+1000000,(byte)0,count]);
        return WorldPackets.Extended(ServerPackets.EX_QUEST_NPC_LOG_LIST,fields.ToArray());
    }
}

internal sealed partial class Npc
{
    public bool isInCombat()=>Body?.Aggro==true||Rival is {Removed:false};
    public List<Npc> Nearby(int range,bool monsters)=>Context?.Visible()
        .Where(m=>m.Id!=getObjectId()&&(!monsters||m.T.Hostile)&&LocationUtil.Distance(getLocation(),new(m.X,m.Y,m.Z),true)<=range)
        .Select(m=>Context.Wrap(m)).ToList()??[];
    public List<Player> NearbyPlayers(int range)=>Context?.Viewer is {} p&&p.getInstanceId()==InstanceId&&calculateDistance3D(p)<=range?[p]:[];
}
internal sealed partial class ScriptScene
{
    public Func<IEnumerable<Mob>> Visible=()=>[];
    public Player? Viewer;
}
