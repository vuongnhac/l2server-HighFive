namespace HighFiveQuests;
internal sealed class TerritoryProgress
{
    public int Side {get;set;}
    public int Points {get;set;}
    public int QuestPoints {get;set;}
    public int Wards {get;set;}
    public int Objectives {get;set;}
    public HashSet<int> Destroyed {get;set;}=[];
}
internal abstract class TerritoryWarSuperClass:Quest
{
    public int CATAPULT_ID,TERRITORY_ID,RANDOM_MIN,RANDOM_MAX;
    public int[] LEADER_IDS=[],GUARD_IDS=[],NPC_IDS=[],CLASS_IDS=[];
    public NpcStringId[] npcString=[];
    protected void registerKillIds()
    {
        addKillId(CATAPULT_ID);
        addSkillSeeId(36590);
        addKillId(LEADER_IDS);
        addKillId(GUARD_IDS);
    }
    public virtual int getTerritoryIdForThisNPCId(int npcId)=>0;
    internal static void Mercenary(Player player,bool siege)
    {
        var state=player.getQuestState("Q00147_PathtoBecominganEliteMercenary");
        bool exalted=state?.isCompleted()==true;
        if(exalted)state=player.getQuestState("Q00148_PathtoBecominganExaltedMercenary");
        if(state==null||!state.isStarted())return;
        int cond=state.getCond();
        if(siege?cond is not (1 or 2):cond is not (1 or 3))return;
        string key=siege?"catapult":"kills";
        int count=state.getInt(key)+1;
        state.set(key,count);
        if(count>=(siege?(exalted?2:1):(exalted?30:10)))state.setCond(cond+(siege?2:1));
    }
    internal static void Honor(Player player)
    {
        var state=player.getQuestState("Q00176_StepsForHonor");
        if(state==null||state.getCond() is not (1 or 3 or 5 or 7))return;
        int cond=state.getCond(),kills=state.getInt("kills")+1;
        if(kills<9*((cond+1)/2)){state.set("kills",kills);return;}
        state.setCond(cond+1);
        if(cond==7)state.unset("kills");else state.set("kills",0);
    }
    public override void onSkillSee(Npc npc,Player caster,Skill skill,List<object> targets,bool summon)
    {
        if(targets.Contains(npc)&&caster.P.War.Side==TERRITORY_ID)
            (caster.Clans??Scene.Estates).Battle.Resolve(npc,caster,skill.Id);
    }
    public override void onAttack(Npc npc,Player player,int damage,bool summon)
    {
        int side=getTerritoryIdForThisNPCId(npc.Id);
        if(side is >=81 and <=89&&NPC_IDS.Contains(npc.Id)&&npc.getCurrentHp()==npc.getMaxHp())
        {
            var defenders=player.Clans?.Defenders(side)??[];
            foreach(var defender in defenders.Append(player).Distinct().Where(p=>p.P.War.Side==side))
            {
                var state=getQuestState(defender,true)!;
                if(!state.isStarted())state.startQuest();
            }
        }
    }
    public override void onKill(Npc npc,Player killer,bool summon)
    {
        var war=killer.P.War;
        if(war.Side==TERRITORY_ID||war.Side is <81 or >89)return;
        if(npc.Id==CATAPULT_ID&&war.Destroyed.Add(TERRITORY_ID))
        {
            war.Points+=4;
            Mercenary(killer,true);
            foreach(var p in (killer.Clans?.Combatants()??[]).Append(killer).Distinct())p.Messages.Add((int)npcString[0]);
        }
        else if(LEADER_IDS.Contains(npc.Id))war.Points+=3;
        if(Kills.Contains(npc.Id))war.Objectives++;
    }
    internal void Credit(Player player)
    {
        var state=getQuestState(player,true)!;
        var today=DateTime.Today.ToString("yyyyMMdd");
        if(state.get("doneDate")==today)return;
        if(!state.isStarted())
        {
            state.startQuest();state.set("max",getRandom(RANDOM_MIN,RANDOM_MAX));
        }
        int kills=state.getInt("kill")+1;
        if(kills>=state.getInt("max"))
        {
            player.P.War.QuestPoints++;
            addExpAndSp(player,534000,51000);
            state.exitQuest(true);state.set("doneDate",today);
            player.Messages.Add((int)npcString[1]);
        }
        else {state.set("kill",kills);player.Messages.Add((int)npcString[0]);}
    }
}
