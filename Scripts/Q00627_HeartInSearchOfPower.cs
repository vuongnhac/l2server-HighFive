#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00627_HeartInSearchOfPower : Quest
{
	
	private const int MYSTERIOUS_NECROMANCER = 31518;
	private const int ENFEUX = 31519;
	
	
	private const int SEAL_OF_LIGHT = 7170;
	private const int BEAD_OF_OBEDIENCE = 7171;
	private const int GEM_OF_SAINTS = 7172;
	
	
	private static readonly Dictionary<int,int> MONSTERS = new();
	static Q00627_HeartInSearchOfPower()
 {
		MONSTERS.Add(21520, 661); 
		MONSTERS.Add(21523, 668); 
		MONSTERS.Add(21524, 714); 
		MONSTERS.Add(21525, 714); 
		MONSTERS.Add(21526, 796); 
		MONSTERS.Add(21529, 659); 
		MONSTERS.Add(21530, 704); 
		MONSTERS.Add(21531, 791); 
		MONSTERS.Add(21532, 820); 
		MONSTERS.Add(21535, 827); 
		MONSTERS.Add(21536, 798); 
		MONSTERS.Add(21539, 875); 
		MONSTERS.Add(21540, 875); 
		MONSTERS.Add(21658, 791); 
	}
	
	
	private const int MIN_LEVEL_REQUIRED = 60;
	private const int BEAD_OF_OBEDIENCE_COUNT_REQUIRED = 300;
	
	
	private const int ASOFE = 4043;
	private const int THONS = 4044;
	private const int ENRIA = 4042;
	private const int MOLD_HARDENER = 4041;
	
	public Q00627_HeartInSearchOfPower()
	{
		Id=627;
		addStartNpc(MYSTERIOUS_NECROMANCER);
		addTalkId(MYSTERIOUS_NECROMANCER, ENFEUX);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(SEAL_OF_LIGHT, BEAD_OF_OBEDIENCE, GEM_OF_SAINTS);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = evt;
		switch (evt)
		{
			case "31518-02.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL_REQUIRED))
				{
					return null;
				}
				
				qs.startQuest();
				break;
			}
			case "31518-06.html":
			{
				if (!qs.isCond(2) || (getQuestItemsCount(player, BEAD_OF_OBEDIENCE) < BEAD_OF_OBEDIENCE_COUNT_REQUIRED))
				{
					return "31518-05.html";
				}
				
				giveItems(player, SEAL_OF_LIGHT, 1);
				takeItems(player, BEAD_OF_OBEDIENCE, -1);
				qs.setCond(3, true);
				break;
			}
			case "Adena":
			case "Asofes":
			case "Thons":
			case "Enrias":
			case "Mold_Hardener":
			{
				if (!qs.isCond(4) || !hasQuestItems(player, GEM_OF_SAINTS))
				{
					return "31518-11.html";
				}
				
				switch (evt)
				{
					case "Adena":
					{
						giveAdena(player, 100000, true);
						break;
					}
					case "Asofes":
					{
						giveItems(player, ASOFE, 13);
						giveAdena(player, 6400, true);
						break;
					}
					case "Thons":
					{
						giveItems(player, THONS, 13);
						giveAdena(player, 6400, true);
						break;
					}
					case "Enrias":
					{
						giveItems(player, ENRIA, 6);
						giveAdena(player, 13600, true);
						break;
					}
					case "Mold_Hardener":
					{
						giveItems(player, MOLD_HARDENER, 3);
						giveAdena(player, 17200, true);
						break;
					}
				}
				
				htmltext = "31518-10.html";
				qs.exitQuest(true);
				break;
			}
			case "31519-02.html":
			{
				if (hasQuestItems(player, SEAL_OF_LIGHT) && qs.isCond(3))
				{
					giveItems(player, GEM_OF_SAINTS, 1);
					takeItems(player, SEAL_OF_LIGHT, -1);
					qs.setCond(4, true);
				}
				else
				{
					htmltext = getNoQuestMsg(player);
				}
				break;
			}
			case "31518-09.html":
			{
				break;
			}
			default:
			{
				htmltext = null;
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
			if (npc.getId() == MYSTERIOUS_NECROMANCER)
			{
				htmltext = (player.getLevel() >= MIN_LEVEL_REQUIRED) ? "31518-01.htm" : "31518-00.htm";
			}
		}
		else if (qs.isStarted())
		{
			if (npc.getId() == MYSTERIOUS_NECROMANCER)
			{
				switch (qs.getCond())
				{
					case 1:
					{
						htmltext = "31518-03.html";
						break;
					}
					case 2:
					{
						htmltext = "31518-04.html";
						break;
					}
					case 3:
					{
						htmltext = "31518-07.html";
						break;
					}
					case 4:
					{
						htmltext = "31518-08.html";
						break;
					}
				}
			}
			else if (qs.isCond(3))
			{
				htmltext = "31519-01.html";
			}
			else if (qs.isCond(4))
			{
				htmltext = "31519-03.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		Player partyMember = getRandomPartyMember(killer, 1);
		if ((partyMember == null) || (getRandom(1000) >= MONSTERS[npc.getId()]))
		{
			return;
		}
		
		giveItems(partyMember, BEAD_OF_OBEDIENCE, 1);
		if (getQuestItemsCount(partyMember, BEAD_OF_OBEDIENCE) < BEAD_OF_OBEDIENCE_COUNT_REQUIRED)
		{
			partyMember.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			return;
		}
		
		getQuestState(partyMember, false).setCond(2, true);
	}
}
