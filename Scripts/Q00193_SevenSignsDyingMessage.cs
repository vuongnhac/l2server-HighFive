#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00193_SevenSignsDyingMessage : Quest
{
	
	private const int SHILENS_EVIL_THOUGHTS = 27343;
	private const int HOLLINT = 30191;
	private const int SIR_GUSTAV_ATHEBALDT = 30760;
	private const int CAIN = 32569;
	private const int ERIC = 32570;
	
	
	private const int JACOBS_NECKLACE = 13814;
	private const int DEADMANS_HERB = 13816;
	private const int SCULPTURE_OF_DOUBT = 14353;
	
	
	private const int MIN_LEVEL = 79;
	private bool isBusy = false;
	
	
	private static readonly SkillHolder NPC_HEAL = new SkillHolder(4065, 8);
	
	public Q00193_SevenSignsDyingMessage()
	{
		Id=193;
		addStartNpc(HOLLINT);
		addTalkId(HOLLINT, CAIN, ERIC, SIR_GUSTAV_ATHEBALDT);
		addKillId(SHILENS_EVIL_THOUGHTS);
		registerQuestItems(JACOBS_NECKLACE, DEADMANS_HERB, SCULPTURE_OF_DOUBT);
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
			case "hollin_q0193_04.html":
			{
				if (!qs.isCreated())
				{
					break;
				}
				
				qs.startQuest();
				giveItems(player, JACOBS_NECKLACE, 1);
				htmltext = evt;
				break;
			}
			case "priest_kein_q0193_02.html":
			case "priest_kein_q0193_03.html":
			case "priest_kein_q0193_04.html":
			{
				if (qs.isCond(1) && hasQuestItems(player, JACOBS_NECKLACE))
				{
					htmltext = evt;
				}
				break;
			}
			case "priest_kein_q0193_05.html":
			{
				if (qs.isCond(1) && hasQuestItems(player, JACOBS_NECKLACE))
				{
					takeItems(player, JACOBS_NECKLACE, -1);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "showmovie":
			{
				if (qs.isCond(3) && hasQuestItems(player, DEADMANS_HERB))
				{
					takeItems(player, DEADMANS_HERB, -1);
					qs.setCond(4, true);
					playMovie(player, Movie.SSQ_DYING_MASSAGE);
					return "";
				}
				break;
			}
			case "priest_kein_q0193_13.html":
			case "priest_kein_q0193_14.html":
			{
				if (qs.isCond(5) && hasQuestItems(player, SCULPTURE_OF_DOUBT))
				{
					htmltext = evt;
				}
				break;
			}
			case "priest_kein_q0193_15.html":
			{
				if (qs.isCond(5) && hasQuestItems(player, SCULPTURE_OF_DOUBT))
				{
					takeItems(player, SCULPTURE_OF_DOUBT, -1);
					qs.setCond(6, true);
					htmltext = evt;
				}
				break;
			}
			case "herbalist_eric_q0193_02.html":
			{
				if (qs.isCond(2))
				{
					giveItems(player, DEADMANS_HERB, 1);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "fight":
			{
				htmltext = "priest_kein_q0193_09a.html";
				if (qs.isCond(4))
				{
					isBusy = true;
					NpcSay ns = new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.S1_THAT_STRANGER_MUST_BE_DEFEATED_HERE_IS_THE_ULTIMATE_HELP);
					ns.addStringParameter(player.getName());
					npc.broadcastPacket(ns);
					startScriptTimer("heal", 30000 - getRandom(20000), npc, player);
					Npc monster = addSpawn(SHILENS_EVIL_THOUGHTS, 82425, 47232, -3216, 0, false, 0, false);
					monster.broadcastPacket(new NpcSay(monster.getObjectId(), ChatType.NPC_GENERAL, monster.getId(), NpcStringId.YOU_ARE_NOT_THE_OWNER_OF_THAT_ITEM));
					monster.setRunning();
					monster.addDamageHate(player, 0, 999);
					monster.attack(player);
					startScriptTimer("despawn", 300000, monster);
				}
				break;
			}
			case "reward":
			{
				if (qs.isCond(6))
				{
					if (player.getLevel() >= MIN_LEVEL)
					{
						addExpAndSp(player, 52518015, 5817677);
						qs.exitQuest(false, true);
						htmltext = "sir_gustaf_athebaldt_q0193_02.html";
					}
					else
					{
						htmltext = "level_check.html";
					}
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
			case "despawn":
			{
				if (npc.getId() == SHILENS_EVIL_THOUGHTS)
				{
					if (!npc.isDead())
					{
						isBusy = false;
						npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.NEXT_TIME_YOU_WILL_NOT_ESCAPE));
						npc.deleteMe();
						cancelScriptTimers("heal");
					}
				}
				break;
			}
			case "heal":
			{
				if (getQuestState(player, false) == null)
				{
					break;
				}
				
				if (!npc.isInsideRadius3D(player, 600))
				{
					NpcSay ns = new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.LOOK_HERE_S1_DON_T_FALL_TOO_FAR_BEHIND);
					ns.addStringParameter(player.getName());
					npc.broadcastPacket(ns);
				}
				else if (!player.isDead())
				{
					npc.setTarget(player);
					npc.doCast(NPC_HEAL.getSkill());
				}
				
				startScriptTimer("heal", 30000 - getRandom(20000), npc, player);
				break;
			}
		}
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		Player partyMember = getRandomPartyMember(player, 4);
		if (partyMember == null)
		{
			return;
		}
		
		if (npc.isInsideRadius3D(partyMember, 1500))
		{
			giveItems(partyMember, SCULPTURE_OF_DOUBT, 1);
			partyMember.Sounds.Add("ITEMSOUND_QUEST_FINISH");
			getQuestState(partyMember, false).setCond(5);
		}
		
		isBusy = false;
		cancelScriptTimers("despawn");
		cancelScriptTimers("heal");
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
				if (npc.getId() == HOLLINT)
				{
					qs = player.getQuestState("Q00192_SevenSignsSeriesOfDoubt");
					htmltext = ((player.getLevel() >= MIN_LEVEL) && (qs != null) && qs.isCompleted()) ? "hollin_q0193_01.htm" : "hollin_q0193_03.html";
				}
				break;
			}
			case Phase.STARTED:
			{
				switch (npc.getId())
				{
					case HOLLINT:
					{
						if (qs.isCond(1) && hasQuestItems(player, JACOBS_NECKLACE))
						{
							htmltext = "hollin_q0193_05.html";
						}
						break;
					}
					case CAIN:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								if (hasQuestItems(player, JACOBS_NECKLACE))
								{
									htmltext = "priest_kein_q0193_01.html";
								}
								break;
							}
							case 2:
							{
								htmltext = "priest_kein_q0193_06.html";
								break;
							}
							case 3:
							{
								if (hasQuestItems(player, DEADMANS_HERB))
								{
									htmltext = "priest_kein_q0193_07.html";
								}
								break;
							}
							case 4:
							{
								htmltext = isBusy ? "priest_kein_q0193_09b.html" : "priest_kein_q0193_09.html";
								break;
							}
							case 5:
							{
								if (hasQuestItems(player, SCULPTURE_OF_DOUBT))
								{
									htmltext = "priest_kein_q0193_12.html";
								}
								break;
							}
						}
						break;
					}
					case ERIC:
					{
						switch (qs.getCond())
						{
							case 2:
							{
								htmltext = "herbalist_eric_q0193_01.html";
								break;
							}
							case 3:
							{
								htmltext = "herbalist_eric_q0193_03.html";
								break;
							}
						}
						break;
					}
					case SIR_GUSTAV_ATHEBALDT:
					{
						if (qs.isCond(6))
						{
							htmltext = "sir_gustaf_athebaldt_q0193_01.html";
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
