#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00155_FindSirWindawood : Quest
{
	
	private const int ABELLOS = 30042;
	private const int SIR_COLLIN_WINDAWOOD = 30311;
	
	
	private const int OFFICIAL_LETTER = 1019;
	private const int HASTE_POTION = 734;
	
	
	private const int MIN_LEVEL = 3;
	
	public Q00155_FindSirWindawood()
	{
		Id=155;
		addStartNpc(ABELLOS);
		addTalkId(ABELLOS, SIR_COLLIN_WINDAWOOD);
		registerQuestItems(OFFICIAL_LETTER);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && evt.equalsIgnoreCase("abel_q0305_04.htm"))
		{
			qs.startQuest();
			giveItems(player, OFFICIAL_LETTER, 1);
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (npc.getId() == SIR_COLLIN_WINDAWOOD)
		{
			if (qs.isStarted() && hasQuestItems(player, OFFICIAL_LETTER))
			{
				giveItems(player, HASTE_POTION, 1);
				qs.exitQuest(false, true);
				htmltext = "sir_collin_windawood_q0305_01.html";
			}
			
			return htmltext;
		}
		
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() >= MIN_LEVEL) ? "abel_q0305_03.htm" : "abel_q0305_02.htm";
				break;
			}
			case Phase.STARTED:
			{
				htmltext = "abel_q0305_05.html";
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(player);
				break;
			}
		}
		
		return htmltext;
	}
}
