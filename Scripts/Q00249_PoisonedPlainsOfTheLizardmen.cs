#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00249_PoisonedPlainsOfTheLizardmen : Quest
{
	
	private const int MOUEN = 30196;
	private const int JOHNNY = 32744;
	
	
	private const int MIN_LEVEL = 82;
	
	public Q00249_PoisonedPlainsOfTheLizardmen()
	{
		Id=249;
		addStartNpc(MOUEN);
		addTalkId(MOUEN, JOHNNY);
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
			case "mouen_q0249_03.htm":
			case "johny_q0249_04.htm":
			{
				htmltext = evt;
				break;
			}
			case "mouen_q0249_04.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "johny_q0249_05.htm":
			{
				if (qs.isCond(1))
				{
					giveAdena(player, 83056, true);
					addExpAndSp(player, 477496, 58743);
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
		int npcId = npc.getId();
		string htmltext = getNoQuestMsg(player);
		if (npcId == MOUEN)
		{
			switch (qs.getState())
			{
				case Phase.CREATED:
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "mouen_q0249_01.htm" : "mouen_q0249_02.htm";
					break;
				}
				case Phase.STARTED:
				{
					if (qs.isCond(1))
					{
						htmltext = "mouen_q0249_05.htm";
					}
					break;
				}
				case Phase.COMPLETED:
				{
					htmltext = "mouen_q0249_06.htm";
					break;
				}
			}
		}
		else if (npcId == JOHNNY)
		{
			if (qs.isCond(1))
			{
				htmltext = "johny_q0249_01.htm";
			}
			else if (qs.isCompleted())
			{
				htmltext = "johny_q0249_03.htm";
			}
		}
		
		return htmltext;
	}
}
