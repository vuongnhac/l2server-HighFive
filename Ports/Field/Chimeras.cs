#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for {@code Chimera} mobs.<br>
 * It defines their behaviors and actions within the Hellbound area.
 * @author DS
 */
internal class Chimeras : WorldScript
{
	// NPCs
	private static readonly int[] NPCS = new int[] {
		22349, // Chimera of Earth
		22350, // Chimera of Darkness
		22351, // Chimera of Wind
		22352, // Chimera of Fire
	};
	private const int CELTUS = 22353;

	// Locations
	private static readonly Location[] LOCATIONS = new Location[] {
		new Location(3678, 233418, -3319),
		new Location(2038, 237125, -3363),
		new Location(7222, 240617, -2033),
		new Location(9969, 235570, -1993)
	};

	// Skills
	private const int BOTTLE = 2359; // Magic Bottle

	// Items
	private const int DIM_LIFE_FORCE = 9680;
	private const int LIFE_FORCE = 9681;
	private const int CONTAINED_LIFE_FORCE = 9682;

	// Misc
	private static readonly int CONTAINED_LIFE_FORCE_AMOUNT = RatesConfig.RATE_DEATH_DROP_AMOUNT_MULTIPLIER > 1 ? (int) RatesConfig.RATE_DEATH_DROP_AMOUNT_MULTIPLIER : 1; // Retail value is 1

	/**
	 * Initializes the {@code Chimeras} script.<br>
	 * Registers specific NPC IDs for skill detection and spawning.
	 */
	public Chimeras()
	{
		addSkillSeeId(NPCS);
		addSpawnId(CELTUS);
		addSkillSeeId(CELTUS);
	}

	public override void onTimerEvent(string @event, StatSet @params, Npc npc, Player player)
	{
		switch (@event)
		{
			case "TELEPORT":
			{
				npc.teleToLocation(@params.getObject<Location>("loc"), false);
				break;
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It checks if the current level is {@code 7}.<br>
	 * If so, it moves the {@code Npc} to a random location from the predefined list.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		if (HellboundEngine.getInstance().getLevel() == 7) // Have random spawn points only in 7 level
		{
			Location loc = getRandomEntry(LOCATIONS);
			if (!npc.isInsideRadius2D(loc, 200))
			{
				npc.getSpawn().setLocation(loc);
				StatSet @params = new StatSet();
				@params.set("loc", loc);
				startScriptTimer("TELEPORT", @params, 100, npc);
			}
		}
	}

	/**
	 * Handles the logic when an {@code Npc} sees a specific skill being used.<br>
	 * This method checks if the {@code Skill} is a magic bottle and triggers special rewards.<br>
	 * It handles item drops and trust updates based on the NPC type.
	 * @param npc The {@code Npc} that is observing the action.
	 * @param caster The {@code Player} who performed the skill.
	 * @param skill The {@code Skill} object being used.
	 * @param targets A list of {@code WorldObject} objects targeted by the skill.
	 * @param isSummon A boolean indicating if the skill is a summon.
	 */
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<WorldObject> targets, bool isSummon)
	{
		if (((skill.getId() == BOTTLE) && !npc.isDead()) //
			&& ((!targets.isEmpty()) && (targets.get(0) == npc)) //
			&& (npc.getCurrentHp() < (npc.getMaxHp() * 0.1)))
		{
			if (HellboundEngine.getInstance().getLevel() == 7)
			{
				HellboundEngine.getInstance().updateTrust(3, true);
			}

			npc.setDead(true);
			if (npc.getId() == CELTUS)
			{
				npc.dropItem(caster, CONTAINED_LIFE_FORCE, CONTAINED_LIFE_FORCE_AMOUNT);
			}
			else
			{
				if (getRandom(100) < 80)
				{
					npc.dropItem(caster, DIM_LIFE_FORCE, 1);
				}
				else if (getRandom(100) < 80)
				{
					npc.dropItem(caster, LIFE_FORCE, 1);
				}
			}

			npc.onDecay();
		}
	}
}
