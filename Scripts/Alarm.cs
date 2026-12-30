#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Alarm : NpcScript
{
	
	private const int ALARM = 32367;
	
	
	private const int ART_OF_PERSUASION_ID = 184;
	private const int NIKOLAS_COOPERATION_ID = 185;
	
	
	private Alarm()
	{
		addStartNpc(ALARM);
		addTalkId(ALARM);
		addGreetingId(ALARM);
		addSpawnId(ALARM);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		Player player0 = npc.getVariables().ObjectValue<Player>("player0");
		Npc npc0 = npc.getVariables().ObjectValue<Npc>("npc0");
		switch (evt)
		{
			case "32367-184_04.html":
			case "32367-184_06.html":
			case "32367-184_08.html":
			{
				htmltext = evt;
				break;
			}
			case "2":
			{
				if (player0 == player)
				{
					if (verifyMemoState(player, ART_OF_PERSUASION_ID, 3))
					{
						htmltext = "32367-184_02.html";
					}
					else if (verifyMemoState(player, NIKOLAS_COOPERATION_ID, 3))
					{
						htmltext = "32367-185_02.html";
					}
				}
				break;
			}
			case "3":
			{
				if (verifyMemoState(player, ART_OF_PERSUASION_ID, 3))
				{
					setMemoStateEx(player, ART_OF_PERSUASION_ID, 1, 1);
					htmltext = "32367-184_04.html";
				}
				else if (verifyMemoState(player, NIKOLAS_COOPERATION_ID, 3))
				{
					setMemoStateEx(player, NIKOLAS_COOPERATION_ID, 1, 1);
					htmltext = "32367-185_04.html";
				}
				break;
			}
			case "4":
			{
				if (verifyMemoState(player, ART_OF_PERSUASION_ID, 3))
				{
					setMemoStateEx(player, ART_OF_PERSUASION_ID, 1, getMemoStateEx(player, ART_OF_PERSUASION_ID, 1) + 1);
					htmltext = "32367-184_06.html";
				}
				else if (verifyMemoState(player, NIKOLAS_COOPERATION_ID, 3))
				{
					setMemoStateEx(player, NIKOLAS_COOPERATION_ID, 1, getMemoStateEx(player, NIKOLAS_COOPERATION_ID, 1) + 1);
					htmltext = "32367-185_06.html";
				}
				break;
			}
			case "5":
			{
				if (verifyMemoState(player, ART_OF_PERSUASION_ID, 3))
				{
					setMemoStateEx(player, ART_OF_PERSUASION_ID, 1, getMemoStateEx(player, ART_OF_PERSUASION_ID, 1) + 1);
					htmltext = "32367-184_08.html";
				}
				else if (verifyMemoState(player, NIKOLAS_COOPERATION_ID, 3))
				{
					setMemoStateEx(player, NIKOLAS_COOPERATION_ID, 1, getMemoStateEx(player, NIKOLAS_COOPERATION_ID, 1) + 1);
					htmltext = "32367-185_08.html";
				}
				break;
			}
			case "6":
			{
				if (verifyMemoState(player, ART_OF_PERSUASION_ID, 3))
				{
					if (getMemoStateEx(player, ART_OF_PERSUASION_ID, 1) >= 3)
					{
						if ((npc0 != null) && npc0.getVariables().getBoolean("SPAWNED"))
						{
							npc0.getVariables().set("SPAWNED", false);
						}
						
						setMemoState(player, ART_OF_PERSUASION_ID, 4);
						htmltext = "32367-184_09.html";
						npc.deleteMe();
					}
					else
					{
						setMemoStateEx(player, ART_OF_PERSUASION_ID, 1, 0);
						htmltext = "32367-184_10.html";
					}
				}
				else if (verifyMemoState(player, NIKOLAS_COOPERATION_ID, 3))
				{
					if (getMemoStateEx(player, NIKOLAS_COOPERATION_ID, 1) >= 3)
					{
						if ((npc0 != null) && npc0.getVariables().getBoolean("SPAWNED"))
						{
							npc0.getVariables().set("SPAWNED", false);
						}
						
						setMemoState(player, NIKOLAS_COOPERATION_ID, 4);
						htmltext = "32367-185_09.html";
						npc.deleteMe();
					}
					else
					{
						setMemoStateEx(player, NIKOLAS_COOPERATION_ID, 1, 0);
						htmltext = "32367-185_10.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		Npc variables = npc.getVariables();
		Player player0 = variables.ObjectValue<Player>("player0");
		Npc npc0 = variables.ObjectValue<Npc>("npc0");
		switch (evt)
		{
			case "SELF_DESTRUCT_IN_60":
			{
				startScriptTimer("SELF_DESTRUCT_IN_30", 30000, npc);
				npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.THE_ALARM_WILL_SELF_DESTRUCT_IN_60_SECONDS_ENTER_PASSCODE_TO_OVERRIDE);
				break;
			}
			case "SELF_DESTRUCT_IN_30":
			{
				startScriptTimer("SELF_DESTRUCT_IN_10", 20000, npc);
				npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.THE_ALARM_WILL_SELF_DESTRUCT_IN_30_SECONDS_ENTER_PASSCODE_TO_OVERRIDE);
				break;
			}
			case "SELF_DESTRUCT_IN_10":
			{
				startScriptTimer("RECORDER_CRUSHED", 10000, npc);
				npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.THE_ALARM_WILL_SELF_DESTRUCT_IN_10_SECONDS_ENTER_PASSCODE_TO_OVERRIDE);
				break;
			}
			case "RECORDER_CRUSHED":
			{
				if (npc0 != null)
				{
					Npc deviceVariables = npc0.getVariables();
					if (deviceVariables.getBoolean("SPAWNED"))
					{
						deviceVariables.set("SPAWNED", false);
						if (player0 != null)
						{
							npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.RECORDER_CRUSHED);
							if (verifyMemoState(player0, ART_OF_PERSUASION_ID, -1))
							{
								setMemoState(player0, ART_OF_PERSUASION_ID, 5);
							}
							else if (verifyMemoState(player0, NIKOLAS_COOPERATION_ID, -1))
							{
								setMemoState(player0, NIKOLAS_COOPERATION_ID, 5);
							}
						}
					}
				}
				
				npc.deleteMe();
				break;
			}
			default:
			{
				break;
			}
		}
	}
	
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		string htmltext = getNoQuestMsg(talker);
		if (verifyMemoState(talker, ART_OF_PERSUASION_ID, 3) || verifyMemoState(talker, NIKOLAS_COOPERATION_ID, 3))
		{
			if (npc.getVariables().ObjectValue<Player>("player0") == talker)
			{
				htmltext = "32367-01.html";
			}
			else
			{
				htmltext = "32367-02.html";
			}
		}
		
		return htmltext;
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("SELF_DESTRUCT_IN_60", 60000, npc);
		npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.INTRUDER_ALERT_THE_ALARM_WILL_SELF_DESTRUCT_IN_2_MINUTES);
		Player player = npc.getVariables().ObjectValue<Player>("player0");
		if (player != null)
		{
			player.Sounds.Add("ITEMSOUND_SIREN");
		}
	}
	
	
	private static bool verifyMemoState(Player player, int questId, int memoState)
	{
		QuestState qs = null;
		switch (questId)
		{
			case ART_OF_PERSUASION_ID:
			{
				qs = player.getQuestState("Q00184_ArtOfPersuasion");
				break;
			}
			case NIKOLAS_COOPERATION_ID:
			{
				qs = player.getQuestState("Q00185_NikolasCooperation");
				break;
			}
		}
		
		return (qs != null) && ((memoState < 0) || qs.isMemoState(memoState));
	}
	
	
	private void setMemoState(Player player, int questId, int memoState)
	{
		QuestState qs = null;
		switch (questId)
		{
			case ART_OF_PERSUASION_ID:
			{
				qs = player.getQuestState("Q00184_ArtOfPersuasion");
				break;
			}
			case NIKOLAS_COOPERATION_ID:
			{
				qs = player.getQuestState("Q00185_NikolasCooperation");
				break;
			}
		}
		
		if (qs != null)
		{
			qs.setMemoState(memoState);
		}
	}
	
	
	private static int getMemoStateEx(Player player, int questId, int slot)
	{
		QuestState qs = null;
		switch (questId)
		{
			case ART_OF_PERSUASION_ID:
			{
				qs = player.getQuestState("Q00184_ArtOfPersuasion");
				break;
			}
			case NIKOLAS_COOPERATION_ID:
			{
				qs = player.getQuestState("Q00185_NikolasCooperation");
				break;
			}
		}
		
		return (qs != null) ? qs.getMemoStateEx(slot) : -1;
	}
	
	
	private void setMemoStateEx(Player player, int questId, int slot, int memoStateEx)
	{
		QuestState qs = null;
		switch (questId)
		{
			case ART_OF_PERSUASION_ID:
			{
				qs = player.getQuestState("Q00184_ArtOfPersuasion");
				break;
			}
			case NIKOLAS_COOPERATION_ID:
			{
				qs = player.getQuestState("Q00185_NikolasCooperation");
				break;
			}
		}
		
		if (qs != null)
		{
			qs.setMemoStateEx(slot, memoStateEx);
		}
	}
	
	
	
}
