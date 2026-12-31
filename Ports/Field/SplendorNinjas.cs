#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Blade, Punishment and Wailing of Splendor (retail saint_ninja AI).<br>
 * When first hit, the main form calls its other self with 80% chance, once. Out of combat both forms blink to another point of their territory every 5 minutes, and the other self leaves after 5 minutes out of combat.
 * @author Mobius
 */
internal class SplendorNinjas : WorldScript
{
	// Main form and its other self.
	private static readonly Map<int, int> OTHER_SELF = new();
	static SplendorNinjas()
	{
		OTHER_SELF.put(21524, 21525); // Blade of Splendor
		OTHER_SELF.put(21531, 21658); // Punishment of Splendor
		OTHER_SELF.put(21539, 21540); // Wailing of Splendor
	}

	// Skills
	private static readonly SkillHolder ULTIMATE_EVASION = new SkillHolder(4103, 2);
	private static readonly SkillHolder TELEPORT_EFFECT = new SkillHolder(4671, 1);

	// Misc
	private const long FIRST_TELEPORT_DELAY = 60000;
	private const long INTERVAL = 300000;

	private SplendorNinjas()
	{
		Set<int> mainForms = OTHER_SELF.keySet();
		addSpawnId(mainForms);
		addSpawnId(OTHER_SELF.values());
		addAttackId(mainForms);
	}

	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if ((npc == null) || npc.isDead())
		{
			return;
		}

		bool inCombat = npc.getAI().getIntention() == Intention.ATTACK;
		if (@event.equals("DESPAWN"))
		{
			if (inCombat)
			{
				startScriptTimer("DESPAWN", INTERVAL, npc);
			}
			else
			{
				npc.deleteMe();
			}
		}
		else if (@event.equals("TELEPORT"))
		{
			if (!inCombat)
			{
				SpawnPoint spawn = npc.getSpawn();
				NpcSpawnTemplate spawnTemplate = (spawn == null) ? null : spawn.getNpcSpawnTemplate();
				Location location = (spawnTemplate == null) ? null : spawnTemplate.getSpawnLocation();
				if (location != null)
				{
					npc.teleToLocation(location);
				}

				Skill teleportEffect = TELEPORT_EFFECT.getSkill();
				if (!npc.isSkillDisabled(teleportEffect))
				{
					npc.doCast(teleportEffect);
				}
			}

			startScriptTimer("TELEPORT", INTERVAL, npc);
		}
	}

	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (npc.isScriptValue(0) && (getRandom(100) < 80))
		{
			npc.setScriptValue(1);
			addAttackDesire(addSpawn(OTHER_SELF.get(npc.getId()).Value, npc.getX() + getRandom(20), npc.getY() + getRandom(20), npc.getZ(), npc.getHeading(), false, 0), attacker);
		}
	}

	public override void onSpawn(Npc npc)
	{
		npc.setScriptValue(0);
		npc.doCast(ULTIMATE_EVASION.getSkill());
		startScriptTimer("TELEPORT", FIRST_TELEPORT_DELAY, npc);
		if (!OTHER_SELF.containsKey(npc.getId()))
		{
			startScriptTimer("DESPAWN", INTERVAL, npc);
		}
	}

}
