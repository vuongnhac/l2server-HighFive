#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00626_ADarkTwilight : Quest
{
	
	private const int HIERARCH = 31517;
	
	
	private const int BLOOD_OF_SAINT = 7169;
	
	
	private static readonly Dictionary<int,int> MONSTERS = new();
	static Q00626_ADarkTwilight()
 {
		MONSTERS.Add(21520, 641); 
		MONSTERS.Add(21523, 648); 
		MONSTERS.Add(21524, 692); 
		MONSTERS.Add(21525, 710); 
		MONSTERS.Add(21526, 772); 
		MONSTERS.Add(21529, 639); 
		MONSTERS.Add(21530, 683); 
		MONSTERS.Add(21531, 767); 
		MONSTERS.Add(21532, 795); 
		MONSTERS.Add(21535, 802); 
		MONSTERS.Add(21536, 774); 
		MONSTERS.Add(21539, 848); 
		MONSTERS.Add(21540, 880); 
		MONSTERS.Add(21658, 790); 
	}
	
	
	private const int MIN_LEVEL_REQUIRED = 60;
	private const int ITEMS_COUNT_REQUIRED = 300;
	
	public Q00626_ADarkTwilight()
	{
		Id=626;
		addStartNpc(HIERARCH);
		addTalkId(HIERARCH);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(BLOOD_OF_SAINT);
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
			case "31517-05.html":
			{
				break;
			}
			case "31517-02.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL_REQUIRED))
				{
					return null;
				}
				
				qs.startQuest();
				break;
			}
			case "Exp":
			{
				if (!qs.isStarted() || (getQuestItemsCount(player, BLOOD_OF_SAINT) < ITEMS_COUNT_REQUIRED))
				{
					return "31517-06.html";
				}
				
				addExpAndSp(player, 162773, 12500);
				qs.exitQuest(true, true);
				htmltext = "31517-07.html";
				break;
			}
			case "Adena":
			{
				if (!qs.isStarted() || (getQuestItemsCount(player, BLOOD_OF_SAINT) < ITEMS_COUNT_REQUIRED))
				{
					return "31517-06.html";
				}
				
				giveAdena(player, 100000, true);
				qs.exitQuest(true, true);
				htmltext = "31517-07.html";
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
			htmltext = (player.getLevel() >= MIN_LEVEL_REQUIRED) ? "31517-01.htm" : "31517-00.htm";
		}
		else if (qs.isCond(1))
		{
			htmltext = "31517-03.html";
		}
		else if (qs.isCond(2))
		{
			htmltext = "31517-04.html";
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
		
		giveItems(partyMember, BLOOD_OF_SAINT, 1);
		if (getQuestItemsCount(partyMember, BLOOD_OF_SAINT) < ITEMS_COUNT_REQUIRED)
		{
			partyMember.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			return;
		}
		
		getQuestState(partyMember, false).setCond(2, true);
	}
}
