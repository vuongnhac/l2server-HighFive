#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Orc overlords with the retail SpecialSkill parameter call on their Ultimate Buff when they are about to fall.<br>
 * Below 30% HP, each hit has a 10% chance to make an overlord shout and cast it, unless it is already active.
 * @author Mobius
 */
internal class SpecialSkillMonsters : WorldScript
{
	private static readonly int[] NPCS = new int[] {
		20270, // Breka Orc Overlord
		20495, // Turek Orc Warlord
		20588, // Timak Orc Overlord
		20778, // Ragna Orc Overlord
		21116, // Hames Orc Overlord
	};
	private static readonly SkillHolder ULTIMATE_BUFF = new SkillHolder(4318, 1);
	private static readonly string[] MESSAGES = new string[] {
		"Dear ultimate power!!!",
		"I never thought I'd use this against a novice!",
		"You won't take me down easily.",
		"The battle has just begun!"
	};

	private SpecialSkillMonsters()
	{
		addAttackId(NPCS);
	}

	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if ((npc.getCurrentHp() > (npc.getMaxHp() * 0.3)) || (getRandom(100) >= 10) || npc.isAffectedBySkill(ULTIMATE_BUFF.getSkillId()))
		{
			return;
		}

		npc.broadcastSay(ChatType.NPC_GENERAL, getRandomEntry(MESSAGES));
		npc.setTarget(npc);
		npc.doCast(ULTIMATE_BUFF.getSkill());
	}

}
