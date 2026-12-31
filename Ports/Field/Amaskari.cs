#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class manages the dialogue and specific skill behaviors for {@code Amaskari} and its minions.<br>
 * It handles automated chat sequences and triggers certain skills during interactions.
 * @author GKR
 */
internal class Amaskari : WorldScript
{
	// NPCs
	private const int AMASKARI = 22449;
	private const int AMASKARI_PRISONER = 22450;

	// Skills
	// private static final SkillHolder INVINCIBILITY = new SkillHolder(5417, 1);
	private const int BUFF_ID = 4632;
	private static readonly SkillHolder[] BUFF = new SkillHolder[] {
		new SkillHolder(BUFF_ID, 1),
		new SkillHolder(BUFF_ID, 2),
		new SkillHolder(BUFF_ID, 3)
	};

	// Misc
	private static readonly NpcStringId[] AMASKARI_NPCSTRING_ID = new NpcStringId[] {
		NpcStringId.I_LL_MAKE_EVERYONE_FEEL_THE_SAME_SUFFERING_AS_ME,
		NpcStringId.HA_HA_YES_DIE_SLOWLY_WRITHING_IN_PAIN_AND_AGONY,
		NpcStringId.MORE_NEED_MORE_SEVERE_PAIN,
		NpcStringId.SOMETHING_IS_BURNING_INSIDE_MY_BODY
	};
	private static readonly NpcStringId[] MINIONS_NPCSTRING_ID = new NpcStringId[] {
		NpcStringId.AHH_MY_LIFE_IS_BEING_DRAINED_OUT,
		NpcStringId.THANK_YOU_FOR_SAVING_ME,
		NpcStringId.IT_WILL_KILL_EVERYONE,
		NpcStringId.EEEK_I_FEEL_SICK_YOW
	};

	/**
	 * Initializes the {@code Amaskari} script.<br>
	 * Registers the required IDs for attacks, kills, and spawns.
	 */
	public Amaskari()
	{
		addKillId(AMASKARI, AMASKARI_PRISONER);
		addAttackId(AMASKARI);
		addSpawnId(AMASKARI_PRISONER);
	}

	/**
	 * Handles specific events for the {@code Amaskari} script.<br>
	 * It processes logic for stopping toggles and spawning messages.
	 * @param event The name of the timer to trigger.
	 * @param npc The {@code Npc} instance involved in the timer.
	 * @param player The {@code Player} instance involved in the timer.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equalsIgnoreCase("stop_toggle"))
		{
			npc.broadcastSay(ChatType.NPC_GENERAL, AMASKARI_NPCSTRING_ID[2]);
			npc.asMonster().clearAggroList();
			npc.asMonster().getAI().setIntentionActive();
			npc.setInvul(false);
			// npc.doCast(INVINCIBILITY.getSkill())
		}
		else if (@event.equalsIgnoreCase("onspawn_msg") && (npc != null) && !npc.isDead())
		{
			if (getRandom(100) > 20)
			{
				npc.broadcastSay(ChatType.NPC_GENERAL, MINIONS_NPCSTRING_ID[2]);
			}
			else if (getRandom(100) > 40)
			{
				npc.broadcastSay(ChatType.NPC_GENERAL, MINIONS_NPCSTRING_ID[3]);
			}

			startScriptTimer("onspawn_msg", (getRandom(8) + 1) * 30000, npc);
		}
	}

	/**
	 * Handles logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * This method triggers specific dialogue and effects for the boss.<br>
	 * It also manages reactions for any active minions.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the target.
	 * @param isSummon Indicates if the attack was performed by a summon.
	 * @param skill The {@code Skill} used for the attack.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon, Skill skill)
	{
		if ((npc.getId() == AMASKARI) && (getRandom(1000) < 25))
		{
			npc.broadcastSay(ChatType.NPC_GENERAL, AMASKARI_NPCSTRING_ID[0]);
			foreach (Npc minion in Each(npc.asMonster().getMinionList().getSpawnedMinions()))
			{
				if ((minion != null) && !minion.isDead() && (getRandom(10) == 0))
				{
					minion.broadcastSay(ChatType.NPC_GENERAL, MINIONS_NPCSTRING_ID[0]);
					double currentHp = minion.getCurrentHp();
					minion.setCurrentHp(currentHp - (currentHp / 5));
				}
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It handles special logic for prisoners and minions.<br>
	 * Prisoners trigger specific dialogue and buffs on their masters.<br>
	 * Minions may speak before being deleted.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who killed the {@code Npc}.
	 * @param isSummon Indicates if the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		int npcId = npc.getId();
		if (npcId == AMASKARI_PRISONER)
		{
			Npc master = npc.asMonster().getLeader();
			if ((master != null) && !master.isDead())
			{
				master.broadcastSay(ChatType.NPC_GENERAL, AMASKARI_NPCSTRING_ID[1]);
				BuffInfo info = master.getEffectList().getBuffInfoBySkillId(BUFF_ID);
				if ((info != null) && (info.getSkill().getAbnormalLevel() == 3) && master.isInvul())
				{
					double currentHp = master.getCurrentHp();
					master.setCurrentHp(currentHp + (currentHp / 5));
				}
				else
				{
					master.clearAggroList();
					master.getAI().setIntentionActive();
					if (info == null)
					{
						master.doCast(BUFF[0].getSkill());
					}
					else if (info.getSkill().getAbnormalLevel() < 3)
					{
						master.doCast(BUFF[info.getSkill().getAbnormalLevel()].getSkill());
					}
					else
					{
						master.broadcastSay(ChatType.NPC_GENERAL, AMASKARI_NPCSTRING_ID[3]);
						// master.doCast(INVINCIBILITY.getSkill())
						master.setInvul(true);
						startScriptTimer("stop_toggle", 10000, master);
					}
				}
			}
		}
		else if (npcId == AMASKARI)
		{
			foreach (Npc minion in Each(npc.asMonster().getMinionList().getSpawnedMinions()))
			{
				if ((minion != null) && !minion.isDead())
				{
					if (getRandom(1000) > 300)
					{
						minion.broadcastSay(ChatType.NPC_GENERAL, MINIONS_NPCSTRING_ID[1]);
					}

					HellboundEngine.getInstance().updateTrust(30, true);
					minion.deleteMe();
				}
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It starts a quest timer for the specific NPC.<br>
	 * The timer duration is randomized between 3 and 12 seconds.
	 * @param npc The {@code Npc} instance that just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("onspawn_msg", (getRandom(3) + 1) * 30000, npc);
	}
}
