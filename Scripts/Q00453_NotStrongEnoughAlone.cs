#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00453_NotStrongEnoughAlone : Quest
{
	
	private const int KLEMIS = 32734;
	private static readonly int[] MONSTER1 =
	{
		22746,
		22747,
		22748,
		22749,
		22750,
		22751,
		22752,
		22753
	};
	private static readonly int[] MONSTER2 =
	{
		22754,
		22755,
		22756,
		22757,
		22758,
		22759
	};
	private static readonly int[] MONSTER3 =
	{
		22760,
		22761,
		22762,
		22763,
		22764,
		22765
	};
	
	
	private static readonly int[][] REWARD =
	{
		
		new int[] { 15815, 15816, 15817, 15818, 15819, 15820, 15821, 15822, 15823, 15824, 15825 },
		new int[] { 15634, 15635, 15636, 15637, 15638, 15639, 15640, 15641, 15642, 15643, 15644 }
		
	};
	
	public Q00453_NotStrongEnoughAlone()
	{
		Id=453;
		addStartNpc(KLEMIS);
		addTalkId(KLEMIS);
		addKillId(MONSTER1);
		addKillId(MONSTER2);
		addKillId(MONSTER3);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = evt;
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return htmltext;
		}
		
		if (evt.equalsIgnoreCase("clemis_q0453_06.htm"))
		{
			qs.startQuest();
		}
		else if (evt.equalsIgnoreCase("clemis_q0453_07.html"))
		{
			qs.setCond(2, true);
		}
		else if (evt.equalsIgnoreCase("clemis_q0453_08.html"))
		{
			qs.setCond(3, true);
		}
		else if (evt.equalsIgnoreCase("clemis_q0453_09.html"))
		{
			qs.setCond(4, true);
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		QuestState prev = player.getQuestState("Q10282_ToTheSeedOfAnnihilation");
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				if ((player.getLevel() >= 84) && (prev != null) && prev.isCompleted())
				{
					htmltext = "clemis_q0453_01.htm";
				}
				else
				{
					htmltext = "clemis_q0453_03.html";
				}
				break;
			}
			case Phase.STARTED:
			{
				switch (qs.getCond())
				{
					case 1:
					{
						htmltext = "clemis_q0453_10.html";
						break;
					}
					case 2:
					{
						htmltext = "clemis_q0453_11.html";
						break;
					}
					case 3:
					{
						htmltext = "clemis_q0453_12.html";
						break;
					}
					case 4:
					{
						htmltext = "clemis_q0453_13.html";
						break;
					}
					case 5:
					{
						
						int roll = getRandom(100);
						int index = REWARD[0].Length - 1;
						if (roll < 36)
						{
							index = roll / 9;
						}
						else if ((roll >= 38) && (roll < 92))
						{
							index = ((roll - 38) / 9) + 4;
						}
						
						giveItems(player, getRandomEntry(REWARD)[index], 1);
						qs.exitQuest(QuestFinishType.DAILY, true);
						htmltext = "clemis_q0453_14.html";
						break;
					}
				}
				break;
			}
			case Phase.COMPLETED:
			{
				if (!qs.isNowAvailable())
				{
					htmltext = "clemis_q0453_02.htm";
				}
				else
				{
					qs.setState(Phase.CREATED);
					if ((player.getLevel() >= 84) && (prev != null) && (prev.getState() == Phase.COMPLETED))
					{
						htmltext = "clemis_q0453_01.htm";
					}
					else
					{
						htmltext = "clemis_q0453_03.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		Party party = player.getParty();
		if (party != null)
		{
			foreach (Player member in party.getMembers())
			{
				increaseKill(member, npc);
			}
		}
		else
		{
			increaseKill(player, npc);
		}
	}
	
	private void increaseKill(Player player, Npc npc)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return;
		}
		
		int npcId = npc.getId();
		if (LocationUtil.checkIfInRange(1500, npc, player, false))
		{
			ExQuestNpcLogList log = new ExQuestNpcLogList(getId());
			if (MONSTER1.Contains(npcId) && qs.isCond(2))
			{
				if (npcId == MONSTER1[4])
				{
					npcId = MONSTER1[0];
				}
				else if (npcId == MONSTER1[5])
				{
					npcId = MONSTER1[1];
				}
				else if (npcId == MONSTER1[6])
				{
					npcId = MONSTER1[2];
				}
				else if (npcId == MONSTER1[7])
				{
					npcId = MONSTER1[3];
				}
				
				int i = qs.getInt(Convert.ToString(npcId));
				if (i < 15)
				{
					qs.set(Convert.ToString(npcId), Convert.ToString(i + 1));
					player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				}
				
				checkProgress(qs, 15, MONSTER1[0], MONSTER1[1], MONSTER1[2], MONSTER1[3]);
				log.addNpc(MONSTER1[0], qs.getInt(Convert.ToString(MONSTER1[0])));
				log.addNpc(MONSTER1[1], qs.getInt(Convert.ToString(MONSTER1[1])));
				log.addNpc(MONSTER1[2], qs.getInt(Convert.ToString(MONSTER1[2])));
				log.addNpc(MONSTER1[3], qs.getInt(Convert.ToString(MONSTER1[3])));
			}
			else if (MONSTER2.Contains(npcId) && qs.isCond(3))
			{
				if (npcId == MONSTER2[3])
				{
					npcId = MONSTER2[0];
				}
				else if (npcId == MONSTER2[4])
				{
					npcId = MONSTER2[1];
				}
				else if (npcId == MONSTER2[5])
				{
					npcId = MONSTER2[2];
				}
				
				int i = qs.getInt(Convert.ToString(npcId));
				if (i < 20)
				{
					qs.set(Convert.ToString(npcId), Convert.ToString(i + 1));
					player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				}
				
				checkProgress(qs, 20, MONSTER2[0], MONSTER2[1], MONSTER2[2]);
				log.addNpc(MONSTER2[0], qs.getInt(Convert.ToString(MONSTER2[0])));
				log.addNpc(MONSTER2[1], qs.getInt(Convert.ToString(MONSTER2[1])));
				log.addNpc(MONSTER2[2], qs.getInt(Convert.ToString(MONSTER2[2])));
			}
			else if (MONSTER3.Contains(npcId) && qs.isCond(4))
			{
				if (npcId == MONSTER3[3])
				{
					npcId = MONSTER3[0];
				}
				else if (npcId == MONSTER3[4])
				{
					npcId = MONSTER3[1];
				}
				else if (npcId == MONSTER3[5])
				{
					npcId = MONSTER3[2];
				}
				
				int i = qs.getInt(Convert.ToString(npcId));
				if (i < 20)
				{
					qs.set(Convert.ToString(npcId), Convert.ToString(i + 1));
					player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				}
				
				checkProgress(qs, 20, MONSTER3[0], MONSTER3[1], MONSTER3[2]);
				log.addNpc(MONSTER3[0], qs.getInt(Convert.ToString(MONSTER3[0])));
				log.addNpc(MONSTER3[1], qs.getInt(Convert.ToString(MONSTER3[1])));
				log.addNpc(MONSTER3[2], qs.getInt(Convert.ToString(MONSTER3[2])));
			}
			
			player.sendPacket(log);
		}
	}
	
	private void checkProgress(QuestState qs, int count, params int[] mobs)
	{
		foreach (int mob in mobs)
		{
			if (qs.getInt(Convert.ToString(mob)) < count)
			{
				return;
			}
		}
		
		qs.setCond(5, true);
	}
}
