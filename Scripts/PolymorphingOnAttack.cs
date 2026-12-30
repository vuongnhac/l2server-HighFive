#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class PolymorphingOnAttack : NpcScript
{
	private static readonly Dictionary<int, List<int>> MOBSPAWNS = new();
	static PolymorphingOnAttack()
 {
		
		MOBSPAWNS.Add(21258, Arrays.asList(21259, -1, 101, 100, -1)); 
		MOBSPAWNS.Add(21261, Arrays.asList(21262, 50, 70, 30, 0)); 
		MOBSPAWNS.Add(21262, Arrays.asList(21263, 30, 50, 20, 1)); 
		MOBSPAWNS.Add(21263, Arrays.asList(21264, 5, 30, 10, 2)); 
		MOBSPAWNS.Add(21265, Arrays.asList(21271, 50, 70, 30, 0)); 
		MOBSPAWNS.Add(21266, Arrays.asList(21269, -1, 101, 100, -1)); 
		MOBSPAWNS.Add(21267, Arrays.asList(21270, -1, 101, 100, -1)); 
		MOBSPAWNS.Add(21271, Arrays.asList(21272, 30, 50, 20, 1)); 
		MOBSPAWNS.Add(21272, Arrays.asList(21273, 5, 30, 10, 2)); 
		MOBSPAWNS.Add(20832, Arrays.asList(21602, 50, 70, 30, 0)); 
		MOBSPAWNS.Add(21602, Arrays.asList(21603, 30, 50, 20, 1)); 
		MOBSPAWNS.Add(20833, Arrays.asList(21605, 50, 70, 30, 0)); 
		MOBSPAWNS.Add(21605, Arrays.asList(21606, 30, 50, 20, 1)); 
		MOBSPAWNS.Add(20835, Arrays.asList(21608, 50, 70, 30, 0)); 
		MOBSPAWNS.Add(21608, Arrays.asList(21609, 30, 50, 20, 1)); 
		MOBSPAWNS.Add(20839, Arrays.asList(21611, 50, 70, 30, 0)); 
		MOBSPAWNS.Add(21611, Arrays.asList(21612, 30, 50, 20, 1)); 
		MOBSPAWNS.Add(20840, Arrays.asList(21614, 50, 70, 30, 0)); 
		MOBSPAWNS.Add(21614, Arrays.asList(21615, 30, 50, 20, 1)); 
		MOBSPAWNS.Add(20841, Arrays.asList(21617, 50, 70, 30, 0)); 
		MOBSPAWNS.Add(21617, Arrays.asList(21618, 30, 50, 20, 1)); 
		MOBSPAWNS.Add(20842, Arrays.asList(21620, 50, 70, 30, 0)); 
		MOBSPAWNS.Add(21620, Arrays.asList(21621, 30, 50, 20, 1)); 
		MOBSPAWNS.Add(20843, Arrays.asList(21623, 50, 70, 30, 0)); 
		MOBSPAWNS.Add(21623, Arrays.asList(21624, 30, 50, 20, 1)); 
		MOBSPAWNS.Add(20844, Arrays.asList(21626, 50, 70, 30, 0)); 
		MOBSPAWNS.Add(21626, Arrays.asList(21627, 30, 50, 20, 1)); 
		MOBSPAWNS.Add(20845, Arrays.asList(21629, 50, 70, 30, 0)); 
		MOBSPAWNS.Add(21629, Arrays.asList(21630, 30, 50, 20, 1)); 
		MOBSPAWNS.Add(20846, Arrays.asList(21632, 50, 70, 30, 0)); 
		MOBSPAWNS.Add(21632, Arrays.asList(21633, 30, 50, 20, 1)); 
		MOBSPAWNS.Add(20847, Arrays.asList(21635, 50, 70, 30, 0)); 
		MOBSPAWNS.Add(21635, Arrays.asList(21636, 30, 50, 20, 1)); 
		MOBSPAWNS.Add(21521, Arrays.asList(21522, 50, 70, 30, -1)); 
		MOBSPAWNS.Add(21527, Arrays.asList(21528, 50, 70, 30, -1)); 
		MOBSPAWNS.Add(21533, Arrays.asList(21534, 50, 70, 30, -1)); 
		MOBSPAWNS.Add(21537, Arrays.asList(21538, 50, 70, 30, -1)); 
	}
	
	private static readonly NpcStringId[][] MOBTEXTS =
	{
		new NpcStringId[]
		{
			NpcStringId.ENOUGH_FOOLING_AROUND_GET_READY_TO_DIE,
			NpcStringId.YOU_IDIOT_I_VE_JUST_BEEN_TOYING_WITH_YOU,
			NpcStringId.NOW_THE_FUN_STARTS
		},
		new NpcStringId[]
		{
			NpcStringId.I_MUST_ADMIT_NO_ONE_MAKES_MY_BLOOD_BOIL_QUITE_LIKE_YOU_DO,
			NpcStringId.NOW_THE_BATTLE_BEGINS,
			NpcStringId.WITNESS_MY_TRUE_POWER
		},
		new NpcStringId[]
		{
			NpcStringId.PREPARE_TO_DIE,
			NpcStringId.I_LL_DOUBLE_MY_STRENGTH,
			NpcStringId.YOU_HAVE_MORE_SKILL_THAN_I_THOUGHT
		}
	};
	
	
	private PolymorphingOnAttack()
	{
		addAttackId(MOBSPAWNS.Keys.ToArray());
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (npc.isSpawned() && !npc.isDead())
		{
			List<int> tmp = MOBSPAWNS[npc.getId()];
			int hpPercent = (int) ((npc.getCurrentHp() * 100) / npc.getMaxHp());
			if ((tmp != null) && (hpPercent > tmp[1]) && (hpPercent < tmp[2]) && (getRandom(100) < tmp[3]))
			{
				if (tmp[4] >= 0)
				{
					npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, getRandomEntry(MOBTEXTS[tmp[4]])));
				}
				
				npc.deleteMe();
				Npc newNpc = addSpawn(tmp[0], npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
				Npc pet=isSummon && attacker.hasSummon()?attacker.Summon:null;
				newNpc.setRunning();
				if(pet!=null){newNpc.addDamageHate(pet,0,500);return;} newNpc.addDamageHate(attacker,0,500);
				newNpc.attack(attacker);
			}
		}
	}
	
	
	
}
