#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00351_BlackSwan : Quest
{
	
	private const int ROMAN = 30897;
	private const int GOSTA = 30916;
	private const int IASON_HEINE = 30969;
	
	
	private const int ORDER_OF_GOSTA = 4296;
	private const int LIZARD_FANG = 4297;
	private const int BARREL_OF_LEAGUE = 4298;
	private const int BILL_OF_IASON_HEINE = 4407;
	
	
	private const int MIN_LEVEL = 32;
	
	
	private const int TASABA_LIZARDMAN1 = 20784;
	private const int TASABA_LIZARDMAN_SHAMAN1 = 20785;
	private const int TASABA_LIZARDMAN2 = 21639;
	private const int TASABA_LIZARDMAN_SHAMAN2 = 21640;
	private static readonly Dictionary<int,int> MONSTER_DROP_CHANCES = new();
	static Q00351_BlackSwan()
 {
		MONSTER_DROP_CHANCES.Add(TASABA_LIZARDMAN1, 4);
		MONSTER_DROP_CHANCES.Add(TASABA_LIZARDMAN_SHAMAN1, 3);
		MONSTER_DROP_CHANCES.Add(TASABA_LIZARDMAN2, 4);
		MONSTER_DROP_CHANCES.Add(TASABA_LIZARDMAN_SHAMAN2, 3);
	}
	
	public Q00351_BlackSwan()
	{
		Id=351;
		addStartNpc(GOSTA, ROMAN);
		addTalkId(GOSTA, IASON_HEINE, ROMAN);
		addKillId(TASABA_LIZARDMAN1, TASABA_LIZARDMAN_SHAMAN1, TASABA_LIZARDMAN2, TASABA_LIZARDMAN_SHAMAN2);
		registerQuestItems(ORDER_OF_GOSTA, LIZARD_FANG, BARREL_OF_LEAGUE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "captain_gosta_q0351_03.htm":
			case "iason_haine_q0351_06.html":
			{
				htmltext = evt;
				break;
			}
			case "captain_gosta_q0351_04.htm":
			{
				giveItems(player, ORDER_OF_GOSTA, 1);
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "iason_haine_q0351_02.html":
			{
				long lizardFangCount = getQuestItemsCount(player, LIZARD_FANG);
				if (lizardFangCount == 0)
				{
					htmltext = evt;
				}
				else
				{
					long adenaBonus = (lizardFangCount >= 10) ? 3880 : 0;
					giveAdena(player, adenaBonus + (20 * lizardFangCount), true);
					takeItems(player, LIZARD_FANG, -1);
					htmltext = "iason_haine_q0351_03.html";
				}
				break;
			}
			case "iason_haine_q0351_04.html":
			{
				long barrelOfLeagueCount = getQuestItemsCount(player, BARREL_OF_LEAGUE);
				if (barrelOfLeagueCount == 0)
				{
					htmltext = evt;
				}
				else
				{
					giveItems(player, BILL_OF_IASON_HEINE, barrelOfLeagueCount);
					giveAdena(player, 3880, true);
					takeItems(player, BARREL_OF_LEAGUE, -1);
					qs.setCond(2);
					htmltext = "iason_haine_q0351_05.html";
				}
				break;
			}
			case "iason_haine_q0351_07.html":
			{
				htmltext = (!hasQuestItems(player, BARREL_OF_LEAGUE, LIZARD_FANG)) ? evt : "iason_haine_q0351_08.html";
				break;
			}
			case "iason_haine_q0351_09.html":
			{
				htmltext = evt;
				qs.exitQuest(true, true);
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		QuestState qs2 = player.getQuestState("Q00345_MethodToRaiseTheDead");
		string htmltext = getNoQuestMsg(player);
		switch (npc.getId())
		{
			case GOSTA:
			{
				if (qs.isCreated())
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "captain_gosta_q0351_02.htm" : "captain_gosta_q0351_01.html";
				}
				else if (qs.isStarted())
				{
					htmltext = "captain_gosta_q0351_05.html";
				}
				break;
			}
			case IASON_HEINE:
			{
				if (qs.isStarted())
				{
					htmltext = "iason_haine_q0351_01.html";
				}
				break;
			}
			case ROMAN:
			{
				if (qs.isStarted() || ((qs2 != null) && qs2.isStarted()))
				{
					htmltext = (hasQuestItems(player, BILL_OF_IASON_HEINE)) ? "head_blacksmith_roman_q0351_01.html" : "head_blacksmith_roman_q0351_02.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isStarted() || !hasQuestItems(killer, ORDER_OF_GOSTA) || !LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			return;
		}
		
		int random = getRandom(20);
		if (random < 10)
		{
			giveItemRandomly(killer, npc, LIZARD_FANG, 1, 0, 1, true);
			if (getRandom(20) == 0)
			{
				giveItemRandomly(killer, npc, BARREL_OF_LEAGUE, 1, 0, 1, false);
			}
		}
		else if (random < 15)
		{
			giveItemRandomly(killer, npc, LIZARD_FANG, 2, 0, 1, true);
			if (getRandom(20) == 0)
			{
				giveItemRandomly(killer, npc, BARREL_OF_LEAGUE, 1, 0, 1, false);
			}
		}
		else if (getRandom(100) < MONSTER_DROP_CHANCES[npc.getId()])
		{
			giveItemRandomly(killer, npc, BARREL_OF_LEAGUE, 1, 0, 1, true);
		}
	}
}
