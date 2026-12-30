#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00454_CompletelyLost : Quest
{
	
	private const int INJURED_SOLDIER = 32738;
	private const int ERMIAN = 32736;
	
	
	private const int MIN_LEVEL = 84;
	private static readonly Location MOVE_TO = new Location(-180219, 186341, -10600);
	
	public Q00454_CompletelyLost()
	{
		Id=454;
		addStartNpc(INJURED_SOLDIER);
		addTalkId(INJURED_SOLDIER, ERMIAN);
		addAttackId(INJURED_SOLDIER);
		
		addCreatureSeeId(INJURED_SOLDIER);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		
		if (player == null)
		{
			return null;
		}
		
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "wunded_gracia_soldier_q0454_04.htm":
			{
				if (player.getLevel() >= MIN_LEVEL)
				{
					if (npc.getVariables().getInt("quest_escort", 0) == 0)
					{
						npc.getVariables().set("leader", player);
						npc.getVariables().set("quest_escort", 1);
						if (player.isInParty())
						{
							npc.getVariables().set("partyId", player.getParty().getLeaderObjectId());
						}
						
						qs.setMemoState(1);
						qs.startQuest();
						htmltext = evt;
					}
					else
					{
						Player leader = npc.Vars.GetValueOrDefault("leader") as Player;
						if (leader.isInParty() && leader.getParty().containsPlayer(player))
						{
							qs.startQuest();
							qs.setMemoState(1);
							htmltext = getHtm(player, "wunded_gracia_soldier_q0454_04a.htm");
							htmltext = htmltext.Replace("%leader%", leader.getName());
						}
						else
						{
							htmltext = getHtm(player, "wunded_gracia_soldier_q0454_01b.htm");
							htmltext = htmltext.Replace("%leader%", leader.getName());
						}
					}
				}
				break;
			}
			case "agree1":
			{
				if (qs.isMemoState(1))
				{
					Player leader = npc.Vars.GetValueOrDefault("leader") as Player;
					if (leader != null)
					{
						if (leader.isInParty())
						{
							qs.setMemoState(2);
							onEventReceived("SCE_A_SEED_ESCORT_QUEST_START", npc, npc, null);
							htmltext = "wunded_gracia_soldier_q0454_06.html";
						}
						else
						{
							htmltext = "wunded_gracia_soldier_q0454_05a.html";
						}
					}
				}
				break;
			}
			case "agree2":
			{
				if (qs.isMemoState(1))
				{
					qs.setMemoState(2);
					htmltext = "wunded_gracia_soldier_q0454_06.html";
					onEventReceived("SCE_A_SEED_ESCORT_QUEST_START", npc, npc, null);
					Player leader = npc.Vars.GetValueOrDefault("leader") as Player;
					if ((leader != null) && leader.isInParty())
					{
						foreach (Player member in leader.getParty().getMembers())
						{
							if (member != null)
							{
								QuestState qsMember = getQuestState(member, false);
								if ((qsMember != null) && qsMember.isMemoState(1) 
									&& (npc.getVariables().getInt("partyId", 0) == leader.getParty().getLeaderObjectId()))
								{
									qsMember.setMemoState(2);
								}
							}
						}
					}
				}
				break;
			}
			case "wunded_gracia_soldier_q0454_07.html":
			{
				if (qs.isMemoState(1))
				{
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "SAY_TIMER1":
			{
				broadcastNpcSay(npc, NpcStringId.GASP);
				break;
			}
			case "SAY_TIMER2":
			{
				broadcastNpcSay(npc, NpcStringId.SOB_TO_SEE_ERMIAN_AGAIN_CAN_I_GO_TO_MY_FAMILY_NOW);
				startScriptTimer("EXPIRED_TIMER", 2000, npc);
				break;
			}
			case "CHECK_TIMER":
			{
				Player leader = npc.Vars.GetValueOrDefault("leader") as Player;
				if (leader != null)
				{
					double dist = leader.calculateDistance2D(npc);
					if (dist > 1000)
					{
						if (((dist > 5000) && (dist < 6900)) || ((dist > 31000) && (dist < 32000)))
						{
							npc.teleToLocation(leader.Position);
						}
						else if (npc.getVariables().getInt("whisper", 0) == 0)
						{
							whisper(npc, leader, NpcStringId.WHERE_ARE_YOU_I_CAN_T_SEE_ANYTHING);
							npc.getVariables().set("whisper", 1);
						}
						else if (npc.getVariables().getInt("whisper", 0) == 1)
						{
							whisper(npc, leader, NpcStringId.WHERE_ARE_YOU_REALLY_I_CAN_T_FOLLOW_YOU_LIKE_THIS);
							npc.getVariables().set("whisper", 2);
						}
						else if (npc.getVariables().getInt("whisper", 0) == 2)
						{
							whisper(npc, leader, NpcStringId.I_M_SORRY_THIS_IS_IT_FOR_ME);
							onEventReceived("SCE_A_SEED_ESCORT_QUEST_FAILURE", npc, npc, null);
						}
					}
				}
				
				startScriptTimer("CHECK_TIMER", 2000, npc);
				break;
			}
			case "TIME_LIMIT1":
			{
				Player leader = npc.Vars.GetValueOrDefault("leader") as Player;
				if (leader != null)
				{
					startScriptTimer("TIME_LIMIT2", 150000, npc);
					whisper(npc, leader, NpcStringId.IS_IT_STILL_LONG_OFF);
				}
				break;
			}
			case "TIME_LIMIT2":
			{
				Player leader = npc.Vars.GetValueOrDefault("leader") as Player;
				if (leader != null)
				{
					startScriptTimer("TIME_LIMIT3", 150000, npc);
					whisper(npc, leader, NpcStringId.IS_ERMIAN_WELL_EVEN_I_CAN_T_BELIEVE_THAT_I_SURVIVED_IN_A_PLACE_LIKE_THIS);
				}
				break;
			}
			case "TIME_LIMIT3":
			{
				Player leader = npc.Vars.GetValueOrDefault("leader") as Player;
				if (leader != null)
				{
					startScriptTimer("TIME_LIMIT4", 150000, npc);
					whisper(npc, leader, NpcStringId.I_DON_T_KNOW_HOW_LONG_IT_S_BEEN_SINCE_I_PARTED_COMPANY_WITH_YOU_TIME_DOESN_T_SEEM_TO_MOVE_IT_JUST_FEELS_TOO_LONG);
				}
				break;
			}
			case "TIME_LIMIT4":
			{
				Player leader = npc.Vars.GetValueOrDefault("leader") as Player;
				if (leader != null)
				{
					startScriptTimer("TIME_LIMIT5", 150000, npc);
					whisper(npc, leader, NpcStringId.SORRY_TO_SAY_THIS_BUT_THE_PLACE_YOU_STRUCK_ME_BEFORE_NOW_HURTS_GREATLY);
				}
				break;
			}
			case "TIME_LIMIT5":
			{
				Player leader = npc.Vars.GetValueOrDefault("leader") as Player;
				if (leader != null)
				{
					whisper(npc, leader, NpcStringId.UGH_I_M_SORRY_IT_LOOKS_LIKE_THIS_IS_IT_FOR_ME_I_WANTED_TO_LIVE_AND_SEE_MY_FAMILY);
				}
				
				onEventReceived("SCE_A_SEED_ESCORT_QUEST_FAILURE", npc, npc, null);
				startScriptTimer("EXPIRED_TIMER", 2000, npc);
				break;
			}
			case "EXPIRED_TIMER":
			{
				npc.deleteMe();
				break;
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.COMPLETED:
			{
				if (!qs.isNowAvailable())
				{
					htmltext = "wunded_gracia_soldier_q0454_02.htm";
					break;
				}
				
				qs.setState(Phase.CREATED); goto case Phase.CREATED;
				
			}
			case Phase.CREATED:
			{
				if (player.getLevel() >= MIN_LEVEL)
				{
					int quest_escort = npc.getVariables().getInt("quest_escort", 0);
					if (quest_escort == 0)
					{
						htmltext = "wunded_gracia_soldier_q0454_01.htm";
					}
					else if (quest_escort == 99)
					{
						htmltext = "wunded_gracia_soldier_q0454_01c.htm";
					}
					else
					{
						Player leader = npc.Vars.GetValueOrDefault("leader") as Player;
						if (leader.isInParty() && leader.getParty().containsPlayer(player))
						{
							htmltext = getHtm(player, "wunded_gracia_soldier_q0454_01a.htm");
							htmltext = htmltext.Replace("%leader%", leader.getName());
							htmltext = htmltext.Replace("%name%", player.getName());
						}
						else
						{
							htmltext = getHtm(player, "wunded_gracia_soldier_q0454_01b.htm");
							htmltext = htmltext.Replace("%leader%", leader.getName());
						}
					}
				}
				else
				{
					htmltext = "wunded_gracia_soldier_q0454_03.htm";
				}
				break;
			}
			case Phase.STARTED:
			{
				switch (npc.getId())
				{
					case INJURED_SOLDIER:
					{
						if (qs.isMemoState(1))
						{
							htmltext = "wunded_gracia_soldier_q0454_05.html";
						}
						else if (qs.isMemoState(2))
						{
							htmltext = "wunded_gracia_soldier_q0454_08.html";
						}
						break;
					}
					case ERMIAN:
					{
						switch (qs.getMemoState())
						{
							case 1:
							case 2:
							{
								htmltext = "ermian_q0454_01.html";
								break;
							}
							case 3:
							{
								qs.exitQuest(QuestFinishType.DAILY, true);
								htmltext = "ermian_q0454_02.html";
								break;
							}
							case 4:
							{
								int group = getRandom(3);
								int chance = getRandom(100);
								if (group == 0)
								{
									if (getRandomBoolean())
									{
										if (chance < 11)
										{
											giveItems(player, 15792, 1); 
										}
										else if ((chance <= 11) && (chance < 22))
										{
											giveItems(player, 15798, 1); 
										}
										else if ((chance <= 22) && (chance < 33))
										{
											giveItems(player, 15795, 1); 
										}
										else if ((chance <= 33) && (chance < 44))
										{
											giveItems(player, 15801, 1); 
										}
										else if ((chance <= 44) && (chance < 55))
										{
											giveItems(player, 15808, 1); 
										}
										else if ((chance <= 55) && (chance < 66))
										{
											giveItems(player, 15804, 1); 
										}
										else if ((chance <= 66) && (chance < 77))
										{
											giveItems(player, 15809, 1); 
										}
										else if ((chance <= 77) && (chance < 88))
										{
											giveItems(player, 15810, 1); 
										}
										else
										{
											giveItems(player, 15811, 1); 
										}
									}
									else
									{
										if (chance < 11)
										{
											giveItems(player, 15660, 3); 
										}
										else if ((chance <= 11) && (chance < 22))
										{
											giveItems(player, 15666, 3); 
										}
										else if ((chance <= 22) && (chance < 33))
										{
											giveItems(player, 15663, 3); 
										}
										else if ((chance <= 33) && (chance < 44))
										{
											giveItems(player, 15667, 3); 
										}
										else if ((chance <= 44) && (chance < 55))
										{
											giveItems(player, 15669, 3); 
										}
										else if ((chance <= 55) && (chance < 66))
										{
											giveItems(player, 15668, 3); 
										}
										else if ((chance <= 66) && (chance < 77))
										{
											giveItems(player, 15769, 3); 
										}
										else if ((chance <= 77) && (chance < 88))
										{
											giveItems(player, 15770, 3); 
										}
										else
										{
											giveItems(player, 15771, 3); 
										}
									}
								}
								else if (group == 1)
								{
									if (getRandomBoolean())
									{
										if (chance < 12)
										{
											giveItems(player, 15805, 1); 
										}
										else if ((chance <= 12) && (chance < 24))
										{
											giveItems(player, 15796, 1); 
										}
										else if ((chance <= 24) && (chance < 36))
										{
											giveItems(player, 15793, 1); 
										}
										else if ((chance <= 36) && (chance < 48))
										{
											giveItems(player, 15799, 1); 
										}
										else if ((chance <= 48) && (chance < 60))
										{
											giveItems(player, 15802, 1); 
										}
										else if ((chance <= 60) && (chance < 72))
										{
											giveItems(player, 15809, 1); 
										}
										else if ((chance <= 72) && (chance < 84))
										{
											giveItems(player, 15810, 1); 
										}
										else
										{
											giveItems(player, 15811, 1); 
										}
									}
									else
									{
										if (chance < 12)
										{
											giveItems(player, 15672, 3); 
										}
										else if ((chance <= 12) && (chance < 24))
										{
											giveItems(player, 15664, 3); 
										}
										else if ((chance <= 24) && (chance < 36))
										{
											giveItems(player, 15661, 3); 
										}
										else if ((chance <= 36) && (chance < 48))
										{
											giveItems(player, 15670, 3); 
										}
										else if ((chance <= 48) && (chance < 60))
										{
											giveItems(player, 15671, 3); 
										}
										else if ((chance <= 60) && (chance < 72))
										{
											giveItems(player, 15769, 3); 
										}
										else if ((chance <= 72) && (chance < 84))
										{
											giveItems(player, 15770, 3); 
										}
										else
										{
											giveItems(player, 15771, 3); 
										}
									}
								}
								else if (getRandomBoolean())
								{
									if (chance < 11)
									{
										giveItems(player, 15800, 1);
									}
									else if ((chance <= 11) && (chance < 22)) 
									{
										giveItems(player, 15803, 1); 
									}
									else if ((chance <= 22) && (chance < 33))
									{
										giveItems(player, 15806, 1); 
									}
									else if ((chance <= 33) && (chance < 44))
									{
										giveItems(player, 15807, 1); 
									}
									else if ((chance <= 44) && (chance < 55))
									{
										giveItems(player, 15797, 1); 
									}
									else if ((chance <= 55) && (chance < 66))
									{
										giveItems(player, 15794, 1); 
									}
									else if ((chance <= 66) && (chance < 77))
									{
										giveItems(player, 15809, 1); 
									}
									else if ((chance <= 77) && (chance < 88))
									{
										giveItems(player, 15810, 1); 
									}
									else
									{
										giveItems(player, 15811, 1); 
									}
								}
								else
								{
									if (chance < 11)
									{
										giveItems(player, 15673, 3); 
									}
									else if ((chance <= 11) && (chance < 22))
									{
										giveItems(player, 15674, 3); 
									}
									else if ((chance <= 22) && (chance < 33))
									{
										giveItems(player, 15675, 3); 
									}
									else if ((chance <= 33) && (chance < 44))
									{
										giveItems(player, 15691, 3); 
									}
									else if ((chance <= 44) && (chance < 55))
									{
										giveItems(player, 15665, 3); 
									}
									else if ((chance <= 55) && (chance < 66))
									{
										giveItems(player, 15662, 3); 
									}
									else if ((chance <= 66) && (chance < 77))
									{
										giveItems(player, 15769, 3); 
									}
									else if ((chance <= 77) && (chance < 88))
									{
										giveItems(player, 15770, 3); 
									}
									else
									{
										giveItems(player, 15771, 3); 
									}
								}
								
								qs.exitQuest(QuestFinishType.DAILY, true);
								htmltext = "ermian_q0454_03.html";
								break;
							}
						}
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
        {
            npc.setScriptValue(1);
            npc.setIntentionActive();
            startScriptTimer("SAY_TIMER1", 2000, npc);
        }
        private void broadcastNpcSay(Npc npc, NpcStringId stringId)
	{
		npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, stringId));
	}
	
	
	private void whisper(Npc npc, Player player, NpcStringId stringId)
	{
		player.sendPacket(new NpcSay(npc.getObjectId(), ChatType.WHISPER, npc.getId(), stringId));
	}
	
	private string onEventReceived(string eventName, Npc sender, Npc receiver, object reference)
	{
		switch (eventName)
		{
			case "SCE_A_SEED_ESCORT_QUEST_START":
			{
				Player leader = receiver.Vars.GetValueOrDefault("leader") as Player;
				if (leader != null)
				{
					receiver.setTarget(leader);
					receiver.Arrival=onMoveFinished;receiver.setIntentionFollow(leader);
				}
				
				startScriptTimer("CHECK_TIMER", 1000, receiver);
				startScriptTimer("TIME_LIMIT1", 60000, receiver);
				receiver.setScriptValue(2);
				receiver.getVariables().set("quest_escort", 99);
				break;
			}
			case "SCE_A_SEED_ESCORT_QUEST_SUCCESS":
			{
				Player leader = receiver.Vars.GetValueOrDefault("leader") as Player;
				if (leader != null)
				{
					if (leader.isInParty())
					{
						foreach (Player member in leader.getParty().getMembers())
						{
							if (member != null)
							{
								QuestState qs = getQuestState(member, false);
								if ((qs != null) && qs.isMemoState(2))
								{
									qs.setMemoState(4);
								}
							}
						}
					}
					else
					{
						QuestState qs = getQuestState(leader, false);
						if ((qs != null) && qs.isMemoState(2))
						{
							qs.setMemoState(4);
						}
					}
				}
				
				
				cancelScriptTimer("CHECK_TIMER", receiver);
				cancelScriptTimer("TIME_LIMIT1", receiver);
				cancelScriptTimer("TIME_LIMIT2", receiver);
				cancelScriptTimer("TIME_LIMIT3", receiver);
				cancelScriptTimer("TIME_LIMIT4", receiver);
				cancelScriptTimer("TIME_LIMIT5", receiver);
				break;
			}
			case "SCE_A_SEED_ESCORT_QUEST_FAILURE":
			{
				Player leader = receiver.Vars.GetValueOrDefault("leader") as Player;
				if (leader != null)
				{
					if (leader.isInParty())
					{
						foreach (Player member in leader.getParty().getMembers())
						{
							if (member != null)
							{
								QuestState qs = getQuestState(member, false);
								if ((qs != null) && qs.isMemoState(2))
								{
									qs.setMemoState(3);
								}
							}
						}
					}
					else
					{
						QuestState qs = getQuestState(leader, false);
						if ((qs != null) && qs.isMemoState(2))
						{
							qs.setMemoState(3);
						}
					}
				}
				
				receiver.deleteMe();
				
				
				cancelScriptTimer("CHECK_TIMER", receiver);
				cancelScriptTimer("TIME_LIMIT1", receiver);
				cancelScriptTimer("TIME_LIMIT2", receiver);
				cancelScriptTimer("TIME_LIMIT3", receiver);
				cancelScriptTimer("TIME_LIMIT4", receiver);
				cancelScriptTimer("TIME_LIMIT5", receiver);
				break;
			}
		}
		
		return null;
	}
	
	public void onMoveFinished(Npc npc)
        {
            if (!npc.isScriptValue(2)) return;
            Npc ermian = npc.Nearby(300,false).FirstOrDefault(n=>n.Id==ERMIAN);
            if(ermian==null)return;
            npc.setScriptValue(3);
            npc.stopFollow();
            npc.setIntentionMoveTo(MOVE_TO);
            onEventReceived("SCE_A_SEED_ESCORT_QUEST_SUCCESS",npc,npc,null);
            npc.FaceUnit(ermian);
            startScriptTimer("SAY_TIMER2",2000,npc);
        }
        public override void onCreatureSee(Npc npc, Player creature)
	{
		if (true && npc.isScriptValue(0))
		{
			addAttackDesire(npc, creature, 10);
		}
	}
}
