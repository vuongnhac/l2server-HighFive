#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Manages the parade event on Fantasy Isle.<br>
 * This {@code Script} handles the logic for moving NPCs and coordinating the parade sequence.
 * @author JOJO, Mobius
 */
internal class Parade : WorldScript
{
	private static readonly DateTimeFormatter DATE_FORMAT = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm");

	// @formatter:off
	internal readonly int[] ACTORS = new int[] {
		32379,	0,	32379,
		32379,	0,	32379,
		32379,	0,	32379,
		0,	0,	0,
		32380,	0,	32380,
		32380,	32381,	32380,
		32380,	0,	32380,
		32380,	32381,	32380,
		0,	0,	0,
		32382,	32382,	32382,
		32382,	32383,	32382,
		32383,	32384,	32383,
		32383,	32384,	32383,
		0,	0,	0,
		0,	32385,	0,
		32385,	0,	32385,
		0,	32385,	0,
		0,	0,	0,
		32412,	0,	32411,
		0,	0,	0,
		32421,	0,	32409,
		32423,	0,	32422,
		0,	0,	0,
		32420,	32419,	32417,
		32418,	0,	32416,
		0,	0,	0,
		32414,	0,	32414,
		0,	32413,	0,
		32414,	0,	32414,
		0,	0,	0,
		32393,	0,	32394,
		0,	32430,	0,
		32392,	0,	32391,
		0,	0,	0,
		0,	32404,	0,
		32403,	0,	32401,
		0,	0,	0,
		0,	32408,	0,
		32406,	0,	32407,
		0,	32405,	0,
		0,	0,	0,
		32390,	32389,	32387,
		32388,	0,	32386,
		0,	0,	0,
		0,	32400,	0,
		32397,	32398,	32396,
		0,	0,	0,
		0,	32450,	0,
		32448,	32449,	32447,
		0,	0,	0,
		32380,	0,	32380,
		32380,	32381,	32380,
		32380,	0,	32380,
		32380,	32381,	32380,
		0,	0,	0,
		32379,	0,	32379,
		32379,	0,	32379,
		32379,	0,	32379,
		0,	0,	0,
		0,	32415,	0
	};

	// (Northbound 270 degrees) Route 1
	private static readonly int[][] START1 = new int[][] {new int[] {-54780, -56810, -2015, 49152},new int[] {-54860, -56810, -2015, 49152},new int[] {-54940, -56810, -2015, 49152}};
	private static readonly int[][] GOAL1 = new int[][] {new int[] {-54780, -57965, -2015, 49152},new int[] {-54860, -57965, -2015, 49152},new int[] {-54940, -57965, -2015, 49152}};

	// (Westbound 180 degrees) Route 2
	private static readonly int[][] START2 = new int[][] {new int[] {-55715, -58900, -2015, 32768},new int[] {-55715, -58820, -2015, 32768},new int[] {-55715, -58740, -2015, 32768}};
	private static readonly int[][] GOAL2 = new int[][] {new int[] {-60850, -58900, -2015, 32768},new int[] {-60850, -58820, -2015, 32768},new int[] {-60850, -58740, -2015, 32768}};

	// (Southbound 90 degrees) Route 3
	private static readonly int[][] START3 = new int[][] {new int[] {-61790, -57965, -2015, 16384},new int[] {-61710, -57965, -2015, 16384},new int[] {-61630, -57965, -2015, 16384}};
	private static readonly int[][] GOAL3 = new int[][] {new int[] {-61790, -53890, -2116, 16384},new int[] {-61710, -53890, -2116, 16384},new int[] {-61630, -53890, -2116, 16384}};

	// (Eastbound 0 degrees) Route 4
	private static readonly int[][] START4 = new int[][] {new int[] {-60840, -52990, -2108, 0},new int[] {-60840, -53070, -2108, 0},new int[] {-60840, -53150, -2108, 0}};
	private static readonly int[][] GOAL4 = new int[][] {new int[] {-58620, -52990, -2015, 0},new int[] {-58620, -53070, -2015, 0},new int[] {-58620, -53150, -2015, 0}};

	// (To 315 degrees northeast) Route 5
	private static readonly int[][] START5 = new int[][] {new int[] {-57233, -53554, -2015, 57344},new int[] {-57290, -53610, -2015, 57344},new int[] {-57346, -53667, -2015, 57344}};
	private static readonly int[][] GOAL5 = new int[][] {new int[] {-55338, -55435, -2015, 57344},new int[] {-55395, -55491, -2015, 57344},new int[] {-55451, -55547, -2015, 57344}};

