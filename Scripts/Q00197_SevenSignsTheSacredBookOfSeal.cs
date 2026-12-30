#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00197_SevenSignsTheSacredBookOfSeal : Quest
{
	
	private const int SHILENS_EVIL_THOUGHTS = 27396;
	private const int ORVEN = 30857;
	private const int WOOD = 32593;
	private const int LEOPARD = 32594;
	private const int LAWRENCE = 32595;
	private const int SOPHIA = 32596;
	
	
	private const int MYSTERIOUS_HAND_WRITTEN_TEXT = 13829;
	private const int SCULPTURE_OF_DOUBT = 14354;
	
	
	private const int MIN_LEVEL = 79;
	private bool isBusy = false;
	
	public Q00197_SevenSignsTheSacredBookOfSeal()
	{
		Id=197;
		addStartNpc(WOOD);
		addTalkId(WOOD, ORVEN, LEOPARD, LAWRENCE, SOPHIA);
		addKillId(SHILENS_EVIL_THOUGHTS);
		registerQuestItems(MYSTERIOUS_HAND_WRITTEN_TEXT, SCULPTURE_OF_DOUBT);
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
			case "priest_wood_q0197_04.htm":
			case "priest_wood_q0197_05.htm":
			{
				htmltext = evt;
				break;
			}
			case "priest_wood_q0197_06.html":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "priest_wood_q0197_08.html":
			{
				if (qs.isCond(6) && hasQuestItems(player, MYSTERIOUS_HAND_WRITTEN_TEXT, SCULPTURE_OF_DOUBT))
				{
					htmltext = evt;
				}
				break;
			}
			case "priest_wood_q0197_09.html":
			{
				if (qs.isCond(6))
				{
					if (player.getLevel() >= MIN_LEVEL)
					{
						addExpAndSp(player, 52518015, 5817677);
						qs.exitQuest(false, true);
						htmltext = evt;
					}
					else
					{
						htmltext = "level_check.html";
					}
				}
				break;
			}
			case "highpriest_orven_q0197_02.html":
			case "highpriest_orven_q0197_03.html":
			{
				if (qs.isCond(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "highpriest_orven_q0197_04.html":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "ciper_officer_leopard_q0197_02.html":
			{
				if (qs.isCond(2))
				{
					htmltext = evt;
				}
				break;
			}
			case "ciper_officer_leopard_q0197_03.html":
			{
				if (qs.isCond(2))
				{
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "great_master_lawrence_q0197_02.html":
			case "great_master_lawrence_q0197_03.html":
			{
				if (qs.isCond(3))
				{
					htmltext = evt;
				}
				break;
			}
			case "great_master_lawrence_q0197_04.html":
			{
				if (qs.isCond(3) && !isBusy)
				{
					isBusy = true;
					npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.S1_THAT_STRANGER_MUST_BE_DEFEATED_HERE_IS_THE_ULTIMATE_HELP).addStringParameter(player.getName()));
					Npc monster = addSpawn(SHILENS_EVIL_THOUGHTS, 152520, -57502, -3408, 0, false, 0, false);
					monster.broadcastPacket(new NpcSay(monster.getObjectId(), ChatType.NPC_GENERAL, monster.getId(), NpcStringId.YOU_ARE_NOT_THE_OWNER_OF_THAT_ITEM));
					monster.setRunning();
					monster.addDamageHate(player, 0, 999);
					monster.attack(player);
					startScriptTimer("despawn", 300000, monster);
					htmltext = evt;
				}
				break;
			}
			case "great_master_lawrence_q0197_07.html":
			case "great_master_lawrence_q0197_08.html":
			case "great_master_lawrence_q0197_09.html":
			{
				if (qs.isCond(4) && hasQuestItems(player, SCULPTURE_OF_DOUBT))
				{
					htmltext = evt;
				}
				break;
			}
			case "great_master_lawrence_q0197_10.html":
			{
				if (qs.isCond(4) && hasQuestItems(player, SCULPTURE_OF_DOUBT))
				{
					qs.setCond(5, true);
					htmltext = evt;
				}
				break;
			}
			case "director_sophia_q0197_02.html":
			case "director_sophia_q0197_03.html":
			{
				if (qs.isCond(5) && hasQuestItems(player, SCULPTURE_OF_DOUBT))
				{
					htmltext = evt;
				}
				break;
			}
			case "director_sophia_q0197_04.html":
			{
				if (qs.isCond(5) && hasQuestItems(player, SCULPTURE_OF_DOUBT))
				{
					giveItems(player, MYSTERIOUS_HAND_WRITTEN_TEXT, 1);
					qs.setCond(6, true);
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if ((npc.getId() == SHILENS_EVIL_THOUGHTS) && "despawn".Equals(evt))
		{
			if (!npc.isDead())
			{
				isBusy = false;
				npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.NEXT_TIME_YOU_WILL_NOT_ESCAPE));
				npc.deleteMe();
			}
		}
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		Player partyMember = getRandomPartyMember(player, 3);
		if (partyMember == null)
		{
			return;
		}
		
		QuestState qs = getQuestState(partyMember, false);
		if (npc.isInsideRadius3D(partyMember, 1500))
		{
			giveItems(player, SCULPTURE_OF_DOUBT, 1);
			player.Sounds.Add("ITEMSOUND_QUEST_FINISH");
			qs.setCond(4);
		}
		
		isBusy = false;
		cancelScriptTimers("despawn");
		npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.S1_YOU_MAY_HAVE_WON_THIS_TIME_BUT_NEXT_TIME_I_WILL_SURELY_CAPTURE_YOU).addStringParameter(partyMember.getName()));
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(player);
				break;
			}
			case Phase.CREATED:
			{
				if (npc.getId() == WOOD)
				{
					qs = player.getQuestState("Q00196_SevenSignsSealOfTheEmperor");
					htmltext = ((player.getLevel() >= MIN_LEVEL) && (qs != null) && qs.isCompleted()) ? "priest_wood_q0197_03.htm" : "priest_wood_q0197_02.html";
				}
				break;
			}
			case Phase.STARTED:
			{
				switch (npc.getId())
				{
					case WOOD:
					{
						if ((qs.getCond() > 0) && (qs.getCond() < 6))
						{
							htmltext = "priest_wood_q0197_10.html";
						}
						else if (qs.isCond(6) && hasQuestItems(player, MYSTERIOUS_HAND_WRITTEN_TEXT, SCULPTURE_OF_DOUBT))
						{
							htmltext = "priest_wood_q0197_07.html";
						}
						break;
					}
					case ORVEN:
					{
						if (qs.isCond(1))
						{
							htmltext = "highpriest_orven_q0197_01.html";
						}
						else if (qs.getCond() >= 2)
						{
							htmltext = "highpriest_orven_q0197_05.html";
						}
						break;
					}
					case LEOPARD:
					{
						if (qs.isCond(2))
						{
							htmltext = "ciper_officer_leopard_q0197_01.html";
						}
						else if (qs.getCond() >= 3)
						{
							htmltext = "ciper_officer_leopard_q0197_04.html";
						}
						break;
					}
					case LAWRENCE:
					{
						if (qs.isCond(3))
						{
							htmltext = isBusy ? "great_master_lawrence_q0197_04a.html" : "great_master_lawrence_q0197_01.html";
						}
						else if (qs.isCond(4))
						{
							if (hasQuestItems(player, SCULPTURE_OF_DOUBT))
							{
								htmltext = "great_master_lawrence_q0197_07.html";
							}
						}
						else if ((qs.getCond() >= 5) && hasQuestItems(player, SCULPTURE_OF_DOUBT))
						{
							htmltext = "great_master_lawrence_q0197_11.html";
						}
						break;
					}
					case SOPHIA:
					{
						if (qs.isCond(5))
						{
							if (hasQuestItems(player, SCULPTURE_OF_DOUBT))
							{
								htmltext = "director_sophia_q0197_01.html";
							}
						}
						else if ((qs.getCond() >= 6) && hasQuestItems(player, SCULPTURE_OF_DOUBT, MYSTERIOUS_HAND_WRITTEN_TEXT))
						{
							htmltext = "director_sophia_q0197_05.html";
						}
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
}
