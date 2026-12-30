namespace HighFiveQuests;
internal sealed class EtisVanEtinaPhantom:NpcScript
{
    public EtisVanEtinaPhantom()
    {
        addSpawnId(18950,18951);addKillId(18950);addSpellFinishedId(18950,18951);
    }
    public override void onSpawn(Npc n)
    {
        if((n.getTarget() as Player??n.NearbyPlayers(1500).FirstOrDefault()) is {} target)n.setTarget(target);
        startScriptTimer("stone",1000,n);
        startScriptTimer("attack",6500,n);
        if(n.getId()==18951)startScriptTimer("blast",7000,n);
    }
    public override void onTimerEvent(string evt,Npc n,Player p)
    {
        if(n.isDead())return;
        switch(evt)
        {
            case "stone":
                if(!n.isCastingNow()){n.doCast(new Skill(6735,1));n.setInvul(true);n.setImmobilized(true);}
                startScriptTimer("release",5000,n);
                break;
            case "release":n.setInvul(false);n.setImmobilized(false);break;
            case "attack":
                if(n.getTarget() is Player target){n.setRunning();n.addDamageHate(target,0,999);}
                break;
            case "blast":
                if(!n.isCastingNow()&&n.NearbyPlayers(100).FirstOrDefault() is {} victim)
                {n.setTarget(victim);n.doCast(new Skill(6708,1));}
                startScriptTimer("blast",500,n);break;
        }
    }
    public override void onSpellFinished(Npc n,Player p,Skill skill)
    {
        if(skill.Id is not (6707 or 6708))return;
        n.doDie(null);
        if(n.getId()==18950)onKill(n,p,false);
    }
    public override void onKill(Npc n,Player p,bool summon)
    {
        if(n.Summoner?.Etis is {} phase&&phase.Real==n)
        {phase.Real=null;phase.Reset();}
    }
}
