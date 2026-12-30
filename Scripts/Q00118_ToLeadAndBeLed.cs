#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00118_ToLeadAndBeLed : Quest
{
	
	private const int BLACKSMITH_PINTER = 30298;
	
	
	private const int CRYSTAL_D = 1458;
	private const int BLOOD_OF_MAILLE_LIZARDMAN = 8062;
	private const int LEG_OF_KING_ARANEID = 8063;
	
	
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
	
	
	private const int MAILLE_LIZARDMAN = 20919;
	private const int MAILLE_LIZARDMAN_SCOUT = 20920;
	private const int MAILLE_LIZARDMAN_GUARD = 20921;
	private const int KING_OF_THE_ARANEID = 20927;
	
	
	private const int MIN_LEVEL = 19;
	private const int CRYSTAL_COUNT_1 = 922;
	private const int CRYSTAL_COUNT_2 = 771;
	
	public Q00118_ToLeadAndBeLed()
	{
		Id=118;
		addStartNpc(BLACKSMITH_PINTER);
		addTalkId(BLACKSMITH_PINTER);
		addKillId(MAILLE_LIZARDMAN, MAILLE_LIZARDMAN_SCOUT, MAILLE_LIZARDMAN_GUARD, KING_OF_THE_ARANEID);
		registerQuestItems(LEG_OF_KING_ARANEID, BLOOD_OF_MAILLE_LIZARDMAN);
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
			
			QuestState q118 = apprentice.getQuestState("Q00118_ToLeadAndBeLed");
			switch (evt)
			{
				case "sponsor":
				{
					if (!LocationUtil.checkIfInRange(1500, npc, apprentice, true))
					{
						htmltext = "30298-09.html";
					}
					else
					{
						if ((q118 == null) || (!q118.isMemoState(2) && !q118.isMemoState(3)))
						{
							htmltext = "30298-14.html";
						}
						else if (q118.isMemoState(2))
						{
							htmltext = "30298-08.html";
						}
						else if (q118.isMemoState(3))
						{
							htmltext = "30298-12.html";
						}
					}
					break;
				}
				case "30298-10.html":
				{
					if (LocationUtil.checkIfInRange(1500, npc, apprentice, true) && (q118 != null) && q118.isMemoState(2))
					{
						switch (q118.getMemoStateEx(1))
						{
							case 1:
							{
								if (getQuestItemsCount(player, CRYSTAL_D) >= CRYSTAL_COUNT_1)
								{
									takeItems(player, CRYSTAL_D, CRYSTAL_COUNT_1);
									q118.setMemoState(3);
									q118.setCond(6, true);
									htmltext = evt;
								}
								else
								{
									htmltext = "30298-11.html";
								}
								break;
							}
							case 2:
							case 3:
							{
								if (getQuestItemsCount(player, CRYSTAL_D) >= CRYSTAL_COUNT_2)
								{
									takeItems(player, CRYSTAL_D, CRYSTAL_COUNT_2);
									q118.setMemoState(3);
									q118.setCond(6, true);
									htmltext = evt;
								}
								else
								{
									htmltext = "30298-11a.html";
								}
								break;
							}
						}
					}
					break;
				}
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
			case "30298-03.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					qs.setMemoState(1);
					htmltext = evt;
				}
				break;
			}
			case "30298-05a.html":
			case "30298-05b.html":
			case "30298-05c.html":
			case "30298-05g.html":
			{
				htmltext = evt;
				break;
			}
			case "30298-05d.html":
			{
				if (qs.isMemoState(1) && (getQuestItemsCount(player, BLOOD_OF_MAILLE_LIZARDMAN) >= 10))
				{
					takeItems(player, BLOOD_OF_MAILLE_LIZARDMAN, -1);
					qs.setMemoState(2);
					qs.setMemoStateEx(1, 1);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "30298-05e.html":
			{
				if (qs.isMemoState(1) && (getQuestItemsCount(player, BLOOD_OF_MAILLE_LIZARDMAN) >= 10))
				{
					takeItems(player, BLOOD_OF_MAILLE_LIZARDMAN, -1);
					qs.setMemoState(2);
					qs.setMemoStateEx(1, 2);
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "30298-05f.html":
			{
				if (qs.isMemoState(1) && (getQuestItemsCount(player, BLOOD_OF_MAILLE_LIZARDMAN) >= 10))
				{
					takeItems(player, BLOOD_OF_MAILLE_LIZARDMAN, -1);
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
		QuestState q123 = player.getQuestState("Q00123_TheLeaderAndTheFollower");
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				if ((q123 != null) && q123.isStarted())
				{
					htmltext = "30298-02b.html";
				}
				else if ((q123 != null) && q123.isCompleted())
				{
					htmltext = "30298-02a.htm";
				}
				else if ((player.getLevel() >= MIN_LEVEL) && (player.getPledgeType() == -1) && (player.getSponsor() > 0))
				{
					htmltext = "30298-01.htm";
				}
				else
				{
					htmltext = "30298-02.htm";
				}
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isMemoState(1))
				{
					if (getQuestItemsCount(player, BLOOD_OF_MAILLE_LIZARDMAN) < 10)
					{
						htmltext = "30298-04.html";
					}
					else
					{
						htmltext = "30298-05.html";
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
							htmltext = "30298-06a.html";
						}
						else if (memoEx == 2)
						{
							htmltext = "30298-06b.html";
						}
						else if (memoEx == 3)
						{
							htmltext = "30298-06c.html";
						}
					}
					else
					{
						Player c0 = Scene.Estates.Find(sponsorObjId);
						if ((c0 != null) && LocationUtil.checkIfInRange(1500, npc, c0, true))
						{
							htmltext = "30298-07.html";
						}
						else
						{
							if (memoEx == 1)
							{
								htmltext = "30298-06.html";
							}
							else if (memoEx == 2)
							{
								htmltext = "30298-06d.html";
							}
							else if (memoEx == 3)
							{
								htmltext = "30298-06e.html";
							}
						}
					}
				}
				else if (qs.isMemoState(3))
				{
					qs.setMemoState(4);
					qs.setCond(7, true);
					htmltext = "30298-15.html";
				}
				else if (qs.isMemoState(4))
				{
					if (getQuestItemsCount(player, LEG_OF_KING_ARANEID) < 8)
					{
						htmltext = "30298-16.html";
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
							takeItems(player, LEG_OF_KING_ARANEID, -1);
						}
						else if (memoEx == 2)
						{
							giveItems(player, CLAN_OATH_HELM, 1);
							giveItems(player, CLAN_OATH_BRIGANDINE, 1);
							giveItems(player, CLAN_OATH_LEATHER_GLOVES_LIGHT_ARMOR, 1);
							giveItems(player, CLAN_OATH_BOOTS_LIGHT_ARMOR, 1);
							takeItems(player, LEG_OF_KING_ARANEID, -1);
						}
						else if (memoEx == 3)
						{
							giveItems(player, CLAN_OATH_HELM, 1);
							giveItems(player, CLAN_OATH_AKETON, 1);
							giveItems(player, CLAN_OATH_PADDED_GLOVES_ROBE, 1);
							giveItems(player, CLAN_OATH_SANDALS_ROBE, 1);
							takeItems(player, LEG_OF_KING_ARANEID, -1);
						}
						
						qs.exitQuest(false, true);
						htmltext = "30298-17.html";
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
			case MAILLE_LIZARDMAN:
			case MAILLE_LIZARDMAN_SCOUT:
			case MAILLE_LIZARDMAN_GUARD:
			{
				if (qs.isMemoState(1) && giveItemRandomly(killer, npc, BLOOD_OF_MAILLE_LIZARDMAN, 1, 10, 0.7, true))
				{
					qs.setCond(2);
				}
				break;
			}
			case KING_OF_THE_ARANEID:
			{
				if (qs.isMemoState(4))
				{
					int sponsorObjId = killer.getSponsor();
					if (sponsorObjId > 0)
					{
						Player c0 = Scene.Estates.Find(sponsorObjId);
						if ((c0 != null) && LocationUtil.checkIfInRange(1500, npc, c0, true) && giveItemRandomly(killer, npc, LEG_OF_KING_ARANEID, 1, 8, 0.7, true))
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
