#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00246_PossessorOfAPreciousSoul3 : Quest
{
	
	private const int LADD = 30721;
	private const int CARADINE = 31740;
	private const int OSSIAN = 31741;
	private const int PILGRIM_OF_SPLENDOR = 21541;
	private const int JUDGE_OF_SPLENDOR = 21544;
	private const int BARAKIEL = 25325;
	private static readonly int[] MOBS =
	{
		21535, 
		21536, 
		21537, 
		21538, 
		21539, 
		21540, 
	};
	
	
	private const int CARADINE_LETTER = 7678;
	private const int CARADINE_LETTER_LAST = 7679;
	private const int WATERBINDER = 7591;
	private const int EVERGREEN = 7592;
	private const int RAIN_SONG = 7593;
	private const int RELIC_BOX = 7594;
	private const int FRAGMENTS = 21725;
	
	
	private const int MIN_LEVEL = 65;
	private const int FRAGMENT_COUNT = 100;
	
	
	private const int CHANCE_FOR_DROP = 200;
	private const int CHANCE_FOR_DROP_FRAGMENTS = 774;
	
	public Q00246_PossessorOfAPreciousSoul3()
	{
		Id=246;
		addStartNpc(CARADINE);
		addTalkId(LADD, CARADINE, OSSIAN);
		addKillId(PILGRIM_OF_SPLENDOR, JUDGE_OF_SPLENDOR, BARAKIEL);
		addKillId(MOBS);
		registerQuestItems(WATERBINDER, EVERGREEN, FRAGMENTS, RAIN_SONG, RELIC_BOX);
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
			case "31740-4.html":
			{
				QuestState q242 = player.getQuestState("Q00242_PossessorOfAPreciousSoul2");
				if (st.isCreated() && (player.getLevel() >= MIN_LEVEL) && (q242 != null) && q242.isCompleted() && hasQuestItems(player, CARADINE_LETTER))
				{
					takeItems(player, CARADINE_LETTER, -1);
					st.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "31741-2.html":
			{
				if (st.isStarted() && st.isCond(1))
				{
					st.set("awaitsWaterbinder", "1");
					st.set("awaitsEvergreen", "1");
					st.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "31741-5.html":
			{
				if (st.isCond(3) && hasQuestItems(player, WATERBINDER) && hasQuestItems(player, EVERGREEN))
				{
					takeItems(player, WATERBINDER, -1);
					takeItems(player, EVERGREEN, -1);
					st.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "31741-9.html":
			{
				if (st.isCond(5) && (hasQuestItems(player, RAIN_SONG) || (getQuestItemsCount(player, FRAGMENTS) >= FRAGMENT_COUNT)))
				{
					takeItems(player, RAIN_SONG, -1);
					takeItems(player, FRAGMENTS, -1);
					giveItems(player, RELIC_BOX, 1);
					st.setCond(6, true);
					htmltext = evt;
				}
				else
				{
					return "31741-8.html";
				}
				break;
			}
			case "30721-2.html":
			{
				if (st.isCond(6) && hasQuestItems(player, RELIC_BOX))
				{
					takeItems(player, RELIC_BOX, -1);
					giveItems(player, CARADINE_LETTER_LAST, 1);
					addExpAndSp(player, 719843, 0);
					st.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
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
			case CARADINE:
			{
				if (st.isCreated())
				{
					QuestState qs = player.getQuestState("Q00242_PossessorOfAPreciousSoul2");
					htmltext = ((player.getLevel() >= MIN_LEVEL) && (qs != null) && qs.isCompleted()) ? "31740-1.htm" : "31740-2.html";
				}
				else if (st.isStarted())
				{
					htmltext = "31740-5.html";
				}
				break;
			}
			case OSSIAN:
			{
				if (!st.isStarted())
				{
					break;
				}
				
				switch (st.getCond())
				{
					case 1:
					{
						htmltext = "31741-1.html";
						break;
					}
					case 2:
					{
						htmltext = "31741-4.html";
						break;
					}
					case 3:
					{
						if (hasQuestItems(player, WATERBINDER) && hasQuestItems(player, EVERGREEN))
						{
							htmltext = "31741-3.html";
						}
						break;
					}
					case 4:
					{
						htmltext = "31741-8.html";
						break;
					}
					case 5:
					{
						if (hasQuestItems(player, RAIN_SONG) || (getQuestItemsCount(player, FRAGMENTS) >= FRAGMENT_COUNT))
						{
							htmltext = "31741-7.html";
						}
						else
						{
							htmltext = "31741-8.html";
						}
						break;
					}
					case 6:
					{
						if (getQuestItemsCount(player, RELIC_BOX) >= 1)
						{
							htmltext = "31741-11.html";
						}
						break;
					}
				}
				break;
			}
			case LADD:
			{
				if (st.isCond(6))
				{
					htmltext = "30721-1.html";
				}
				else if (st.isCompleted())
				{
					htmltext = getAlreadyCompletedMsg(player);
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		Player partyMember;
		QuestState st;
		int npcId = npc.getId();
		switch (npcId)
		{
			case PILGRIM_OF_SPLENDOR:
			{
				partyMember = getRandomPartyMember(player, "awaitsWaterbinder", "1");
				if (partyMember == null)
				{
					break;
				}
				
				st = getQuestState(partyMember, false);
				if (st.isCond(2) && !hasQuestItems(partyMember, WATERBINDER) && (getRandom(1000) < CHANCE_FOR_DROP))
				{
					giveItems(partyMember, WATERBINDER, 1);
					st.unset("awaitsWaterbinder");
					if (hasQuestItems(partyMember, EVERGREEN))
					{
						st.setCond(3, true);
					}
					else
					{
						partyMember.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
					}
				}
				break;
			}
			case JUDGE_OF_SPLENDOR:
			{
				partyMember = getRandomPartyMember(player, "awaitsEvergreen", "1");
				if (partyMember == null)
				{
					break;
				}
				
				st = getQuestState(partyMember, false);
				if (st.isCond(2) && !hasQuestItems(partyMember, EVERGREEN) && (getRandom(1000) < CHANCE_FOR_DROP))
				{
					giveItems(partyMember, EVERGREEN, 1);
					st.unset("awaitsEvergreen");
					if (hasQuestItems(partyMember, WATERBINDER))
					{
						st.setCond(3, true);
					}
					else
					{
						partyMember.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
					}
				}
				break;
			}
			case BARAKIEL:
			{
				QuestState pst;
				Party party = player.getParty();
				if (party != null)
				{
					foreach (Player member in party.getMembers())
					{
						if (member.calculateDistance3D(npc) > 1500)
						{
							continue;
						}
						
						pst = getQuestState(member, false);
						if ((pst != null) && pst.isCond(4) && !hasQuestItems(member, RAIN_SONG))
						{
							giveItems(member, RAIN_SONG, 1);
							pst.setCond(5, true);
						}
					}
				}
				else
				{
					pst = player.getQuestState(getName());
					if ((pst != null) && pst.isCond(4) && !hasQuestItems(player, RAIN_SONG))
					{
						giveItems(player, RAIN_SONG, 1);
						pst.setCond(5, true);
					}
				}
				break;
			}
			default:
			{
				if (!MOBS.Contains(npcId))
				{
					return;
				}
				
				partyMember = getRandomPartyMember(player, 4);
				if ((partyMember == null) || (getQuestItemsCount(partyMember, FRAGMENTS) >= FRAGMENT_COUNT) || (getRandom(1000) >= CHANCE_FOR_DROP_FRAGMENTS))
				{
					return;
				}
				
				giveItems(partyMember, FRAGMENTS, 1);
				if (getQuestItemsCount(partyMember, FRAGMENTS) < FRAGMENT_COUNT)
				{
					partyMember.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				}
				else
				{
					getQuestState(partyMember, false).setCond(5, true);
				}
				break;
			}
		}
	}
}
