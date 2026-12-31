#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Couple monsters heal and empower themselves when their partner falls next to them, then turn on their current target.
 * @author Mobius
 */
internal class CoupleMonsters : WorldScript
{
	private const int CHAKRAM_BEETLE = 21432;
	private const int JAMADHR_BEETLE = 21433;
	private const int PARTNER_RANGE = 100;
	private const string EVENT_SELF_BUFF = "SELF_BUFF";

	private CoupleMonsters()
	{
		addKillId(CHAKRAM_BEETLE, JAMADHR_BEETLE);
	}

	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equals(EVENT_SELF_BUFF) && (npc != null) && !npc.isDead())
		{
			WorldObject target = npc.getTarget();
			castOnSelf(npc.asMonster(), npc.getParameters().getSkillHolder("SelfBuff"));
			npc.setTarget(target);
		}
	}

	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		Npc monster = npc.asMonster();
		if (monster.hasMinions())
		{
			foreach (Npc minion in Each(monster.getMinionList().getSpawnedMinions()))
			{
				avenge(minion, npc);
			}
		}

		Npc leader = monster.getLeader();
		if (leader != null)
		{
			avenge(leader, npc);
		}
	}

	private void avenge(Npc partner, Npc fallen)
	{
		if (partner.isDead() || (partner.calculateDistance3D(fallen) >= PARTNER_RANGE))
		{
			return;
		}

		WorldObject target = partner.getTarget();
		Skill heal = castOnSelf(partner, partner.getParameters().getSkillHolder("MagicHeal"));
		if (heal == null)
		{
			castOnSelf(partner, partner.getParameters().getSkillHolder("SelfBuff"));
		}
		else
		{
			// The buff follows once the heal is cast.
			startScriptTimer(EVENT_SELF_BUFF, heal.getHitTime() + 500, partner);
		}

		if ((target != null) && target.isCreature())
		{
			Creature creature = target.asCreature();
			partner.clearAggroList();
			partner.addDamageHate(creature, 0, 1000);
			partner.getAI().setIntentionAttack(creature);
		}
	}

	/**
	 * Casts a skill on the monster itself when it can afford it.
	 * @param monster The casting monster.
	 * @param holder The skill to cast, {@code null} when the monster has none.
	 * @return The cast skill, or {@code null} when nothing was cast.
	 */
	private Skill castOnSelf(Npc monster, SkillHolder holder)
	{
		if (holder == null)
		{
			return null;
		}

		Skill skill = holder.getSkill();
		if ((monster.getCurrentMp() <= skill.getMpConsume()) || (monster.getCurrentHp() <= skill.getHpConsume()) || monster.isSkillDisabled(skill))
		{
			return null;
		}

		monster.setTarget(monster);
		monster.doCast(skill);
		return skill;
	}

}
