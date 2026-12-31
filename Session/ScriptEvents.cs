namespace HighFiveQuests;

internal enum Movie { SSQ_SUSPICIOUS_DEATHS=8, SSQ_DYING_MASSAGE, SSQ_CONTRACT_OF_MAMMON, SSQ_RITUAL_OF_PRIEST, SSQ_SEALING_EMPEROR_1ST, SSQ_SEALING_EMPEROR_2ND, SSQ_EMBRYO, SSQ2_HOLY_BURIAL_GROUND_OPENING=24, SSQ2_HOLY_BURIAL_GROUND_CLOSING, SSQ2_SOLINA_TOMB_OPENING, SSQ2_SOLINA_TOMB_CLOSING, SSQ2_ELYSS_NARRATION, SSQ2_BOSS_OPENING, SSQ2_BOSS_CLOSING }
internal abstract partial class Quest
{
    public HashSet<int> Sight=[],Proximity=[],SkillSeen=[],Finished=[];
    protected void addCreatureSeeId(HashSet<int> ids)=>Sight.UnionWith(ids);
    protected void addCreatureSeeId(params int[] ids)=>Sight.UnionWith(ids);
    protected void addAggroRangeEnterId(params int[] ids)=>Proximity.UnionWith(ids);
    protected void addSkillSeeId(params int[] ids)=>SkillSeen.UnionWith(ids);
    protected void addSpellFinishedId(params int[] ids)=>Finished.UnionWith(ids);
    public virtual void onCreatureSee(Npc npc,Npc creature){}
    public virtual void onCreatureSee(Npc npc,Player player){}
    public virtual void onAggroRangeEnter(Npc npc,Player player,bool summon){}
    public virtual void onSkillSee(Npc npc,Player player,Skill skill,List<object> targets,bool summon){}
    public virtual void onSpellFinished(Npc npc,Player player,Skill skill){}
    public virtual bool checkPartyMember(Player member,Npc npc)=>true;
    public virtual bool checkPartyMember(QuestState state,Npc npc)=>true;
    public virtual void actionForEachPlayer(Player player,Npc npc,bool summon){}
    protected void executeForEachPlayer(Player p,Npc npc,bool summon,bool includeParty,bool includeChannel)
    {
        if(includeParty&&p.Group!=null)
        {
            foreach(var member in p.Group.getMembers())
                if(member.getInstanceId()==p.getInstanceId())actionForEachPlayer(member,npc,summon);
        }
        else actionForEachPlayer(p,npc,summon);
    }
    protected Player? getRandomPartyMember(Player p,Npc npc)
    {
        var members=(p.Group?.getMembers()??[p]).Where(m=>m.getInstanceId()==p.getInstanceId()&&checkPartyMember(m,npc)).ToArray();
        return members.Length==0?null:getRandomEntry(members);
    }
    protected static void addRadar(Player p,int x,int y,int z)=>p.addMarker(x,y,z);
    protected static void removeRadar(Player p,int x,int y,int z)=>p.removeMarker(x,y,z);
    protected static void playMovie(Player p,Movie movie){p.Film=(int)movie;p.Pending.Add(WorldPackets.Extended(ServerPackets.EX_START_SCENE_PLAYER,(int)movie));}
    protected void cancelScriptTimers(string evt)=>Scene.Cancel(this,evt);
}
