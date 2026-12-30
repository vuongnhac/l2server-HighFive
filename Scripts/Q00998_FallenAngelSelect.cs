#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00998_FallenAngelSelect : Quest
{
	
	private const int NATOOLS = 30894;
	
	
	private const int MIN_LEVEL = 38;
	
	public Q00998_FallenAngelSelect()
	{
		Id=998;
		setCustom(true);
		addStartNpc(NATOOLS);
		addTalkId(NATOOLS);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted() || !canChoose(player))
		{
			return null;
		}
		
		switch (evt)
		{
			case "30894-01.html":
			case "30894-02.html":
			case "30894-03.html":
			{
				return evt;
			}
			case "dawn":
			{
				beginBranch(qs, player, "Q00142_FallenAngelRequestOfDawn");
				return null;
			}
			case "dusk":
			{
				beginBranch(qs, player, "Q00143_FallenAngelRequestOfDusk");
				return null;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		if (!getQuestState(player, true).isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		return canChoose(player) ? "30894-01.html" : "30894-00.html";
	}
	
	private void beginBranch(QuestState qs, Player player, string questName)
	{
		Quest branch = Quest.All.FirstOrDefault(script=>script.Name==questName);
		if (branch == null)
		{
			return;
		}
		
		branch.getQuestState(player,true);
		branch.onEvent("30894-01.html", null, player);
		qs.setState(Phase.COMPLETED);
	}
	
	
	private static bool canChoose(Player player)
	{
		if (player.getLevel() < MIN_LEVEL)
		{
			return false;
		}
		
		QuestState shadowFox = player.getQuestState("Q00141_ShadowFoxPart3");
		if ((shadowFox == null) || !shadowFox.isCompleted())
		{
			return false;
		}
		
		return isUntouched(player, "Q00142_FallenAngelRequestOfDawn") && isUntouched(player, "Q00143_FallenAngelRequestOfDusk");
	}
	
	private static bool isUntouched(Player player, string questName)
	{
		QuestState qs = player.getQuestState(questName);
		return (qs == null) || qs.isCreated();
	}
}
