#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10505_JewelOfValakas : Quest
{
	
	private const int KLEIN = 31540;
	
	
	private const int VALAKAS = 29028;
	
	
	private const int EMPTY_CRYSTAL = 21906;
	private const int FILLED_CRYSTAL_VALAKAS_ENERGY = 21908;
	private const int JEWEL_OF_VALAKAS = 21896;
	private const int VACUALITE_FLOATING_STONE = 7267;
	
	
	private const int MIN_LEVEL = 84;
	
	public Q10505_JewelOfValakas()
	{
		Id=10505;
		addStartNpc(KLEIN);
		addTalkId(KLEIN);
		addKillId(VALAKAS);
		registerQuestItems(EMPTY_CRYSTAL, FILLED_CRYSTAL_VALAKAS_ENERGY);
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCond(1) || !hasQuestItems(player, EMPTY_CRYSTAL))
		{
			return;
		}
		
		if (!LocationUtil.checkIfInRange(8000, npc, player, false))
		{
			return;
		}
		
		takeItems(player, EMPTY_CRYSTAL, -1);
		giveItems(player, FILLED_CRYSTAL_VALAKAS_ENERGY, 1);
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
		
		
		if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasQuestItems(player, VACUALITE_FLOATING_STONE))
		{
			return null;
		}
		
		switch (evt)
		{
			case "31540-05.htm":
			case "31540-06.htm":
			{
				return evt;
			}
			case "31540-07.html":
			{
				qs.startQuest();
				giveItems(player, EMPTY_CRYSTAL, 1);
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
					htmltext = "31540-02.html";
				}
				else if (!hasQuestItems(player, VACUALITE_FLOATING_STONE))
				{
					htmltext = "31540-04.html";
				}
				else
				{
					htmltext = "31540-01.htm";
				}
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(1))
				{
					
					if (hasQuestItems(player, EMPTY_CRYSTAL))
					{
						htmltext = "31540-08.html";
					}
					else
					{
						giveItems(player, EMPTY_CRYSTAL, 1);
						htmltext = "31540-09.html";
					}
				}
				else if (qs.isCond(2))
				{
					giveItems(player, JEWEL_OF_VALAKAS, 1);
					player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
					qs.exitQuest(false, true);
					htmltext = "31540-10.html";
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = "31540-03.html";
				break;
			}
		}
		
		return htmltext;
	}
}
