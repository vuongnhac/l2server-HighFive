#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10272_LightFragment : Quest
{
	
	private const int ORBYU = 32560;
	private const int ARTIUS = 32559;
	private const int GINBY = 32566;
	private const int LELRIKIA = 32567;
	private const int LEKON = 32557;
	
	
	
	
	private static readonly Dictionary<int, int[]> MOBS = new();
	
	static Q10272_LightFragment()
 {
		MOBS.Add(22536, new int[]{348, 5, 4, 3, 4}); 
		MOBS.Add(22537, new int[]{133, 3, 1, 1, 1}); 
		MOBS.Add(22538, new int[]{548, 3, 1, 1, 1}); 
		MOBS.Add(22539, new int[]{600, 3, 1, 1, 1}); 
		MOBS.Add(22540, new int[]{250, 3, 1, 1, 1}); 
		MOBS.Add(22541, new int[]{293, 3, 1, 1, 1}); 
		MOBS.Add(22542, new int[]{323, 3, 3, 3, 2}); 
		MOBS.Add(22543, new int[]{355, 3, 1, 1, 1}); 
		MOBS.Add(22544, new int[]{476, 3, 1, 1, 1}); 
		MOBS.Add(22547, new int[]{  7, 3, 1, 1, 1}); 
		MOBS.Add(22596, new int[]{423, 3, 1, 1, 1}); 
	}
	
	
	
	private const int FRAGMENT_POWDER = 13853;
	private const int LIGHT_FRAGMENT_POWDER = 13854;
	private const int LIGHT_FRAGMENT = 13855;
	
	
	private const int MIN_LEVEL = 75;
	private const int POWDER_COUNT = 100;
	private const int GINBY_FEE = 10000;
	
	public Q10272_LightFragment()
	{
		Id=10272;
		addStartNpc(ORBYU);
		addTalkId(ORBYU, ARTIUS, GINBY, LELRIKIA, LEKON);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(FRAGMENT_POWDER, LIGHT_FRAGMENT_POWDER);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "32560-05.htm":
			{
				return qs.isCreated() && canStart(player) ? evt : null;
			}
			case "32559-02.html":
			{
				return qs.isCond(1) ? evt : null;
			}
			case "32559-05.html":
			case "32559-06.html":
			{
				return qs.isCond(2) ? evt : null;
			}
			case "32566-04.html":
			case "32566-06.html":
			case "32567-02.html":
			case "32567-03.html":
			{
				return qs.isCond(3) ? evt : null;
			}
			case "32559-11.html":
			{
				return qs.isCond(4) ? evt : null;
			}
			case "32557-02.html":
			{
				return qs.isCond(7) ? evt : null;
			}
			case "32560-06.html":
			{
				if (!qs.isCreated() || !canStart(player))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "32559-03.html":
			{
				return advance(qs, 1, 2, evt);
			}
			case "32559-07.html":
			{
				return advance(qs, 2, 3, evt);
			}
			case "32567-04.html":
			{
				return advance(qs, 3, 4, evt);
			}
			case "32559-12.html":
			{
				return advance(qs, 4, 5, evt);
			}
			case "pay":
			{
				if (!qs.isCond(3))
				{
					return null;
				}
				
				if (getQuestItemsCount(player, Inventory.ADENA_ID) < GINBY_FEE)
				{
					return "32566-04a.html";
				}
				
				takeItems(player, Inventory.ADENA_ID, GINBY_FEE);
				return "32566-05.html";
			}
			case "32557-03.html":
			{
				if (!qs.isCond(7))
				{
					return null;
				}
				
				if (getQuestItemsCount(player, LIGHT_FRAGMENT_POWDER) < POWDER_COUNT)
				{
					return "32557-04.html";
				}
				
				takeItems(player, LIGHT_FRAGMENT_POWDER, POWDER_COUNT);
				qs.set("wait", "1");
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		switch (npc.getId())
		{
			case ORBYU:
			{
				if (qs.isCompleted())
				{
					return "32560-04.html";
				}
				
				if (qs.isStarted())
				{
					return "32560-06.html";
				}
				
				if (player.getLevel() < MIN_LEVEL)
				{
					return "32560-03.html";
				}
				
				return canStart(player) ? "32560-01.htm" : "32560-02.html";
			}
			case ARTIUS:
			{
				return talkToArtius(player, qs);
			}
			case GINBY:
			{
				if (qs.isCond(1) || qs.isCond(2))
				{
					return "32566-02.html";
				}
				
				if (qs.isCond(3))
				{
					return "32566-01.html";
				}
				
				if (qs.isCond(4))
				{
					return "32566-09.html";
				}
				
				return qs.isCond(5) || qs.isCond(6) ? "32566-10.html" : getNoQuestMsg(player);
			}
			case LELRIKIA:
			{
				if (qs.isCond(3))
				{
					return "32567-01.html";
				}
				
				return qs.isCond(4) ? "32567-05.html" : getNoQuestMsg(player);
			}
			case LEKON:
			{
				if (qs.isCond(8))
				{
					return "32557-06.html";
				}
				
				if (!qs.isCond(7))
				{
					return getNoQuestMsg(player);
				}
				
				if (qs.getInt("wait") != 1)
				{
					return "32557-01.html";
				}
				
				qs.unset("wait");
				qs.setCond(8, true);
				giveItems(player, LIGHT_FRAGMENT, 1);
				return "32557-05.html";
			}
		}
		
		return getNoQuestMsg(player);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, 5, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		
		int[] drop = MOBS[npc.getId()];
		Player winner = qs.getPlayer();
		giveItems(winner, FRAGMENT_POWDER, getRandom(1000) < drop[0] ? getRandom(drop[1]) + drop[2] : getRandom(drop[3]) + drop[4]);
		winner.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
	
	private string talkToArtius(Player player, QuestState qs)
	{
		if (qs.isCompleted())
		{
			return "32559-19.html";
		}
		
		switch (qs.getCond())
		{
			case 1:
			{
				return "32559-01.html";
			}
			case 2:
			{
				return "32559-04.html";
			}
			case 3:
			{
				return "32559-08.html";
			}
			case 4:
			{
				return "32559-10.html";
			}
			case 5:
			{
				if (getQuestItemsCount(player, FRAGMENT_POWDER) < POWDER_COUNT)
				{
					return hasQuestItems(player, FRAGMENT_POWDER) ? "32559-14.html" : "32559-13.html";
				}
				
				qs.setCond(6, true);
				return "32559-15.html";
			}
			case 6:
			{
				if (getQuestItemsCount(player, LIGHT_FRAGMENT_POWDER) < POWDER_COUNT)
				{
					return "32559-16.html";
				}
				
				qs.setCond(7, true);
				return "32559-17.html";
			}
			case 8:
			{
				giveAdena(player, 556980, true);
				addExpAndSp(player, 1009016, 91363);
				qs.exitQuest(false, true);
				return "32559-18.html";
			}
		}
		
		
		return getNoQuestMsg(player);
	}
	
	private string advance(QuestState qs, int from, int to, string page)
	{
		if (!qs.isCond(from))
		{
			return null;
		}
		
		qs.setCond(to, true);
		return page;
	}
	
	private static bool canStart(Player player)
	{
		QuestState previous = player.getQuestState("Q10271_TheEnvelopingDarkness");
		return (player.getLevel() >= MIN_LEVEL) && (previous != null) && previous.isCompleted();
	}
}
