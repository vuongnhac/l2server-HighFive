#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00278_HomeSecurity : Quest
{
	
	private const int TUNATUN = 31537;
	
	
	private const int FARM_RAVAGER = 18905;
	private const int FARM_BANDIT = 18906;
	private const int BEAST_DEVOURER = 18907;
	
	
	private const int SEL_MAHUM_MANE = 15531;
	
	
	private const int ENCHANT_WEAPON_S = 959;
	private const int ENCHANT_ARMOR_S = 960;
	private const int HIGH_GRADE_WATER_ORE = 9553;
	
	
	private const int MIN_LEVEL = 82;
	private const int SEL_MAHUM_MANE_COUNT = 300;
	
	public Q00278_HomeSecurity()
	{
		Id=278;
		addStartNpc(TUNATUN);
		addTalkId(TUNATUN);
		addKillId(FARM_RAVAGER, FARM_BANDIT, BEAST_DEVOURER);
		registerQuestItems(SEL_MAHUM_MANE);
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
			case "31537-02.htm":
			{
				if (qs.isCreated())
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "31537-02.htm" : "31537-03.html";
				}
				break;
			}
			case "31537-04.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "31537-07.html":
			{
				
				if (!qs.isCond(2) || (getQuestItemsCount(player, SEL_MAHUM_MANE) < SEL_MAHUM_MANE_COUNT))
				{
					break;
				}
				
				int roll = getRandom(100);
				if (roll < 10)
				{
					giveItems(player, ENCHANT_ARMOR_S, 1);
				}
				else if (roll < 19)
				{
					giveItems(player, ENCHANT_ARMOR_S, 2);
				}
				else if (roll < 27)
				{
					giveItems(player, ENCHANT_ARMOR_S, 3);
				}
				else if (roll < 34)
				{
					giveItems(player, ENCHANT_ARMOR_S, 4);
				}
				else if (roll < 40)
				{
					giveItems(player, ENCHANT_ARMOR_S, 5);
				}
				else if (roll < 45)
				{
					giveItems(player, ENCHANT_ARMOR_S, 6);
				}
				else if (roll < 49)
				{
					giveItems(player, ENCHANT_ARMOR_S, 7);
				}
				else if (roll < 52)
				{
					giveItems(player, ENCHANT_ARMOR_S, 8);
				}
				else if (roll < 54)
				{
					giveItems(player, ENCHANT_ARMOR_S, 9);
				}
				else if (roll < 55)
				{
					giveItems(player, ENCHANT_ARMOR_S, 10);
				}
				else if (roll < 75)
				{
					giveItems(player, HIGH_GRADE_WATER_ORE, 1);
				}
				else if (roll < 90)
				{
					giveItems(player, HIGH_GRADE_WATER_ORE, 2);
				}
				else
				{
					giveItems(player, ENCHANT_WEAPON_S, 1);
				}
				
				qs.exitQuest(true, true);
				htmltext = evt;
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
			return "31537-01.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		
		return (getQuestItemsCount(player, SEL_MAHUM_MANE) >= SEL_MAHUM_MANE_COUNT) ? "31537-05.html" : "31537-06.html";
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(player, 1, 3, npc);
		if (qs == null)
		{
			return;
		}
		
		
		if (npc.getId() == FARM_RAVAGER)
		{
			int itemCount = (getRandom(1000) < 486) ? getRandom(6) + 1 : getRandom(5) + 1;
			if (giveItemRandomly(qs.getPlayer(), npc, SEL_MAHUM_MANE, itemCount, SEL_MAHUM_MANE_COUNT, 1, true))
			{
				qs.setCond(2, true);
			}
			return;
		}
		
		if (giveItemRandomly(qs.getPlayer(), npc, SEL_MAHUM_MANE, 1, SEL_MAHUM_MANE_COUNT, 0.085, true))
		{
			qs.setCond(2, true);
		}
	}
}
