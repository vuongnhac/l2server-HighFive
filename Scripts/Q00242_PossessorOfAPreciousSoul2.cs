#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00242_PossessorOfAPreciousSoul2 : Quest
{
	
	private const int VIRGIL = 31742;
	private const int KASSANDRA = 31743;
	private const int OGMAR = 31744;
	private const int FALLEN_UNICORN = 31746;
	private const int PURE_UNICORN = 31747;
	private const int CORNERSTONE = 31748;
	private const int MYSTERIOUS_KNIGHT = 31751;
	private const int ANGEL_CORPSE = 31752;
	private const int KALIS = 30759;
	private const int MATILD = 30738;
	private const int RESTRAINER_OF_GLORY = 27317;
	
	
	private const int VIRGILS_LETTER = 7677;
	private const int ORB_OF_BINDING = 7595;
	private const int SORCERY_INGREDIENT = 7596;
	private const int CARADINE_LETTER = 7678;
	
	
	private const int MIN_LEVEL = 60;
	private const int ORB_COUNT = 4;
	
	public Q00242_PossessorOfAPreciousSoul2()
	{
		Id=242;
		addStartNpc(VIRGIL);
		addTalkId(VIRGIL, KASSANDRA, OGMAR, MYSTERIOUS_KNIGHT, ANGEL_CORPSE, KALIS, MATILD, FALLEN_UNICORN, CORNERSTONE, PURE_UNICORN);
		addKillId(RESTRAINER_OF_GLORY);
		registerQuestItems(ORB_OF_BINDING, SORCERY_INGREDIENT);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState st = getQuestState(player, false);
		if (st == null)
		{
			return null;
		}
		
		if (!player.isSubClassActive())
		{
			return "no_sub.html";
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "virgil_q0242_03.html":
			{
				QuestState q241 = player.getQuestState("Q00241_PossessorOfAPreciousSoul1");
				if (st.isCreated() && (player.getLevel() >= MIN_LEVEL) && (q241 != null) && q241.isCompleted() && hasQuestItems(player, VIRGILS_LETTER))
				{
					st.startQuest();
					takeItems(player, VIRGILS_LETTER, -1);
					htmltext = evt;
				}
				break;
			}
			case "kasandra_q0242_05.html":
			{
				if (st.isCond(1))
				{
					st.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "ogmar_q0242_02.html":
			{
				if (st.isCond(2))
				{
					st.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "mysterious_knight_q0242_02.html":
			{
				if (st.isCond(3))
				{
					st.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "witch_kalis_q0242_02.html":
			{
				if (st.isCond(6))
				{
					st.setCond(7, true);
					htmltext = evt;
				}
				break;
			}
			case "alchemist_matild_q0242_02.html":
			{
				if (st.isCond(7))
				{
					st.setCond(8, true);
					giveItems(player, SORCERY_INGREDIENT, 1);
					htmltext = evt;
				}
				break;
			}
			case "witch_kalis_q0242_05.html":
			{
				if (st.isCond(8))
				{
					takeItems(player, SORCERY_INGREDIENT, -1);
					st.set("awaitsDrops", "1");
					st.setCond(9, true);
					st.set("cornerstones", "0");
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
			case "PURE_UNICORN":
			{
				npc.getSpawn().stopRespawn();
				npc.deleteMe();
				startScriptTimer("FALLEN_UNICORN", 30000, addSpawn(PURE_UNICORN, 85884, -76588, -3470, 30000), player);
				return;
			}
			case "FALLEN_UNICORN":
			{
				addSpawn(FALLEN_UNICORN, 85884, -76588, -3470, 0).getSpawn().startRespawn();
				return;
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState st = getQuestState(player, true);
		if (st.isStarted() && !player.isSubClassActive())
		{
			return "no_sub.html";
		}
		
		string htmltext = getNoQuestMsg(player);
		
		switch (npc.getId())
		{
			case VIRGIL:
			{
				switch (st.getState())
				{
					case Phase.CREATED:
					{
						QuestState qs = player.getQuestState("Q00241_PossessorOfAPreciousSoul1");
						if ((qs != null) && qs.isCompleted())
						{
							htmltext = (player.isSubClassActive() && (player.getLevel() >= MIN_LEVEL)) ? "virgil_q0242_01.htm" : "virgil_q0242_02.htm";
						}
						break;
					}
					case Phase.STARTED:
					{
						if (st.isCond(1))
						{
							htmltext = "virgil_q0242_04.html";
						}
						else if (st.isCond(11))
						{
							htmltext = "virgil_q0242_06.html";
							giveItems(player, CARADINE_LETTER, 1);
							addExpAndSp(player, 455764, 0);
							st.exitQuest(false, true);
						}
						break;
					}
					case Phase.COMPLETED:
					{
						htmltext = getAlreadyCompletedMsg(player);
						break;
					}
				}
				break;
			}
			case KASSANDRA:
			{
				switch (st.getCond())
				{
					case 1:
					{
						htmltext = "kasandra_q0242_01.html";
						break;
					}
					case 2:
					{
						htmltext = "kasandra_q0242_06.html";
						break;
					}
					case 11:
					{
						htmltext = "kasandra_q0242_07.html";
						break;
					}
				}
				break;
			}
			case OGMAR:
			{
				if (st.isCond(2))
				{
					htmltext = "ogmar_q0242_01.html";
				}
				else if (st.isCond(3))
				{
					htmltext = "ogmar_q0242_03.html";
				}
				break;
			}
			case MYSTERIOUS_KNIGHT:
			{
				switch (st.getCond())
				{
					case 3:
					{
						htmltext = "mysterious_knight_q0242_01.html";
						break;
					}
					case 4:
					{
						htmltext = "mysterious_knight_q0242_03.html";
						break;
					}
					case 5:
					{
						st.setCond(6, true);
						htmltext = "mysterious_knight_q0242_04.html";
						break;
					}
					case 6:
					{
						htmltext = "mysterious_knight_q0242_05.html";
						break;
					}
				}
				break;
			}
			case ANGEL_CORPSE:
			{
				if (st.isCond(4))
				{
					
					npc.doDie(npc);
					int corpses = st.getInt("corpses") + 1;
					if (corpses < 3)
					{
						st.set("corpses", Convert.ToString(corpses));
						htmltext = "dead_angel_q0242_01.html";
					}
					else
					{
						st.unset("corpses");
						st.setCond(5, true);
						htmltext = "dead_angel_q0242_02.html";
					}
				}
				else if (st.isCond(5))
				{
					htmltext = "dead_angel_q0242_01.html";
				}
				break;
			}
			case KALIS:
			{
				switch (st.getCond())
				{
					case 6:
					{
						htmltext = "witch_kalis_q0242_01.html";
						break;
					}
					case 7:
					{
						htmltext = "witch_kalis_q0242_03.html";
						break;
					}
					case 8:
					{
						if (hasQuestItems(player, SORCERY_INGREDIENT))
						{
							htmltext = "witch_kalis_q0242_04.html";
						}
						break;
					}
					case 9:
					{
						htmltext = "witch_kalis_q0242_06.html";
						break;
					}
				}
				break;
			}
			case MATILD:
			{
				if (st.isCond(7))
				{
					htmltext = "alchemist_matild_q0242_01.html";
				}
				else if (st.isCond(8))
				{
					htmltext = "alchemist_matild_q0242_03.html";
				}
				break;
			}
			case CORNERSTONE:
			{
				if (!st.isCond(9))
				{
					break;
				}
				
				if (!hasQuestItems(player, ORB_OF_BINDING))
				{
					htmltext = "holding_cornerstone_q0242_01.html";
					break;
				}
				
				htmltext = "holding_cornerstone_q0242_03.html";
				takeItems(player, ORB_OF_BINDING, 1);
				npc.doDie(npc);
				
				int cornerstones = st.getInt("cornerstones") + 1;
				st.set("cornerstones", Convert.ToString(cornerstones));
				if (cornerstones == ORB_COUNT)
				{
					st.setCond(10);
				}
				
				player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
				npc.setTarget(player);
				npc.doCast(new Skill(4546, 1));
				break;
			}
			case FALLEN_UNICORN:
			{
				if (st.isCond(9))
				{
					htmltext = "fallen_unicorn_q0242_01.html";
				}
				else if (st.isCond(10))
				{
					htmltext = "fallen_unicorn_q0242_02.html";
					startScriptTimer("PURE_UNICORN", 3000, npc, player);
				}
				break;
			}
			case PURE_UNICORN:
			{
				if (st.isCond(10))
				{
					st.setCond(11, true);
					htmltext = "white_unicorn_q0242_01.html";
				}
				else if (st.isCond(11))
				{
					htmltext = "white_unicorn_q0242_02.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		Player partyMember = getRandomPartyMember(player, "awaitsDrops", "1");
		if ((partyMember == null) || !partyMember.isSubClassActive())
		{
			return;
		}
		
		QuestState st = getQuestState(partyMember, false);
		if (st.isCond(9) && (getQuestItemsCount(partyMember, ORB_OF_BINDING) < ORB_COUNT))
		{
			giveItems(partyMember, ORB_OF_BINDING, 1);
			partyMember.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
		
		if (getQuestItemsCount(partyMember, ORB_OF_BINDING) >= ORB_COUNT)
		{
			st.unset("awaitsDrops");
		}
	}
}
