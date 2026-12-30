#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00612_BattleAgainstKetraOrcs : Quest
{
	
	private const int ASHAS = 31377;
	
	
	private static readonly Dictionary<int,int> MOBS = new();
	static Q00612_BattleAgainstKetraOrcs()
 {
		MOBS.Add(21324, 500); 
		MOBS.Add(21327, 510); 
		MOBS.Add(21328, 522); 
		MOBS.Add(21329, 519); 
		MOBS.Add(21331, 529); 
		MOBS.Add(21332, 529); 
		MOBS.Add(21334, 539); 
		MOBS.Add(21336, 548); 
		MOBS.Add(21338, 558); 
		MOBS.Add(21339, 568); 
		MOBS.Add(21340, 568); 
		MOBS.Add(21342, 578); 
		MOBS.Add(21343, 664); 
		MOBS.Add(21345, 713); 
		MOBS.Add(21347, 738); 
	}
	
	
	private const int SEED = 7187;
	private const int MOLAR = 7234;
	
	
	private const int MIN_LEVEL = 74;
	private const int MOLAR_COUNT = 100;
	
	public Q00612_BattleAgainstKetraOrcs()
	{
		Id=612;
		addStartNpc(ASHAS);
		addTalkId(ASHAS);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(MOLAR);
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
			case "31377-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				break;
			}
			case "31377-06.html":
			{
				break;
			}
			case "31377-07.html":
			{
				if (!qs.isStarted() || (getQuestItemsCount(player, MOLAR) < MOLAR_COUNT))
				{
					return "31377-08.html";
				}
				
				takeItems(player, MOLAR, MOLAR_COUNT);
				giveItems(player, SEED, 20);
				break;
			}
			case "31377-09.html":
			{
				qs.exitQuest(true, true);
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
		if (qs.isCreated())
		{
			return (player.getLevel() >= MIN_LEVEL) ? "31377-01.htm" : "31377-02.htm";
		}
		
		if (qs.isStarted())
		{
			return hasQuestItems(player, MOLAR) ? "31377-04.html" : "31377-05.html";
		}
		
		return getNoQuestMsg(player);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		Player member = getRandomPartyMember(killer, 1);
		if ((member == null) || (getRandom(1000) >= MOBS[npc.getId()]))
		{
			return;
		}
		
		giveItems(member, MOLAR, 1);
		member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
}
