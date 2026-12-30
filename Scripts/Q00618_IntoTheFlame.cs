#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00618_IntoTheFlame : Quest
{
	
	private const int KLEIN = 31540;
	private const int HILDA = 31271;
	
	
	private static readonly Dictionary<int,int> MONSTERS = new();
	static Q00618_IntoTheFlame()
 {
		MONSTERS.Add(21274, 630);
		MONSTERS.Add(21276, 630);
		MONSTERS.Add(21282, 670);
		MONSTERS.Add(21283, 670);
		MONSTERS.Add(21284, 670);
		MONSTERS.Add(21290, 710);
		MONSTERS.Add(21291, 710);
		MONSTERS.Add(21292, 710);
	}
	
	
	private const int VACUALITE_ORE = 7265;
	private const int VACUALITE = 7266;
	private const int VACUALITE_FLOATING_STONE = 7267;
	
	
	private const int MIN_LEVEL = 60;
	private const int REQUIRED_COUNT = 50;
	
	public Q00618_IntoTheFlame()
	{
		Id=618;
		addStartNpc(KLEIN);
		addTalkId(HILDA, KLEIN);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(VACUALITE_ORE, VACUALITE);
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
			case "31540-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					break;
				}
				
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "31540-05.html":
			{
				if (!qs.isCond(4) || !hasQuestItems(player, VACUALITE))
				{
					htmltext = "31540-03.htm";
				}
				else
				{
					giveItems(player, VACUALITE_FLOATING_STONE, 1);
					qs.exitQuest(true, true);
					htmltext = evt;
				}
				break;
			}
			case "31271-02.html":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "31271-05.html":
			{
				if ((getQuestItemsCount(player, VACUALITE_ORE) >= REQUIRED_COUNT) && qs.isCond(3))
				{
					takeItems(player, VACUALITE_ORE, -1);
					giveItems(player, VACUALITE, 1);
					qs.setCond(4, true);
					htmltext = evt;
				}
				else
				{
					htmltext = "31271-03.html";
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
		if (npc.getId() == KLEIN)
		{
			if (qs.isCreated())
			{
				htmltext = (player.getLevel() < MIN_LEVEL) ? "31540-01.html" : "31540-02.htm";
			}
			else if (qs.isStarted())
			{
				htmltext = qs.isCond(4) ? "31540-04.html" : "31540-03.htm";
			}
		}
		else
		{
			switch (qs.getCond())
			{
				case 1:
				{
					htmltext = "31271-01.html";
					break;
				}
				case 2:
				{
					htmltext = "31271-03.html";
					break;
				}
				case 3:
				{
					htmltext = "31271-04.html";
					break;
				}
				case 4:
				{
					htmltext = "31271-06.html";
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isPet)
	{
		Player member = getRandomPartyMember(player, 2);
		if (member == null)
		{
			return;
		}
		
		if ((getQuestItemsCount(member, VACUALITE_ORE) >= REQUIRED_COUNT) || (getRandom(1000) >= MONSTERS[npc.getId()]))
		{
			return;
		}
		
		giveItems(member, VACUALITE_ORE, 1);
		if (getQuestItemsCount(member, VACUALITE_ORE) >= REQUIRED_COUNT)
		{
			getQuestState(member, false).setCond(3, true);
		}
		else
		{
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
