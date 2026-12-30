#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00356_DigUpTheSeaOfSpores : Quest
{
	
	private const int GAUEN = 30717;
	
	
	private const int CARNIVORE_SPORE = 5865;
	private const int HERBIVOROUS_SPORE = 5866;
	
	
	private const int MIN_LEVEL = 43;
	
	
	private const int ROTTING_TREE = 20558;
	private const int SPORE_ZOMBIE = 20562;
	private static readonly Dictionary<int, Double> MONSTER_DROP_CHANCES = new();
	static Q00356_DigUpTheSeaOfSpores()
 {
		MONSTER_DROP_CHANCES.Add(ROTTING_TREE, 0.73);
		MONSTER_DROP_CHANCES.Add(SPORE_ZOMBIE, 0.94);
	}
	
	public Q00356_DigUpTheSeaOfSpores()
	{
		Id=356;
		addStartNpc(GAUEN);
		addTalkId(GAUEN);
		addKillId(ROTTING_TREE, SPORE_ZOMBIE);
		registerQuestItems(HERBIVOROUS_SPORE, CARNIVORE_SPORE);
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
			case "magister_gauen_q0356_03.htm":
			case "magister_gauen_q0356_04.htm":
			case "magister_gauen_q0356_05.htm":
			case "magister_gauen_q0356_11.html":
			case "magister_gauen_q0356_15.html":
			{
				htmltext = evt;
				break;
			}
			case "magister_gauen_q0356_06.htm":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "magister_gauen_q0356_12.html":
			{
				addExpAndSp(player, 31850, 0);
				takeItems(player, CARNIVORE_SPORE, -1);
				takeItems(player, HERBIVOROUS_SPORE, -1);
				htmltext = evt;
				break;
			}
			case "magister_gauen_q0356_19.html":
			{
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
			case "magister_gauen_q0356_14.html":
			{
				addExpAndSp(player, 45500, 2600);
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
			case "FINISH":
			{
				int value = getRandom(100);
				int adena = 0;
				if (value < 20)
				{
					adena = 44000;
					htmltext = "magister_gauen_q0356_16.html";
				}
				else if (value < 70)
				{
					adena = 20950;
					htmltext = "magister_gauen_q0356_17.html";
				}
				else
				{
					adena = 10400;
					htmltext = "magister_gauen_q0356_18.html";
				}
				
				giveAdena(player, adena, true);
				qs.exitQuest(true, true);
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
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "magister_gauen_q0356_02.htm" : "magister_gauen_q0356_01.htm";
		}
		else if (qs.isStarted())
		{
			bool hasAllHerbSpores = (getQuestItemsCount(player, HERBIVOROUS_SPORE) >= 50);
			bool hasAllCarnSpores = (getQuestItemsCount(player, CARNIVORE_SPORE) >= 50);
			if (hasAllHerbSpores && hasAllCarnSpores)
			{
				htmltext = "magister_gauen_q0356_10.html";
			}
			else if (hasAllCarnSpores)
			{
				htmltext = "magister_gauen_q0356_09.html";
			}
			else if (hasAllHerbSpores)
			{
				htmltext = "magister_gauen_q0356_08.html";
			}
			else
			{
				htmltext = "magister_gauen_q0356_07.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			return;
		}
		
		int dropItem = ((npc.getId() == ROTTING_TREE) ? HERBIVOROUS_SPORE : CARNIVORE_SPORE);
		int otherItem = ((dropItem == HERBIVOROUS_SPORE) ? CARNIVORE_SPORE : HERBIVOROUS_SPORE);
		if (!giveItemRandomly(killer, npc, dropItem, 1, 50, MONSTER_DROP_CHANCES[npc.getId()], true))
		{
			return;
		}
		
		
		if (getQuestItemsCount(killer, dropItem) < 50)
		{
			return;
		}
		
		qs.setCond((getQuestItemsCount(killer, otherItem) >= 50) ? 3 : 2, true);
	}
}
