#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00113_StatusOfTheBeaconTower : Quest
{
	
	private const int MOIRA = 31979;
	private const int TORRANT = 32016;
	
	
	private const int FLAME_BOX = 14860;
	private const int FIRE_BOX = 8086;
	
	public Q00113_StatusOfTheBeaconTower()
	{
		Id=113;
		addStartNpc(MOIRA);
		addTalkId(MOIRA, TORRANT);
		registerQuestItems(FIRE_BOX, FLAME_BOX);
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
			case "seer_moirase_q0113_0104.htm":
			{
				if (!qs.isCreated())
				{
					return null;
				}
				
				qs.startQuest();
				giveItems(player, FLAME_BOX, 1);
				break;
			}
			case "torant_q0113_0201.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				if (hasQuestItems(player, FIRE_BOX))
				{
					giveAdena(player, 21578, true);
					addExpAndSp(player, 76665, 5333);
				}
				else
				{
					giveAdena(player, 154800, true);
					addExpAndSp(player, 619300, 44200);
				}
				
				qs.exitQuest(false, true);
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
		switch (npc.getId())
		{
			case MOIRA:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() >= 80) ? "seer_moirase_q0113_0101.htm" : "seer_moirase_q0113_0103.htm";
						break;
					}
					case Phase.STARTED:
					{
						htmltext = "seer_moirase_q0113_0105.html";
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
			case TORRANT:
			{
				if (qs.isStarted())
				{
					htmltext = "torant_q0113_0101.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
