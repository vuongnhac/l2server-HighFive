#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10288_SecretMission : Quest
{
	
	private const int DOMINIC = 31350;
	private const int AQUILANI = 32780;
	private const int GREYMORE = 32757;
	
	
	private const int LETTER = 15529;
	
	
	private const int MIN_LEVEL = 82;
	
	
	private static readonly Location TELEPORT = new Location(118833, -80589, -2688);
	
	public Q10288_SecretMission()
	{
		Id=10288;
		addStartNpc(AQUILANI, DOMINIC);
		addFirstTalkId(AQUILANI);
		addTalkId(DOMINIC, GREYMORE, AQUILANI);
		registerQuestItems(LETTER);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "31350-02.html":
			case "31350-04.htm":
			{
				return (qs.isCreated() && (player.getLevel() >= MIN_LEVEL)) ? evt : null;
			}
			case "31350-03.html":
			{
				if (!qs.isCreated())
				{
					return null;
				}
				
				
				return (player.getLevel() >= MIN_LEVEL) ? evt : "31350-02b.html";
			}
			case "31350-05.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				giveItems(player, LETTER, 1);
				return evt;
			}
			case "32780-02.html":
			{
				return (qs.isCond(1) && hasQuestItems(player, LETTER)) ? evt : null;
			}
			case "32780-03.html":
			{
				if (!qs.isCond(1) || !hasQuestItems(player, LETTER))
				{
					return null;
				}
				
				qs.setCond(2, true);
				return evt;
			}
			case "32780-06.html":
			{
				return qs.isCond(2) ? evt : null;
			}
			case "32757-02.html":
			{
				return (qs.isCond(2) && hasQuestItems(player, LETTER)) ? evt : null;
			}
			case "32757-03.html":
			{
				if (!qs.isCond(2) || !hasQuestItems(player, LETTER))
				{
					return null;
				}
				
				giveAdena(player, 106583, true);
				addExpAndSp(player, 417788, 46320);
				qs.exitQuest(false, true);
				return evt;
			}
			case "teleport":
			{
				if ((npc.getId() == AQUILANI) && qs.isCompleted())
				{
					player.teleToLocation(TELEPORT);
				}
				
				return null;
			}
		}
		
		return null;
	}
	
	
	public override string onFirstTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		
		
		if ((qs != null) && qs.isCompleted())
		{
			return "32780-05.html";
		}
		
		return "32780.html";
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (npc.getId())
		{
			case DOMINIC:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = "31350-01.htm";
						break;
					}
					case Phase.STARTED:
					{
						if (qs.isCond(1))
						{
							htmltext = "31350-06.html";
						}
						break;
					}
					case Phase.COMPLETED:
					{
						htmltext = "31350-07.html";
						break;
					}
				}
				break;
			}
			case AQUILANI:
			{
				if (qs.isCond(1) && hasQuestItems(player, LETTER))
				{
					htmltext = "32780-01.html";
				}
				else if (qs.isCond(2))
				{
					htmltext = "32780-04.html";
				}
				break;
			}
			case GREYMORE:
			{
				if (qs.isStarted() && qs.isCond(2) && hasQuestItems(player, LETTER))
				{
					return "32757-01.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
