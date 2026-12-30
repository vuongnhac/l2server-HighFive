#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class DrakeLeader : NpcScript
{
	
	private const int DRAKE_LEADER = 22848;
	private const int DRAKE_WARRIOR = 22849;
	private const int DRAKE_SCOUT = 22850;
	private const int DRAKE_MAGE = 22851;
	private static readonly int[] PRIVATES =
	{
		DRAKE_WARRIOR,
		DRAKE_SCOUT,
		DRAKE_MAGE
	};
	
	
	private const int POWERFUL_RAGE = 6818;
	private const int ENHANCE_PHYSICAL_DEFENCE = 6820;
	
	
	private const double TRIGGER_HP_THRESHOLD = 0.60;
	private const int SKILL_USE_CHANCE_PERCENT = 1;
	private const int USE_SKILL_PERCENT = 30;
	private const int PRIVATE_COUNT = 4;
	private const int PATROL_WARRIORS = 2;
	private const int PRIVATE_CHECK_DELAY = 10000;
	
	
	private DrakeLeader()
	{
		addSpawnId(DRAKE_LEADER);
		addAttackId(DRAKE_LEADER);
		addKillId(DRAKE_LEADER);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if ((npc == null) || npc.isDead())
		{
			return;
		}
		
		if (evt.Equals("SPAWN_PRIVATES"))
		{
			if (npc.getScriptValue() > 0)
			{
				return;
			}
			
			npc.setScriptValue(1);
			Npc leader = npc;
			int spawned = 0;
			
			if (npc.OnPatrol)
			{
				
				for (int i = 0; i < PATROL_WARRIORS; i++)
				{
					addMinion(leader, DRAKE_WARRIOR);
				}
				
				spawned = PATROL_WARRIORS;
			}
			
			for (int i = spawned; i < PRIVATE_COUNT; i++)
			{
				addMinion(leader, PRIVATES[getRandom(PRIVATES.Length)]);
			}
		}
		else if (evt.Equals("PRIVATE_CHECK"))
		{
			
			if (npc.isInCombat())
			{
				startScriptTimer("PRIVATE_CHECK", PRIVATE_CHECK_DELAY, npc);
			}
			else
			{
				npc.deleteMe();
			}
		}
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (npc.getCurrentHp() > (npc.getMaxHp() * TRIGGER_HP_THRESHOLD))
		{
			return;
		}
		
		useSkill(npc, POWERFUL_RAGE, ENHANCE_PHYSICAL_DEFENCE, SKILL_USE_CHANCE_PERCENT, USE_SKILL_PERCENT);
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		Npc leader = npc;
		if (!leader.hasMinions())
		{
			return;
		}
		
		
		foreach (Npc minion in leader.getSpawnedMinions())
		{
			
			minion.DetachLeader();
			startScriptTimer("PRIVATE_CHECK", PRIVATE_CHECK_DELAY, minion);
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("SPAWN_PRIVATES", 500, npc);
	}
	
	
	private void useSkill(Npc npc, int skillFirst, int skillSecond, int skillUseChance, int useSkill)
	{
		if ((npc == null) || npc.isDead())
		{
			return;
		}
		
		if (npc.isCastingNow())
		{
			return;
		}
		
		if (getRandom(100) > skillUseChance)
		{
			return;
		}
		
		if (getRandom(100) <= useSkill)
		{
			npc.setTarget(npc);
			if (getRandomBoolean())
			{
				npc.doCast(new Skill(skillFirst, 1));
			}
			else
			{
				npc.doCast(new Skill(skillSecond, 1));
			}
		}
	}
	
	
	
}
