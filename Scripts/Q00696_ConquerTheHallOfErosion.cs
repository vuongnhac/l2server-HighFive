#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00696_ConquerTheHallOfErosion : Quest
{
	
	private const int TEPIOS = 32603;
	
	
	private const int MARK_OF_KEUCEREUS_STAGE_1 = 13691;
	private const int MARK_OF_KEUCEREUS_STAGE_2 = 13692;
	
	
	private const int MIN_LEVEL = 80;
	private const int ATTACK_STAGE = 1;
	
	public Q00696_ConquerTheHallOfErosion()
	{
		Id=696;
		addStartNpc(TEPIOS);
		addTalkId(TEPIOS);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (!evt.Equals("32603-02.html"))
		{
			return null;
		}
		
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCreated() || (player.getLevel() < MIN_LEVEL))
		{
			return null;
		}
		
		
		if (getQuestItemsCount(player, MARK_OF_KEUCEREUS_STAGE_1) != 1)
		{
			return "32603-05.html";
		}
		
		if (Scene.Seed.getCurrentStage() != ATTACK_STAGE)
		{
			return "32603-03.html";
		}
		
		qs.startQuest();
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return player.getLevel() >= MIN_LEVEL ? "32603-01.htm" : "32603-00.html";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		if (qs.getInt("cohemenes") == 0)
		{
			return "32603-01a.html";
		}
		
		
		if (!hasQuestItems(player, MARK_OF_KEUCEREUS_STAGE_2))
		{
			giveItems(player, MARK_OF_KEUCEREUS_STAGE_2, 1);
		}
		
		qs.exitQuest(true, true);
		return "32603-04.html";
	}
}
