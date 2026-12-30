#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * The parades of {@code Dragon Valley}.<br>
 * Fourteen unseen watchers roll every 60 to 74 minutes and, one time in fourteen, the ground shakes and a parade is born at their site: three {@code Magma Drake Mother} with twenty seven {@code Magma Drake Hatchling}, or thirty {@code Gem Dragon Hatchling}, each shown after its own delay, running its lane once and leaving at the end of it.<br>
 * A mother brings two hatchlings of her own that follow her. The sites, lanes and delays come from {@code DragonValleyParades.xml}.
 * @author Altur
 */
internal class DragonValleyParades : WorldScript
{
	// NPCs
	private const int WATCHER = 32723;
	private const int MAGMA_DRAKE_MOTHER = 22835;
	private const int MAGMA_DRAKE_HATCHLING = 22836;
	private const int GEM_DRAGON_HATCHLING = 22837;

	// Misc
	private const int ROLL_INTERVAL = 3600000; // 60 minutes.
	private const int ROLL_RANDOM = 900000; // Up to 15 minutes more.
	private const int ROLL_TO_EVENT = 5000;
	private const int EVENT_CHANCE = 14; // One in.
	private const int DELAY_UNIT = 100; // The delays of the file are tenths of a second.
	private const int MOTHER_HATCHLINGS = 2;
	private const int QUAKE_INTENSITY = 50;
	private const int QUAKE_DURATION = 10;
	private readonly Map<string, List<ParadeNpc>> PARADES = new();

	public class ParadeNpc
	{
		public readonly int _npcId;
		public readonly int _x;
		public readonly int _y;
		public readonly int _z;
		public readonly int _heading;
		public readonly string _route;
		public readonly int _delay;

		internal ParadeNpc(int npcId, int x, int y, int z, int heading, string route, int delay)
		{
			_npcId = npcId;
			_x = x;
			_y = y;
			_z = z;
			_heading = heading;
			_route = route;
			_delay = delay;
		}

		public int getNpcId()
		{
			return _npcId;
		}

		public int getX()
		{
			return _x;
		}

		public int getY()
		{
			return _y;
		}

		public int getZ()
		{
			return _z;
		}

		public int getHeading()
		{
			return _heading;
		}

		public string getRoute()
		{
			return _route;
		}

		public int getDelay()
		{
			return _delay;
		}
	}

	/**
	 * Loads the parade sites and registers the watchers and the parade npcs.
	 */
	private DragonValleyParades()
	{
		load();
		addSpawnId(WATCHER);
		addRouteFinishedId(MAGMA_DRAKE_MOTHER, MAGMA_DRAKE_HATCHLING, GEM_DRAGON_HATCHLING);
		// The columns in DragonValleyParades.xml are made of 18969-18971, which Java never hears of: they would stand at the end of the road forever.
		addRouteFinishedId(18969, 18970, 18971);
	}

	/**
	 * Handles the roll of a watcher and the delayed appearance of a parade npc.
	 * @param event the timer name
	 * @param npc the NPC handling the event
	 * @param player the player interacting with the NPC
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if ((npc == null) || npc.isDead())
		{
			return;
		}

		switch (@event)
		{
			case "ROLL":
			{
				startScriptTimer("EVENT", ROLL_TO_EVENT, npc);
				startScriptTimer("ROLL", ROLL_INTERVAL + getRandom(ROLL_RANDOM), npc);
				break;
			}
			case "EVENT":
			{
				// The watcher and its maker roll apart in retail, the parade is born when both rolls match.
				if (getRandom(EVENT_CHANCE) != 0)
				{
					break;
				}

				SpawnPoint site = npc.getSpawn();
				List<ParadeNpc> parade = PARADES.get(siteKey(site.getX(), site.getY()));
				if (parade == null)
				{
					break;
				}

				npc.broadcastPacket(new Earthquake(npc.getX(), npc.getY(), npc.getZ(), QUAKE_INTENSITY, QUAKE_DURATION));
				foreach (ParadeNpc member in Each(parade))
				{
					Npc born = addSpawn(member.getNpcId(), member.getX(), member.getY(), member.getZ(), member.getHeading(), false, 0);
					born.getVariables().set("ROUTE", member.getRoute());
					born.setRandomWalking(false);
					born.setInvisible(true);
					born.disableCoreAI(true);
					startScriptTimer("SHOW", member.getDelay() * DELAY_UNIT, born);
				}
				break;
			}
			case "SHOW":
			{
				npc.setInvisible(false);
				npc.disableCoreAI(false);
				npc.setRunning();
				WalkingTaskManager.getInstance().startMoving(npc, npc.getVariables().getString("ROUTE"));
				if (npc.getId() == MAGMA_DRAKE_MOTHER)
				{
					for (int i = 0; i < MOTHER_HATCHLINGS; i++)
					{
						MinionList.spawnMinion(npc.asMonster(), MAGMA_DRAKE_HATCHLING);
					}
				}
				break;
			}
			default:
			{
				break;
			}
		}
	}

	public override void load()
	{
		PARADES.clear();
		parseDatapackFile("data/scripts/ai/areas/DragonValley/DragonValleyParades.xml");
	}

	public override void parseDocument(Document document, JFile file)
	{
		for (Node list = document.getFirstChild(); list != null; list = list.getNextSibling())
		{
			if (!"list".equals(list.getNodeName()))
			{
				continue;
			}

			for (Node parade = list.getFirstChild(); parade != null; parade = parade.getNextSibling())
			{
				if (!"parade".equals(parade.getNodeName()))
				{
					continue;
				}

				NamedNodeMap paradeAttrs = parade.getAttributes();
				List<ParadeNpc> npcs = new();
				for (Node npc = parade.getFirstChild(); npc != null; npc = npc.getNextSibling())
				{
					if (!"npc".equals(npc.getNodeName()))
					{
						continue;
					}

					NamedNodeMap attrs = npc.getAttributes();
					npcs.add(new ParadeNpc(parseInteger(attrs, "id"), parseInteger(attrs, "x"), parseInteger(attrs, "y"), parseInteger(attrs, "z"), parseInteger(attrs, "heading"), parseString(attrs, "route"), parseInteger(attrs, "delay")));
				}

				PARADES.put(siteKey(parseInteger(paradeAttrs, "x"), parseInteger(paradeAttrs, "y")), npcs);
			}
		}
	}

	/**
	 * A parade npc that reached the end of its lane leaves, a mother takes her hatchlings along.
	 * @param npc the npc that finished its route
	 */
	public override void onRouteFinished(Npc npc)
	{
		npc.deleteMe();
	}

	/**
	 * Hides a newly spawned watcher and starts its roll.
	 * @param npc the watcher
	 */
	public override void onSpawn(Npc npc)
	{
		npc.setInvisible(true);
		startScriptTimer("ROLL", ROLL_INTERVAL + getRandom(ROLL_RANDOM), npc);
	}

	private string siteKey(int x, int y)
	{
		return x + "-" + y;
	}

	/**
	 * Main entry point for the DragonValleyParades script.
	 * @param args Command line arguments (unused).
	 */

}
