#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00194_SevenSignsMammonsContract : Quest
{
	
	private const int SIR_GUSTAV_ATHEBALDT = 30760;
	private const int CLAUDIA_ATHEBALDT = 31001;
	private const int COLIN = 32571;
	private const int FROG = 32572;
	private const int TESS = 32573;
	private const int KUTA = 32574;
	
	
	private const int ATHEBALDTS_INTRODUCTION = 13818;
	private const int NATIVES_GLOVE = 13819;
	private const int FROG_KINGS_BEAD = 13820;
	private const int GRANDA_TESS_CANDY_POUCH = 13821;
	
	
	private const int MIN_LEVEL = 79;
	
	
	private static readonly SkillHolder TRANSFORMATION_FROG = new SkillHolder(6201, 1);
	private static readonly SkillHolder TRANSFORMATION_KID = new SkillHolder(6202, 1);
	private static readonly SkillHolder TRANSFORMATION_NATIVE = new SkillHolder(6203, 1);
	
	public Q00194_SevenSignsMammonsContract()
	{
		Id=194;
		addStartNpc(SIR_GUSTAV_ATHEBALDT);
		addTalkId(SIR_GUSTAV_ATHEBALDT, COLIN, FROG, TESS, KUTA, CLAUDIA_ATHEBALDT);
		registerQuestItems(ATHEBALDTS_INTRODUCTION, NATIVES_GLOVE, FROG_KINGS_BEAD, GRANDA_TESS_CANDY_POUCH);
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
			case "sir_gustaf_athebaldt_q0194_05.html":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "sir_gustaf_athebaldt_q0194_06.html":
			{
				if (qs.isCond(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "sir_gustaf_athebaldt_q0194_07.html":
			{
				if (qs.isCond(1))
				{
					htmltext = evt;
					player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
				}
				break;
			}
			case "showmovie":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2, true);
					playMovie(player, Movie.SSQ_CONTRACT_OF_MAMMON);
					return "";
				}
				break;
			}
			case "sir_gustaf_athebaldt_q0194_12.html":
			{
				if (qs.isCond(2))
				{
					giveItems(player, ATHEBALDTS_INTRODUCTION, 1);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "secret_agent_colin_q0194_03.html":
			case "secret_agent_colin_q0194_04.html":
			{
				if (qs.isCond(3) && hasQuestItems(player, ATHEBALDTS_INTRODUCTION))
				{
					htmltext = evt;
				}
				break;
			}
			case "secret_agent_colin_q0194_04a.html":
			{
				if (qs.isCond(3) && hasQuestItems(player, ATHEBALDTS_INTRODUCTION))
				{
					takeItems(player, ATHEBALDTS_INTRODUCTION, -1);
					npc.setTarget(player);
					npc.doCast(TRANSFORMATION_FROG.getSkill());
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "secret_agent_colin_q0194_05a.html":
			{
				if (qs.isCond(4) && (player.getTransformationId() != 111) && !hasQuestItems(player, FROG_KINGS_BEAD))
				{
					npc.setTarget(player);
					npc.doCast(TRANSFORMATION_FROG.getSkill());
					htmltext = evt;
				}
				break;
			}
			case "secret_agent_colin_q0194_05c.html":
			{
				if (qs.isCond(4) && (player.getTransformationId() == 111) && !hasQuestItems(player, FROG_KINGS_BEAD))
				{
					player.stopAllEffects();
					htmltext = evt;
				}
				break;
			}
			case "secret_agent_colin_q0194_05e.html":
			{
				if (qs.isCond(5) && hasQuestItems(player, FROG_KINGS_BEAD))
				{
					takeItems(player, FROG_KINGS_BEAD, -1);
					qs.setCond(6, true);
					htmltext = evt;
					if (player.getTransformationId() == 111)
					{
						player.stopAllEffects();
					}
				}
				break;
			}
			case "secret_agent_colin_q0194_07.html":
			{
				if (qs.isCond(6))
				{
					npc.setTarget(player);
					npc.doCast(TRANSFORMATION_KID.getSkill());
					qs.setCond(7, true);
					htmltext = evt;
				}
				break;
			}
			case "secret_agent_colin_q0194_08a.html":
			{
				if (qs.isCond(7) && (player.getTransformationId() != 112) && !hasQuestItems(player, GRANDA_TESS_CANDY_POUCH))
				{
					npc.setTarget(player);
					npc.doCast(TRANSFORMATION_KID.getSkill());
					htmltext = evt;
				}
				break;
			}
			case "secret_agent_colin_q0194_08c.html":
			{
				if (qs.isCond(7) && (player.getTransformationId() == 112) && !hasQuestItems(player, GRANDA_TESS_CANDY_POUCH))
				{
					player.stopAllEffects();
					htmltext = evt;
				}
				break;
			}
			case "secret_agent_colin_q0194_08e.html":
			{
				if (qs.isCond(8) && hasQuestItems(player, GRANDA_TESS_CANDY_POUCH))
				{
					takeItems(player, GRANDA_TESS_CANDY_POUCH, -1);
					qs.setCond(9, true);
					htmltext = evt;
					if (player.getTransformationId() == 112)
					{
						player.stopAllEffects();
					}
				}
				break;
			}
			case "secret_agent_colin_q0194_10.html":
			{
				if (qs.isCond(9))
				{
					npc.setTarget(player);
					npc.doCast(TRANSFORMATION_NATIVE.getSkill());
					qs.setCond(10, true);
					htmltext = evt;
				}
				break;
			}
			case "secret_agent_colin_q0194_11a.html":
			{
				if (qs.isCond(10) && (player.getTransformationId() != 124) && !hasQuestItems(player, NATIVES_GLOVE))
				{
					npc.setTarget(player);
					npc.doCast(TRANSFORMATION_NATIVE.getSkill());
					htmltext = evt;
				}
				break;
			}
			case "secret_agent_colin_q0194_11c.html":
			{
				if (qs.isCond(10) && (player.getTransformationId() == 124) && !hasQuestItems(player, NATIVES_GLOVE))
				{
					player.stopAllEffects();
					htmltext = evt;
				}
				break;
			}
			case "secret_agent_colin_q0194_11e.html":
			{
				if (qs.isCond(11) && hasQuestItems(player, NATIVES_GLOVE))
				{
					takeItems(player, NATIVES_GLOVE, -1);
					qs.setCond(12, true);
					htmltext = evt;
					if (player.getTransformationId() == 124)
					{
						player.stopAllEffects();
					}
				}
				break;
			}
			case "king_frog_q0194_02.html":
			case "king_frog_q0194_03.html":
			{
				if (qs.isCond(4))
				{
					htmltext = evt;
				}
				break;
			}
			case "king_frog_q0194_04.html":
			{
				if (qs.isCond(4))
				{
					giveItems(player, FROG_KINGS_BEAD, 1);
					qs.setCond(5, true);
					htmltext = evt;
				}
				break;
			}
			case "grandmother_tess_q0194_02.html":
			{
				if (qs.isCond(7))
				{
					htmltext = evt;
				}
				break;
			}
			case "grandmother_tess_q0194_03.html":
			{
				if (qs.isCond(7))
				{
					giveItems(player, GRANDA_TESS_CANDY_POUCH, 1);
					qs.setCond(8, true);
					htmltext = evt;
				}
				break;
			}
			case "native_kuda_q0194_02.html":
			case "native_kuda_q0194_03.html":
			{
				if (qs.isCond(10))
				{
					htmltext = evt;
				}
				break;
			}
			case "native_kuda_q0194_04.html":
			{
				if (qs.isCond(10))
				{
					giveItems(player, NATIVES_GLOVE, 1);
					qs.setCond(11, true);
					htmltext = evt;
				}
				break;
			}
			case "claudia_a_q0194_10.html":
			{
				if (qs.isCond(12))
				{
					htmltext = evt;
				}
				break;
			}
			case "claudia_a_q0194_11.html":
			{
				if (qs.isCond(12))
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
		}
		
		return htmltext;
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
				if (npc.getId() == SIR_GUSTAV_ATHEBALDT)
				{
					qs = player.getQuestState("Q00193_SevenSignsDyingMessage");
					htmltext = ((player.getLevel() >= MIN_LEVEL) && (qs != null) && qs.isCompleted()) ? "sir_gustaf_athebaldt_q0194_01.htm" : "sir_gustaf_athebaldt_q0194_03.html";
				}
				break;
			}
			case Phase.STARTED:
			{
				switch (npc.getId())
				{
					case SIR_GUSTAV_ATHEBALDT:
					{
						if (qs.isCond(1))
						{
							htmltext = "sir_gustaf_athebaldt_q0194_05.html";
						}
						else if (qs.isCond(2))
						{
							htmltext = "sir_gustaf_athebaldt_q0194_11.html";
						}
						else if (qs.isCond(3) && hasQuestItems(player, ATHEBALDTS_INTRODUCTION))
						{
							htmltext = "sir_gustaf_athebaldt_q0194_13.html";
						}
						break;
					}
					case COLIN:
					{
						switch (qs.getCond())
						{
							case 1:
							case 2:
							{
								htmltext = "secret_agent_colin_q0194_01.html";
								break;
							}
							case 3:
							{
								if (hasQuestItems(player, ATHEBALDTS_INTRODUCTION))
								{
									htmltext = "secret_agent_colin_q0194_02.html";
								}
								break;
							}
							case 4:
							{
								if (!hasQuestItems(player, FROG_KINGS_BEAD))
								{
									htmltext = (player.getTransformationId() != 111) ? "secret_agent_colin_q0194_05.html" : "secret_agent_colin_q0194_05b.html";
								}
								break;
							}
							case 5:
							{
								if (hasQuestItems(player, FROG_KINGS_BEAD))
								{
									htmltext = "secret_agent_colin_q0194_05d.html";
								}
								break;
							}
							case 6:
							{
								htmltext = "secret_agent_colin_q0194_06.html";
								break;
							}
							case 7:
							{
								if (!hasQuestItems(player, GRANDA_TESS_CANDY_POUCH))
								{
									htmltext = (player.getTransformationId() != 112) ? "secret_agent_colin_q0194_08.html" : "secret_agent_colin_q0194_08b.html";
								}
								break;
							}
							case 8:
							{
								if (hasQuestItems(player, GRANDA_TESS_CANDY_POUCH))
								{
									htmltext = "secret_agent_colin_q0194_08d.html";
								}
								break;
							}
							case 9:
							{
								htmltext = "secret_agent_colin_q0194_09.html";
								break;
							}
							case 10:
							{
								if (!hasQuestItems(player, NATIVES_GLOVE))
								{
									htmltext = (player.getTransformationId() != 124) ? "secret_agent_colin_q0194_11.html" : "secret_agent_colin_q0194_11b.html";
								}
								break;
							}
							case 11:
							{
								if (hasQuestItems(player, NATIVES_GLOVE))
								{
									htmltext = "secret_agent_colin_q0194_11d.html";
								}
								break;
							}
							case 12:
							{
								htmltext = "secret_agent_colin_q0194_12.html";
								break;
							}
						}
						break;
					}
					case FROG:
					{
						switch (qs.getCond())
						{
							case 1:
							case 2:
							case 3:
							{
								htmltext = "king_frog_q0194_07.html";
								break;
							}
							case 4:
							{
								htmltext = (player.getTransformationId() == 111) ? "king_frog_q0194_01.html" : "king_frog_q0194_05.html";
								break;
							}
							case 5:
							{
								if (hasQuestItems(player, FROG_KINGS_BEAD) && (player.getTransformationId() == 111))
								{
									htmltext = "king_frog_q0194_06.html";
								}
								break;
							}
						}
						break;
					}
					case TESS:
					{
						switch (qs.getCond())
						{
							case 1:
							case 2:
							case 3:
							case 4:
							case 5:
							case 6:
							{
								htmltext = "grandmother_tess_q0194_06.html";
								break;
							}
							case 7:
							{
								htmltext = (player.getTransformationId() == 112) ? "grandmother_tess_q0194_01.html" : "grandmother_tess_q0194_04.html";
								break;
							}
							case 8:
							{
								if (hasQuestItems(player, GRANDA_TESS_CANDY_POUCH) && (player.getTransformationId() == 112))
								{
									htmltext = "grandmother_tess_q0194_05.html";
								}
								break;
							}
						}
						break;
					}
					case KUTA:
					{
						switch (qs.getCond())
						{
							case 1:
							case 2:
							case 3:
							case 4:
							case 5:
							case 6:
							case 7:
							case 8:
							case 9:
							{
								htmltext = "native_kuda_q0194_07.html";
								break;
							}
							case 10:
							{
								htmltext = (player.getTransformationId() == 124) ? "native_kuda_q0194_01.html" : "native_kuda_q0194_05.html";
								break;
							}
							case 11:
							{
								if (hasQuestItems(player, NATIVES_GLOVE) && (player.getTransformationId() == 124))
								{
									htmltext = "native_kuda_q0194_06.html";
								}
								break;
							}
						}
						break;
					}
					case CLAUDIA_ATHEBALDT:
					{
						if (qs.isCond(12))
						{
							htmltext = "claudia_a_q0194_13.html";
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
