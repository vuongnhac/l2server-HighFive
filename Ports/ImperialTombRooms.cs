#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the spawn makers of the {@code Imperial Tomb} rooms that talk to each other, the way the retail makers do.<br>
 * Rooms 05 to 08: the death of the Soldier Scarab of the room fills its hidden batch maker once.<br>
 * Rooms 09 to 11: three sibling makers, every death fills one of the three at random after the delay of the maker of the dead.<br>
 * Rooms 12 to 14: the first maker fills itself for seven deaths, the eighth brings the elite maker, and every elite death fills the first maker again and rearms its seven.<br>
 * Rooms 18 to 20: the Seer of Blood keeps the rest of the room away while it lives and lets it back in when it dies.
 * @author Altur
 */
internal class ImperialTombRooms : WorldScript
{
	// NPCs
	private const int SOLDIER_SCARAB = 21399; // The unique of rooms 05 to 08.
	private const int SEER_OF_BLOOD = 21434; // The unique of rooms 18 to 20.
	private static readonly int[] RANDOM_ROOM_NPCS = new int[] {
		21400, // Hexa Beetle
		21408, // Royal Guard of Empire
		21409, // Royal Guard of Empire
		21410, // Guardian Scarab
		21411, // Guardian Scarab
	};
	private static readonly int[] SERIAL_ROOM_NPCS = new int[] {
		21401, // Hexa Beetle
		21406, // Knight of Empire
		21407, // Knight of Empire
		21416, // Imperial Commander
		21417, // Imperial Commander
		21424, // Ashkenas
		21432, // Chakram Beetle
	};

	// Misc
	private const string MAKER_PREFIX = "godard14_"; // Group names are the retail maker names, godard14_<room>_<maker>.
	private const string FIRST_MAKER = "_01";
	private const string SECOND_MAKER = "_02";
	private const string THIRD_MAKER = "_03";
	private const string FILL_EVENT = "FILL_";
	private const int SIBLING_MAKERS = 3;
	private const int SERIAL_LOOPS = 7;
	private const int SERIAL_DELAY = 40000;
	private const int FIRST_MAKER_DELAY = 60000;
	private const int SECOND_MAKER_DELAY = 45000;
	private const int THIRD_MAKER_DELAY = 35000;
	private static readonly string[] UNIQUE_ROOMS = new string[] {
		"05",
		"06",
		"07",
		"08",
	};
	private static readonly string[] RANDOM_ROOMS = new string[] {
		"09",
		"10",
		"11",
	};
	private static readonly string[] SERIAL_ROOMS = new string[] {
		"12",
		"13",
		"14",
	};
	private static readonly string[] SEER_ROOMS = new string[] {
		"18",
		"19",
		"20",
	};

	private readonly Map<string, int> _serialLoops = new();

	/**
	 * Private constructor for the {@code ImperialTombRooms} class.<br>
	 * This constructor initializes the script by registering the NPC triggers of the rooms.<br>
	 */
	private ImperialTombRooms()
	{
		addKillId(SOLDIER_SCARAB, SEER_OF_BLOOD);
		addKillId(RANDOM_ROOM_NPCS);
		addKillId(SERIAL_ROOM_NPCS);
		addSpawnId(SEER_OF_BLOOD);
	}

	/**
	 * A fill message reaches its maker.
	 * @param event the event name
	 * @param npc the NPC
	 * @param player the player interacting with the NPC
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.startsWith(FILL_EVENT))
		{
			fillGroup(@event.substring(FILL_EVENT.length()));
		}
	}

	/**
	 * A newborn Seer of Blood sends the rest of its room away.
	 * @param npc The {@code Npc} that has just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		string seerRoom = roomOf(npc, SEER_ROOMS);
		if (seerRoom != null)
		{
			despawnGroup(MAKER_PREFIX + seerRoom + FIRST_MAKER);
		}
	}

	/**
	 * Routes each death to the maker logic of its room.
	 * @param npc the NPC that was killed
	 * @param killer the player who killed the NPC
	 * @param isSummon whether the killer is a summon
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		string group = groupName(npc);
		if (group == null)
		{
			// The uniques stand at the first level of their room, outside any group.
			if (npc.getId() == SOLDIER_SCARAB)
			{
				string uniqueRoom = roomOf(npc, UNIQUE_ROOMS);
				if (uniqueRoom != null)
				{
					fillGroup(MAKER_PREFIX + uniqueRoom + SECOND_MAKER);
				}
			}
			else if (npc.getId() == SEER_OF_BLOOD)
			{
				string seerRoom = roomOf(npc, SEER_ROOMS);
				if (seerRoom != null)
				{
					fillGroup(MAKER_PREFIX + seerRoom + FIRST_MAKER);
				}
			}
			return;
		}

		if (!group.startsWith(MAKER_PREFIX))
		{
			return;
		}

		int makerStart = group.length() - FIRST_MAKER.length();
		string room = group.substring(MAKER_PREFIX.length(), makerStart);
		string maker = group.substring(makerStart);
		if (isOneOf(room, RANDOM_ROOMS))
		{
			// The dead asks one of the three siblings to fill up, after the delay of its own maker.
			startScriptTimer(FILL_EVENT + MAKER_PREFIX + room + "_0" + (Rnd.get(SIBLING_MAKERS) + 1), makerDelay(maker));
		}
		else if (isOneOf(room, SERIAL_ROOMS))
		{
			if (maker.equals(FIRST_MAKER))
			{
				int loops = _serialLoops.getOrDefault(room, SERIAL_LOOPS);
				if (loops > 0)
				{
					_serialLoops.put(room, loops - 1);
					startScriptTimer(FILL_EVENT + group, SERIAL_DELAY);
				}
				else
				{
					startScriptTimer(FILL_EVENT + MAKER_PREFIX + room + SECOND_MAKER, SERIAL_DELAY);
				}
			}
			else
			{
				// An elite death rearms the seven and fills the first maker again.
				_serialLoops.put(room, SERIAL_LOOPS);
				startScriptTimer(FILL_EVENT + MAKER_PREFIX + room + FIRST_MAKER, SERIAL_DELAY);
			}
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

	/**
	 * The room of a first level npc, read from the name of its spawn template (godard14_2515_NN), when it is one of the given rooms.
	 * @param npc the npc
	 * @param rooms the rooms that count
	 * @return the two digit room, or {@code null}
	 */
	private string roomOf(Npc npc, string[] rooms)
	{
		NpcSpawnTemplate entry = spawnEntry(npc);
		if (entry == null)
		{
			return null;
		}

		string name = entry.getSpawnTemplate().getName();
		if (name == null)
		{
			return null;
		}

		int length = name.length();
		if (length < 2)
		{
			return null;
		}

		string room = name.substring(length - 2);
		return isOneOf(room, rooms) ? room : null;
	}

	private bool isOneOf(string room, string[] rooms)
	{
		foreach (string candidate in Each(rooms))
		{
			if (candidate.equals(room))
			{
				return true;
			}
		}

		return false;
	}

	private int makerDelay(string maker)
	{
		if (maker.equals(SECOND_MAKER))
		{
			return SECOND_MAKER_DELAY;
		}

		if (maker.equals(THIRD_MAKER))
		{
			return THIRD_MAKER_DELAY;
		}

		return FIRST_MAKER_DELAY;
	}

	private void despawnGroup(string name)
	{
		SpawnGroup group = SpawnData.getInstance().getSpawnGroupByName(name);
		if (group != null)
		{
			group.despawnAll();
		}
	}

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

	/**
	 * Main entry point for the ImperialTombRooms script.
	 * @param args Command line arguments (unused).
	 */

}
