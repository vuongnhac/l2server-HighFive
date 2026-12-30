#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Pagan Temple chapel makers.<br>
 * Each chapel of the temple has a second maker that retail drives from the first one: when a chapel boss dies the second maker fills up its missing npcs, and in the four chapels of the high priest the alternative maker and the ritual victim only live while the priest is dead.
 * @author Altur
 */
internal class PaganChapels : WorldScript
{
	// NPCs
	private const int CHAPEL_1ST_BOSS = 22146; // Triol's Priest, chapels 17 to 28
	private const int CHAPEL_2ND_BOSS = 22151; // Triol's Priest, chapels 29 to 38
	private const int HIGH_PRIEST = 22155; // Triol's High Priest, chapels 39 to 42

	// Spawn templates of the chapels where the high priest excludes the alternative maker
	private static readonly string[] EXCLUSIVE_CHAPELS = new string[] {
		"rune14_1916_39",
		"rune14_1916_40",
		"rune14_1916_41",
		"rune14_1916_42"
	};

	// Group name suffixes, the retail maker names
	private const string FIRST_MAKER = "m1";
	private const string SECOND_MAKER = "m2";
	private const string VICTIM_GROUP = "m1_victim";

	private PaganChapels()
	{
		addKillId(CHAPEL_1ST_BOSS, CHAPEL_2ND_BOSS, HIGH_PRIEST);
		addSpawnId(HIGH_PRIEST);
	}

	public override void onSpawn(Npc npc)
	{
		string chapel = exclusiveChapel(npc);
		if (chapel != null)
		{
			// While the high priest lives his maker keeps the alternative maker and the victim despawned.
			despawnGroup(chapel + SECOND_MAKER);
			despawnGroup(chapel + VICTIM_GROUP);
		}
	}

	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (npc.getId() == HIGH_PRIEST)
		{
			string chapel = exclusiveChapel(npc);
			if (chapel != null)
			{
				fillGroup(chapel + SECOND_MAKER);
				fillGroup(chapel + VICTIM_GROUP);
			}
			return;
		}

		// A chapel boss dies and its first maker asks the second maker of the same chapel to fill up.
		string maker = groupName(npc);
		if ((maker != null) && maker.endsWith(FIRST_MAKER))
		{
			fillGroup(maker.substring(0, maker.length() - FIRST_MAKER.length()) + SECOND_MAKER);
		}
	}

	private NpcSpawnTemplate spawnEntry(Npc npc)
	{
		SpawnPoint spawn = npc.getSpawn();
		if (spawn == null)
		{
			return null;
		}

		return spawn.getNpcSpawnTemplate();
	}

	private string groupName(Npc npc)
	{
		NpcSpawnTemplate entry = spawnEntry(npc);
		if (entry == null)
		{
			return null;
		}

		SpawnGroup group = entry.getGroup();
		if (group == null)
		{
			return null;
		}

		return group.getName();
	}

	private string exclusiveChapel(Npc npc)
	{
		NpcSpawnTemplate entry = spawnEntry(npc);
		if (entry == null)
		{
			return null;
		}

		string name = entry.getSpawnTemplate().getName();
		foreach (string chapel in Each(EXCLUSIVE_CHAPELS))
		{
			if (chapel.equals(name))
			{
				return chapel;
			}
		}

		return null;
	}

	private void despawnGroup(string name)
	{
		SpawnGroup group = SpawnData.getInstance().getSpawnGroupByName(name);
		if (group != null)
		{
			group.despawnAll();
		}
	}

	/**
	 * Spawns what every entry of the group is missing, the way the retail maker answers the 1001 event.
	 * @param name The group name.
	 */
	private void fillGroup(string name)
	{
		SpawnGroup group = SpawnData.getInstance().getSpawnGroupByName(name);
		if (group == null)
		{
			return;
		}

		foreach (NpcSpawnTemplate entry in Each(group.getSpawns()))
		{
			int alive = 0;
			foreach (Npc spawned in Each(entry.getSpawnedNpcs()))
			{
				if (!spawned.isDead())
				{
					alive++;
				}
			}

			for (int i = alive; i < entry.getCount(); i++)
			{
				entry.spawnOne(null);
			}
		}
	}

}
