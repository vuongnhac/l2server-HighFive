#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class MuscleBomber : NpcScript
{
	
	private const int MUSCLE_BOMBER = 25724;
	private const int DRAKOS_ASSASSIN = 22823;
	
	
	private static readonly SkillHolder ENHANCE_LEVEL_1 = new SkillHolder(6842, 1);
	private static readonly SkillHolder ENHANCE_LEVEL_2 = new SkillHolder(6842, 2);
	
	
	private const string HIGH_HP_FLAG = "HIGH_HP_FLAG";
	private const string MED_HP_FLAG = "MED_HP_FLAG";
	private const string LIMIT_FLAG = "LIMIT_FLAG";
	
	
	private const string TIMER_SUMMON = "TIMER_SUMMON";
	private const string TIMER_LIMIT = "TIMER_LIMIT";
	
	
	private const int MAX_CHASE_DIST = 2500;
	private const double HIGH_HP_PERCENTAGE = 0.80;
	private const double MED_HP_PERCENTAGE = 0.50;
	
	
	public MuscleBomber()
	{
		addAttackId(MUSCLE_BOMBER);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case TIMER_LIMIT:
			{
				npc.getVariables().set(LIMIT_FLAG, true);
				break;
			}
			case TIMER_SUMMON:
			{
				if (!npc.isDead() && !npc.getVariables().getBoolean(LIMIT_FLAG, false))
				{
					if (player != null)
					{
						int npcX = npc.getX();
						int npcY = npc.getY();
						int npcZ = npc.getZ();
						int npcHeading = npc.getHeading();
						addAttackDesire(addSpawn(DRAKOS_ASSASSIN, npcX + getRandom(100), npcY + getRandom(10), npcZ, npcHeading, false, 0), player);
						addAttackDesire(addSpawn(DRAKOS_ASSASSIN, npcX + getRandom(100), npcY + getRandom(10), npcZ, npcHeading, false, 0), player);
					}
					
					startScriptTimer(TIMER_SUMMON, 60000, npc, player);
				}
				break;
			}
		}
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		SpawnPoint spawn = npc.getSpawn();
		if (LocationUtil.calculateDistance(npc, spawn, false, false) > MAX_CHASE_DIST)
		{
			npc.teleToLocation(spawn.getX(), spawn.getY(), spawn.getZ());
		}
		
		double currentHp = npc.getCurrentHp();
		int maxHp = npc.getMaxHp();
		if ((currentHp < (maxHp * HIGH_HP_PERCENTAGE)) && !npc.getVariables().getBoolean(HIGH_HP_FLAG, false))
		{
			npc.getVariables().set(HIGH_HP_FLAG, true);
			addSkillCastDesire(npc, npc, ENHANCE_LEVEL_1, 99999);
		}
		
		if ((currentHp < (maxHp * MED_HP_PERCENTAGE)) && !npc.getVariables().getBoolean(MED_HP_FLAG, false))
		{
			npc.getVariables().set(MED_HP_FLAG, true);
			addSkillCastDesire(npc, npc, ENHANCE_LEVEL_2, 99999);
			startScriptTimer(TIMER_SUMMON, 60000, npc, attacker);
			startScriptTimer(TIMER_LIMIT, 300000, npc, attacker);
		}
	}
	
	
	
}
