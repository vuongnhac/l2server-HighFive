namespace HighFiveQuests;
internal sealed class EtisVanEtina:NpcScript
{
    internal sealed class Phase
    {
        internal bool Transformed;
        internal Npc? Real,Fake;
        internal void Reset()
        {
            Real?.deleteMe();Fake?.deleteMe();
            Real=Fake=null;
        }
    }
    public EtisVanEtina(){addSpawnId(18949);addKillId(18949);}
    public override void onSpawn(Npc n)
    {
        n.Etis?.Reset();n.Etis=new Phase();
        startScriptTimer("THINK",5000,n,true);
    }
    public override void onTimerEvent(string evt,Npc n,Player p)
    {
        if(n.isDead()||n.Etis is not {} phase)return;
        phase.Transformed|=n.getCurrentHpPercent()<50;
        if(!phase.Transformed||phase.Real is {Removed:false} real&&!real.isDead())return;
        phase.Reset();
        phase.Real=addSpawn(n,18950,n.getLocation(),true,0);
        phase.Fake=addSpawn(n,18951,n.getLocation(),true,0);
        if(n.getTarget() is Player target)
        {
            phase.Real.setTarget(target);phase.Fake.setTarget(target);
        }
    }
    public override void onKill(Npc n,Player p,bool summon)
    {
        n.Etis?.Reset();n.Etis=null;
    }
}
internal sealed partial class Npc
{
    internal EtisVanEtina.Phase? Etis;
}
