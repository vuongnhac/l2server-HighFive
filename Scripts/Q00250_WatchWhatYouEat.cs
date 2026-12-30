#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00250_WatchWhatYouEat : Quest
{
	
	private const int SALLY = 32743;
	
	
	private const int MIN_LEVEL = 82;
	
	
	private static readonly int[][] MOBS =
	{
		
		new int[] { 18864, 15493 },
		new int[] { 18865, 15494 },
		new int[] { 18868, 15495 }
		
	};
	
	public Q00250_WatchWhatYouEat()
	{
		Id=250;
		addStartNpc(SALLY);
		addFirstTalkId(SALLY);
		addTalkId(SALLY);
		foreach (int[] mob in MOBS)
		{
			addKillId(mob[0]);
		}
		
		registerQuestItems(15493, 15494, 15495);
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
			case "cute_harry_q0250_02.htm":
			case "cute_harry_q0250_07.htm":
			case "cute_harry_q0250_08.htm":
			case "cute_harry_q0250_09.htm":
			case "32743-20.html":
			case "32743-21.html":
			case "32743-24.html":
			case "32743-25.html":
			case "32743-26.html":
			case "32743-27.html":
			{
				htmltext = evt;
				break;
			}
			case "cute_harry_q0250_03.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "32743-22.html":
			{
				htmltext = qs.isCompleted() ? "32743-23.html" : evt;
				break;
			}
			case "cute_harry_q0250_10.htm":
			{
				if (qs.isCond(2))
				{
					giveAdena(player, 135661, true);
					addExpAndSp(player, 698334, 76369);
					qs.exitQuest(false, true);
					htmltext = evt;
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
		if (npc.getId() != SALLY)
		{
			return htmltext;
		}
		
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() >= MIN_LEVEL) ? "cute_harry_q0250_01.htm" : "cute_harry_q0250_11.htm";
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(1))
				{
					htmltext = "cute_harry_q0250_04.htm";
				}
				else if (qs.isCond(2))
				{
					if (hasQuestItems(player, MOBS[0][1]) && hasQuestItems(player, MOBS[1][1]) && hasQuestItems(player, MOBS[2][1]))
					{
						htmltext = "cute_harry_q0250_05.htm";
						foreach (int[] items in MOBS)
						{
							takeItems(player, items[1], -1);
						}
					}
					else
					{
						htmltext = "cute_harry_q0250_06.htm";
					}
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = "cute_harry_q0250_12.htm";
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onFirstTalk(Npc npc, Player player)
	{
		if (npc.getId() == SALLY)
		{
			return "32743-20.html";
		}
		
		return null;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCond(1))
		{
			return;
		}
		
		int npcId = npc.getId();
		foreach (int[] mob in MOBS)
		{
			if ((npcId == mob[0]) && !hasQuestItems(player, mob[1]))
			{
				giveItems(player, mob[1], 1);
				player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
		}
		
		if (hasQuestItems(player, MOBS[0][1]) && hasQuestItems(player, MOBS[1][1]) && hasQuestItems(player, MOBS[2][1]))
		{
			qs.setCond(2, true);
		}
	}
}
