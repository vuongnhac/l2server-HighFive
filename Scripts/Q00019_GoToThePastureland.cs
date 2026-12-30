#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00019_GoToThePastureland : Quest
{
	
	private const int VLADIMIR = 31302;
	private const int TUNATUN = 31537;
	
	
	private const int VEAL = 15532;
	private const int YOUNG_WILD_BEAST_MEAT = 7547;
	
	public Q00019_GoToThePastureland()
	{
		Id=19;
		addStartNpc(VLADIMIR);
		addTalkId(VLADIMIR, TUNATUN);
		registerQuestItems(VEAL);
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
			case "31302-02.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= 82))
				{
					qs.startQuest();
					giveItems(player, VEAL, 1);
					htmltext = evt;
				}
				break;
			}
			case "31537-02.html":
			{
				if (!qs.isCond(1))
				{
					break;
				}
				
				if (hasQuestItems(player, YOUNG_WILD_BEAST_MEAT))
				{
					takeItems(player, YOUNG_WILD_BEAST_MEAT, 1);
					giveAdena(player, 50000, true);
					addExpAndSp(player, 136766, 12688);
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				else if (hasQuestItems(player, VEAL))
				{
					giveAdena(player, 147200, true);
					addExpAndSp(player, 385040, 75250);
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				else
				{
					htmltext = "31537-03.html";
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
		int npcId = npc.getId();
		if (npcId == VLADIMIR)
		{
			switch (qs.getState())
			{
				case Phase.CREATED:
				{
					if (player.getLevel() >= 82)
					{
						htmltext = "31302-01.htm";
					}
					else
					{
						htmltext = "31302-03.html";
					}
					break;
				}
				case Phase.STARTED:
				{
					htmltext = "31302-04.html";
					break;
				}
				case Phase.COMPLETED:
				{
					htmltext = getAlreadyCompletedMsg(player);
					break;
				}
			}
		}
		else if ((npcId == TUNATUN) && qs.isCond(1))
		{
			htmltext = "31537-01.html";
		}
		
		return htmltext;
	}
}
