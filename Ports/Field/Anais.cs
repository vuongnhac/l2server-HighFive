#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the boss {@code Anais}.<br>
 * It defines the behaviors and logic used by this specific NPC during combat.
 * @author nonom
 */
internal class Anais : WorldScript
{
	// NPCs
	private const int ANAIS = 25701;
	private const int DIVINE_BURNER = 18915;
	private const int GRAIL_WARD = 18929;

	// Skill
	private static readonly SkillHolder DIVINE_NOVA = new SkillHolder(6326, 1);

	// Instances
	internal List<Npc> _divineBurners = new(4);
	private Player _nextTarget = null;
	private Npc _current = null;
	private int _pot = 0;

	/**
	 * Private constructor for the {@code Anais} class.<br>
	 * It initializes the required attack, spawn, and kill IDs.<br>
	 * This method is not intended to be called from outside this class.
	 */
	private Anais()
	{
		addAttackId(ANAIS);
		addSpawnId(DIVINE_BURNER);
		addKillId(GRAIL_WARD);
	}

	/**
	 * Handles specific AI events for the {@code Anais} boss.<br>
	 * It processes logic for checking targets, attacking guards, and self-destruction.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} instance currently executing the script.
	 * @param player The {@code Player} involved in the current action.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "CHECK":
			{
				if (!npc.isAttackingNow())
				{
					cancelScriptTimer("CHECK", npc);
				}

				if ((_current != null) || (_pot < 4))
				{
					WorldObject target = npc.getTarget();
					_nextTarget = (target != null) && target.isPlayer() ? target.asPlayer() : null;

					Npc b = _divineBurners.get(_pot);
					_pot += 1;
					b.setDisplayEffect(1);
					b.setWalking();

					Npc ward = addSpawn(GRAIL_WARD, new Location(b.getX(), b.getY(), b.getZ()), true, 0);
					ward.asAttackable().addDamageHate(_nextTarget, 0, 999);
					ward.setRunning();

					CreatureAI ai = ward.getAI();
					ai.setIntentionAttack(_nextTarget);
					startScriptTimer("GUARD_ATTACK", 1000, ward, _nextTarget, true);
					startScriptTimer("SUICIDE", 20000, ward);
					ai.setIntentionAttack(_nextTarget);
				}
				break;
			}
			case "GUARD_ATTACK":
			{
				if (_nextTarget != null)
				{
					double distance = npc.calculateDistance2D(_nextTarget);
					if (distance < 100)
					{
						npc.doCast(DIVINE_NOVA.getSkill());
					}
					else if (distance > 2000)
					{
						npc.doDie(null);
						cancelScriptTimer("GUARD_ATTACK", npc, player);
					}
				}
				break;
			}
			case "SUICIDE":
			{
				npc.doCast(DIVINE_NOVA.getSkill());
				cancelScriptTimer("GUARD_ATTACK", npc, _nextTarget);
				if (_current != null)
				{
					_current.setDisplayEffect(2);
					_current.setWalking();
					_current = null;
				}

				npc.doDie(null);
				break;
			}
		}
	}

	/**
	 * Handles the behavior of a divine burner when it attacks.<br>
	 * It updates the visual effects and movement state of the NPC.<br>
	 * This method also manages the quest timer for specific burners.
	 * @param pot The index of the burner in the list.
	 * @param anais The {@code Npc} instance representing Anais.
	 */
	private void burnerOnAttack(int pot, Npc anais)
	{
		Npc npc = _divineBurners.get(pot);
		npc.setDisplayEffect(1);
		npc.setWalking();
		if (pot < 4)
		{
			_current = npc;
			if (!hasScriptTimer("CHECK", anais))
			{
				startScriptTimer("CHECK", 3000, anais);
			}
		}
		else
		{
			cancelScriptTimer("CHECK", anais);
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked.<br>
	 * This method determines which action to take based on the current health of the {@code Npc}.<br>
	 * It triggers specific behaviors depending on the internal potion state.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} who performed the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon Whether the attack was performed by a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (_pot == 0)
		{
			burnerOnAttack(0, npc);
		}
		else if ((npc.getCurrentHp() <= (npc.getMaxHp() * 0.75)) && (_pot == 1))
		{
			burnerOnAttack(1, npc);
		}
		else if ((npc.getCurrentHp() <= (npc.getMaxHp() * 0.5)) && (_pot == 2))
		{
			burnerOnAttack(2, npc);
		}
		else if ((npc.getCurrentHp() <= (npc.getMaxHp() * 0.25)) && (_pot == 3))
		{
			burnerOnAttack(3, npc);
		}
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It adds the new {@code Npc} to the internal list of divine burners.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		_divineBurners.add(npc);
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It handles the logic for effects that occur after a death.<br>
	 * It also resets specific quest timers and updates the current target state.
	 * @param npc The {@code Npc} instance that was killed.
	 * @param killer The {@code Player} who dealt the killing blow.
	 * @param isSummon Indicates if the kill was performed by a summon as {@code true}.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		npc.doCast(DIVINE_NOVA.getSkill());
		cancelScriptTimer("GUARD_ATTACK", npc, _nextTarget);
		cancelScriptTimer("CHECK", npc);
		if (_current != null)
		{
			_current.setDisplayEffect(2);
			_current.setWalking();
			_current = null;
		}
	}

	/**
	 * This is the entry point for the {@code Anais} class.<br>
	 * It initializes a new instance of the {@code Anais} object.
	 * @param args Command line arguments passed to the application.
	 */

}
