#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Tunatun : NpcScript
{
	
	private const int TUNATUN = 31537;
	
	
	private const int BEAST_HANDLERS_WHIP = 15473;
	
	
	private const int MIN_LEVEL = 82;
	
	
	private Tunatun()
	{
		addStartNpc(TUNATUN);
		addGreetingId(TUNATUN);
		addTalkId(TUNATUN);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if ("Whip".Equals(evt))
		{
			if (hasQuestItems(player, BEAST_HANDLERS_WHIP))
			{
				return "31537-01.html";
			}
			
			QuestState qs = player.getQuestState("Q00020_BringUpWithLove");
			int playerLevel = player.getLevel();
			if ((qs == null) && (playerLevel < MIN_LEVEL))
			{
				return "31537-02.html";
			}
			else if ((qs != null) || (playerLevel >= MIN_LEVEL))
			{
				giveItems(player, BEAST_HANDLERS_WHIP, 1);
				return "31537-03.html";
			}
		}
		
		return evt;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}
	
	
	
}
