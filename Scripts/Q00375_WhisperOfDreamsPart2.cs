#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00375_WhisperOfDreamsPart2 : Quest
{
	
	private const int MANAKIA = 30515;
	
	
	private const int KARIK = 20629;
	private const int CAVE_HOWLER = 20624;
	
	
	private const int MYSTERIOUS_STONE = 5887;
	private const int SEALED_MYSTERIOUS_STONE = 5886;
	private const int KARIK_HORN = 5888;
	private const int CAVE_HOWLER_SKULL = 5889;
	
	
	private const int RECIPE_SEALED_DARK_CRYSTAL_ROBE = 5348;
	private const int RECIPE_SEALED_ROBE_OF_NIGHTMARE = 5350;
	private const int RECIPE_SEALED_MAJESTIC_ROBE = 5352;
	
	public Q00375_WhisperOfDreamsPart2()
	{
		Id=375;
		registerQuestItems(KARIK_HORN, CAVE_HOWLER_SKULL);
		addStartNpc(MANAKIA);
		addTalkId(MANAKIA);
		addKillId(KARIK, CAVE_HOWLER);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = evt;
		QuestState st = getQuestState(player, false);
		if (st == null)
		{
			return htmltext;
		}
		
		
		if (evt.Equals("30515-03.htm"))
		{
			st.startQuest();
		}
		else if (evt.Equals("30515-07.htm"))
		{
			st.exitQuest(true, true);
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = getNoQuestMsg(player);
		QuestState st = getQuestState(player, true);
		
		switch (st.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (!hasQuestItems(player, MYSTERIOUS_STONE) || (player.getLevel() < 60)) ? "30515-01.htm" : "30515-02.htm";
				break;
			}
			case Phase.STARTED:
			{
				if ((getQuestItemsCount(player, KARIK_HORN) >= 100) && (getQuestItemsCount(player, CAVE_HOWLER_SKULL) >= 100))
				{
					htmltext = "30515-05.htm";
					player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
					
					int random = getRandom(100);
					if (random < 34)
					{
						giveItems(player, RECIPE_SEALED_DARK_CRYSTAL_ROBE, 1);
					}
					else if (random < 67)
					{
						giveItems(player, RECIPE_SEALED_MAJESTIC_ROBE, 1);
					}
					else
					{
						giveItems(player, RECIPE_SEALED_ROBE_OF_NIGHTMARE, 1);
					}
					
					takeItems(player, KARIK_HORN, -1);
					takeItems(player, CAVE_HOWLER_SKULL, -1);
					takeItems(player, MYSTERIOUS_STONE, -1);
					takeItems(player, SEALED_MYSTERIOUS_STONE, -1);
				}
				else
				{
					htmltext = "30515-04.htm";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		Player partyMember = getRandomPartyMemberState(killer, Phase.STARTED);
		if (partyMember == null)
		{
			return;
		}
		
		switch (npc.getId())
		{
			case KARIK:
			{
				giveDrop(partyMember, KARIK_HORN, 25);
				break;
			}
			case CAVE_HOWLER:
			{
				giveDrop(partyMember, CAVE_HOWLER_SKULL, 20);
				break;
			}
		}
	}
	
	private void giveDrop(Player player, int itemId, int doubleChance)
	{
		long count = getQuestItemsCount(player, itemId);
		if (count >= 100)
		{
			return;
		}
		
		if (count == 99)
		{
			giveItems(player, itemId, 1);
			player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
		}
		else
		{
			giveItems(player, itemId, (getRandom(100) < doubleChance) ? 2 : 1);
			player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
