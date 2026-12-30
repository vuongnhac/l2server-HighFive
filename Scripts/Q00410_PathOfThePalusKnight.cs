#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00410_PathOfThePalusKnight : Quest
{
	
	private const int MASTER_VIRGIL = 30329;
	private const int KALINTA = 30422;
	
	
	private const int PALLUS_TALISMAN = 1237;
	private const int LYCANTHROPE_SKULL = 1238;
	private const int VIRGILS_LETTER = 1239;
	private const int MORTE_TALISMAN = 1240;
	private const int VENOMOUS_SPIDERS_CARAPACE = 1241;
	private const int ARACHNID_TRACKER_SILK = 1242;
	private const int COFFIN_OF_ETERNAL_REST = 1243;
	
	
	private const int GAZE_OF_ABYSS = 1244;
	
	
	private const int VENOMOUS_SPIDER = 20038;
	private const int ARACHNID_TRACKER = 20043;
	private const int LYCANTHROPE = 20049;
	
	
	private const int MIN_LEVEL = 18;
	
	public Q00410_PathOfThePalusKnight()
	{
		Id=410;
		addStartNpc(MASTER_VIRGIL);
		addTalkId(MASTER_VIRGIL, KALINTA);
		addKillId(VENOMOUS_SPIDER, ARACHNID_TRACKER, LYCANTHROPE);
		registerQuestItems(PALLUS_TALISMAN, LYCANTHROPE_SKULL, VIRGILS_LETTER, MORTE_TALISMAN, VENOMOUS_SPIDERS_CARAPACE, ARACHNID_TRACKER_SILK, COFFIN_OF_ETERNAL_REST);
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
			case "ACCEPT":
			{
				if (player.getPlayerClass() == PlayerClass.DARK_FIGHTER)
				{
					if (player.getLevel() >= MIN_LEVEL)
					{
						if (hasQuestItems(player, GAZE_OF_ABYSS))
						{
							htmltext = "master_virgil_q0410_04.htm";
						}
						else
						{
							htmltext = "master_virgil_q0410_05.htm";
						}
					}
					else
					{
						htmltext = "master_virgil_q0410_02.htm";
					}
				}
				else if (player.getPlayerClass() == PlayerClass.PALUS_KNIGHT)
				{
					htmltext = "master_virgil_q0410_02a.htm";
				}
				else
				{
					htmltext = "master_virgil_q0410_03.htm";
				}
				break;
			}
			case "master_virgil_q0410_06.htm":
			{
				qs.startQuest();
				giveItems(player, PALLUS_TALISMAN, 1);
				htmltext = evt;
				break;
			}
			case "master_virgil_q0410_10.html":
			{
				if (hasQuestItems(player, PALLUS_TALISMAN, LYCANTHROPE_SKULL))
				{
					takeItems(player, PALLUS_TALISMAN, -1);
					takeItems(player, LYCANTHROPE_SKULL, -1);
					giveItems(player, VIRGILS_LETTER, 1);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "kalinta_q0410_02.html":
			{
				if (hasQuestItems(player, VIRGILS_LETTER))
				{
					takeItems(player, VIRGILS_LETTER, -1);
					giveItems(player, MORTE_TALISMAN, 1);
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "kalinta_q0410_06.html":
			{
				if (hasQuestItems(player, MORTE_TALISMAN, ARACHNID_TRACKER_SILK, VENOMOUS_SPIDERS_CARAPACE))
				{
					takeItems(player, MORTE_TALISMAN, -1);
					takeItems(player, VENOMOUS_SPIDERS_CARAPACE, -1);
					takeItems(player, ARACHNID_TRACKER_SILK, -1);
					giveItems(player, COFFIN_OF_ETERNAL_REST, 1);
					qs.setCond(6, true);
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
		if (qs.isCreated() || qs.isCompleted())
		{
			if (npc.getId() == MASTER_VIRGIL)
			{
				htmltext = "master_virgil_q0410_01.htm";
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case MASTER_VIRGIL:
				{
					if (hasQuestItems(player, PALLUS_TALISMAN))
					{
						if (!hasQuestItems(player, LYCANTHROPE_SKULL))
						{
							htmltext = "master_virgil_q0410_07.html";
						}
						else if (hasQuestItems(player, LYCANTHROPE_SKULL) && (getQuestItemsCount(player, LYCANTHROPE_SKULL) < 13))
						{
							htmltext = "master_virgil_q0410_08.html";
						}
						else
						{
							htmltext = "master_virgil_q0410_09.html";
						}
					}
					else if (hasQuestItems(player, COFFIN_OF_ETERNAL_REST))
					{
						giveAdena(player, 163800, true);
						giveItems(player, GAZE_OF_ABYSS, 1);
						int level = player.getLevel();
						if (level >= 20)
						{
							addExpAndSp(player, 320534, 26212);
						}
						else if (level == 19)
						{
							addExpAndSp(player, 456128, 32910);
						}
						else
						{
							addExpAndSp(player, 591724, 39608);
						}
						
						qs.exitQuest(false, true);
						player.sendPacket(new SocialAction(player.getObjectId(), 3));
						htmltext = "master_virgil_q0410_11.html";
					}
					else if (hasAtLeastOneQuestItem(player, VIRGILS_LETTER, MORTE_TALISMAN))
					{
						htmltext = "master_virgil_q0410_12.html";
					}
					break;
				}
				case KALINTA:
				{
					if (hasQuestItems(player, VIRGILS_LETTER))
					{
						htmltext = "kalinta_q0410_01.html";
					}
					else if (hasQuestItems(player, MORTE_TALISMAN))
					{
						if (!hasQuestItems(player, ARACHNID_TRACKER_SILK, VENOMOUS_SPIDERS_CARAPACE))
						{
							htmltext = "kalinta_q0410_03.html";
						}
						else if (!hasQuestItems(player, ARACHNID_TRACKER_SILK) && hasQuestItems(player, VENOMOUS_SPIDERS_CARAPACE))
						{
							htmltext = "kalinta_q0410_04.html";
						}
						else if ((getQuestItemsCount(player, ARACHNID_TRACKER_SILK) >= 5) && hasQuestItems(player, VENOMOUS_SPIDERS_CARAPACE))
						{
							htmltext = "kalinta_q0410_05.html";
						}
						else if (hasQuestItems(player, ARACHNID_TRACKER_SILK, VENOMOUS_SPIDERS_CARAPACE))
						{
							htmltext = "kalinta_q0410_04.html";
						}
					}
					else if (hasQuestItems(player, COFFIN_OF_ETERNAL_REST))
					{
						htmltext = "kalinta_q0410_06.html";
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isStarted() && LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			switch (npc.getId())
			{
				case VENOMOUS_SPIDER:
				{
					if (hasQuestItems(killer, MORTE_TALISMAN) && (getQuestItemsCount(killer, VENOMOUS_SPIDERS_CARAPACE) < 1))
					{
						giveItems(killer, VENOMOUS_SPIDERS_CARAPACE, 1);
						if (getQuestItemsCount(killer, ARACHNID_TRACKER_SILK) >= 5)
						{
							qs.setCond(5, true);
						}
					}
					break;
				}
				case ARACHNID_TRACKER:
				{
					if (hasQuestItems(killer, MORTE_TALISMAN) && (getQuestItemsCount(killer, ARACHNID_TRACKER_SILK) < 5))
					{
						giveItems(killer, ARACHNID_TRACKER_SILK, 1);
						if (getQuestItemsCount(killer, ARACHNID_TRACKER_SILK) >= 5)
						{
							if (hasQuestItems(killer, VENOMOUS_SPIDERS_CARAPACE))
							{
								qs.setCond(5, true);
							}
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case LYCANTHROPE:
				{
					if (hasQuestItems(killer, PALLUS_TALISMAN) && (getQuestItemsCount(killer, LYCANTHROPE_SKULL) < 13))
					{
						giveItems(killer, LYCANTHROPE_SKULL, 1);
						if (getQuestItemsCount(killer, LYCANTHROPE_SKULL) >= 13)
						{
							qs.setCond(2, true);
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
			}
		}
	}
}
