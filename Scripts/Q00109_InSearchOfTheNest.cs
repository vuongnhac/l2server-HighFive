#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00109_InSearchOfTheNest : Quest
{
	
	private const int PIERCE = 31553;
	private const int SCOUTS_CORPSE = 32015;
	private const int KAHMAN = 31554;
	
	
	private const int SCOUTS_NOTE = 14858;
	
	public Q00109_InSearchOfTheNest()
	{
		Id=109;
		addStartNpc(PIERCE);
		addTalkId(PIERCE, SCOUTS_CORPSE, KAHMAN);
		registerQuestItems(SCOUTS_NOTE);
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
			case "merc_cap_peace_q0109_0104.htm":
			{
				qs.startQuest();
				break;
			}
			case "corpse_of_scout_q0109_0201.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				giveItems(player, SCOUTS_NOTE, 1);
				qs.setCond(2, true);
				break;
			}
			case "merc_cap_peace_q0109_0301a.html":
			{
				if (!qs.isCond(2))
				{
					return null;
				}
				
				takeItems(player, SCOUTS_NOTE, -1);
				qs.setCond(3, true);
				break;
			}
			case "merc_kahmun_q0109_0401.html":
			{
				if (!qs.isCond(3))
				{
					return null;
				}
				
				giveAdena(player, 161500, true);
				addExpAndSp(player, 701500, 50000);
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
			case PIERCE:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() < 81) ? "merc_cap_peace_q0109_0103.htm" : "merc_cap_peace_q0109_0101.htm";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = "merc_cap_peace_q0109_0105.html";
								break;
							}
							case 2:
							{
								htmltext = "merc_cap_peace_q0109_0201.html";
								break;
							}
							case 3:
							{
								htmltext = "merc_cap_peace_q0109_0303.html";
								break;
							}
						}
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
			case SCOUTS_CORPSE:
			{
				if (qs.isStarted())
				{
					if (qs.isCond(1))
					{
						htmltext = "corpse_of_scout_q0109_0101.html";
					}
					else if (qs.isCond(2))
					{
						htmltext = "corpse_of_scout_q0109_0203.html";
					}
				}
				break;
			}
			case KAHMAN:
			{
				if (qs.isStarted() && qs.isCond(3))
				{
					htmltext = "merc_kahmun_q0109_0301.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
