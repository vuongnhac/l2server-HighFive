#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00237_WindsOfChange : Quest
{
	
	private const int FLAUEN = 30899;
	private const int IASON = 30969;
	private const int ROMAN = 30897;
	private const int MORELYN = 30925;
	private const int HELVETICA = 32641;
	private const int ATHENIA = 32643;
	
	
	private const int FLAUENS_LETTER = 14862;
	private const int DOSKOZER_LETTER = 14863;
	private const int ATHENIA_LETTER = 14864;
	private const int VICINITY_OF_FOS = 14865;
	private const int SUPPORT_CERTIFICATE = 14866;
	
	
	private const int MIN_LEVEL = 82;
	
	public Q00237_WindsOfChange()
	{
		Id=237;
		addStartNpc(FLAUEN);
		addTalkId(FLAUEN, IASON, ROMAN, MORELYN, HELVETICA, ATHENIA);
		registerQuestItems(FLAUENS_LETTER, DOSKOZER_LETTER, ATHENIA_LETTER);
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
			case "gatekeeper_flauen_q0237_04.htm":
			case "gatekeeper_flauen_q0237_05.htm":
			case "gatekeeper_flauen_q0237_06.htm":
			case "gatekeeper_flauen_q0237_07.htm":
			case "iason_haine_q0237_03.html":
			case "iason_haine_q0237_05.html":
			case "iason_haine_q0237_06.html":
			case "iason_haine_q0237_07.html":
			case "iason_haine_q0237_11.html":
			case "iason_haine_q0237_12.html":
			case "iason_haine_q0237_13.html":
			case "iason_haine_q0237_14.html":
			case "head_blacksmith_roman_q0237_02.html":
			case "highpriestess_morelyn_q0237_02.html":
			{
				htmltext = evt;
				break;
			}
			case "gatekeeper_flauen_q0237_08.html":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					giveItems(player, FLAUENS_LETTER, 1);
					htmltext = evt;
				}
				break;
			}
			case "iason_haine_q0237_02.html":
			{
				if (qs.isCond(1) && hasQuestItems(player, FLAUENS_LETTER))
				{
					takeItems(player, FLAUENS_LETTER, -1);
					htmltext = evt;
				}
				break;
			}
			case "iason_haine_q0237_08.html":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "head_blacksmith_roman_q0237_03.html":
			{
				if (qs.isCond(2))
				{
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "highpriestess_morelyn_q0237_03.html":
			{
				if (qs.isCond(3))
				{
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "iason_haine_q0237_15.html":
			{
				if (qs.isCond(4))
				{
					giveItems(player, DOSKOZER_LETTER, 1);
					qs.setCond(5, true);
					htmltext = evt;
				}
				break;
			}
			case "iason_haine_q0237_16.html":
			{
				if (qs.isCond(4))
				{
					giveItems(player, ATHENIA_LETTER, 1);
					qs.setCond(6, true);
					htmltext = evt;
				}
				break;
			}
			case "gakka_q0237_02.html":
			{
				if (qs.isCond(5) && hasQuestItems(player, DOSKOZER_LETTER))
				{
					giveAdena(player, 213876, true);
					giveItems(player, VICINITY_OF_FOS, 1);
					addExpAndSp(player, 892773, 60012);
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
			case "minehr_q0237_02.html":
			{
				if (qs.isCond(6) && hasQuestItems(player, ATHENIA_LETTER))
				{
					giveAdena(player, 213876, true);
					giveItems(player, SUPPORT_CERTIFICATE, 1);
					addExpAndSp(player, 892773, 60012);
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		string htmltext = getNoQuestMsg(talker);
		
		switch (npc.getId())
		{
			case FLAUEN:
			{
				switch (qs.getState())
				{
					case Phase.COMPLETED:
					{
						htmltext = "gatekeeper_flauen_q0237_02.html";
						break;
					}
					case Phase.CREATED:
					{
						htmltext = (talker.getLevel() >= MIN_LEVEL) ? "gatekeeper_flauen_q0237_01.htm" : "gatekeeper_flauen_q0237_03.html";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							case 4:
							{
								htmltext = "gatekeeper_flauen_q0237_09.html";
								break;
							}
							case 2:
							{
								htmltext = "gatekeeper_flauen_q0237_10.html";
								break;
							}
							case 3:
							{
								htmltext = "gatekeeper_flauen_q0237_11.html";
								break;
							}
							case 5:
							case 6:
							{
								htmltext = "gatekeeper_flauen_q0237_12.html";
								break;
							}
						}
						break;
					}
				}
				break;
			}
			case IASON:
			{
				switch (qs.getCond())
				{
					case 1:
					{
						htmltext = "iason_haine_q0237_01.html";
						break;
					}
					case 2:
					{
						htmltext = "iason_haine_q0237_09.html";
						break;
					}
					case 4:
					{
						htmltext = "iason_haine_q0237_10.html";
						break;
					}
					case 5:
					case 6:
					{
						htmltext = "iason_haine_q0237_17.html";
						break;
					}
				}
				break;
			}
			case ROMAN:
			{
				int romanCond = qs.getCond();
				if (romanCond == 2)
				{
					htmltext = "head_blacksmith_roman_q0237_01.html";
				}
				else if (romanCond > 2)
				{
					htmltext = "head_blacksmith_roman_q0237_04.html";
				}
				break;
			}
			case MORELYN:
			{
				int morelynCond = qs.getCond();
				if (morelynCond == 3)
				{
					htmltext = "highpriestess_morelyn_q0237_01.html";
				}
				else if (morelynCond > 3)
				{
					htmltext = "highpriestess_morelyn_q0237_04.html";
				}
				break;
			}
			case HELVETICA:
			{
				if (qs.isCompleted())
				{
					QuestState q238 = talker.getQuestState("Q00238_SuccessFailureOfBusiness");
					htmltext = (hasQuestItems(talker, VICINITY_OF_FOS) || ((q238 != null) && q238.isCompleted())) ? "gakka_q0237_05.html" : "gakka_q0237_06.html";
				}
				else if (qs.isCond(5))
				{
					htmltext = "gakka_q0237_01.html";
				}
				else if (qs.isCond(6))
				{
					htmltext = "gakka_q0237_04.html";
				}
				break;
			}
			case ATHENIA:
			{
				if (qs.isCompleted())
				{
					QuestState q239 = talker.getQuestState("Q00239_WontYouJoinUs");
					htmltext = (hasQuestItems(talker, SUPPORT_CERTIFICATE) || ((q239 != null) && q239.isCompleted())) ? "minehr_q0237_05.html" : "minehr_q0237_06.html";
				}
				else if (qs.isCond(5))
				{
					htmltext = "minehr_q0237_04.html";
				}
				else if (qs.isCond(6))
				{
					htmltext = "minehr_q0237_01.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
