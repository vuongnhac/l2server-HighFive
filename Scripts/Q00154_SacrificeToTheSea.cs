#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00154_SacrificeToTheSea : Quest
{
	
	private const int ROCKSWELL = 30312;
	private const int CRISTEL = 30051;
	private const int ROLLFNAN = 30055;
	
	
	private const int FOX_FUR = 1032;
	private const int FOX_FUR_YAM = 1033;
	private const int MAIDEN_DOLL = 1034;
	
	
	private const int ELDER_KELTIR = 20544;
	private const int YOUNG_KELTIR = 20545;
	private const int KELTIR = 20481;
	
	
	private const int MAGE_EARING = 113;
	
	
	private const int MIN_LEVEL = 2;
	
	public Q00154_SacrificeToTheSea()
	{
		Id=154;
		addStartNpc(ROCKSWELL);
		addTalkId(ROCKSWELL, CRISTEL, ROLLFNAN);
		addKillId(ELDER_KELTIR, YOUNG_KELTIR, KELTIR);
		registerQuestItems(FOX_FUR, FOX_FUR_YAM, MAIDEN_DOLL);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && evt.Equals("rockswell_q0304_04.htm"))
		{
			qs.startQuest();
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		string htmltext = getNoQuestMsg(talker);
		
		switch (npc.getId())
		{
			case ROCKSWELL:
			{
				if (qs.isCreated())
				{
					htmltext = ((talker.getLevel() >= MIN_LEVEL) ? "rockswell_q0304_03.htm" : "rockswell_q0304_02.htm");
				}
				else if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "rockswell_q0304_05.html";
							break;
						}
						case 2:
						{
							htmltext = "rockswell_q0304_08.html";
							break;
						}
						case 3:
						{
							htmltext = "rockswell_q0304_06.html";
							break;
						}
						case 4:
						{
							if (hasQuestItems(talker, MAIDEN_DOLL))
							{
								takeItems(talker, MAIDEN_DOLL, -1);
								rewardItems(talker, MAGE_EARING, 1);
								addExpAndSp(talker, 1000, 0);
								qs.exitQuest(false, true);
								htmltext = "rockswell_q0304_07.html";
							}
							break;
						}
					}
				}
				else
				{
					htmltext = getAlreadyCompletedMsg(talker);
				}
				break;
			}
			case CRISTEL:
			{
				switch (qs.getCond())
				{
					case 1:
					{
						htmltext = "cristel_q0304_01.html";
						break;
					}
					case 2:
					{
						if (getQuestItemsCount(talker, FOX_FUR) >= 10)
						{
							takeItems(talker, FOX_FUR, -1);
							giveItems(talker, FOX_FUR_YAM, 1);
							qs.setCond(3, true);
							htmltext = "cristel_q0304_02.html";
						}
						break;
					}
					case 3:
					{
						htmltext = "cristel_q0304_03.html";
						break;
					}
					case 4:
					{
						htmltext = "cristel_q0304_04.html";
						break;
					}
				}
				break;
			}
			case ROLLFNAN:
			{
				switch (qs.getCond())
				{
					case 1:
					case 2:
					{
						htmltext = "rollfnan_q0304_03.html";
						break;
					}
					case 3:
					{
						if (hasQuestItems(talker, FOX_FUR_YAM))
						{
							takeItems(talker, FOX_FUR_YAM, -1);
							giveItems(talker, MAIDEN_DOLL, 1);
							qs.setCond(4, true);
							htmltext = "rollfnan_q0304_01.html";
						}
						break;
					}
					case 4:
					{
						htmltext = "rollfnan_q0304_02.html";
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, 1, 3, npc);
		if ((qs != null) && giveItemRandomly(qs.getPlayer(), npc, FOX_FUR, 1, 10, 0.4, true))
		{
			qs.setCond(2);
		}
	}
}
