namespace HighFiveQuests;
internal sealed class DivineBeast:NpcScript
{
    public DivineBeast()=>addSpawnId(14870);
    public override void onSpawn(Npc npc)
    {
        if(npc.Owner is {} p&&p.Summon==npc)startScriptTimer("VALIDATE_TRANSFORMATION",2000,npc,p);
    }
    public override void onTimerEvent(string evt,Npc npc,Player p)
    {
        if(p.Summon!=npc||!p.hasSummon())return;
        if(p.getTransformationId()==258)startScriptTimer(evt,2000,npc,p);
        else {npc.deleteMe();p.Summon=null;}
    }
}
