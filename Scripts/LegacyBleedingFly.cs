#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class LegacyBleedingFly : NpcScript
{
	
	private const int BLEEDING_FLY = 25720;
	private const int PARASITIC_LEECH = 25734;
	
	
	private static readonly SkillHolder SUMMON_PARASITE_LEECH = new SkillHolder(6832, 1);
	private static readonly SkillHolder NPC_ACUMEN_LEVEL_3 = new SkillHolder(6915, 3);
	
	
	private const string MID_HP_FLAG = "MID_HP_FLAG";
	private const string LOW_HP_FLAG = "LOW_HP_FLAG";
	private const string MID_HP_MINION_COUNT = "MID_HP_MINION_COUNT";
	private const string LOW_HP_MINION_COUNT = "LOW_HP_MINION_COUNT";
	
	
	private const string TIMER_MID_HP = "TIMER_MID_HP";
	private const string TIMER_LOW_HP = "TIMER_LOW_HP";
	
	
	private const int MAX_CHASE_DIST = 2500;
	private const double MID_HP_PERCENTAGE = 0.50;
	private const double MIN_HP_PERCENTAGE = 0.25;
	
	
	public LegacyBleedingFly()
	{
		addAttackId(BLEEDING_FLY);
		addSpawnId(BLEEDING_FLY);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (npc.isDead())
		{
			return;
		}
		
		if (TIMER_MID_HP.Equals(evt))
		{
			int midHpMinionCount = npc.getVariables().getInt(MID_HP_MINION_COUNT);
			if (midHpMinionCount > 0)
			{
				npc.getVariables().set(MID_HP_MINION_COUNT, midHpMinionCount - 1);
				addSkillCastDesire(npc, npc, SUMMON_PARASITE_LEECH, 99999);
				int npcX = npc.getX();
				int npcY = npc.getY();
				int npcZ = npc.getZ();
				int npcHeading = npc.getHeading();
				addSpawn(PARASITIC_LEECH, npcX + getRandom(150), npcY + getRandom(150), npcZ, npcHeading, false, 0);
				addSpawn(PARASITIC_LEECH, npcX + getRandom(150), npcY + getRandom(150), npcZ, npcHeading, false, 0);
				if (npc.getVariables().getBoolean(MID_HP_FLAG, false))
				{
					startScriptTimer(TIMER_MID_HP, 140000, npc);
				}
			}
		}
		else if (TIMER_LOW_HP.Equals(evt) && (npc.getVariables().getInt(LOW_HP_MINION_COUNT) > 0))
		{
			npc.getVariables().set(LOW_HP_MINION_COUNT, npc.getVariables().getInt(LOW_HP_MINION_COUNT) - 1);
			addSkillCastDesire(npc, npc, SUMMON_PARASITE_LEECH, 99999);
			addSkillCastDesire(npc, npc, NPC_ACUMEN_LEVEL_3, 99999);
			int npcX = npc.getX();
			int npcY = npc.getY();
			int npcZ = npc.getZ();
			int npcHeading = npc.getHeading();
			addSpawn(PARASITIC_LEECH, npcX + getRandom(150), npcY + getRandom(150), npcZ, npcHeading, false, 0);
			addSpawn(PARASITIC_LEECH, npcX + getRandom(150), npcY + getRandom(150), npcZ, npcHeading, false, 0);
			if (npc.getVariables().getBoolean(LOW_HP_FLAG, false))
			{
				startScriptTimer(TIMER_LOW_HP, 80000, npc);
			}
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		npc.getVariables().set(MID_HP_MINION_COUNT, 5);
		npc.getVariables().set(LOW_HP_MINION_COUNT, 10);
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (LocationUtil.calculateDistance(npc, npc.getSpawn(), false, false) > MAX_CHASE_DIST)
		{
			npc.teleToLocation(npc.getSpawn().getX(), npc.getSpawn().getY(), npc.getSpawn().getZ());
		}
		
		if ((npc.getCurrentHp() < (npc.getMaxHp() * MID_HP_PERCENTAGE)) && !npc.getVariables().getBoolean(MID_HP_FLAG, false))
		{
			npc.getVariables().set(MID_HP_FLAG, true);
			startScriptTimer(TIMER_MID_HP, 1000, npc);
		}
		
		if ((npc.getCurrentHp() < (npc.getMaxHp() * MIN_HP_PERCENTAGE)) && !npc.getVariables().getBoolean(LOW_HP_FLAG, false))
		{
			npc.getVariables().set(MID_HP_FLAG, false);
			npc.getVariables().set(LOW_HP_FLAG, true);
			startScriptTimer(TIMER_LOW_HP, 1000, npc);
		}
	}
	
	
	
}
