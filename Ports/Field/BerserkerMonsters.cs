#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Berserker monsters roar with Increase Rage Might when a monster of their clan dies nearby.<br>
 * Each roar raises the skill level by one, up to the roar count of the monster.
 * @author Mobius
 */
internal class BerserkerMonsters : WorldScript
{
	// Skill
	private const int RAGE_MIGHT = 4317;

	// Misc
	private const int CLAN_HELP_RANGE = 300;

	// Monster id and how many times it roars.
	private static readonly Map<int, int> BERSERKERS = new();
	static BerserkerMonsters()
	{
		BERSERKERS.put(20086, 3); // Ant Guard
		BERSERKERS.put(20248, 2); // Turak Bugbear
		BERSERKERS.put(20267, 1); // Breka Orc
		BERSERKERS.put(20601, 3); // Tamlin Orc
		BERSERKERS.put(21208, 3); // Hallowed Watchman
		BERSERKERS.put(21212, 4); // Hallowed Sentinel
		BERSERKERS.put(21216, 3); // Overlord of the Holy Lands
		BERSERKERS.put(21220, 4); // Sepulcher Archon
		BERSERKERS.put(21224, 3); // Sepulcher Guardian
		BERSERKERS.put(21228, 2); // Sepulcher Guard
		BERSERKERS.put(21232, 3); // Barrow Guardian
		BERSERKERS.put(21236, 4); // Barrow Sentinel
		BERSERKERS.put(21240, 3); // Barrow Overlord
		BERSERKERS.put(21244, 4); // Crypt Archon
		BERSERKERS.put(21248, 3); // Crypt Guardian
		BERSERKERS.put(21252, 2); // Crypt Guard
		BERSERKERS.put(21269, 3); // Cave Ant
		BERSERKERS.put(21271, 3); // Cave Ant
		BERSERKERS.put(21327, 3); // Ketra Orc Raider
		BERSERKERS.put(21332, 3); // Ketra Orc Lieutenant
		BERSERKERS.put(21336, 1); // Ketra Orc White Captain
		BERSERKERS.put(21339, 3); // Ketra Orc General
		BERSERKERS.put(21340, 1); // Ketra Orc Battalion Commander
		BERSERKERS.put(21353, 1); // Varka Silenos Scout
		BERSERKERS.put(21358, 1); // Varka Silenos Warrior
		BERSERKERS.put(21362, 1); // Varka Silenos Officer
		BERSERKERS.put(21365, 1); // Varka Silenos Great Magus
		BERSERKERS.put(21366, 1); // Varka Silenos General
		BERSERKERS.put(21382, 3); // Mercenary of Destruction
		BERSERKERS.put(21410, 3); // Guardian Scarab
		BERSERKERS.put(21420, 3); // Ashuras
	}

	private BerserkerMonsters()
	{
		// Any death inside the clans of the berserkers can make them roar.
		Set<string> clans = new();
		foreach (int npcId in Each(BERSERKERS.keySet()))
		{
			Species template = NpcData.getInstance().getTemplate(npcId);
			Set<string> berserkerClans = template == null ? null : template.getClans();
			if (berserkerClans != null)
			{
				clans.addAll(berserkerClans);
			}
		}

		foreach (Species template in Each(NpcData.getInstance().getTemplates(clanTemplate => clanTemplate.isClan(clans))))
		{
			addKillId(template.getId());
		}
	}

	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		foreach (Npc berserker in Each(World.getVisibleObjectsInRange<Npc>(npc, Kind.Attackable, CLAN_HELP_RANGE)))
		{
			int? maxRoarCount = BERSERKERS.get(berserker.getId());
			if ((maxRoarCount == null) || berserker.isDead() || !berserker.isInMyClan(npc))
			{
				continue;
			}

			// The script value counts the roars since spawn, the skill level follows it.
			int roarCount = berserker.getScriptValue();
			if (roarCount >= maxRoarCount)
			{
				continue;
			}

			Skill skill = SkillData.getInstance().getSkill(RAGE_MIGHT, roarCount + 1);
			if ((skill != null) && (berserker.getCurrentMp() > skill.getMpConsume()) && (berserker.getCurrentHp() > skill.getHpConsume()) && !berserker.isSkillDisabled(skill))
			{
				berserker.setTarget(berserker);
				berserker.doCast(skill);
			}

			berserker.setScriptValue(roarCount + 1);
		}
	}

}
