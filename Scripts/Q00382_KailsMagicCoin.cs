#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00382_KailsMagicCoin : Quest
{
	
	private const int VERGARA = 30687;
	
	
	private const int FALLEN_ORC = 21017;
	private const int FALLEN_ORC_ARCHER = 21019;
	private const int FALLEN_ORC_SHAMAN = 21020;
	private const int FALLEN_ORC_CAPTAIN = 21022;
	
	
	private const int ROYAL_MEMBERSHIP = 5898;
	private const int KAILS_SILVER_BASILISK = 5961;
	private const int KAILS_GOLD_GOLEM = 5962;
	private const int KAILS_BLOOD_DRAGON = 5963;
	
	
	private const double ORC_CAPTAIN_DROP_CHANCE = 0.069;
	private static readonly Dictionary<int, ItemChanceHolder> MONSTER_DROPS = new();
	static Q00382_KailsMagicCoin()
 {
		MONSTER_DROPS.Add(FALLEN_ORC, new ItemChanceHolder(KAILS_SILVER_BASILISK, 0.073));
		MONSTER_DROPS.Add(FALLEN_ORC_ARCHER, new ItemChanceHolder(KAILS_GOLD_GOLEM, 0.075));
		MONSTER_DROPS.Add(FALLEN_ORC_SHAMAN, new ItemChanceHolder(KAILS_BLOOD_DRAGON, 0.073));
	}
	
	
	private const int MIN_LEVEL = 55;
	
	public Q00382_KailsMagicCoin()
	{
		Id=382;
		addStartNpc(VERGARA);
		addTalkId(VERGARA);
		addKillId(FALLEN_ORC, FALLEN_ORC_ARCHER, FALLEN_ORC_SHAMAN, FALLEN_ORC_CAPTAIN);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs == null)
		{
			return htmltext;
		}
		
		switch (evt)
		{
			case "head_blacksmith_vergara_q0382_03.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "head_blacksmith_vergara_q0382_08.htm":
			case "head_blacksmith_vergara_q0382_09.htm":
			{
				if (qs.isStarted())
				{
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		string htmltext = getNoQuestMsg(talker);
		if (qs.isCreated())
		{
			htmltext = ((talker.getLevel() >= MIN_LEVEL) && hasQuestItems(talker, ROYAL_MEMBERSHIP)) ? "head_blacksmith_vergara_q0382_02.htm" : "head_blacksmith_vergara_q0382_01.htm";
		}
		else if (qs.isStarted())
		{
			htmltext = "head_blacksmith_vergara_q0382_04.htm";
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && hasQuestItems(killer, ROYAL_MEMBERSHIP) && LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			if (npc.getId() == FALLEN_ORC_CAPTAIN)
			{
				giveItemRandomly(killer, KAILS_SILVER_BASILISK + getRandom(3), 1, 0, ORC_CAPTAIN_DROP_CHANCE, true);
			}
			else
			{
				ItemChanceHolder ih = MONSTER_DROPS[npc.getId()];
				giveItemRandomly(killer, ih.getId(), 1, 0, ih.getChance(), true);
			}
		}
	}
}
