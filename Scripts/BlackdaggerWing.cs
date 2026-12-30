#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class BlackdaggerWing : NpcScript
{
	
	private const int BLACKDAGGER_WING = 25721;
	
	
	private static readonly SkillHolder POWER_STRIKE = new SkillHolder(6833, 1);
	private static readonly SkillHolder RANGE_MAGIC_ATTACK = new SkillHolder(6834, 1);
	
	
	private const string MID_HP_FLAG = "MID_HP_FLAG";
	private const string POWER_STRIKE_CAST_COUNT = "POWER_STRIKE_CAST_COUNT";
	
	
	private const string DAMAGE_TIMER = "DAMAGE_TIMER";
	
	
	private const int MAX_CHASE_DIST = 2500;
	private const double MID_HP_PERCENTAGE = 0.50;
	
	
	public BlackdaggerWing()
	{
		addAttackId(BLACKDAGGER_WING);
		addSpellFinishedId(BLACKDAGGER_WING);
		addCreatureSeeId(BLACKDAGGER_WING);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (DAMAGE_TIMER.Equals(evt))
		{
			npc.attack(player);
			startScriptTimer(DAMAGE_TIMER, 30000, npc, player);
		}
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		SpawnPoint spawn = npc.getSpawn();
		if (LocationUtil.calculateDistance(npc, spawn, false, false) > MAX_CHASE_DIST)
		{
			npc.teleToLocation(spawn.getX(), spawn.getY(), spawn.getZ());
		}
		
		if ((npc.getCurrentHp() < (npc.getMaxHp() * MID_HP_PERCENTAGE)) && !npc.getVariables().getBoolean(MID_HP_FLAG, false))
		{
			npc.getVariables().set(MID_HP_FLAG, true);
			startScriptTimer(DAMAGE_TIMER, 10000, npc, attacker);
		}
	}
	
	
	
	public override void onCreatureSee(Npc npc, Player creature)
	{
		if (npc.getVariables().getBoolean(MID_HP_FLAG, false))
		{
			Player mostHated = npc.getMostHated();
			if ((mostHated != null) && mostHated.isPlayer() && (mostHated != creature) && (getRandom(5) < 1))
			{
				addSkillCastDesire(npc, creature, RANGE_MAGIC_ATTACK, 99999);
			}
		}
	}
	
	
	
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		if (skill.getId() == POWER_STRIKE.getSkillId())
		{
			int castCount = npc.getVariables().getInt(POWER_STRIKE_CAST_COUNT);
			npc.getVariables().set(POWER_STRIKE_CAST_COUNT, castCount + 1);
			if (castCount > 3)
			{
				addSkillCastDesire(npc, player, RANGE_MAGIC_ATTACK, 99999);
				npc.getVariables().set(POWER_STRIKE_CAST_COUNT, 0);
			}
		}
	}
	
	
	
}
