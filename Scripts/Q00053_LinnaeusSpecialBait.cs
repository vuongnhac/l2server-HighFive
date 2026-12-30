#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00053_LinnaeusSpecialBait : Quest
{
	
	private const int LINNAEUS = 31577;
	private const int CRIMSON_DRAKE = 20670;
	
	
	private const int CRIMSON_DRAKE_HEART = 7624;
	private const int FLAMING_FISHING_LURE = 7613;
	
	public Q00053_LinnaeusSpecialBait()
	{
		Id=53;
		addStartNpc(LINNAEUS);
		addTalkId(LINNAEUS);
		addKillId(CRIMSON_DRAKE);
		registerQuestItems(CRIMSON_DRAKE_HEART);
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
			case "31577-1.htm":
			{
				qs.startQuest();
				break;
			}
			case "31577-3.htm":
			{
				if (qs.isCond(2) && (getQuestItemsCount(player, CRIMSON_DRAKE_HEART) >= 100))
				{
					giveItems(player, FLAMING_FISHING_LURE, 4);
					qs.exitQuest(false, true);
				}
				else
				{
					htmltext = "31577-5.html";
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
				htmltext = (player.getLevel() > 59) ? "31577-0.htm" : "31577-0a.html";
				break;
			}
			case Phase.STARTED:
			{
				htmltext = (qs.isCond(2) && (getQuestItemsCount(player, CRIMSON_DRAKE_HEART) >= 100)) ? "31577-2.html" : "31577-4.html";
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
		
		if (giveItemRandomly(qs.getPlayer(), npc, CRIMSON_DRAKE_HEART, 1, 100, 0.5, true))
		{
			qs.setCond(2, true);
		}
	}
}
