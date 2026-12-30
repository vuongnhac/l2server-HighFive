#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10267_JourneyToGracia : Quest
{
	
	private const int ORVEN = 30857;
	private const int KEUCEREUS = 32548;
	private const int PAPIKU = 32564;
	
	
	private const int LETTER = 13810;
	
	
	private const int MIN_LEVEL = 75;
	
	public Q10267_JourneyToGracia()
	{
		Id=10267;
		addStartNpc(ORVEN);
		addTalkId(ORVEN, KEUCEREUS, PAPIKU);
		registerQuestItems(LETTER);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "30857-02.htm":
			case "30857-03.htm":
			case "30857-04.html":
			case "30857-05.htm":
			{
				return qs.isCreated() && (player.getLevel() >= MIN_LEVEL) ? evt : null;
			}
			case "30857-06.html":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				giveItems(player, LETTER, 1);
				return evt;
			}
			case "32564-02.html":
			{
				
				if (!qs.isCond(1) || !hasQuestItems(player, LETTER))
				{
					return null;
				}
				
				qs.setCond(2, true);
				return evt;
			}
			case "32548-02.html":
			{
				if (!qs.isCond(2) || !hasQuestItems(player, LETTER))
				{
					return null;
				}
				
				giveAdena(player, 92500, true);
				addExpAndSp(player, 75480, 7570);
				qs.exitQuest(false, true);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		switch (npc.getId())
		{
			case ORVEN:
			{
				if (qs.isCompleted())
				{
					return "30857-0a.html";
				}
				
				if (qs.isStarted())
				{
					return "30857-07.html";
				}
				
				return player.getLevel() < MIN_LEVEL ? "30857-00.html" : "30857-01.htm";
			}
			case PAPIKU:
			{
				if (!qs.isStarted())
				{
					return getNoQuestMsg(player);
				}
				
				return qs.isCond(1) && hasQuestItems(player, LETTER) ? "32564-01.html" : "32564-03.html";
			}
			case KEUCEREUS:
			{
				if (qs.isCompleted())
				{
					return "32548-03.html";
				}
				
				return qs.isCond(2) && hasQuestItems(player, LETTER) ? "32548-01.html" : getNoQuestMsg(player);
			}
		}
		
		return getNoQuestMsg(player);
	}
}
