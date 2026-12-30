namespace HighFiveQuests;
internal sealed class HellboundLoader():AreaLoader("Hellbound")
{
    bool admin,voice;
    protected override bool Special(string script,ScriptScene scene)
    {
        if(script=="AdminHellbound"){admin=true;return true;}
        if(script!="Hellbound")return false;
        voice=Environment.GetEnvironmentVariable("HF_HELLBOUND_STATUS")!="0";
        return true;
    }
    internal bool Command(Player player,HellboundEngine engine,string line)
    {
        if(line==".hellbound"&&voice||line=="//hellbound"&&admin&&player.isGM()){
            string text=engine.isLocked()?"Hellbound is currently locked.":$"Hellbound level: {engine.Level} trust: {engine.Trust}"+(engine.getMaxTrust()>0?"/"+engine.getMaxTrust():"");
            player.Pending.Add(Wire.Packet(74,0,10,"",-1,text));return true;
        }
        if(admin&&player.isGM()&&line.Split(' ') is ["//hellbound_setlevel",var raw]&&int.TryParse(raw,out var level)&&level is >=0 and <=11){
            engine.setLevel(level);return true;
        }
        return false;
    }
    internal void Initialize(ScriptScene scene)
    {
        _=HellboundPointData.getInstance();
        _=HellboundSpawns.Entries.Length;
        scene.Hellbound.Tick(scene.Now);
    }
}
