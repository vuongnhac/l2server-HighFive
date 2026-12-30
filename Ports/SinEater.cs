namespace HighFiveQuests;
internal sealed class SinEater:NpcScript
{
    static readonly NpcStringId[] Speech=[
        NpcStringId.YAWWWWN_IT_S_SO_BORING_HERE_WE_SHOULD_GO_AND_FIND_SOME_ACTION,
        NpcStringId.HEY_IF_YOU_CONTINUE_TO_WASTE_TIME_YOU_WILL_NEVER_FINISH_YOUR_PENANCE,
        NpcStringId.I_KNOW_YOU_DON_T_LIKE_ME_THE_FEELING_IS_MUTUAL,
        NpcStringId.I_NEED_A_DRINK,
        NpcStringId.OH_THIS_IS_DRAGGING_ON_TOO_LONG_AT_THIS_RATE_I_WON_T_MAKE_IT_HOME_BEFORE_THE_SEVEN_SEALS_ARE_BROKEN,
        NpcStringId.OH_THIS_IS_JUST_GREAT_WHAT_ARE_YOU_GOING_TO_DO_NOW,
        NpcStringId.YOU_INCONSIDERATE_MORON_CAN_T_YOU_EVEN_TAKE_CARE_OF_LITTLE_OLD_ME,
        NpcStringId.OH_NO_THE_MAN_WHO_EATS_ONE_S_SINS_HAS_DIED_PENITENCE_IS_FURTHER_AWAY,
        NpcStringId.OH_THAT_SMARTS,
        NpcStringId.HEY_MASTER_PAY_ATTENTION_I_M_DYING_OVER_HERE,
        NpcStringId.WHAT_HAVE_I_DONE_TO_DESERVE_THIS,
        NpcStringId.HEY_IT_SEEMS_LIKE_YOU_NEED_MY_HELP_DOESN_T_IT,
        NpcStringId.ALMOST_GOT_IT_OUCH_STOP_DAMN_THESE_BLOODY_MANACLES,
        NpcStringId.USING_A_SPECIAL_SKILL_HERE_COULD_TRIGGER_A_BLOODBATH,
        NpcStringId.HEY_WHAT_DO_YOU_EXPECT_OF_ME,
        NpcStringId.UGGGGGH_PUSH_IT_S_NOT_COMING_OUT,
        NpcStringId.AH_I_MISSED_THE_MARK];
    public SinEater(){addSpawnId(12564);addAttackId(12564);addKillId(12564);addFirstTalkId(12564);addStartNpc(12564);}
    static void Say(Npc n,int i)=>n.broadcastSay(ChatType.NPC_GENERAL,Speech[i]);
    public override void onSpawn(Npc n)
    {
        if(n.Owner is not {} p||p.Summon!=n||n.getBoolean("talking",false))return;
        n.set("talking",true);Say(n,11+getRandom(2));startScriptTimer("TALK",60000,n,p);
    }
    public override void onTimerEvent(string evt,Npc n,Player p)
    {
        if(evt!="TALK"||p.Summon!=n||n.isDead())return;
        if(getRandom(100)<30)Say(n,getRandom(5));
        startScriptTimer(evt,60000,n,p);
    }
    public override void onKill(Npc n,Player p,bool summoned)
    {
        int r=getRandom(100);Say(n,r<30?5:r<70?6:7);
    }
    public override void onAttack(Npc n,Player p,int damage,bool summoned)
    {
        if(getRandom(100)>=30)return;
        int r=getRandom(100);Say(n,r<35?8:r<70?9:10);
    }
    public override string? onFirstTalk(Npc n,Player p)
    {
        if(n.Owner==p&&getRandom(100)<10)Say(n,13+getRandom(4));
        return null;
    }
}
