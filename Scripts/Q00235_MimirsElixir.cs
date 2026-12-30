#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00235_MimirsElixir : Quest
{
	
	private const int JOAN = 30718;
	private const int LADD = 30721;
	private const int ALCHEMISTS_MIXING_URN = 31149;
	
	
	private const int STAR_OF_DESTINY = 5011;
	private const int MAGISTERS_MIXING_STONE = 5905;
	private const int BLOOD_FIRE = 6318;
	private const int MIMIRS_ELIXIR = 6319;
	private const int PURE_SILVER = 6320;
	private const int TRUE_GOLD = 6321;
	private const int SAGES_STONE = 6322;
	
	
	private const int ENCHANT_WEAPON_A = 729;
	
	
	private const int MIN_LEVEL = 75;
	
	
	private static readonly SkillHolder QUEST_MIMIRS_ELIXIR = new SkillHolder(4339, 1);
	
	
	private const int CHIMERA_PIECE = 20965;
	private const int BLOODY_GUARDIAN = 21090;
	
	public Q00235_MimirsElixir()
	{
		Id=235;
		addStartNpc(LADD);
		addTalkId(LADD, JOAN, ALCHEMISTS_MIXING_URN);
		addKillId(CHIMERA_PIECE, BLOODY_GUARDIAN);
		registerQuestItems(MAGISTERS_MIXING_STONE, BLOOD_FIRE, MIMIRS_ELIXIR, TRUE_GOLD, SAGES_STONE);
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
			case "magister_ladd_q0235_02.htm":
			case "magister_ladd_q0235_03.htm":
			case "magister_ladd_q0235_04.htm":
			case "magister_ladd_q0235_05.htm":
			{
				htmltext = evt;
				break;
			}
			case "magister_ladd_q0235_06.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL) && hasQuestItems(player, STAR_OF_DESTINY))
				{
					qs.setMemoState(1);
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "magister_ladd_q0235_09.html":
			{
				if (qs.isMemoState(1))
				{
					qs.setMemoState(2);
					qs.setCond(2);
					htmltext = evt;
				}
				break;
			}
			case "magister_ladd_q0235_12.html":
			{
				if (qs.isMemoState(5))
				{
					giveItems(player, MAGISTERS_MIXING_STONE, 1);
					qs.setMemoState(6);
					qs.setCond(6);
					htmltext = evt;
				}
				break;
			}
			case "magister_ladd_q0235_15.html":
			{
				if (qs.isMemoState(8))
				{
					htmltext = evt;
				}
				break;
			}
			case "magister_ladd_q0235_16.html":
			{
				if (qs.isMemoState(8) && hasQuestItems(player, MAGISTERS_MIXING_STONE, MIMIRS_ELIXIR))
				{
					npc.setTarget(player);
					npc.doCast(QUEST_MIMIRS_ELIXIR.getSkill());
					takeItems(player, STAR_OF_DESTINY, -1);
					giveItems(player, ENCHANT_WEAPON_A, 1);
					qs.exitQuest(false, true);
					player.broadcastSocialAction(3);
					htmltext = evt;
				}
				break;
			}
			case "magister_joan_q0235_02.html":
			{
				if (qs.isMemoState(2))
				{
					htmltext = evt;
				}
				break;
			}
			case "magister_joan_q0235_03.html":
			{
				if (qs.isMemoState(2))
				{
					qs.setMemoState(3);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "magister_joan_q0235_06.html":
			{
				if (qs.isMemoState(4) && hasQuestItems(player, SAGES_STONE))
				{
					giveItems(player, TRUE_GOLD, 1);
					takeItems(player, SAGES_STONE, 1);
					qs.setMemoState(5);
					qs.setCond(5, true);
					htmltext = evt;
				}
				break;
			}
			case "alchemical_mixing_jar_q0235_02.html":
			case "alchemical_mixing_jar_q0235_05.html":
			case "alchemical_mixing_jar_q0235_07.html":
			case "alchemical_mixing_jar_q0235_10.html":
			case "alchemical_mixing_jar_q0235_11.html":
			{
				if (qs.isMemoState(7))
				{
					htmltext = evt;
				}
				break;
			}
			case "PURE_SILVER":
			{
				if (qs.isMemoState(7))
				{
					htmltext = ((hasQuestItems(player, PURE_SILVER)) ? "alchemical_mixing_jar_q0235_04.html" : "alchemical_mixing_jar_q0235_03.html");
				}
				break;
			}
			case "TRUE_GOLD":
			{
				if (qs.isMemoState(7))
				{
					htmltext = ((hasQuestItems(player, TRUE_GOLD)) ? "alchemical_mixing_jar_q0235_06.html" : "alchemical_mixing_jar_q0235_03.html");
				}
				break;
			}
			case "BLOOD_FIRE":
			{
				if (qs.isMemoState(7))
				{
					htmltext = ((hasQuestItems(player, BLOOD_FIRE)) ? "alchemical_mixing_jar_q0235_09.html" : "alchemical_mixing_jar_q0235_03.html");
				}
				break;
			}
			case "alchemical_mixing_jar_q0235_12.html":
			{
				if (qs.isMemoState(7) && hasQuestItems(player, BLOOD_FIRE, PURE_SILVER, TRUE_GOLD))
				{
					giveItems(player, MIMIRS_ELIXIR, 1);
					takeItems(player, -1, BLOOD_FIRE, PURE_SILVER, TRUE_GOLD);
					qs.setMemoState(8);
					qs.setCond(8, true);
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
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			if (npc.getId() == LADD)
			{
				if (player.getRace() == Race.KAMAEL)
				{
					htmltext = "magister_ladd_q0235_01c.html";
				}
				else if (player.getLevel() < MIN_LEVEL)
				{
					htmltext = "magister_ladd_q0235_01a.html";
				}
				else
				{
					htmltext = ((hasQuestItems(player, STAR_OF_DESTINY)) ? "magister_ladd_q0235_01.htm" : "magister_ladd_q0235_01b.html");
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case LADD:
				{
					switch (qs.getMemoState())
					{
						case 1:
						{
							htmltext = ((hasQuestItems(player, PURE_SILVER)) ? "magister_ladd_q0235_08.html" : "magister_ladd_q0235_07.html");
							break;
						}
						case 2:
						case 3:
						case 4:
						{
							htmltext = "magister_ladd_q0235_10.html";
							break;
						}
						case 5:
						{
							htmltext = "magister_ladd_q0235_11.html";
							break;
						}
						case 6:
						case 7:
						{
							htmltext = "magister_ladd_q0235_13.html";
							break;
						}
						case 8:
						{
							htmltext = "magister_ladd_q0235_14.html";
							break;
						}
					}
					break;
				}
				case JOAN:
				{
					switch (qs.getMemoState())
					{
						case 2:
						{
							htmltext = "magister_joan_q0235_01.html";
							break;
						}
						case 3:
						{
							htmltext = "magister_joan_q0235_04.html";
							break;
						}
						case 4:
						{
							htmltext = "magister_joan_q0235_05.html";
							break;
						}
					}
					break;
				}
				case ALCHEMISTS_MIXING_URN:
				{
					if (qs.isMemoState(7) && hasQuestItems(player, MAGISTERS_MIXING_STONE))
					{
						htmltext = "alchemical_mixing_jar_q0235_01.html";
					}
					break;
				}
			}
		}
		else if (qs.isCompleted())
		{
			if (npc.getId() == LADD)
			{
				htmltext = getAlreadyCompletedMsg(player);
			}
		}
		
		return htmltext;
	}
	
	
	public override bool checkPartyMember(Player member, Npc npc)
	{
		QuestState qs = getQuestState(member, false);
		if (qs == null)
		{
			return false;
		}
		
		if (npc.getId() == CHIMERA_PIECE)
		{
			return qs.isMemoState(3) && !hasQuestItems(member, SAGES_STONE);
		}
		
		return qs.isMemoState(6) && !hasQuestItems(member, BLOOD_FIRE);
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		if (getRandom(5) != 0)
		{
			return;
		}
		
		Player luckyPlayer = getRandomPartyMember(player, npc);
		if (luckyPlayer == null)
		{
			return;
		}
		
		bool chimera = npc.getId() == CHIMERA_PIECE;
		giveItems(luckyPlayer, chimera ? SAGES_STONE : BLOOD_FIRE, 1);
		luckyPlayer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		
		QuestState qs = getQuestState(luckyPlayer, false);
		qs.setMemoState(chimera ? 4 : 7);
		qs.setCond(chimera ? 4 : 7);
	}
}
