#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00184_ArtOfPersuasion : Quest
{
	
	private const int MAESTRO_NIKOLA = 30621;
	private const int RESEARCHER_LORAIN = 30673;
	private const int DESTROYED_DEVICE = 32366;
	private const int ALARM_OF_GIANT = 32367;
	
	
	private const int METALLOGRAPH = 10359;
	private const int BROKEN_METAL_PIECES = 10360;
	private const int NIKOLAS_MAP = 10361;
	
	
	private const int LORAINES_CERTIFICATE = 10362;
	
	
	private const int MIN_LEVEL = 40;
	private const int MAX_LEVEL_FOR_EXP_SP = 46;
	
	public Q00184_ArtOfPersuasion()
	{
		Id=184;
		addStartNpc(MAESTRO_NIKOLA);
		addTalkId(MAESTRO_NIKOLA, RESEARCHER_LORAIN, DESTROYED_DEVICE, ALARM_OF_GIANT);
		registerQuestItems(METALLOGRAPH, BROKEN_METAL_PIECES, NIKOLAS_MAP);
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
			case "maestro_nikola_q0184_06.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					qs.setMemoState(1);
					giveItems(player, NIKOLAS_MAP, 1);
					htmltext = evt;
				}
				break;
			}
			case "maestro_nikola_q0184_03.htm":
			{
				htmltext = player.getLevel() >= MIN_LEVEL ? evt : "maestro_nikola_q0184_03a.htm";
				break;
			}
			case "maestro_nikola_q0184_04.htm":
			case "maestro_nikola_q0184_05.htm":
			{
				htmltext = evt;
				break;
			}
			case "researcher_lorain_q0184_02.html":
			{
				if (qs.isMemoState(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "researcher_lorain_q0184_03.html":
			{
				if (qs.isMemoState(1))
				{
					takeItems(player, NIKOLAS_MAP, -1);
					qs.setMemoState(2);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "researcher_lorain_q0184_05.html":
			{
				if (qs.isMemoState(2))
				{
					qs.setMemoState(3);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "researcher_lorain_q0184_08.html":
			{
				if (qs.isMemoState(6))
				{
					htmltext = evt;
				}
				break;
			}
			case "researcher_lorain_q0184_09.html":
			{
				if (qs.isMemoState(6))
				{
					if (hasQuestItems(player, METALLOGRAPH))
					{
						giveItems(player, LORAINES_CERTIFICATE, 1);
						qs.exitQuest(false, true);
						htmltext = evt;
					}
					else
					{
						htmltext = "researcher_lorain_q0184_10.html";
						qs.exitQuest(false, true);
					}
					
					giveAdena(player, 72527, true);
					if (player.getLevel() < MAX_LEVEL_FOR_EXP_SP)
					{
						addExpAndSp(player, 203717, 14032);
					}
				}
				break;
			}
			case "broken_controller_q0184_03.html":
			{
				if (qs.isMemoState(3) && !npc.getVariables().getBoolean("SPAWNED", false))
				{
					npc.getVariables().set("SPAWNED", true);
					npc.getVariables().set("PLAYER_ID", player.getObjectId());
					Npc alarm = addSpawn(ALARM_OF_GIANT, player.getX() + 80, player.getY() + 60, player.getZ(), 16384, false, 0);
					alarm.getVariables().set("player0", player);
					alarm.getVariables().set("npc0", npc);
				}
				break;
			}
			case "broken_controller_q0184_06.html":
			{
				if (qs.isMemoState(4))
				{
					giveItems(player, METALLOGRAPH, 1);
					qs.setMemoState(6);
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "broken_controller_q0184_08.html":
			{
				if (qs.isMemoState(5))
				{
					giveItems(player, BROKEN_METAL_PIECES, 1);
					qs.setMemoState(6);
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
		int memoState = qs.getMemoState();
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			if (npc.getId() == MAESTRO_NIKOLA)
			{
				QuestState q183 = player.getQuestState("Q00183_RelicExploration");
				QuestState q184 = player.getQuestState("Q00184_ArtOfPersuasion");
				QuestState q185 = player.getQuestState("Q00185_NikolasCooperation");
				if ((q183 != null) && q183.isCompleted() && (q184 != null) && (q185 != null))
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "maestro_nikola_q0184_01.htm" : "maestro_nikola_q0184_02.htm";
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case MAESTRO_NIKOLA:
				{
					if (memoState == 1)
					{
						htmltext = "maestro_nikola_q0184_07.html";
					}
					break;
				}
				case RESEARCHER_LORAIN:
				{
					if (memoState == 1)
					{
						htmltext = "researcher_lorain_q0184_01.html";
					}
					else if (memoState == 2)
					{
						htmltext = "researcher_lorain_q0184_04.html";
					}
					else if ((memoState >= 3) && (memoState <= 5))
					{
						htmltext = "researcher_lorain_q0184_06.html";
					}
					else if (memoState == 6)
					{
						htmltext = "researcher_lorain_q0184_07.html";
					}
					break;
				}
				case DESTROYED_DEVICE:
				{
					if (memoState == 3)
					{
						if (!npc.getVariables().getBoolean("SPAWNED", false))
						{
							htmltext = "broken_controller_q0184_01.html";
						}
						else if (npc.getVariables().getInt("PLAYER_ID") == player.getObjectId())
						{
							htmltext = "broken_controller_q0184_03.html";
						}
						else
						{
							htmltext = "broken_controller_q0184_04.html";
						}
					}
					else if (memoState == 4)
					{
						htmltext = "broken_controller_q0184_05.html";
					}
					else if (memoState == 5)
					{
						htmltext = "broken_controller_q0184_07.html";
					}
					break;
				}
			}
		}
		else if (qs.isCompleted() && (npc.getId() == MAESTRO_NIKOLA))
		{
			htmltext = getAlreadyCompletedMsg(player);
		}
		
		return htmltext;
	}
}
