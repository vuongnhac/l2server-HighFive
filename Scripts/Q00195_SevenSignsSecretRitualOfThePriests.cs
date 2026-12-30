#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00195_SevenSignsSecretRitualOfThePriests : Quest
{
	
	private const int RAYMOND = 30289;
	private const int IASON_HEINE = 30969;
	private const int CLAUDIA_ATHEBALDT = 31001;
	private const int LIGHT_OF_DAWN = 32575;
	private const int JOHN = 32576;
	private const int PASSWORD_ENTRY_DEVICE = 32577;
	private const int IDENTITY_CONFIRM_DEVICE = 32578;
	private const int DARKNESS_OF_DAWN = 32579;
	private const int SHELF = 32580;
	
	
	private const int IDENTITY_CARD = 13822;
	private const int SHUNAIMANS_CONTRACT = 13823;
	
	
	private const int MIN_LEVEL = 79;
	
	
	
	private static readonly SkillHolder TRANSFORMATION = new SkillHolder(6204, 1);
	
	public Q00195_SevenSignsSecretRitualOfThePriests()
	{
		Id=195;
		addFirstTalkId(IDENTITY_CONFIRM_DEVICE, PASSWORD_ENTRY_DEVICE, DARKNESS_OF_DAWN, SHELF);
		addStartNpc(CLAUDIA_ATHEBALDT);
		addTalkId(CLAUDIA_ATHEBALDT, JOHN, RAYMOND, IASON_HEINE, LIGHT_OF_DAWN, DARKNESS_OF_DAWN, IDENTITY_CONFIRM_DEVICE, PASSWORD_ENTRY_DEVICE, SHELF);
		registerQuestItems(IDENTITY_CARD, SHUNAIMANS_CONTRACT);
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
			case "claudia_a_q0195_04.html":
			case "claudia_a_q0195_05.html":
			case "claudia_a_q0195_06.html":
			case "bookshelf2_dawn_q0195_02a.html":
			{
				htmltext = evt;
				break;
			}
			case "claudia_a_q0195_07.html":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "master_guard_john_q0195_02.html":
			{
				if (qs.isCond(1))
				{
					giveItems(player, IDENTITY_CARD, 1);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "bishop_raimund_q0195_02.html":
			case "bishop_raimund_q0195_03.html":
			case "bishop_raimund_q0195_05.html":
			{
				if (qs.isCond(2))
				{
					htmltext = evt;
				}
				break;
			}
			case "bishop_raimund_q0195_04.html":
			{
				if (qs.isCond(2))
				{
					npc.setTarget(player);
					npc.doCast(TRANSFORMATION.getSkill());
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "bishop_raimund_q0195_10.html":
			{
				if (qs.isCond(3))
				{
					htmltext = evt;
				}
				break;
			}
			case "bishop_raimund_q0195_11.html":
			{
				if (qs.isCond(3) && hasQuestItems(player, IDENTITY_CARD) && hasQuestItems(player, SHUNAIMANS_CONTRACT))
				{
					takeItems(player, IDENTITY_CARD, -1);
					qs.setCond(4, true);
					htmltext = evt;
					if (player.getTransformationId() == 113)
					{
						
						player.stopAllEffects();
					}
				}
				break;
			}
			case "bishop_raimund_q0195_07.html":
			{
				if (qs.isCond(3))
				{
					npc.setTarget(player);
					npc.doCast(TRANSFORMATION.getSkill());
					htmltext = evt;
				}
				break;
			}
			case "bishop_raimund_q0195_08.html":
			{
				if (qs.isCond(3))
				{
					
					player.stopAllEffects();
					htmltext = evt;
				}
				break;
			}
			case "iason_haine_q0195_02.html":
			{
				if (qs.isCond(4) && hasQuestItems(player, SHUNAIMANS_CONTRACT))
				{
					htmltext = evt;
				}
				break;
			}
			case "reward":
			{
				if (qs.isCond(4) && hasQuestItems(player, SHUNAIMANS_CONTRACT))
				{
					if (player.getLevel() >= MIN_LEVEL)
					{
						addExpAndSp(player, 52518015, 5817677);
						qs.exitQuest(false, true);
						htmltext = "iason_haine_q0195_03.html";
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
	
	
	public override string onFirstTalk(Npc npc, Player player)
	{
		string htmltext = null;
		switch (npc.getId())
		{
			case IDENTITY_CONFIRM_DEVICE:
			{
				htmltext = "identification_device_q0195_01.html";
				break;
			}
			case PASSWORD_ENTRY_DEVICE:
			{
				htmltext = "code_input_device_q0195_01.html";
				break;
			}
			case DARKNESS_OF_DAWN:
			{
				htmltext = "darkness_of_dawn_q0195_01.html";
				break;
			}
			case SHELF:
			{
				htmltext = "bookshelf4_dawn_q0195_01.html";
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
				if (npc.getId() == CLAUDIA_ATHEBALDT)
				{
					qs = player.getQuestState("Q00194_SevenSignsMammonsContract");
					htmltext = ((player.getLevel() >= MIN_LEVEL) && (qs != null) && qs.isCompleted()) ? "claudia_a_q0195_01.htm" : "claudia_a_q0195_03.html";
				}
				break;
			}
			case Phase.STARTED:
			{
				switch (npc.getId())
				{
					case CLAUDIA_ATHEBALDT:
					{
						if (qs.isCond(1))
						{
							htmltext = "claudia_a_q0195_08.html";
						}
						break;
					}
					case JOHN:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = "master_guard_john_q0195_01.html";
								break;
							}
							case 2:
							{
								htmltext = "master_guard_john_q0195_03.html";
								break;
							}
						}
						break;
					}
					case RAYMOND:
					{
						switch (qs.getCond())
						{
							case 2:
							{
								if (hasQuestItems(player, IDENTITY_CARD) && (player.getTransformationId() != 113))
								{
									htmltext = "bishop_raimund_q0195_01.html";
								}
								break;
							}
							case 3:
							{
								if (hasQuestItems(player, IDENTITY_CARD))
								{
									htmltext = hasQuestItems(player, SHUNAIMANS_CONTRACT) ? "bishop_raimund_q0195_09.html" : "bishop_raimund_q0195_06.html";
								}
								break;
							}
							case 4:
							{
								htmltext = "bishop_raimund_q0195_12.html";
								break;
							}
						}
						break;
					}
					case LIGHT_OF_DAWN:
					{
						if (qs.isCond(3) && hasQuestItems(player, IDENTITY_CARD))
						{
							htmltext = "claudia_a_q0195_08.html";
						}
						break;
					}
					case PASSWORD_ENTRY_DEVICE:
					{
						if (qs.isCond(3) && hasQuestItems(player, IDENTITY_CARD))
						{
							htmltext = "code_input_device_q0195_03.html";
							player.teleToLocation(-78240, 205858, -7856);
						}
						break;
					}
					case SHELF:
					{
						if (qs.isCond(3) && !hasQuestItems(player, SHUNAIMANS_CONTRACT))
						{
							giveItems(player, SHUNAIMANS_CONTRACT, 1);
							htmltext = "bookshelf2_dawn_q0195_02.html";
						}
						break;
					}
					case DARKNESS_OF_DAWN:
					{
						if (qs.isCond(3) && !hasQuestItems(player, SHUNAIMANS_CONTRACT))
						{
							htmltext = "darkness_of_dawn_q0195_03.html";
						}
						break;
					}
					case IASON_HEINE:
					{
						if (qs.isCond(4) && hasQuestItems(player, SHUNAIMANS_CONTRACT))
						{
							htmltext = "iason_haine_q0195_01.html";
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
