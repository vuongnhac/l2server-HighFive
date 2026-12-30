#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00360_PlunderTheirSupplies : Quest
{
	
	private const int COLEMAN = 30873;
	
	
	private const int MIN_LEVEL = 52;
	
	
	private static readonly Dictionary<int,int> MONSTER_DROP_CHANCES = new();
	
	
	private const int RECIPE_OF_SUPPLY = 5870;
	private const int SUPPLY_ITEMS = 5872;
	private const int SUSPICIOUS_DOCUMENT_PIECE = 5871;
	static Q00360_PlunderTheirSupplies()
 {
		MONSTER_DROP_CHANCES.Add(20666, 50); 
		MONSTER_DROP_CHANCES.Add(20669, 75); 
	}
	
	public Q00360_PlunderTheirSupplies()
	{
		Id=360;
		addStartNpc(COLEMAN);
		addTalkId(COLEMAN);
		addKillId(MONSTER_DROP_CHANCES.Keys.ToArray());
		registerQuestItems(SUPPLY_ITEMS, SUSPICIOUS_DOCUMENT_PIECE, RECIPE_OF_SUPPLY);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs == null)
		{
			return htmltext;
		}
		
		switch (evt)
		{
			case "guard_coleman_q0360_03.htm":
			case "guard_coleman_q0360_09.html":
			{
				htmltext = evt;
				break;
			}
			case "guard_coleman_q0360_04.htm":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "guard_coleman_q0360_10.html":
			{
				qs.exitQuest(false, true);
				htmltext = evt;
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
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() >= MIN_LEVEL) ? "guard_coleman_q0360_02.htm" : "guard_coleman_q0360_01.html";
				break;
			}
			case Phase.STARTED:
			{
				long supplyCount = getQuestItemsCount(player, SUPPLY_ITEMS);
				long recipeCount = getQuestItemsCount(player, RECIPE_OF_SUPPLY);
				if (supplyCount == 0)
				{
					if (recipeCount == 0)
					{
						htmltext = "guard_coleman_q0360_05.html";
					}
					else
					{
						giveAdena(player, (recipeCount * 6000), true);
						takeItems(player, RECIPE_OF_SUPPLY, -1);
						htmltext = "guard_coleman_q0360_08.html";
					}
				}
				else
				{
					if (recipeCount == 0)
					{
						giveAdena(player, ((supplyCount * 100) + 6000), true);
						takeItems(player, SUPPLY_ITEMS, -1);
						htmltext = "guard_coleman_q0360_06.html";
					}
					else
					{
						giveAdena(player, (((supplyCount * 100) + 6000) + (recipeCount * 6000)), true);
						takeItems(player, SUPPLY_ITEMS, -1);
						takeItems(player, RECIPE_OF_SUPPLY, -1);
						htmltext = "guard_coleman_q0360_07.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isPet)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isStarted() || !LocationUtil.checkIfInRange(1500, npc, killer, false))
		{
			return;
		}
		
		if (getRandom(100) < MONSTER_DROP_CHANCES[npc.getId()])
		{
			giveItems(killer, SUPPLY_ITEMS, 1);
			killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
		
		if (getRandom(100) < 10)
		{
			if (getQuestItemsCount(killer, SUSPICIOUS_DOCUMENT_PIECE) < 4)
			{
				giveItems(killer, SUSPICIOUS_DOCUMENT_PIECE, 1);
			}
			else
			{
				giveItems(killer, RECIPE_OF_SUPPLY, 1);
				takeItems(killer, SUSPICIOUS_DOCUMENT_PIECE, -1);
			}
			
			killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
