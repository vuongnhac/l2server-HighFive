#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00102_SeaOfSporesFever : Quest
{
	
	private const int COBENDELL = 30156;
	private const int BERROS = 30217;
	private const int VELTRESS = 30219;
	private const int RAYEN = 30221;
	private const int ALBERIUS = 30284;
	private const int GARTRANDELL = 30285;
	
	
	private const int DRYAD = 20013;
	private const int DRYAD_ELDER = 20019;
	
	
	private const int SWORD_OF_SENTINEL = 743;
	private const int STAFF_OF_SENTINEL = 744;
	private const int ALBERIUS_LIST = 746;
	private const int ALBERIUS_LETTER = 964;
	private const int EVERGREEN_AMULET = 965;
	private const int DRYADS_TEAR = 966;
	private const int LESSER_HEALING_POTION = 1060;
	private const int COBENDELLS_MEDICINE1 = 1130;
	private const int COBENDELLS_MEDICINE2 = 1131;
	private const int COBENDELLS_MEDICINE3 = 1132;
	private const int COBENDELLS_MEDICINE4 = 1133;
	private const int COBENDELLS_MEDICINE5 = 1134;
	private const int SOULSHOT_NO_GRADE = 1835;
	private const int SPIRITSHOT_NO_GRADE = 2509;
	private const int ECHO_CRYSTAL_THEME_OF_BATTLE = 4412;
	private const int ECHO_CRYSTAL_THEME_OF_LOVE = 4413;
	private const int ECHO_CRYSTAL_THEME_OF_SOLITUDE = 4414;
	private const int ECHO_CRYSTAL_THEME_OF_FEAST = 4415;
	private const int ECHO_CRYSTAL_THEME_OF_CELEBRATION = 4416;
	
	
	private const int MIN_LEVEL = 12;
	private static readonly Dictionary<int,int> SENTINELS = new();
	static Q00102_SeaOfSporesFever()
 {
		SENTINELS.Add(GARTRANDELL, COBENDELLS_MEDICINE5);
		SENTINELS.Add(RAYEN, COBENDELLS_MEDICINE4);
		SENTINELS.Add(VELTRESS, COBENDELLS_MEDICINE3);
		SENTINELS.Add(BERROS, COBENDELLS_MEDICINE2);
		SENTINELS.Add(ALBERIUS, COBENDELLS_MEDICINE1);
	}
	
	public Q00102_SeaOfSporesFever()
	{
		Id=102;
		addStartNpc(ALBERIUS);
		addTalkId(ALBERIUS, COBENDELL, GARTRANDELL, BERROS, VELTRESS, RAYEN);
		addKillId(DRYAD, DRYAD_ELDER);
		registerQuestItems(ALBERIUS_LIST, ALBERIUS_LETTER, EVERGREEN_AMULET, DRYADS_TEAR, COBENDELLS_MEDICINE1, COBENDELLS_MEDICINE2, COBENDELLS_MEDICINE3, COBENDELLS_MEDICINE4, COBENDELLS_MEDICINE5);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && evt.Equals("30284-02.htm"))
		{
			qs.startQuest();
			giveItems(player, ALBERIUS_LETTER, 1);
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (npc.getId())
		{
			case ALBERIUS:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = player.getRace() == Race.ELF ? player.getLevel() >= MIN_LEVEL ? "30284-07.htm" : "30284-08.htm" : "30284-00.htm";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								if (hasQuestItems(player, ALBERIUS_LETTER))
								{
									htmltext = "30284-03.html";
								}
								break;
							}
							case 2:
							{
								if (hasQuestItems(player, EVERGREEN_AMULET))
								{
									htmltext = "30284-09.html";
								}
								break;
							}
							case 4:
							{
								if (hasQuestItems(player, COBENDELLS_MEDICINE1))
								{
									takeItems(player, COBENDELLS_MEDICINE1, -1);
									giveItems(player, ALBERIUS_LIST, 1);
									qs.setCond(5);
									htmltext = "30284-04.html";
								}
								break;
							}
							case 5:
							{
								if (hasAtLeastOneQuestItem(player, COBENDELLS_MEDICINE1, COBENDELLS_MEDICINE2, COBENDELLS_MEDICINE3, COBENDELLS_MEDICINE4, COBENDELLS_MEDICINE5))
								{
									htmltext = "30284-05.html";
								}
								break;
							}
							case 6:
							{
								if (!hasAtLeastOneQuestItem(player, COBENDELLS_MEDICINE1, COBENDELLS_MEDICINE2, COBENDELLS_MEDICINE3, COBENDELLS_MEDICINE4, COBENDELLS_MEDICINE5))
								{
									giveItems(player, LESSER_HEALING_POTION, 100);
									giveItems(player, ECHO_CRYSTAL_THEME_OF_BATTLE, 10);
									giveItems(player, ECHO_CRYSTAL_THEME_OF_LOVE, 10);
									giveItems(player, ECHO_CRYSTAL_THEME_OF_SOLITUDE, 10);
									giveItems(player, ECHO_CRYSTAL_THEME_OF_FEAST, 10);
									giveItems(player, ECHO_CRYSTAL_THEME_OF_CELEBRATION, 10);
									if (player.isMageClass())
									{
										giveItems(player, STAFF_OF_SENTINEL, 1);
										giveItems(player, SPIRITSHOT_NO_GRADE, 500);
									}
									else
									{
										giveItems(player, SWORD_OF_SENTINEL, 1);
										giveItems(player, SOULSHOT_NO_GRADE, 500);
									}
									
									addExpAndSp(player, 30202, 1339);
									giveAdena(player, 6331, true);
									qs.exitQuest(false, true);
									htmltext = "30284-06.html";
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
				break;
			}
			case COBENDELL:
			{
				switch (qs.getCond())
				{
					case 1:
					{
						if (hasQuestItems(player, ALBERIUS_LETTER))
						{
							takeItems(player, ALBERIUS_LETTER, -1);
							giveItems(player, EVERGREEN_AMULET, 1);
							qs.setCond(2, true);
							htmltext = "30156-03.html";
						}
						break;
					}
					case 2:
					{
						if (hasQuestItems(player, EVERGREEN_AMULET) && (getQuestItemsCount(player, DRYADS_TEAR) < 10))
						{
							htmltext = "30156-04.html";
						}
						break;
					}
					case 3:
					{
						if (getQuestItemsCount(player, DRYADS_TEAR) >= 10)
						{
							takeItems(player, EVERGREEN_AMULET, -1);
							takeItems(player, DRYADS_TEAR, -1);
							giveItems(player, COBENDELLS_MEDICINE1, 1);
							giveItems(player, COBENDELLS_MEDICINE2, 1);
							giveItems(player, COBENDELLS_MEDICINE3, 1);
							giveItems(player, COBENDELLS_MEDICINE4, 1);
							giveItems(player, COBENDELLS_MEDICINE5, 1);
							qs.setCond(4, true);
							htmltext = "30156-05.html";
						}
						break;
					}
					case 4:
					{
						if (hasAtLeastOneQuestItem(player, COBENDELLS_MEDICINE1, COBENDELLS_MEDICINE2, COBENDELLS_MEDICINE3, COBENDELLS_MEDICINE4, COBENDELLS_MEDICINE5))
						{
							htmltext = "30156-06.html";
						}
						break;
					}
					case 5:
					{
						if (hasAtLeastOneQuestItem(player, COBENDELLS_MEDICINE1, COBENDELLS_MEDICINE2, COBENDELLS_MEDICINE3, COBENDELLS_MEDICINE4, COBENDELLS_MEDICINE5))
						{
							htmltext = "30156-07.html";
						}
						break;
					}
				}
				break;
			}
			case GARTRANDELL:
			case RAYEN:
			case VELTRESS:
			case BERROS:
			{
				int npcId = npc.getId();
				int medicine = SENTINELS[npcId];
				if (hasQuestItems(player, ALBERIUS_LIST, medicine))
				{
					takeItems(player, medicine, -1);
					if (!hasAtLeastOneQuestItem(player, COBENDELLS_MEDICINE1, COBENDELLS_MEDICINE2, COBENDELLS_MEDICINE3, COBENDELLS_MEDICINE4, COBENDELLS_MEDICINE5))
					{
						qs.setCond(6);
					}
					
					htmltext = npcId + "-01.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isCond(2) && (getRandom(10) < 3))
		{
			giveItems(killer, DRYADS_TEAR, 1);
			if (getQuestItemsCount(killer, DRYADS_TEAR) < 10)
			{
				killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
			else
			{
				qs.setCond(3, true);
			}
		}
	}
}
