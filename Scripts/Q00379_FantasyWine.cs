#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00379_FantasyWine : Quest
{
	
	private const int HARLAN = 30074;
	
	
	private static readonly ItemHolder LEAF_OF_EUCALYPTUS = new ItemHolder(5893, 80);
	private static readonly ItemHolder STONE_OF_CHILL = new ItemHolder(5894, 100);
	private const int OLD_WINE_15_YEAR = 5956;
	private const int OLD_WINE_30_YEAR = 5957;
	private const int OLD_WINE_60_YEAR = 5958;
	
	
	private const int ENKU_ORC_CHAMPION = 20291;
	private const int ENKU_ORC_SHAMAN = 20292;
	
	
	private const int MIN_LEVEL = 20;
	
	public Q00379_FantasyWine()
	{
		Id=379;
		addStartNpc(HARLAN);
		addTalkId(HARLAN);
		addKillId(ENKU_ORC_CHAMPION, ENKU_ORC_SHAMAN);
		registerQuestItems(LEAF_OF_EUCALYPTUS.getId(), STONE_OF_CHILL.getId());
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
			case "hitsran_q0379_03.htm":
			case "hitsran_q0379_04.htm":
			case "hitsran_q0379_05.html":
			{
				htmltext = evt;
				break;
			}
			case "hitsran_q0379_06.htm":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "hitsran_q0379_11.html":
			{
				if (hasAllItems(player, true, LEAF_OF_EUCALYPTUS, STONE_OF_CHILL))
				{
					int random = getRandom(10);
					int item;
					if (random < 3)
					{
						item = OLD_WINE_15_YEAR;
						htmltext = evt;
					}
					else if (random < 9)
					{
						item = OLD_WINE_30_YEAR;
						htmltext = "hitsran_q0379_12.html";
					}
					else
					{
						item = OLD_WINE_60_YEAR;
						htmltext = "hitsran_q0379_13.html";
					}
					
					giveItems(player, item, 1);
					takeAllItems(player, LEAF_OF_EUCALYPTUS, STONE_OF_CHILL);
					qs.exitQuest(true, true);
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
		if (qs.isCreated())
		{
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "hitsran_q0379_02.htm" : "hitsran_q0379_01.html";
		}
		else if (qs.isStarted())
		{
			bool hasLeafOfEucalyptus = hasItem(player, LEAF_OF_EUCALYPTUS);
			bool hasStoneOfChill = hasItem(player, STONE_OF_CHILL);
			if (!hasLeafOfEucalyptus && !hasStoneOfChill)
			{
				htmltext = "hitsran_q0379_07.html";
			}
			else if (hasLeafOfEucalyptus && !hasStoneOfChill)
			{
				htmltext = "hitsran_q0379_08.html";
			}
			else if (!hasLeafOfEucalyptus)
			{
				htmltext = "hitsran_q0379_09.html";
			}
			else
			{
				htmltext = "hitsran_q0379_10.html";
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
		
		ItemHolder dropItem = ((npc.getId() == ENKU_ORC_CHAMPION) ? LEAF_OF_EUCALYPTUS : STONE_OF_CHILL);
		ItemHolder otherItem = ((dropItem == LEAF_OF_EUCALYPTUS) ? STONE_OF_CHILL : LEAF_OF_EUCALYPTUS);
		giveItemRandomly(killer, npc, dropItem.getId(), 1, dropItem.getCount(), 1, true);
		
		if ((getQuestItemsCount(killer, dropItem.getId()) >= dropItem.getCount()) && hasItem(killer, otherItem))
		{
			qs.setCond(2, true);
		}
	}
}
