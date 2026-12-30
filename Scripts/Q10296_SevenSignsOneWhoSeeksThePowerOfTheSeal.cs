#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10296_SevenSignsOneWhoSeeksThePowerOfTheSeal : Quest
{
	
	private const int HARDIN = 30832;
	private const int WOOD = 32593;
	private const int FRANZ = 32597;
	private const int ELCADIA = 32784;
	private const int ELCADIA_2 = 32787;
	private const int ERISS_EVIL_THOUGHTS = 32792;
	private const int ODD_GLOBE = 32815;
	
	
	private const int CERTIFICATE_OF_DAWN = 17265;
	
	
	private const int MIN_LEVEL = 81;
	
	public Q10296_SevenSignsOneWhoSeeksThePowerOfTheSeal()
	{
		Id=10296;
		addStartNpc(ERISS_EVIL_THOUGHTS, ODD_GLOBE);
		addTalkId(ERISS_EVIL_THOUGHTS, ODD_GLOBE, HARDIN, WOOD, FRANZ, ELCADIA, ELCADIA_2);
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
			case "32792-02.htm":
			{
				if (qs.isCreated() && canStart(player))
				{
					htmltext = evt;
				}
				break;
			}
			case "32792-03.htm":
			{
				if (qs.isCreated() && canStart(player))
				{
					qs.startQuest();
					qs.setMemoState(1);
					htmltext = evt;
				}
				break;
			}
			case "30832-03.html":
			{
				if (qs.isMemoState(4))
				{
					htmltext = evt;
				}
				break;
			}
			case "30832-04.html":
			{
				if (qs.isMemoState(4))
				{
					qs.setMemoState(5);
					qs.setCond(5, true);
					htmltext = evt;
				}
				break;
			}
			case "32593-03.html":
			{
				if (qs.isMemoState(5))
				{
					htmltext = evt;
				}
				break;
			}
			case "32597-02.html":
			{
				if (qs.isMemoState(5))
				{
					htmltext = evt;
				}
				break;
			}
			case "32597-03.html":
			{
				if (qs.isMemoState(5))
				{
					if (player.isSubClassActive())
					{
						htmltext = evt;
					}
					else
					{
						addExpAndSp(player, 125000000, 12500000);
						giveItems(player, CERTIFICATE_OF_DAWN, 1);
						qs.exitQuest(false, true);
						htmltext = "32597-04.html";
					}
				}
				break;
			}
			case "32784-02.html":
			{
				if (qs.isMemoState(3))
				{
					htmltext = evt;
				}
				break;
			}
			case "32784-03.html":
			{
				if (qs.isMemoState(3))
				{
					qs.setMemoState(4);
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		int npcId = npc.getId();
		string htmltext = getNoQuestMsg(player);
		if (qs.isCompleted())
		{
			if (npcId == ERISS_EVIL_THOUGHTS)
			{
				htmltext = "32792-04.html";
			}
		}
		else if (qs.isCreated())
		{
			if (canStart(player))
			{
				htmltext = (npcId == ERISS_EVIL_THOUGHTS) ? "32792-01.htm" : "32815-01.html";
			}
		}
		else if (qs.isStarted())
		{
			switch (npcId)
			{
				case ERISS_EVIL_THOUGHTS:
				{
					if (qs.isMemoState(1))
					{
						qs.setMemoState(2);
						qs.setCond(2, true);
						htmltext = "32792-05.html";
					}
					else if (qs.isMemoState(2))
					{
						htmltext = "32792-06.html";
					}
					break;
				}
				case ODD_GLOBE:
				{
					int memoState = qs.getMemoState();
					if ((memoState > 0) && (memoState <= 2))
					{
						htmltext = "32815-01.html";
					}
					else if (memoState > 2)
					{
						htmltext = "32815-02.html";
					}
					break;
				}
				case HARDIN:
				{
					int memoState = qs.getMemoState();
					if (memoState < 4)
					{
						htmltext = "30832-01.html";
					}
					else if (memoState == 4)
					{
						htmltext = "30832-02.html";
					}
					else if (memoState > 4)
					{
						htmltext = "30832-04.html";
					}
					break;
				}
				case WOOD:
				{
					int memoState = qs.getMemoState();
					if (memoState < 5)
					{
						htmltext = "32593-01.html";
					}
					else if (memoState == 5)
					{
						htmltext = "32593-02.html";
					}
					else if (memoState > 5)
					{
						htmltext = "32593-04.html";
					}
					break;
				}
				case FRANZ:
				{
					if (qs.isMemoState(5))
					{
						htmltext = "32597-01.html";
					}
					break;
				}
				case ELCADIA:
				{
					int memoState = qs.getMemoState();
					if (memoState == 3)
					{
						htmltext = "32784-01.html";
					}
					else if (memoState > 3)
					{
						htmltext = "32784-04.html";
					}
					break;
				}
				case ELCADIA_2:
				{
					int memoState = qs.getMemoState();
					if (memoState < 1)
					{
						htmltext = "32787-01.html";
					}
					else if (memoState < 2)
					{
						htmltext = "32787-02.html";
					}
					else if (memoState == 2)
					{
						htmltext = "32787-03.html";
					}
					else
					{
						qs.setCond(3, true);
						htmltext = "32787-04.html";
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	private static bool canStart(Player player)
	{
		QuestState previous = player.getQuestState("Q10295_SevenSignsSolinasTomb");
		return (player.getLevel() >= MIN_LEVEL) && (previous != null) && previous.isCompleted();
	}
}
