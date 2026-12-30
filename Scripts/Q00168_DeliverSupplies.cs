#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00168_DeliverSupplies : Quest
{
	
	private const int JENNA = 30349;
	private const int ROSELYN = 30355;
	private const int KRISTIN = 30357;
	private const int HARANT = 30360;
	
	
	private const int JENNAS_LETTER = 1153;
	private const int SENTRY_BLADE1 = 1154;
	private const int SENTRY_BLADE2 = 1155;
	private const int SENTRY_BLADE3 = 1156;
	private const int OLD_BRONZE_SWORD = 1157;
	
	
	private const int MIN_LEVEL = 3;
	
	public Q00168_DeliverSupplies()
	{
		Id=168;
		addStartNpc(JENNA);
		addTalkId(JENNA, ROSELYN, KRISTIN, HARANT);
		registerQuestItems(JENNAS_LETTER, SENTRY_BLADE1, SENTRY_BLADE2, SENTRY_BLADE3, OLD_BRONZE_SWORD);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !evt.Equals("sentry_jenine_q0325_03.htm"))
		{
			return null;
		}
		
		qs.startQuest();
		giveItems(player, JENNAS_LETTER, 1);
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		int npcId = npc.getId();
		string htmltext = getNoQuestMsg(player);
		switch (npcId)
		{
			case JENNA:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getRace() == Race.DARK_ELF) ? (player.getLevel() >= MIN_LEVEL) ? "sentry_jenine_q0325_02.htm" : "sentry_jenine_q0325_01.htm" : "sentry_jenine_q0325_00.htm";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								if (hasQuestItems(player, JENNAS_LETTER))
								{
									htmltext = "sentry_jenine_q0325_04.html";
								}
								break;
							}
							case 2:
							{
								if (hasQuestItems(player, SENTRY_BLADE1, SENTRY_BLADE2, SENTRY_BLADE3))
								{
									takeItems(player, SENTRY_BLADE1, -1);
									qs.setCond(3, true);
									htmltext = "sentry_jenine_q0325_05.html";
								}
								break;
							}
							case 3:
							{
								if (hasAtLeastOneQuestItem(player, SENTRY_BLADE2, SENTRY_BLADE3))
								{
									htmltext = "sentry_jenine_q0325_07.html";
								}
								break;
							}
							case 4:
							{
								if (getQuestItemsCount(player, OLD_BRONZE_SWORD) >= 2)
								{
									giveAdena(player, 820, true);
									qs.exitQuest(false, true);
									htmltext = "sentry_jenine_q0325_06.html";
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
			case HARANT:
			{
				if (qs.isCond(1) && hasQuestItems(player, JENNAS_LETTER))
				{
					takeItems(player, JENNAS_LETTER, -1);
					giveItems(player, SENTRY_BLADE1, 1);
					giveItems(player, SENTRY_BLADE2, 1);
					giveItems(player, SENTRY_BLADE3, 1);
					qs.setCond(2, true);
					htmltext = "master_harant_q0325_01.html";
				}
				else if (qs.isCond(2))
				{
					htmltext = "master_harant_q0325_02.html";
				}
				break;
			}
			case ROSELYN:
			case KRISTIN:
			{
				int bladeId = (npcId == ROSELYN) ? SENTRY_BLADE2 : SENTRY_BLADE3;
				if (qs.isCond(3) && hasQuestItems(player, bladeId))
				{
					takeItems(player, bladeId, -1);
					giveItems(player, OLD_BRONZE_SWORD, 1);
					if (getQuestItemsCount(player, OLD_BRONZE_SWORD) >= 2)
					{
						qs.setCond(4, true);
					}
					
					htmltext = npcId + "-01.html";
				}
				else if (!hasQuestItems(player, bladeId) && hasQuestItems(player, OLD_BRONZE_SWORD))
				{
					htmltext = npcId + "-02.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
