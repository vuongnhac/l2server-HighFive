namespace HighFiveQuests;
internal sealed class HellboundEngine
{
    static readonly int[] Limits=[0,300000,600000,1000000,1010000,1400000,1490000,2000000,2000001,2500000,4000000,0];
    public int Level {get;set;}
    public int Trust {get;set;}
    int cached=-1;
    long? next;
    ScriptGlobals? globals;
    internal static HellboundEngine Attach(ScriptGlobals globals,IEnumerable<HellboundEngine> legacy)
    {
        var island=legacy.Where(x=>x.Level is >=0 and <=11).OrderByDescending(x=>x.Level).ThenByDescending(x=>x.Trust).FirstOrDefault()??new();
        if(globals.ContainsKey("HBLevel")){
            island.Level=(int)Math.Clamp(globals.getLong("HBLevel"),0,11);
            island.Trust=(int)Math.Clamp(globals.getLong("HBTrust"),0,int.MaxValue);
        }
        island.globals=globals;
        island.Normalize();
        return island;
    }
    void Save(){globals?.set("HBLevel",Level);globals?.set("HBTrust",Trust);}
    public int getLevel()=>Level;
    public int getCachedLevel()=>cached;
    public int getTrust()=>Trust;
    public int getMaxTrust()=>Limits[Level];
    public int getMinTrust()=>Level==0?0:Limits[Level-1];
    public bool isLocked()=>Level<=0;
    void Normalize()
    {
        Trust=isLocked()?0:Math.Clamp(Trust,getMinTrust(),getMaxTrust()>0?getMaxTrust():int.MaxValue);
        Save();
    }
    public void setLevel(int level)
    {
        if((uint)level>=Limits.Length)throw new ArgumentOutOfRangeException(nameof(level));
        if(level==Level)return;
        Level=level;Trust=getMinTrust();Save();
    }
    internal void Tick(long now)
    {
        lock(this){
            next??=now+1000;
            if(now<next)return;
            next=now+60000;
            if(cached==Level&&Level is >0 and <11 and not 4&&Trust==getMaxTrust())setLevel(Level+1);
            if(cached!=Level){Normalize();cached=Level;}
        }
    }
    public void updateTrust(int delta,bool useRates)
    {
        lock(this){
            if(isLocked())return;
            double rate=1;
            if(useRates&&double.TryParse(Environment.GetEnvironmentVariable(delta>0?"HF_HB_TRUST_INCREASE":"HF_HB_TRUST_DECREASE"),
                System.Globalization.CultureInfo.InvariantCulture,out double configured)&&double.IsFinite(configured)&&configured>=0)rate=configured;
            Trust=(int)Math.Clamp(Trust+Math.Truncate(delta*rate),getMinTrust(),getMaxTrust()>0?getMaxTrust():int.MaxValue);
            Save();
        }
    }
    public void Kill(int id)
    {
        if(isLocked()||!HellboundPointData.getInstance().getPointsInfo().TryGetValue(id,out var rule))return;
        if(Level>=rule.Minimum&&Level<=rule.Maximum&&(rule.Floor==0||Trust>rule.Floor))
            updateTrust(rule.Points,true);
        if(id==18465&&Level==4)setLevel(5);
    }
}
