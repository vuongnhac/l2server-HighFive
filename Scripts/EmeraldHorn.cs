#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class EmeraldHorn : NpcScript
{
	private const int EMERALD_HORN = 25718;
	
	
	private static readonly SkillHolder REFLECT_ATTACK = new SkillHolder(6823, 1);
	private static readonly SkillHolder PIERCING_STORM = new SkillHolder(6824, 1);
	private static readonly SkillHolder BLEED_LEVEL_1 = new SkillHolder(6825, 1);
	private static readonly SkillHolder BLEED_LEVEL_2 = new SkillHolder(6825, 2);
	
	
	private const string HIGH_DAMAGE_FLAG = "HIGH_DAMAGE_FLAG";
	private const string TOTAL_DAMAGE_COUNT = "TOTAL_DAMAGE_COUNT";
	private const string CAST_FLAG = "CAST_FLAG";
	
	
	private const string DAMAGE_TIMER_15S = "DAMAGE_TIMER_15S";
	
	
	private const int MAX_CHASE_DIST = 2500;
	
	
	public EmeraldHorn()
	{
		addAttackId(EMERALD_HORN);
		addSpellFinishedId(EMERALD_HORN);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (DAMAGE_TIMER_15S.Equals(evt))
		{
			if (!npc.getVariables().getBoolean(HIGH_DAMAGE_FLAG, false))
			{
				Player mostHated = npc.getMostHated();
				if (mostHated != null)
				{
					if (mostHated.isDead())
					{
						npc.stopHating(mostHated);
					}
					else
					{
						addSkillCastDesire(npc, mostHated, PIERCING_STORM, 99999);
					}
				}
			}
			
			npc.getVariables().set(CAST_FLAG, false);
		}
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		SpawnPoint spawn = npc.getSpawn();
		if (LocationUtil.calculateDistance(npc, spawn, false, false) > MAX_CHASE_DIST)
		{
			npc.teleToLocation(spawn.getX(), spawn.getY(), spawn.getZ());
		}
		
		if (npc.isAffectedBySkill(REFLECT_ATTACK.getSkillId()) && npc.getVariables().getBoolean(CAST_FLAG, false))
		{
			npc.getVariables().set(TOTAL_DAMAGE_COUNT, npc.getVariables().getInt(TOTAL_DAMAGE_COUNT) + damage);
		}
		
		if (npc.getVariables().getInt(TOTAL_DAMAGE_COUNT) > 5000)
		{
			addSkillCastDesire(npc, attacker, BLEED_LEVEL_2, 99999);
			npc.getVariables().set(TOTAL_DAMAGE_COUNT, 0);
			npc.getVariables().set(CAST_FLAG, false);
			npc.getVariables().set(HIGH_DAMAGE_FLAG, true);
		}
		
		if (npc.getVariables().getInt(TOTAL_DAMAGE_COUNT) > 10000)
		{
			addSkillCastDesire(npc, attacker, BLEED_LEVEL_1, 99999);
			npc.getVariables().set(TOTAL_DAMAGE_COUNT, 0);
			npc.getVariables().set(CAST_FLAG, false);
			npc.getVariables().set(HIGH_DAMAGE_FLAG, true);
		}
	}
	
	
	
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		if (getRandom(5) < 1)
		{
			npc.getVariables().set(TOTAL_DAMAGE_COUNT, 0);
			npc.getVariables().set(CAST_FLAG, true);
			addSkillCastDesire(npc, npc, REFLECT_ATTACK, 99999);
			startScriptTimer(DAMAGE_TIMER_15S, 15 * 1000, npc, player);
		}
	}
	
	
	
}
