#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Breka Orc Shaman calls the hero of its HelpHeroSilhouette parameter to the rescue of a player in danger.<br>
 * A player below 20% HP hitting it has a 3% chance to bring the hero next to it, the hero fights the monster for 15 seconds.
 * @author Mobius
 */
internal class HelpHero : WorldScript
{
	private const int BREKA_ORC_SHAMAN = 20269;
	private const string TIMER = "HERO_SAY";
	private static readonly string[] HERO_MESSAGES = new string[] {
		"Your treatment of weaklings is unforgivable!",
		"I'm here to help you! Hi yah!",
		"Justice will be served!",
		"On to immortal glory!",
		"Justice always avenges the powerless!",
		"Are you hurt? Hang in there, we've almost got them!",
		"Why should I tell you my name, you creep!?"
	};

	private HelpHero()
	{
		addAttackId(BREKA_ORC_SHAMAN);
	}

	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equals(TIMER) && (npc != null) && !npc.isDead())
		{
			npc.broadcastSay(ChatType.NPC_GENERAL, getRandomEntry(HERO_MESSAGES));
		}
	}

	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (isSummon || (attacker.getCurrentHp() >= (attacker.getMaxHp() * 0.2)) || (getRandom(100) >= 3))
		{
			return;
		}

		Npc hero = addSpawn(npc.getParameters().getInt("HelpHeroSilhouette"), npc.getX() + 80, npc.getY() + 80, npc.getZ(), 0, false, 15000);
		hero.setTarget(npc);
		hero.asAttackable().addDamageHate(npc, 0, 1000);
		hero.getAI().setIntentionAttack(npc);

		SkillHolder heroSkill = hero.getParameters().getSkillHolder("HeroSkill");
		if (heroSkill != null)
		{
			hero.doCast(heroSkill.getSkill());
		}

		startScriptTimer(TIMER, 8000, hero);
	}

}
