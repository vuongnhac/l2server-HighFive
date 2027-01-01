namespace HighFiveQuests;
internal sealed class ScriptGlobals:Dictionary<string,long>
{
    HellboundEngine? island;
    internal HellboundEngine Island(IEnumerable<HellboundEngine> legacy)=>island??=HellboundEngine.Attach(this,legacy);
    public int DestructionStage(long now)
    {
        if(getLong("SeedOfDestruction")==2&&getLong("TiatUntil")>now)return 2;
        if(getLong("SeedOfDestruction")==2)Destruction(1,getLong("TiatUntil"));
        return 1;
    }
    public void TiatDefeated(long now)
    {
        if(DestructionStage(now)!=1)return;
        var count=getLong("TiatKills")+1;set("TiatKills",count);
        if(count>=HighFiveWorld.GraciaSeedsConfig.SOD_TIAT_KILL_COUNT)Destruction(2,now);
    }
    /// <summary>1 while the raid is needed, 2 while the seed lies open for hunting.</summary>
    internal void Destruction(int stage,long now)
    {
        set("SeedOfDestruction",stage);set("SoDChanged",now);
        if(stage==2)set("TiatUntil",now+HighFiveWorld.GraciaSeedsConfig.SOD_STAGE_2_LENGTH);else set("TiatKills",0);
    }
    public long getLong(string key,long fallback=0)=>this.GetValueOrDefault(key,fallback);
    public void set(string key,long value)=>this[key]=value;
    public void set(string key,string value)=>this[key]=long.Parse(value,System.Globalization.CultureInfo.InvariantCulture);
}
internal abstract partial class Quest
{
    protected static long UtcMillis()=>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
}
