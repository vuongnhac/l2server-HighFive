#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00622_SpecialtyLiquorDelivery : Quest
{
	
	private const int JEREMY = 31521;
	private const int PULIN = 31543;
	private const int NAFF = 31544;
	private const int CROCUS = 31545;
	private const int KUBER = 31546;
	private const int BOELIN = 31547;
	private const int LIETTA = 31267;
	
	
	private const int SPECIAL_DRINK = 7197;
	private const int SPECIAL_DRINK_PRICE = 7198;
	
	
	private const int QUICK_STEP_POTION = 734;
	private const int SEALED_RING_OF_AURAKYRA = 6849;
	private const int SEALED_SANDDRAGONS_EARING = 6847;
	private const int SEALED_DRAGON_NECKLACE = 6851;
	
	
	private const int MIN_LEVEL = 68;
	
	
	private static readonly List<int> TALKERS = Arrays.asList(KUBER, CROCUS, NAFF, PULIN);
	
	public Q00622_SpecialtyLiquorDelivery()
	{
		Id=622;
		addStartNpc(JEREMY);
		addTalkId(JEREMY, BOELIN, LIETTA);
		addTalkId(TALKERS);
		registerQuestItems(SPECIAL_DRINK, SPECIAL_DRINK_PRICE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs == null)
		{
			return htmltext;
		}
		
		switch (evt)
		{
			case "31521-03.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					giveItems(player, SPECIAL_DRINK, 5);
					htmltext = evt;
				}
				break;
			}
			case "31521-06.html":
			{
				if (qs.isCond(6))
				{
					if (getQuestItemsCount(player, SPECIAL_DRINK_PRICE) >= 5)
					{
						qs.setCond(7, true);
						takeItems(player, -1, SPECIAL_DRINK_PRICE);
						htmltext = evt;
					}
					else
					{
						htmltext = "31521-07.html";
					}
				}
				break;
			}
			case "31547-02.html":
			{
				if (qs.isCond(1))
				{
					if (hasQuestItems(player, SPECIAL_DRINK))
					{
						qs.setCond(2, true);
						takeItems(player, SPECIAL_DRINK, 1);
						giveItems(player, SPECIAL_DRINK_PRICE, 1);
						htmltext = evt;
					}
					else
					{
						htmltext = "31547-03.html";
					}
				}
				break;
			}
			case "31543-02.html":
			case "31544-02.html":
			case "31545-02.html":
			case "31546-02.html":
			{
				
				int npcId = npc.getId();
				if (TALKERS.Contains(npcId) && qs.isCond(TALKERS.IndexOf(npcId) + 2))
				{
					if (hasQuestItems(player, SPECIAL_DRINK))
					{
						qs.setCond(qs.getCond() + 1, true);
						takeItems(player, SPECIAL_DRINK, 1);
						giveItems(player, SPECIAL_DRINK_PRICE, 1);
						htmltext = evt;
					}
					else
					{
						htmltext = npcId + "-03.html";
					}
				}
				break;
			}
			case "31267-02.html":
			{
				if (qs.isCond(7))
				{
					int rnd = getRandom(1000);
					if (rnd < 800)
					{
						giveItems(player, QUICK_STEP_POTION, 1);
						giveAdena(player, 18800, true);
					}
					else if (rnd < 880)
					{
						giveItems(player, SEALED_RING_OF_AURAKYRA, 1);
					}
					else if (rnd < 960)
					{
						giveItems(player, SEALED_SANDDRAGONS_EARING, 1);
					}
					else
					{
						giveItems(player, SEALED_DRAGON_NECKLACE, 1);
					}
					
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		int npcId = npc.getId();
		string htmltext = getNoQuestMsg(talker);
		switch (npcId)
		{
			case JEREMY:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (talker.getLevel() >= MIN_LEVEL) ? "31521-01.htm" : "31521-02.htm";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = "31521-04.html";
								break;
							}
							case 6:
							{
								if (hasQuestItems(talker, SPECIAL_DRINK_PRICE))
								{
									htmltext = "31521-05.html";
								}
								break;
							}
							case 7:
							{
								if (!hasQuestItems(talker, SPECIAL_DRINK))
								{
									htmltext = "31521-08.html";
								}
								break;
							}
						}
						break;
					}
					case Phase.COMPLETED:
					{
						htmltext = getAlreadyCompletedMsg(talker);
						break;
					}
				}
				break;
			}
			case BOELIN:
			{
				if (qs.isStarted())
				{
					if (qs.isCond(1))
					{
						if (getQuestItemsCount(talker, SPECIAL_DRINK) >= 5)
						{
							htmltext = "31547-01.html";
						}
					}
					else if (qs.isCond(2))
					{
						htmltext = "31547-04.html";
					}
				}
				break;
			}
			case KUBER:
			case CROCUS:
			case NAFF:
			case PULIN:
			{
				if (qs.isStarted())
				{
					int cond = TALKERS.IndexOf(npcId) + 2;
					if (qs.isCond(cond) && hasQuestItems(talker, SPECIAL_DRINK_PRICE)) 
					{
						htmltext = npcId + "-01.html";
					}
					else if (qs.isCond(cond + 1)) 
					{
						htmltext = npcId + "-04.html";
					}
				}
				break;
			}
			case LIETTA:
			{
				if (qs.isStarted() && qs.isCond(7))
				{
					htmltext = "31267-01.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
