namespace HighFiveQuests;
internal sealed class TarBeetle:NpcScript
{
    internal readonly TarBeetleSpawn population=new();
    public TarBeetle(){addAggroRangeEnterId(18804);addSpellFinishedId(18804);}
    public override void Initialize(){
        startScriptTimer("population",1000);
        startScriptTimer("shots",300000,true);
    }
    public override void onTimerEvent(string evt,Npc n,Player p){
        if(evt=="shots")population.Recharge();
        if(evt=="population"){population.Refresh(Scene);startScriptTimer(evt,60000);}
    }
    public override void onAggroRangeEnter(Npc n,Player p,bool summon)
    {
        int level=p.TarLevel(Scene.Now);
        if(level>=3||n.getScriptValue()<=0||p.calculateDistance2D(n)>300)return;
        Skill skill=new(6142,level+1);
        if(n.isSkillDisabled(skill))return;
        n.setTarget(p);n.doCast(skill);
    }
    public override void onSpellFinished(Npc n,Player p,Skill skill)
    {
        if(skill.Id!=6142)return;
        if(!p.isDead()&&p.calculateDistance2D(n)<=600&&getRandom(100)<90){p.Tar=skill.Level;p.Effects[6142]=Scene.Now+300000;}
        n.setScriptValue(n.getScriptValue()-1);
        if(n.getScriptValue()<=0||n.getCurrentMp()<57){n.deleteMe();population.Live.Remove(n);}
    }
}