	internal readonly int[][][] START = new int[][][] {START1, START2, START3, START4, START5};
	internal readonly int[][][] GOAL = new int[][][] {GOAL1, GOAL2, GOAL3, GOAL4, GOAL5};
	// @formatter:on

	internal int npcIndex;
	internal Set<Npc> spawns = new Set<Npc>();

	/**
	 * Initializes the {@code Parade} script.<br>
	 * This constructor schedules the parade to start at {@code 8:00}.<br>
	 * It repeats every {@code 6} hours using a repeating script timer.
	 */
	public Parade()
	{
		// Starts at 8:00 and repeats every 6 hours.
		long diff = timeLeftMilli(8, 0, 0);
		long cycle = 3600000;
		startScriptTimer("START", diff, cycle);

		// Test - Starts 3 minutes after server startup and repeats every 20 minutes.
		// final long diff = timeLeftMilli(8, 0, 0), cycle = 600000;
		// ThreadPoolManager.scheduleAtFixedRate(new Start(), 180000, cycle);

		LOGGER.info("Fantasy Isle: Parade starting at " + DATE_FORMAT.format(DateTimeOffset.FromUnixTimeMilliseconds(JSystem.currentTimeMillis() + diff).LocalDateTime) + " and is scheduled each next " + (cycle / 3600000) + " hours.");
	}

	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "START":
			{
				load();
				startScriptTimer("SPAWN", 0, 5000);
				startScriptTimer("DELETE", 10000, 1000);
				startScriptTimer("CLEAN", 420000);
				break;
			}
			case "SPAWN":
			{
				for (int i = 0; i < 3; ++i)
				{
					if (npcIndex >= ACTORS.Length)
					{
						cancelScriptTimer("SPAWN");
						break;
					}

					int npcId = ACTORS[npcIndex++];
					if (npcId == 0)
					{
						continue;
					}

					for (int route = 0; route < 5; ++route)
					{
						int[] start = START[route][i];
						int[] goal = GOAL[route][i];
						Npc actor = addSpawn(npcId, start[0], start[1], start[2], start[3], false, 0);
						actor.setRunning();
						actor.getAI().setIntentionMoveTo(new Location(goal[0], goal[1], goal[2], goal[3]));
						spawns.add(actor);
					}
				}
				break;
			}
			case "DELETE":
			{
				if (spawns.isEmpty())
				{
					return;
				}

				foreach (Npc actor in Each(spawns))
				{
					if (actor != null)
					{
						if (actor.calculateDistance2D(actor.getXdestination(), actor.getYdestination(), 0) < 100)
						{
							actor.deleteMe();
							spawns.remove(actor);
						}
						else if (!actor.isMoving())
						{
							actor.getAI().setIntentionMoveTo(new Location(actor.getXdestination(), actor.getYdestination(), actor.getZdestination(), actor.getHeading()));
						}
					}
				}

				if (spawns.isEmpty())
				{
					cancelScriptTimer("DELETE");
				}
				break;
			}
			case "CLEAN":
			{
				cancelScriptTimer("SPAWN");
				cancelScriptTimer("DELETE");
				cancelScriptTimer("CLEAN");
				clean();
				break;
			}
		}
	}

	/**
	 * Initializes the parade state.<br>
	 * Sets the {@code npcIndex} to {@code 0}.
	 */
	public override void load()
	{
		npcIndex = 0;
	}

	/**
	 * Removes all active parade NPCs from the world.<br>
	 * This method calls {@code deleteMe()} on every NPC in the {@code spawns} collection.<br>
	 * It then clears the {@code spawns} list to reset the state.
	 */
	internal void clean()
	{
		foreach (Npc spawn in Each(spawns))
		{
			if (spawn != null)
			{
				spawn.deleteMe();
			}
		}

		spawns.clear();
	}

	/**
	 * Calculates the remaining time until a specific hour, minute, and second.<br>
	 * This method converts the input time into milliseconds based on game ticks.
	 * @param hh The target hour of the day.
	 * @param mm The target minute of the day.
	 * @param ss The target second of the day.
	 * @return The remaining time in milliseconds.
	 */
	private long timeLeftMilli(int hh, int mm, int ss)
	{
		int now = (GameTimeTaskManager.getInstance().getGameTicks() * 60) / 100;
		int dd = ((hh * 3600) + (mm * 60) + ss) - (now % 86400);
		if (dd < 0)
		{
			dd += 86400;
		}

		return (dd * 1000) / 6;
	}

	/**
	 * This is the entry point for the {@code Parade} class.<br>
	 * It initializes a new instance of the {@code Parade} script.
	 * @param args The command line arguments passed to the application.
	 */

}
