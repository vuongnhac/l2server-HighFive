#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00001_LettersOfLove : Quest
{
	
	private const int DARIN = 30048;
	private const int ROXXY = 30006;
	private const int BAULRO = 30033;
	
	
	private const int DARINS_LETTER = 687;
	private const int ROXXYS_KERCHIEF = 688;
	private const int DARINS_RECEIPT = 1079;
	private const int BAULROS_POTION = 1080;
	private const int NECKLACE_OF_KNOWLEDGE = 906;
	
	
	private const int MIN_LEVEL = 2;
	private const int GUIDE_MISSION = 41;
	
	public Q00001_LettersOfLove()
	{
		Id=1;
		addStartNpc(DARIN);
		addTalkId(DARIN, ROXXY, BAULRO);
		registerQuestItems(DARINS_LETTER, ROXXYS_KERCHIEF, DARINS_RECEIPT, BAULROS_POTION);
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
			case "30048-03.html":
			case "30048-04.html":
			case "30048-05.html":
			{
				htmltext = evt;
				break;
			}
			case "30048-06.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					giveItems(player, DARINS_LETTER, 1);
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
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() < MIN_LEVEL) ? "30048-01.html" : "30048-02.html";
				break;
			}
			case Phase.STARTED:
			{
				int npcId = npc.getId();
				switch (qs.getCond())
				{
					case 1:
					{
						if (npcId == DARIN)
						{
							htmltext = "30048-07.html";
						}
						else if (npcId == ROXXY)
						{
							if (hasQuestItems(player, DARINS_LETTER) && !hasQuestItems(player, ROXXYS_KERCHIEF))
							{
								takeItems(player, DARINS_LETTER, -1);
								giveItems(player, ROXXYS_KERCHIEF, 1);
								qs.setCond(2, true);
								htmltext = "30006-01.html";
							}
						}
						break;
					}
					case 2:
					{
						if (npcId == DARIN)
						{
							if (hasQuestItems(player, ROXXYS_KERCHIEF))
							{
								takeItems(player, ROXXYS_KERCHIEF, -1);
								giveItems(player, DARINS_RECEIPT, 1);
								qs.setCond(3, true);
								htmltext = "30048-08.html";
							}
						}
						else if (npcId == ROXXY)
						{
							if (hasQuestItems(player, ROXXYS_KERCHIEF))
							{
								htmltext = "30006-02.html";
							}
						}
						break;
					}
					case 3:
					{
						switch (npcId)
						{
							case DARIN:
							{
								htmltext = hasQuestItems(player, DARINS_RECEIPT) ? "30048-09.html" : "30048-07.html";
								break;
							}
							case ROXXY:
							{
								if (hasQuestItems(player, DARINS_RECEIPT) || hasQuestItems(player, BAULROS_POTION))
								{
									htmltext = "30006-03.html";
								}
								break;
							}
							case BAULRO:
							{
								if (hasQuestItems(player, DARINS_RECEIPT))
								{
									takeItems(player, DARINS_RECEIPT, -1);
									giveItems(player, BAULROS_POTION, 1);
									qs.setCond(4, true);
									htmltext = "30033-01.html";
								}
								else if (hasQuestItems(player, BAULROS_POTION))
								{
									htmltext = "30033-02.html";
								}
								break;
							}
						}
						break;
					}
					case 4:
					{
						switch (npcId)
						{
							case DARIN:
							{
								if (!hasQuestItems(player, BAULROS_POTION))
								{
									htmltext = "30048-07.html";
									break;
								}
								
								
								Quest newbieGuide = Guide;
								if (newbieGuide != null)
								{
									QuestState newbieGuideQs = newbieGuide.getQuestState(player, true);
									if (!haveNRMemo(newbieGuideQs, GUIDE_MISSION))
									{
										setNRMemo(newbieGuideQs, GUIDE_MISSION);
										setNRMemoState(newbieGuideQs, GUIDE_MISSION, 1);
										showOnScreenMsg(player, NpcStringId.DELIVERY_DUTY_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
									}
									else
									{
										int memoState = getNRMemoState(newbieGuideQs, GUIDE_MISSION);
										if ((memoState % 10) != 1)
										{
											setNRMemo(newbieGuideQs, GUIDE_MISSION);
											setNRMemoState(newbieGuideQs, GUIDE_MISSION, memoState + 1);
											showOnScreenMsg(player, NpcStringId.DELIVERY_DUTY_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
										}
									}
								}
								
								giveItems(player, NECKLACE_OF_KNOWLEDGE, 1);
								addExpAndSp(player, 5672, 446);
								giveAdena(player, 2466, false);
								qs.exitQuest(false, true);
								htmltext = "30048-10.html";
								break;
							}
							case BAULRO:
							{
								if (hasQuestItems(player, BAULROS_POTION))
								{
									htmltext = "30033-02.html";
								}
								break;
							}
							case ROXXY:
							{
								if (hasQuestItems(player, BAULROS_POTION))
								{
									htmltext = "30006-03.html";
								}
								break;
							}
						}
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
		
		return htmltext;
	}
}
