#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00020_BringUpWithLove : Quest
{
	
	private const int TUNATUN = 31537;
	
	
	private const int INNOCENCE_JEWEL_OLD = 7185;
	private const int WATER_CRYSTAL = 9553;
	private const int BEAST_HANDLERS_WHIP = 15473;
	private const int INNOCENCE_JEWEL = 15533;
	
	
	private const int MIN_LEVEL = 82;
	
	public Q00020_BringUpWithLove()
	{
		Id=20;
		addStartNpc(TUNATUN);
		addTalkId(TUNATUN);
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
			case "31537-03.htm":
			case "31537-06.htm":
			case "31537-07.htm":
			case "31537-08.htm":
			case "31537-09.htm":
			case "31537-10.htm":
			case "31537-11.htm":
			case "31537-12.htm":
			case "31537-13.htm":
			{
				htmltext = evt;
				break;
			}
			case "31537-04.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					if (hasQuestItems(player, BEAST_HANDLERS_WHIP))
					{
						htmltext = "31537-05.htm";
					}
					else
					{
						giveItems(player, BEAST_HANDLERS_WHIP, 1);
						htmltext = evt;
					}
				}
				break;
			}
			case "31537-14.html":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "31537-17.html":
			{
				if (qs.isStarted() && (hasQuestItems(player, INNOCENCE_JEWEL) || hasQuestItems(player, INNOCENCE_JEWEL_OLD)))
				{
					giveItems(player, WATER_CRYSTAL, 1);
					takeItems(player, INNOCENCE_JEWEL, -1);
					takeItems(player, INNOCENCE_JEWEL_OLD, -1);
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
		switch (qs.getState())
		{
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(player);
				break;
			}
			case Phase.CREATED:
			{
				htmltext = player.getLevel() >= MIN_LEVEL ? "31537-01.htm" : "31537-02.html";
				break;
			}
			case Phase.STARTED:
			{
				htmltext = (hasQuestItems(player, INNOCENCE_JEWEL) || hasQuestItems(player, INNOCENCE_JEWEL_OLD)) ? "31537-16.html" : "31537-15.html";
				break;
			}
		}
		
		return htmltext;
	}
	
	public static void checkJewelOfInnocence(Player player)
	{
		QuestState qs = player.getQuestState("Q00020_BringUpWithLove");
		if ((qs != null) && qs.isCond(1) && !hasQuestItems(player, INNOCENCE_JEWEL) && !hasQuestItems(player, INNOCENCE_JEWEL_OLD) && (getRandom(100) < 5))
		{
			giveItems(player, INNOCENCE_JEWEL, 1);
			qs.setCond(2, true);
		}
	}
}
