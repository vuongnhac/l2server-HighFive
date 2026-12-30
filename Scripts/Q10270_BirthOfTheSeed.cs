#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10270_BirthOfTheSeed : Quest
{
	
	private const int ARTIUS = 32559;
	private const int PLENOS = 32563;
	private const int GINBY = 32566;
	private const int LELRIKIA = 32567;
	
	
	private const int COHEMENES = 25634;
	private const int YEHAN_KLODEKUS = 25665;
	private const int YEHAN_KLANIKUS = 25666;
	
	
	private const int YEHAN_KLODEKUS_BADGE = 13868;
	private const int YEHAN_KLANIKUS_BADGE = 13869;
	private const int LICH_CRYSTAL = 13870;
	
	
	private const int MIN_LEVEL = 75;
	private const int COHEMENES_RANGE = 1500;
	
	
	private static readonly Location INSTANCE_EXIT = new Location(-185057, 242821, 1576);
	
	public Q10270_BirthOfTheSeed()
	{
		Id=10270;
		addStartNpc(PLENOS);
		addTalkId(PLENOS, GINBY, LELRIKIA, ARTIUS);
		addKillId(COHEMENES, YEHAN_KLODEKUS, YEHAN_KLANIKUS);
		registerQuestItems(YEHAN_KLODEKUS_BADGE, YEHAN_KLANIKUS_BADGE, LICH_CRYSTAL);
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isMemoState(2))
		{
			return;
		}
		
		
		int npcId = npc.getId();
		if (npcId == COHEMENES)
		{
			if (!hasQuestItems(player, LICH_CRYSTAL) && LocationUtil.checkIfInRange(COHEMENES_RANGE, npc, player, true))
			{
				giveItems(player, LICH_CRYSTAL, 1);
				player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
			
			return;
		}
		
		int badge = npcId == YEHAN_KLODEKUS ? YEHAN_KLODEKUS_BADGE : YEHAN_KLANIKUS_BADGE;
		if (!hasQuestItems(player, badge))
		{
			giveItems(player, badge, 1);
			player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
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
			case "32563-02.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					htmltext = evt;
				}
				break;
			}
			case "32563-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					break;
				}
				
				qs.startQuest();
				qs.setMemoState(1);
				player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
				htmltext = evt;
				break;
			}
			case "32566-02.html":
			{
				if (qs.isMemoState(4))
				{
					QuestState st1 = player.getQuestState("Q10272_LightFragment");
					if ((st1 == null) || (st1.isStarted() && (st1.getMemoState() < 10)))
					{
						htmltext = evt;
					}
					else if ((st1.isStarted() && (st1.getMemoState() >= 10)) || st1.isCompleted())
					{
						htmltext = "32566-03.html";
					}
				}
				break;
			}
			case "32566-04.html":
			{
				if (qs.isMemoState(4))
				{
					if (getQuestItemsCount(player, Inventory.ADENA_ID) < 10000)
					{
						htmltext = evt;
					}
					else
					{
						takeItems(player, Inventory.ADENA_ID, 10000);
						qs.setMemoState(5);
						htmltext = "32566-05.html";
					}
				}
				break;
			}
			case "32566-06.html":
			{
				if (qs.isMemoState(5))
				{
					htmltext = evt;
				}
				break;
			}
			case "32567-02.html":
			case "32567-03.html":
			{
				if (qs.isMemoState(10))
				{
					htmltext = evt;
				}
				break;
			}
			case "32567-04.html":
			{
				if (qs.isMemoState(10))
				{
					qs.setMemoState(11);
					qs.setCond(5, true);
					htmltext = evt;
				}
				break;
			}
			case "32567-05.html":
			{
				if (qs.isMemoState(11))
				{
					qs.setMemoState(20);
					player.setInstanceById(0);
					player.teleToLocation(INSTANCE_EXIT, true);
					htmltext = evt;
				}
				break;
			}
			case "32559-02.html":
			{
				if (qs.isMemoState(1))
				{
					qs.setMemoState(2);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "32559-08.html":
			{
				if (qs.isMemoState(3))
				{
					QuestState st1 = player.getQuestState("Q10272_LightFragment");
					if ((st1 == null) || (st1.isStarted() && (st1.getMemoState() < 10)))
					{
						qs.setMemoState(4);
						qs.setCond(4, true);
						htmltext = evt;
					}
				}
				break;
			}
			case "32559-10.html":
			{
				if (qs.isMemoState(3))
				{
					QuestState st1 = player.getQuestState("Q10272_LightFragment");
					if ((st1 != null) && ((st1.isStarted() && (st1.getMemoState() >= 10)) || st1.isCompleted()))
					{
						qs.setMemoState(4);
						qs.setCond(4, true);
						htmltext = evt;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		executeForEachPlayer(killer, npc, isSummon, true, false);
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCompleted())
		{
			int npcId = npc.getId();
			if (npcId == PLENOS)
			{
				htmltext = "32563-05.html";
			}
			else if (npcId == ARTIUS)
			{
				htmltext = "32559-03.html";
			}
		}
		else if (qs.isCreated())
		{
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "32563-01.htm" : "32563-04.htm";
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case PLENOS:
				{
					if (qs.isMemoState(1))
					{
						htmltext = "32563-06.html";
					}
					break;
				}
				case GINBY:
				{
					int memoState = qs.getMemoState();
					if (memoState == 4)
					{
						htmltext = "32566-01.html";
					}
					else if (memoState < 4)
					{
						htmltext = "32566-07.html";
					}
					else if (memoState == 5)
					{
						htmltext = "32566-06.html";
					}
					else if ((memoState >= 10) && (memoState < 20))
					{
						htmltext = "32566-08.html";
					}
					else if (memoState == 20)
					{
						htmltext = "32566-09.html";
					}
					break;
				}
				case LELRIKIA:
				{
					int memoState = qs.getMemoState();
					if (memoState == 10)
					{
						htmltext = "32567-01.html";
					}
					else if (memoState == 11)
					{
						htmltext = "32567-06.html";
					}
					break;
				}
				case ARTIUS:
				{
					switch (qs.getMemoState())
					{
						case 1:
						{
							htmltext = "32559-01.html";
							break;
						}
						case 2:
						{
							if (hasQuestItems(player, YEHAN_KLODEKUS_BADGE, YEHAN_KLANIKUS_BADGE, LICH_CRYSTAL))
							{
								qs.setMemoState(3);
								qs.setCond(3, true);
								takeItems(player, -1, YEHAN_KLODEKUS_BADGE, YEHAN_KLANIKUS_BADGE, LICH_CRYSTAL);
								htmltext = "32559-04.html";
							}
							else
							{
								if (!hasQuestItems(player, YEHAN_KLODEKUS_BADGE) && !hasQuestItems(player, YEHAN_KLANIKUS_BADGE) && !hasQuestItems(player, LICH_CRYSTAL))
								{
									htmltext = "32559-05.html";
								}
								else
								{
									htmltext = "32559-06.html";
								}
							}
							break;
						}
						case 3:
						{
							QuestState st1 = player.getQuestState("Q10272_LightFragment");
							if ((st1 == null) || (st1.isStarted() && (st1.getMemoState() < 10)))
							{
								htmltext = "32559-07.html";
							}
							else if ((st1.isStarted() && (st1.getMemoState() >= 10)) || st1.isCompleted())
							{
								htmltext = "32559-09.html";
							}
							break;
						}
						case 20:
						{
							giveAdena(player, 133590, true);
							addExpAndSp(player, 625343, 48222);
							qs.exitQuest(false, true);
							htmltext = "32559-11.html";
							break;
						}
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
}
