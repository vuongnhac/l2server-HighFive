#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class DrakosAssasinSpawn : NpcScript
{
	
	private const int DRAKOS_WARRIOR = 22822;
	private const int DRAKOS_ASSASSIN = 22823;
	private const int DRAKOS_GUARDIAN = 22824;
	private const int DRAKOS_HUNTER = 22862;
	
	
	private const int WARRIOR_HUNTER_POWER_STRIKE = 6857;
	private const int ASSASIN_POWER_STRIKE = 6859;
	private const int GUARDIAN_POWER_STRIKE = 6860;
	
	
	private const double TRIGGER_HP_THRESHOLD = 0.60;
	private const int SKILL_USE_CHANCE_PERCENT = 1;
	private const int USE_SKILL_PERCENT = 30;
	private const int SPAWN_CHANCE_PERCENT = 1;
	private const int SPAWN_COUNT = 2;
	private const int MIN_SPAWN_ADD = 0;
	private const int MAX_SPAWN_ADD = 2;
	
	
	private DrakosAssasinSpawn()
	{
		addAttackId(DRAKOS_WARRIOR, DRAKOS_GUARDIAN, DRAKOS_HUNTER, DRAKOS_ASSASSIN);
		addSpawnId(DRAKOS_ASSASSIN);
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		switch (npc.getId())
		{
			case DRAKOS_WARRIOR:
			{
				spawnAssasin(npc, attacker, isSummon, SPAWN_CHANCE_PERCENT, SPAWN_COUNT, MIN_SPAWN_ADD, MAX_SPAWN_ADD, DRAKOS_ASSASSIN);
				
				if (npc.getCurrentHp() > (npc.getMaxHp() * TRIGGER_HP_THRESHOLD))
				{
					break;
				}
				
				useSkill(npc, attacker, WARRIOR_HUNTER_POWER_STRIKE, SKILL_USE_CHANCE_PERCENT, USE_SKILL_PERCENT);
				break;
			}
			case DRAKOS_GUARDIAN:
			{
				if (npc.getCurrentHp() > (npc.getMaxHp() * TRIGGER_HP_THRESHOLD))
				{
					break;
				}
				
				useSkill(npc, attacker, GUARDIAN_POWER_STRIKE, SKILL_USE_CHANCE_PERCENT, USE_SKILL_PERCENT);
				break;
			}
			case DRAKOS_HUNTER:
			{
				spawnAssasin(npc, attacker, isSummon, SPAWN_CHANCE_PERCENT, SPAWN_COUNT, MIN_SPAWN_ADD, MAX_SPAWN_ADD, DRAKOS_ASSASSIN);
				
				if (npc.getCurrentHp() > (npc.getMaxHp() * TRIGGER_HP_THRESHOLD))
				{
					break;
				}
				
				useSkill(npc, attacker, WARRIOR_HUNTER_POWER_STRIKE, SKILL_USE_CHANCE_PERCENT, USE_SKILL_PERCENT);
				break;
			}
			case DRAKOS_ASSASSIN:
			{
				if (npc.getCurrentHp() > (npc.getMaxHp() * TRIGGER_HP_THRESHOLD))
				{
					break;
				}
				
				useSkill(npc, attacker, ASSASIN_POWER_STRIKE, SKILL_USE_CHANCE_PERCENT, USE_SKILL_PERCENT);
				break;
			}
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		npc.setShowSummonAnimation(true);
	}
	
	
	private void spawnAssasin(Npc npc, Player player, bool isSummon, int chance, int assasinSpawnCount, int minSpawnAdd, int maxSpawnAdd, int npcId)
	{
		
		if (getRandom(100) >= chance)
		{
			return;
		}
		
		int spawnCount = assasinSpawnCount + getRandom(minSpawnAdd, maxSpawnAdd);
		for (int i = 0; i < spawnCount; i++)
		{
			Npc spawn = addSpawn(npcId, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), true, 0, true);
			addAttackDesire(spawn, player);
		}
	}
	
	
	private void useSkill(Npc npc, Player player, int skill, int skillUseChance, int useSkill)
	{
		if ((npc == null) || npc.isDead())
		{
			return;
		}
		
		if (player == null)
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
			npc.setTarget(player);
			npc.doCast(new Skill(skill, 1));
		}
	}
	
	
	
}
