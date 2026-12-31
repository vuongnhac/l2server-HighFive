#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the artificial intelligence for the {@code Cruma Border} herb totem within the {@code Cruma Tower} area.<br>
 * The totem is born with one of its four buffs chosen at random and leaves after a minute if nobody hits it.<br>
 * Damage cannot kill it: the hit that leaves it at 1 HP gives its buff to the whole party of the attacker, and it falls a second later.
 * @author Altur
 */
internal class HerbTotem : WorldScript
{
	// NPCs
	private const int CRUMA_BORDER = 18544;

	// Misc
	private const int BUFF_SLOTS = 4;
	private const int DEATH_DELAY = 1000; // After the buff.

	/**
	 * Private constructor for the {@code HerbTotem} class.<br>
	 * This constructor initializes the script by registering the {@code Cruma Border} NPC triggers.<br>
	 */
	private HerbTotem()
	{
		addSpawnId(CRUMA_BORDER);
		addAttackId(CRUMA_BORDER);
	}

	/**
	 * A totem nobody hit in its first minute leaves, and a totem that gave its buff falls.
	 * @param event the event name
	 * @param npc the totem
	 * @param player the player interacting with the NPC
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if ((npc != null) && !npc.isDead())
		{
			if (@event.equals("DESPAWN"))
			{
				if (npc.getVariables().getInt("HIT", 0) == 0)
				{
					npc.deleteMe();
				}
			}
			else if (@event.equals("DEATH"))
			{
				npc.doDie(npc);
			}
		}
	}

	/**
	 * Picks the buff of this life, keeps the totem alive at 1 HP and starts its minute.
	 * @param npc The {@code Npc} that has just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		npc.getVariables().set("BUFF_SLOT", Rnd.get(1, BUFF_SLOTS));
		npc.setUndying(true);
		npc.disableCoreAI(true);
		startScriptTimer("DESPAWN", npc.getParameters().getInt("DespawnTime") * 1000, npc);
	}

	/**
	 * Marks the totem as hit and, once it stands at 1 HP, gives its buff to the party of the attacker.
	 * @param npc the totem
	 * @param attacker the player performing the attack
	 * @param damage the amount of damage dealt
	 * @param isSummon whether the attack comes from a summon
	 * @param skill the skill used to perform the attack
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon, Skill skill)
	{
		NpcVariables variables = npc.getVariables();
		variables.set("HIT", 1);
		// The attack event fires before the hit lands on the HP, so the hit is discounted here.
		if (((npc.getCurrentHp() - damage) > 1) || (variables.getInt("BUFFED", 0) == 1))
		{
			return;
		}

		variables.set("BUFFED", 1);
		Skill buff = npc.getParameters().getObject<SkillHolder>("Skill0" + variables.getInt("BUFF_SLOT") + "_ID").getSkill();
		Party party = attacker.getParty();
		if (party != null)
		{
			foreach (Player member in Each(party.getMembers()))
			{
				giveBuff(npc, member, buff);
			}
		}
		else
		{
			giveBuff(npc, attacker, buff);
		}

		startScriptTimer("DEATH", DEATH_DELAY, npc);
	}

	/**
	 * Shows the cast and applies the buff straight away: a monster cast drops its playable targets, this one is the retail reward of the totem.
	 * @param npc the totem
	 * @param player the player receiving the buff
	 * @param buff the buff of this totem
	 */
	private void giveBuff(Npc npc, Player player, Skill buff)
	{
		npc.broadcastPacket(new MagicSkillUse(npc, player, buff.getId(), buff.getLevel(), 0, 0));
		buff.applyEffects(npc, player);
	}

	/**
	 * Main entry point for the HerbTotem script.
	 * @param args Command line arguments (unused).
	 */

}
