#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class DragonKnight : NpcScript
{
	
	private const int DRAGON_KNIGHT = 22844;
	private const int DRAGON_KNIGHT2 = 22845;
	private const int ELITE_DRAGON_KNIGHT = 22846;
	private const int DRAGON_WARRIOR = 22847;
	
	
	private const int KNIGHT_SPAWN_CHANCE_PERCENT = 50;
	private const int ELITE_KNIGHT_SPAWN_CHANCE_PERCENT = 20;
	private const int WARRIORS_SPAWN_COUNT_SMALL = 2;
	private const int WARRIORS_SPAWN_COUNT_MEDIUM = 4;
	private const int WARRIORS_SPAWN_COUNT_LARGE = 8;
	
	
	private DragonKnight()
	{
		addKillId(DRAGON_KNIGHT, DRAGON_KNIGHT2, ELITE_DRAGON_KNIGHT);
		addSpawnId(DRAGON_KNIGHT, DRAGON_KNIGHT2, ELITE_DRAGON_KNIGHT);
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		Npc knight = npc;
		if (knight.hasMinions())
		{
			Npc warriors = knight.getMinionList();
			
			foreach (Npc warrior in warriors.getSpawnedMinions())
			{
				warrior.deleteMe();
			}
		}
		
		if (npc.getId() == DRAGON_KNIGHT)
		{
			spawnKnight(npc, killer, KNIGHT_SPAWN_CHANCE_PERCENT, DRAGON_KNIGHT2);
		}
		else if (npc.getId() == DRAGON_KNIGHT2)
		{
			spawnKnight(npc, killer, ELITE_KNIGHT_SPAWN_CHANCE_PERCENT, ELITE_DRAGON_KNIGHT);
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		switch (npc.getId())
		{
			case DRAGON_KNIGHT:
			{
				spawnWarriors(npc, WARRIORS_SPAWN_COUNT_SMALL);
				break;
			}
			case DRAGON_KNIGHT2:
			{
				npc.broadcastSay(ChatType.NPC_SHOUT, getRandomBoolean() ? NpcStringId.THOSE_WHO_SET_FOOT_IN_THIS_PLACE_SHALL_NOT_LEAVE_ALIVE : NpcStringId.WORTHLESS_CREATURES_I_WILL_GRANT_YOU_ETERNAL_SLEEP_IN_FIRE_AND_BRIMSTONE);
				spawnWarriors(npc, WARRIORS_SPAWN_COUNT_MEDIUM);
				break;
			}
			case ELITE_DRAGON_KNIGHT:
			{
				npc.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.IF_YOU_WISH_TO_SEE_HELL_I_WILL_GRANT_YOU_YOUR_WISH);
				spawnWarriors(npc, WARRIORS_SPAWN_COUNT_LARGE);
				break;
			}
			default:
			{
				break;
			}
		}
	}
	
	
	private void spawnWarriors(Npc npc, int warriorSpawnCount)
	{
		Npc knight = npc;
		for (int i = 0; i < warriorSpawnCount; i++)
		{
			addMinion(knight, DRAGON_WARRIOR);
		}
	}
	
	
	private void spawnKnight(Npc npc, Player player, int chance, int npcId)
	{
		if (getRandom(100) >= chance)
		{
			return;
		}
		
		addAttackDesire(addSpawn(npcId, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), true, 0, true), player);
	}
	
	
	
}
