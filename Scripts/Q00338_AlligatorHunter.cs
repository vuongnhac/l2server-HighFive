#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00338_AlligatorHunter : Quest
{
	
	private const int ENVERUN = 30892;
	
	
	private const int ALLIGATOR = 20135;
	
	
	private const int ALLIGATOR_LEATHER = 4337;
	private const int BLUE_BACK_ALLIGATOR_LEATHER = 4338;
	private const int JEWEL_STUDDED_ALLIGATOR_LEATHER = 4339;
	
	
	private const int MIN_LEVEL = 40;
	private const int SECOND_CHANCE = 19;
	
	public Q00338_AlligatorHunter()
	{
		Id=338;
		addStartNpc(ENVERUN);
		addTalkId(ENVERUN);
		addKillId(ALLIGATOR);
		
		registerQuestItems(ALLIGATOR_LEATHER, BLUE_BACK_ALLIGATOR_LEATHER, JEWEL_STUDDED_ALLIGATOR_LEATHER);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = evt;
		switch (evt)
		{
			case "trader_enverun_q0338_03.htm":
			{
				if (!qs.isCreated())
				{
					return null;
				}
				
				qs.startQuest();
				break;
			}
			case "trader_enverun_q0338_06.html":
			{
				long common = getQuestItemsCount(player, ALLIGATOR_LEATHER);
				long blueBack = getQuestItemsCount(player, BLUE_BACK_ALLIGATOR_LEATHER);
				long jewelStudded = getQuestItemsCount(player, JEWEL_STUDDED_ALLIGATOR_LEATHER);
				if ((common + blueBack + jewelStudded) == 0)
				{
					return "trader_enverun_q0338_05.html";
				}
				
				
				long amount = (common * 60) + (blueBack * 900) + (jewelStudded * 5500);
				if ((common + (blueBack * 20) + (jewelStudded * 200)) >= 10)
				{
					amount += 3430;
				}
				
				giveAdena(player, amount, true);
				takeItems(player, -1, ALLIGATOR_LEATHER, BLUE_BACK_ALLIGATOR_LEATHER, JEWEL_STUDDED_ALLIGATOR_LEATHER);
				break;
			}
			case "trader_enverun_q0338_16.html":
			{
				qs.exitQuest(true, true);
				break;
			}
			case "trader_enverun_q0338_11.html":
			case "trader_enverun_q0338_12.html":
			case "trader_enverun_q0338_15.html":
			{
				break;
			}
			default:
			{
				htmltext = null;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "trader_enverun_q0338_02.htm" : "trader_enverun_q0338_01.htm";
		}
		else if (qs.isStarted())
		{
			htmltext = "trader_enverun_q0338_04.html";
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted() || !LocationUtil.checkIfInRange(1500, npc, player, false))
		{
			return;
		}
		
		giveItems(player, ALLIGATOR_LEATHER, 1);
		if (getRandom(100) < SECOND_CHANCE)
		{
			giveItems(player, ALLIGATOR_LEATHER, 1);
		}
		
		player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
}
