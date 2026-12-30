#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10504_JewelOfAntharas : Quest
{
	
	private const int THEODRIC = 30755;
	
	
	private const int ANTHARAS = 29068;
	
	
	private const int CLEAR_CRYSTAL = 21905;
	private const int FILLED_CRYSTAL_ANTHARAS_ENERGY = 21907;
	private const int JEWEL_OF_ANTHARAS = 21898;
	private const int PORTAL_STONE = 3865;
	
	
	private const int MIN_LEVEL = 84;
	
	public Q10504_JewelOfAntharas()
	{
		Id=10504;
		addStartNpc(THEODRIC);
		addTalkId(THEODRIC);
		addKillId(ANTHARAS);
		registerQuestItems(CLEAR_CRYSTAL, FILLED_CRYSTAL_ANTHARAS_ENERGY);
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCond(1) || !hasQuestItems(player, CLEAR_CRYSTAL))
		{
			return;
		}
		
		if (!LocationUtil.checkIfInRange(8000, npc, player, false))
		{
			return;
		}
		
		takeItems(player, CLEAR_CRYSTAL, -1);
		giveItems(player, FILLED_CRYSTAL_ANTHARAS_ENERGY, 1);
		player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		qs.setCond(2, true);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		
		if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasQuestItems(player, PORTAL_STONE))
		{
			return null;
		}
		
		switch (evt)
		{
			case "30755-05.htm":
			case "30755-06.htm":
			{
				return evt;
			}
			case "30755-07.html":
			{
				qs.startQuest();
				giveItems(player, CLEAR_CRYSTAL, 1);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		executeForEachPlayer(killer, npc, isSummon, true, true);
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				if (player.getLevel() < MIN_LEVEL)
				{
					htmltext = "30755-02.html";
				}
				else if (!hasQuestItems(player, PORTAL_STONE))
				{
					htmltext = "30755-04.html";
				}
				else
				{
					htmltext = "30755-01.htm";
				}
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(1))
				{
					
					if (hasQuestItems(player, CLEAR_CRYSTAL))
					{
						htmltext = "30755-08.html";
					}
					else
					{
						giveItems(player, CLEAR_CRYSTAL, 1);
						htmltext = "30755-09.html";
					}
				}
				else if (qs.isCond(2))
				{
					giveItems(player, JEWEL_OF_ANTHARAS, 1);
					player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
					qs.exitQuest(false, true);
					htmltext = "30755-10.html";
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = "30755-03.html";
				break;
			}
		}
		
		return htmltext;
	}
}
