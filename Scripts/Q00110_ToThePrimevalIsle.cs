#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00110_ToThePrimevalIsle : Quest
{
	
	private const int ANTON = 31338;
	private const int MARQUEZ = 32113;
	
	
	private const int ANCIENT_BOOK = 8777;
	
	public Q00110_ToThePrimevalIsle()
	{
		Id=110;
		addStartNpc(ANTON);
		addTalkId(ANTON, MARQUEZ);
		registerQuestItems(ANCIENT_BOOK);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return getNoQuestMsg(player);
		}
		
		switch (evt)
		{
			case "scroll_seller_anton_q0110_03.htm":
			case "scroll_seller_anton_q0110_04.htm":
			{
				if (!qs.isCreated())
				{
					return null;
				}
				
				break;
			}
			case "scroll_seller_anton_q0110_05.html":
			{
				if (!qs.isCreated())
				{
					return null;
				}
				
				giveItems(player, ANCIENT_BOOK, 1);
				qs.startQuest();
				break;
			}
			case "marquez_q0110_03.html":
			case "marquez_q0110_04.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				break;
			}
			case "marquez_q0110_05.html":
			case "marquez_q0110_06.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				giveAdena(player, 191678, true);
				addExpAndSp(player, 251602, 25245);
				qs.exitQuest(false, true);
				break;
			}
			default:
			{
				return null;
			}
		}
		
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (npc.getId())
		{
			case ANTON:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() < 75) ? "scroll_seller_anton_q0110_02.htm" : "scroll_seller_anton_q0110_01.htm";
						break;
					}
					case Phase.STARTED:
					{
						htmltext = "scroll_seller_anton_q0110_07.html";
						break;
					}
					case Phase.COMPLETED:
					{
						htmltext = getAlreadyCompletedMsg(player);
						break;
					}
				}
				break;
			}
			case MARQUEZ:
			{
				if (qs.isCond(1))
				{
					htmltext = "marquez_q0110_01.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
