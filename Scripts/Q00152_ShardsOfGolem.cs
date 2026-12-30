#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00152_ShardsOfGolem : Quest
{
	
	private const int HARRYS = 30035;
	private const int ALTRAN = 30283;
	
	
	private const int STONE_GOLEM = 20016;
	
	
	private const int WOODEN_BREASTPLATE = 23;
	private const int HARRYS_1ST_RECIEPT = 1008;
	private const int HARRYS_2ND_RECIEPT = 1009;
	private const int GOLEM_SHARD = 1010;
	private const int TOOL_BOX = 1011;
	
	
	private const int MIN_LEVEL = 10;
	
	public Q00152_ShardsOfGolem()
	{
		Id=152;
		addStartNpc(HARRYS);
		addTalkId(HARRYS, ALTRAN);
		addKillId(STONE_GOLEM);
		registerQuestItems(HARRYS_1ST_RECIEPT, HARRYS_2ND_RECIEPT, GOLEM_SHARD, TOOL_BOX);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = null;
		if (evt.Equals("harry_q0301_04.htm"))
		{
			qs.startQuest();
			if (!hasQuestItems(player, HARRYS_1ST_RECIEPT))
			{
				giveItems(player, HARRYS_1ST_RECIEPT, 1);
			}
			
			htmltext = evt;
		}
		else if (evt.Equals("blacksmith_alltran_q0301_02.html") && qs.isCond(1) && hasQuestItems(player, HARRYS_1ST_RECIEPT))
		{
			takeItems(player, HARRYS_1ST_RECIEPT, -1);
			giveItems(player, HARRYS_2ND_RECIEPT, 1);
			qs.setCond(2, true);
			htmltext = evt;
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (npc.getId() == ALTRAN)
		{
			switch (qs.getCond())
			{
				case 1:
				{
					if (hasQuestItems(player, HARRYS_1ST_RECIEPT))
					{
						htmltext = "blacksmith_alltran_q0301_01.html";
					}
					break;
				}
				case 2:
				{
					if (hasQuestItems(player, HARRYS_2ND_RECIEPT) && (getQuestItemsCount(player, GOLEM_SHARD) < 5))
					{
						htmltext = "blacksmith_alltran_q0301_03.html";
					}
					break;
				}
				case 3:
				{
					if (hasQuestItems(player, HARRYS_2ND_RECIEPT) && (getQuestItemsCount(player, GOLEM_SHARD) >= 5))
					{
						takeItems(player, GOLEM_SHARD, -1);
						giveItems(player, TOOL_BOX, 1);
						qs.setCond(4, true);
						htmltext = "blacksmith_alltran_q0301_04.html";
					}
					break;
				}
				case 4:
				{
					if (hasQuestItems(player, HARRYS_2ND_RECIEPT, TOOL_BOX))
					{
						htmltext = "blacksmith_alltran_q0301_05.html";
					}
					break;
				}
			}
			
			return htmltext;
		}
		
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = player.getLevel() >= MIN_LEVEL ? "harry_q0301_03.htm" : "harry_q0301_02.htm";
				break;
			}
			case Phase.STARTED:
			{
				switch (qs.getCond())
				{
					case 1:
					{
						if (hasQuestItems(player, HARRYS_1ST_RECIEPT))
						{
							htmltext = "harry_q0301_05a.html";
						}
						break;
					}
					case 2:
					case 3:
					{
						if (hasQuestItems(player, HARRYS_2ND_RECIEPT))
						{
							htmltext = "harry_q0301_05.html";
						}
						break;
					}
					case 4:
					{
						if (hasQuestItems(player, HARRYS_2ND_RECIEPT, TOOL_BOX))
						{
							giveItems(player, WOODEN_BREASTPLATE, 1);
							addExpAndSp(player, 5000, 0);
							qs.exitQuest(false, true);
							htmltext = "harry_q0301_06.html";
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
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isCond(2) && (getRandom(100) < 30) && (getQuestItemsCount(killer, GOLEM_SHARD) < 5))
		{
			giveItems(killer, GOLEM_SHARD, 1);
			if (getQuestItemsCount(killer, GOLEM_SHARD) >= 5)
			{
				qs.setCond(3, true);
			}
			else
			{
				killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
		}
	}
}
