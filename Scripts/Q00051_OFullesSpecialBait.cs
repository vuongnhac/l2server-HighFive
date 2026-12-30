#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00051_OFullesSpecialBait : Quest
{
	
	private const int OFULLE = 31572;
	private const int FETTERED_SOUL = 20552;
	
	
	private const int LOST_BAIT = 7622;
	private const int ICY_AIR_LURE = 7611;
	
	public Q00051_OFullesSpecialBait()
	{
		Id=51;
		addStartNpc(OFULLE);
		addTalkId(OFULLE);
		addKillId(FETTERED_SOUL);
		registerQuestItems(LOST_BAIT);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return getNoQuestMsg(player);
		}
		
		string htmltext = evt;
		switch (evt)
		{
			case "31572-03.htm":
			{
				qs.startQuest();
				break;
			}
			case "31572-07.html":
			{
				if ((qs.isCond(2)) && (getQuestItemsCount(player, LOST_BAIT) >= 100))
				{
					htmltext = "31572-06.htm";
					giveItems(player, ICY_AIR_LURE, 4);
					qs.exitQuest(false, true);
				}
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
		switch (qs.getState())
		{
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(player);
				break;
			}
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() >= 36) ? "31572-01.htm" : "31572-02.html";
				break;
			}
			case Phase.STARTED:
			{
				htmltext = (qs.isCond(2) && (getQuestItemsCount(player, LOST_BAIT) >= 100)) ? "31572-04.html" : "31572-05.html";
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(player, 1, 3, npc);
		if (qs == null)
		{
			return;
		}
		
		if (giveItemRandomly(qs.getPlayer(), npc, LOST_BAIT, 1, 100, 1.0, true))
		{
			qs.setCond(2, true);
		}
	}
}
