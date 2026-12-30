#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00123_TheLeaderAndTheFollower : Quest
{
	
	private const int HEAD_BLACKSMITH_NEWYEAR = 31961;
	
	
	private const int CRYSTAL_D = 1458;
	private const int BRUIN_LIZARDMAN_BLOOD = 8549;
	private const int PICOT_ARANEIDS_LEG = 8550;
	
	
	private const int CLAN_OATH_HELM = 7850;
	private const int CLAN_OATH_ARMOR = 7851;
	private const int CLAN_OATH_GAUNTLETS_HEAVY_ARMOR = 7852;
	private const int CLAN_OATH_SABATON_HEAVY_ARMOR = 7853;
	private const int CLAN_OATH_BRIGANDINE = 7854;
	private const int CLAN_OATH_LEATHER_GLOVES_LIGHT_ARMOR = 7855;
	private const int CLAN_OATH_BOOTS_LIGHT_ARMOR = 7856;
	private const int CLAN_OATH_AKETON = 7857;
	private const int CLAN_OATH_PADDED_GLOVES_ROBE = 7858;
	private const int CLAN_OATH_SANDALS_ROBE = 7859;
	
	
	private const int BRUIN_LIZARDMAN = 27321;
	private const int PICOT_ARANEID = 27322;
	
	
	private const int MIN_LEVEL = 19;
	private const int CRYSTAL_COUNT_1 = 922;
	private const int CRYSTAL_COUNT_2 = 771;
	
	public Q00123_TheLeaderAndTheFollower()
	{
		Id=123;
		addStartNpc(HEAD_BLACKSMITH_NEWYEAR);
		addTalkId(HEAD_BLACKSMITH_NEWYEAR);
		addKillId(BRUIN_LIZARDMAN, PICOT_ARANEID);
		registerQuestItems(BRUIN_LIZARDMAN_BLOOD, PICOT_ARANEIDS_LEG);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		
		
		int apprenticeObjId = player.getApprentice();
		if (apprenticeObjId > 0)
		{
			Player apprentice = Scene.Estates.Find(apprenticeObjId);
			if (apprentice == null)
			{
				return htmltext;
			}
			
			QuestState q123 = apprentice.getQuestState("Q00123_TheLeaderAndTheFollower");
			switch (evt)
			{
				case "sponsor":
				{
					if (!LocationUtil.checkIfInRange(1500, npc, apprentice, true))
					{
						htmltext = "31961-09.html";
					}
					else
					{
						if ((q123 == null) || (!q123.isMemoState(2) && !q123.isMemoState(3)))
						{
							htmltext = "31961-14.html";
						}
						else if (q123.isMemoState(2))
						{
							htmltext = "31961-08.html";
						}
						else if (q123.isMemoState(3))
						{
							htmltext = "31961-12.html";
						}
					}
					break;
				}
				case "31961-10.html":
				{
					if (LocationUtil.checkIfInRange(1500, npc, apprentice, true) && (q123 != null) && q123.isMemoState(2))
					{
						switch (q123.getMemoStateEx(1))
						{
							case 1:
							{
								if (getQuestItemsCount(player, CRYSTAL_D) >= CRYSTAL_COUNT_1)
								{
									takeItems(player, CRYSTAL_D, CRYSTAL_COUNT_1);
									q123.setMemoState(3);
									q123.setCond(6, true);
									htmltext = evt;
								}
								else
								{
									htmltext = "31961-11.html";
								}
								break;
							}
							case 2:
							case 3:
							{
								if (getQuestItemsCount(player, CRYSTAL_D) >= CRYSTAL_COUNT_2)
								{
									takeItems(player, CRYSTAL_D, CRYSTAL_COUNT_2);
									q123.setMemoState(3);
									q123.setCond(6, true);
									htmltext = evt;
								}
								else
								{
									htmltext = "31961-11a.html";
								}
								break;
							}
						}
					}
				}
					break;
			}
			
			return htmltext;
		}
		
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "31961-03.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					qs.setMemoState(1);
					htmltext = evt;
				}
				break;
			}
			case "31961-05a.html":
			case "31961-05b.html":
			case "31961-05c.html":
			case "31961-05g.html":
			{
				htmltext = evt;
				break;
			}
			case "31961-05d.html":
			{
				if (qs.isMemoState(1) && (getQuestItemsCount(player, BRUIN_LIZARDMAN_BLOOD) >= 10))
				{
					takeItems(player, BRUIN_LIZARDMAN_BLOOD, -1);
					qs.setMemoState(2);
					qs.setMemoStateEx(1, 1);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "31961-05e.html":
			{
				if (qs.isMemoState(1) && (getQuestItemsCount(player, BRUIN_LIZARDMAN_BLOOD) >= 10))
				{
					takeItems(player, BRUIN_LIZARDMAN_BLOOD, -1);
					qs.setMemoState(2);
					qs.setMemoStateEx(1, 2);
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "31961-05f.html":
			{
				if (qs.isMemoState(1) && (getQuestItemsCount(player, BRUIN_LIZARDMAN_BLOOD) >= 10))
				{
					takeItems(player, BRUIN_LIZARDMAN_BLOOD, -1);
					qs.setMemoState(2);
					qs.setMemoStateEx(1, 3);
					qs.setCond(5, true);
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
		QuestState q118 = player.getQuestState("Q00118_ToLeadAndBeLed");
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				if ((q118 != null) && q118.isStarted())
				{
					htmltext = "31961-02b.htm";
				}
				else if ((q118 != null) && q118.isCompleted())
				{
					htmltext = "31961-02a.html";
				}
				else if ((player.getLevel() >= MIN_LEVEL) && (player.getPledgeType() == -1) && (player.getSponsor() > 0))
				{
					htmltext = "31961-01.htm";
				}
				else
				{
					htmltext = "31961-02.htm";
				}
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isMemoState(1))
				{
					if (getQuestItemsCount(player, BRUIN_LIZARDMAN_BLOOD) < 10)
					{
						htmltext = "31961-04.html";
					}
					else
					{
						htmltext = "31961-05.html";
					}
				}
				else if (qs.isMemoState(2))
				{
					int sponsorObjId = player.getSponsor();
					int memoEx = qs.getMemoStateEx(1);
					if (sponsorObjId == 0)
					{
						if (memoEx == 1)
						{
							htmltext = "31961-06a.html";
						}
						else if (memoEx == 2)
						{
							htmltext = "31961-06b.html";
						}
						else if (memoEx == 3)
						{
							htmltext = "31961-06c.html";
						}
					}
					else
					{
						Player c0 = Scene.Estates.Find(sponsorObjId);
						if ((c0 != null) && LocationUtil.checkIfInRange(1500, npc, c0, true))
						{
							htmltext = "31961-07.html";
						}
						else
						{
							if (memoEx == 1)
							{
								htmltext = "31961-06.html";
							}
							else if (memoEx == 2)
							{
								htmltext = "31961-06d.html";
							}
							else if (memoEx == 3)
							{
								htmltext = "31961-06e.html";
							}
						}
					}
				}
				else if (qs.isMemoState(3))
				{
					qs.setMemoState(4);
					qs.setCond(7, true);
					htmltext = "31961-15.html";
				}
				else if (qs.isMemoState(4))
				{
					if (getQuestItemsCount(player, PICOT_ARANEIDS_LEG) < 8)
					{
						htmltext = "31961-16.html";
					}
					else
					{
						int memoEx = qs.getMemoStateEx(1);
						if (memoEx == 1)
						{
							giveItems(player, CLAN_OATH_HELM, 1);
							giveItems(player, CLAN_OATH_ARMOR, 1);
							giveItems(player, CLAN_OATH_GAUNTLETS_HEAVY_ARMOR, 1);
							giveItems(player, CLAN_OATH_SABATON_HEAVY_ARMOR, 1);
							takeItems(player, PICOT_ARANEIDS_LEG, -1);
						}
						else if (memoEx == 2)
						{
							giveItems(player, CLAN_OATH_HELM, 1);
							giveItems(player, CLAN_OATH_BRIGANDINE, 1);
							giveItems(player, CLAN_OATH_LEATHER_GLOVES_LIGHT_ARMOR, 1);
							giveItems(player, CLAN_OATH_BOOTS_LIGHT_ARMOR, 1);
							takeItems(player, PICOT_ARANEIDS_LEG, -1);
						}
						else if (memoEx == 3)
						{
							giveItems(player, CLAN_OATH_HELM, 1);
							giveItems(player, CLAN_OATH_AKETON, 1);
							giveItems(player, CLAN_OATH_PADDED_GLOVES_ROBE, 1);
							giveItems(player, CLAN_OATH_SANDALS_ROBE, 1);
							takeItems(player, PICOT_ARANEIDS_LEG, -1);
						}
						
						qs.exitQuest(false, true);
						htmltext = "31961-17.html";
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
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isStarted())
		{
			return;
		}
		
		switch (npc.getId())
		{
			case BRUIN_LIZARDMAN:
			{
				if (qs.isMemoState(1) && giveItemRandomly(killer, npc, BRUIN_LIZARDMAN_BLOOD, 1, 10, 0.7, true))
				{
					qs.setCond(2);
				}
				break;
			}
			case PICOT_ARANEID:
			{
				if (qs.isMemoState(4))
				{
					int sponsorObjId = killer.getSponsor();
					if (sponsorObjId > 0)
					{
						Player c0 = Scene.Estates.Find(sponsorObjId);
						if ((c0 != null) && LocationUtil.checkIfInRange(1500, npc, c0, true) && giveItemRandomly(killer, npc, PICOT_ARANEIDS_LEG, 1, 8, 0.7, true))
						{
							qs.setCond(8);
						}
					}
				}
				break;
			}
		}
	}
}
