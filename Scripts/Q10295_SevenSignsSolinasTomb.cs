#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10295_SevenSignsSolinasTomb : Quest
{
	
	private const int ELCADIA = 32787;
	private const int ERISS_EVIL_THOUGHTS = 32792;
	private const int SOLINAS_EVIL_THOUGHTS = 32793;
	private const int SOLINA = 32794;
	private const int ERIS = 32795;
	private const int ANAIS = 32796;
	private const int JUDE_VAN_ETINA = 32797;
	private const int TELEPORT_CONTROL_DEVICE_1 = 32837;
	private const int POWERFUL_DEVICE_1 = 32838;
	private const int POWERFUL_DEVICE_2 = 32839;
	private const int POWERFUL_DEVICE_3 = 32840;
	private const int POWERFUL_DEVICE_4 = 32841;
	private const int TELEPORT_CONTROL_DEVICE_2 = 32842;
	private const int TOMB_OF_THE_SAINTESS = 32843;
	private const int TELEPORT_CONTROL_DEVICE_3 = 32844;
	private const int ALTAR_OF_HALLOWS_1 = 32857;
	private const int ALTAR_OF_HALLOWS_2 = 32858;
	private const int ALTAR_OF_HALLOWS_3 = 32859;
	private const int ALTAR_OF_HALLOWS_4 = 32860;
	
	
	private const int SCROLL_OF_ABSTINENCE = 17228;
	private const int SHIELD_OF_SACRIFICE = 17229;
	private const int SWORD_OF_HOLY_SPIRIT = 17230;
	private const int STAFF_OF_BLESSING = 17231;
	
	
	
	public Q10295_SevenSignsSolinasTomb()
	{
		Id=10295;
		addStartNpc(ERISS_EVIL_THOUGHTS);
		addTalkId(ERISS_EVIL_THOUGHTS, SOLINAS_EVIL_THOUGHTS, SOLINA, ERIS, ANAIS, JUDE_VAN_ETINA, TELEPORT_CONTROL_DEVICE_1, POWERFUL_DEVICE_1, POWERFUL_DEVICE_2, POWERFUL_DEVICE_3, POWERFUL_DEVICE_4, TELEPORT_CONTROL_DEVICE_2, TOMB_OF_THE_SAINTESS, TELEPORT_CONTROL_DEVICE_3, ALTAR_OF_HALLOWS_1, ALTAR_OF_HALLOWS_2, ALTAR_OF_HALLOWS_3, ALTAR_OF_HALLOWS_4, ELCADIA);
		registerQuestItems(SCROLL_OF_ABSTINENCE, SHIELD_OF_SACRIFICE, SWORD_OF_HOLY_SPIRIT, STAFF_OF_BLESSING);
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
			case "32792-04.htm":
			case "32792-05.htm":
			case "32792-06.htm":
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
			case "32793-06.html":
			{
				if (qs.isMemoState(5))
				{
					htmltext = evt;
				}
				break;
			}
			case "32793-02.html":
			case "32793-03.html":
			{
				if (qs.isMemoState(3))
				{
					htmltext = evt;
				}
				break;
			}
			case "32793-04.html":
			{
				if (qs.isMemoState(3))
				{
					qs.setMemoState(4);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "32793-05.html":
			case "32794-02.html":
			{
				if (qs.isMemoState(4))
				{
					qs.setMemoState(5);
					htmltext = evt;
				}
				break;
			}
			case "32793-07.html":
			{
				if (qs.isMemoState(5))
				{
					htmltext = evt;
				}
				break;
			}
			case "32793-08.html":
			{
				if (qs.isMemoState(5))
				{
					qs.setMemoState(6);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "32837-02.html":
			{
				if (qs.getMemoState() > 1)
				{
					takeItems(player, -1, SCROLL_OF_ABSTINENCE, SHIELD_OF_SACRIFICE, SWORD_OF_HOLY_SPIRIT, STAFF_OF_BLESSING);
					htmltext = evt;
				}
				break;
			}
			case "32838-02.html":
			{
				if (qs.isMemoState(1))
				{
					if (hasQuestItems(player, SCROLL_OF_ABSTINENCE))
					{
						htmltext = evt;
					}
					else
					{
						htmltext = "32838-03.html";
					}
				}
				break;
			}
			case "32839-02.html":
			{
				if (qs.isMemoState(1))
				{
					if (hasQuestItems(player, SHIELD_OF_SACRIFICE))
					{
						htmltext = evt;
					}
					else
					{
						htmltext = "32839-03.html";
					}
				}
				break;
			}
			case "32840-02.html":
			{
				if (qs.isMemoState(1))
				{
					if (hasQuestItems(player, SWORD_OF_HOLY_SPIRIT))
					{
						htmltext = evt;
					}
					else
					{
						htmltext = "32840-03.html";
					}
				}
				break;
			}
			case "32841-02.html":
			{
				if (qs.isMemoState(1))
				{
					if (hasQuestItems(player, STAFF_OF_BLESSING))
					{
						htmltext = evt;
					}
					else
					{
						htmltext = "32841-03.html";
					}
				}
				break;
			}
			case "32857-02.html":
			{
				if (qs.isMemoState(1))
				{
					if (hasQuestItems(player, STAFF_OF_BLESSING))
					{
						htmltext = evt;
					}
					else
					{
						giveItems(player, STAFF_OF_BLESSING, 1);
						htmltext = "32857-03.html";
					}
				}
				break;
			}
			case "32858-02.html":
			{
				if (qs.isMemoState(1))
				{
					if (hasQuestItems(player, SWORD_OF_HOLY_SPIRIT))
					{
						htmltext = evt;
					}
					else
					{
						giveItems(player, SWORD_OF_HOLY_SPIRIT, 1);
						htmltext = "32858-03.html";
					}
				}
				break;
			}
			case "32859-02.html":
			{
				if (qs.isMemoState(1))
				{
					if (hasQuestItems(player, SCROLL_OF_ABSTINENCE))
					{
						htmltext = evt;
					}
					else
					{
						giveItems(player, SCROLL_OF_ABSTINENCE, 1);
						htmltext = "32859-03.html";
					}
				}
				break;
			}
			case "32860-02.html":
			{
				if (qs.isMemoState(1))
				{
					if (hasQuestItems(player, SHIELD_OF_SACRIFICE))
					{
						htmltext = evt;
					}
					else
					{
						giveItems(player, SHIELD_OF_SACRIFICE, 1);
						htmltext = "32860-03.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCompleted())
		{
			if (npc.getId() == ERISS_EVIL_THOUGHTS)
			{
				htmltext = "32792-07.html";
			}
		}
		else if (qs.isCreated())
		{
			if (canStart(player))
			{
				htmltext = "32792-01.htm";
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case ERISS_EVIL_THOUGHTS:
				{
					int memoState = qs.getMemoState();
					if (memoState == 1)
					{
						htmltext = "32792-12.html";
					}
					else if (memoState == 2)
					{
						htmltext = "32792-08.html";
					}
					else if ((memoState > 2) && (memoState < 6))
					{
						htmltext = "32792-09.html";
					}
					else if (memoState == 6)
					{
						if (player.isSubClassActive())
						{
							htmltext = "32792-10.html";
						}
						else
						{
							addExpAndSp(player, 125000000, 12500000);
							qs.exitQuest(false, true);
							htmltext = "32792-11.html";
						}
					}
					break;
				}
				case SOLINAS_EVIL_THOUGHTS:
				{
					switch (qs.getMemoState())
					{
						case 3:
						{
							htmltext = "32793-01.html";
							break;
						}
						case 4:
						{
							htmltext = "32793-09.html";
							break;
						}
						case 5:
						{
							htmltext = "32793-10.html";
							break;
						}
						case 6:
						{
							htmltext = "32793-11.html";
							break;
						}
					}
					break;
				}
				case SOLINA:
				{
					if (qs.isMemoState(4))
					{
						htmltext = "32794-01.html";
					}
					else if (qs.isMemoState(5))
					{
						htmltext = "32794-03.html";
					}
					break;
				}
				case ERIS:
				{
					if (qs.isMemoState(4))
					{
						htmltext = "32795-01.html";
					}
					else if (qs.isMemoState(5))
					{
						htmltext = "32795-02.html";
					}
					break;
				}
				case ANAIS:
				{
					if (qs.isMemoState(4))
					{
						htmltext = "32796-01.html";
					}
					else if (qs.isMemoState(5))
					{
						htmltext = "32796-02.html";
					}
					break;
				}
				case JUDE_VAN_ETINA:
				{
					if (qs.isMemoState(4))
					{
						htmltext = "32797-01.html";
					}
					else if (qs.isMemoState(5))
					{
						htmltext = "32797-02.html";
					}
					break;
				}
				case TELEPORT_CONTROL_DEVICE_1:
				{
					if (qs.getMemoState() > 1)
					{
						takeItems(player, -1, SCROLL_OF_ABSTINENCE, SHIELD_OF_SACRIFICE, SWORD_OF_HOLY_SPIRIT, STAFF_OF_BLESSING);
						htmltext = "32837-01.html";
					}
					else if (qs.isMemoState(1))
					{
						htmltext = "32837-03.html";
					}
					break;
				}
				case POWERFUL_DEVICE_1:
				{
					if (qs.isMemoState(1))
					{
						htmltext = "32838-01.html";
					}
					break;
				}
				case POWERFUL_DEVICE_2:
				{
					if (qs.isMemoState(1))
					{
						htmltext = "32839-01.html";
					}
					break;
				}
				case POWERFUL_DEVICE_3:
				{
					if (qs.isMemoState(1))
					{
						htmltext = "32840-01.html";
					}
					break;
				}
				case POWERFUL_DEVICE_4:
				{
					if (qs.isMemoState(1))
					{
						htmltext = "32841-01.html";
					}
					break;
				}
				case TELEPORT_CONTROL_DEVICE_2:
				{
					if (qs.getMemoState() > 2)
					{
						htmltext = "32842-01.html";
					}
					break;
				}
				case TOMB_OF_THE_SAINTESS:
				{
					if (qs.isMemoState(2))
					{
						htmltext = "32843-01.html";
					}
					else if (qs.getMemoState() > 2)
					{
						htmltext = "32843-02.html";
					}
					break;
				}
				case TELEPORT_CONTROL_DEVICE_3:
				{
					if (qs.getMemoState() > 2)
					{
						htmltext = "32844-01.html";
					}
					break;
				}
				case ALTAR_OF_HALLOWS_1:
				{
					if (qs.isMemoState(1))
					{
						htmltext = "32857-01.html";
					}
					break;
				}
				case ALTAR_OF_HALLOWS_2:
				{
					if (qs.isMemoState(1))
					{
						htmltext = "32858-01.html";
					}
					break;
				}
				case ALTAR_OF_HALLOWS_3:
				{
					if (qs.isMemoState(1))
					{
						htmltext = "32859-01.html";
					}
					break;
				}
				case ALTAR_OF_HALLOWS_4:
				{
					if (qs.isMemoState(1))
					{
						htmltext = "32860-01.html";
					}
					break;
				}
				case ELCADIA:
				{
					int memoState = qs.getMemoState();
					if (memoState < 1)
					{
						htmltext = "32787-01.html";
						break;
					}
					
					switch (memoState)
					{
						case 1:
						{
							htmltext = "32787-02.html";
							break;
						}
						case 2:
						{
							htmltext = "32787-03.html";
							break;
						}
						case 3:
						{
							htmltext = "32787-04.html";
							break;
						}
						case 4:
						{
							htmltext = "32787-05.html";
							break;
						}
						case 5:
						{
							htmltext = "32787-06.html";
							break;
						}
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	private static bool canStart(Player player)
	{
		QuestState previous = player.getQuestState("Q10294_SevenSignsToTheMonasteryOfSilence");
		return (player.getLevel() >= 81) && (previous != null) && previous.isCompleted();
	}
}
