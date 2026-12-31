#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Monsters with ShoutMsg parameters shout like the retail warrior AI: on spawn, now and then while idle or fighting, and when they die.
 * @author Mobius
 */
internal class WarriorShouts : WorldScript
{
	private static readonly int[] NPCS = new int[] {
		20376, // Varikan Brigand Leader
		20398, // Vrykolakas
		20520, // Pirate Captain Uthanka
		20522, // White Fang
		20738, // Kobold Looter Bepook
		22011, // Ghost of a Batur Chief
		22012, // Ghost of a Batur Chief
		22013, // Ghost of a Morek Chief
		22014, // Ghost of a Morek Chief
		22015, // Ghost of a Turka Chief
		22016, // Ghost of a Turka Chief
	};
	private const string TIMER = "SHOUT";

	private WarriorShouts()
	{
		addSpawnId(NPCS);
		addKillId(NPCS);
	}

	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (!@event.equals(TIMER) || (npc == null))
		{
			return;
		}

		if (npc.isDead() || !npc.isSpawned())
		{
			cancelScriptTimer(TIMER, npc);
			return;
		}

		if (npc.isInCombat())
		{
			if (Rnd.get(100) < 10)
			{
				shout(npc, "ShoutMsg3");
			}
		}
		else if (Rnd.get(1000) < 17)
		{
			shout(npc, "ShoutMsg2");
		}
	}

	public override void onSpawn(Npc npc)
	{
		shout(npc, "ShoutMsg1");
		StatSet parameters = npc.getParameters();
		if ((parameters.getInt("ShoutMsg2", 0) > 0) || (parameters.getInt("ShoutMsg3", 0) > 0))
		{
			startScriptTimer(TIMER, 10000, npc, true);
		}
	}

	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		cancelScriptTimer(TIMER, npc);
		if (Rnd.get(100) < 30)
		{
			shout(npc, "ShoutMsg4");
		}
	}

	/**
	 * Shouts the text of a ShoutMsg parameter to the players who see the {@code Npc}.
	 * @param npc The shouting {@code Npc}.
	 * @param parameter The ShoutMsg parameter name.
	 */
	private void shout(Npc npc, string parameter)
	{
		int stringId = npc.getParameters().getInt(parameter, 0);
		if (stringId > 0)
		{
			npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_SHOUT, (NpcStringId) stringId));
		}
	}

}
