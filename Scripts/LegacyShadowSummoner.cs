#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class LegacyShadowSummoner : NpcScript
{
	
	private const int SHADOW_SUMMONER = 25722;
	private const int DEMONS_BANQUET_1 = 25730;
	private const int DEMONS_BANQUET_2 = 25731;
	
	
	private static readonly SkillHolder SUMMON_SKELETON = new SkillHolder(6835, 1);
	
	
	private const string LOW_HP_FLAG = "LOW_HP_FLAG";
	private const string LIMIT_FLAG = "LIMIT_FLAG";
	
	
	private const string SUMMON_TIMER = "SUMMON_TIMER";
	private const string FEED_TIMER = "FEED_TIMER";
	private const string LIMIT_TIMER = "LIMIT_TIMER";
	private const string DELAY_TIMER = "DELAY_TIMER";
	
	
	private const int MAX_CHASE_DIST = 2500;
	private const double MIN_HP_PERCENTAGE = 0.25;
	
	
	public LegacyShadowSummoner()
	{
		addAttackId(SHADOW_SUMMONER);
		addCreatureSeeId(SHADOW_SUMMONER);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (npc.isDead())
		{
			return;
		}
		
		if (SUMMON_TIMER.Equals(evt))
		{
			if (!npc.getVariables().getBoolean(LIMIT_FLAG, false))
			{
				startScriptTimer(DELAY_TIMER, 5000, npc, player);
				startScriptTimer(SUMMON_TIMER, 30000, npc, player);
			}
		}
		else if (FEED_TIMER.Equals(evt))
		{
			if (!npc.getVariables().getBoolean(LIMIT_FLAG, false))
			{
				npc.attack(player);
				startScriptTimer(FEED_TIMER, 30000, npc, player);
			}
		}
		else if (LIMIT_TIMER.Equals(evt))
		{
			npc.getVariables().set(LIMIT_FLAG, true);
		}
		else if (DELAY_TIMER.Equals(evt))
		{
			addSkillCastDesire(npc, npc, SUMMON_SKELETON, 99999);
			Npc demonsBanquet = addSpawn(getRandom(2) < 1 ? DEMONS_BANQUET_1 : DEMONS_BANQUET_2, npc.getX() + 150, npc.getY() + 150, npc.getZ(), npc.getHeading(), false, 0);
			addAttackDesire(demonsBanquet, player, 10000);
		}
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		SpawnPoint spawn = npc.getSpawn();
		if (LocationUtil.calculateDistance(npc, spawn, false, false) > MAX_CHASE_DIST)
		{
			npc.teleToLocation(spawn.getX(), spawn.getY(), spawn.getZ());
		}
		
		if ((npc.getCurrentHp() < (npc.getMaxHp() * MIN_HP_PERCENTAGE)) && !npc.getVariables().getBoolean(LOW_HP_FLAG, false))
		{
			npc.getVariables().set(LOW_HP_FLAG, true);
			startScriptTimer(SUMMON_TIMER, 1000, npc, attacker);
			startScriptTimer(FEED_TIMER, 30000, npc, attacker);
			startScriptTimer(LIMIT_TIMER, 600000, npc, attacker);
		}
	}
	
	
	
	public override void onCreatureSee(Npc npc, Npc creature)
	{
		if (!creature.isDead() && (creature.getId() == DEMONS_BANQUET_2))
		{
			npc.clearAggroList();
			npc.attack(creature);
		}
	}
	
	
	
}
