#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00112_WalkOfFate : Quest
{
	
	private const int LIVINA = 30572;
	private const int KARUDA = 32017;
	
	
	private const int SCROLL_ENCHANT_ARMOR_D_GRADE = 956;
	
	
	private const int MIN_LEVEL = 20;
	
	public Q00112_WalkOfFate()
	{
		Id=112;
		addStartNpc(LIVINA);
		addTalkId(LIVINA, KARUDA);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || (player.getLevel() < MIN_LEVEL))
		{
			return null;
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "seer_livina_q0112_0104.htm":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "karuda_q0112_0201.html":
			{
				if (!qs.isCond(1))
				{
					break;
				}
				
				giveAdena(player, 22308, true);
				addExpAndSp(player, 112876, 5774);
				giveItems(player, SCROLL_ENCHANT_ARMOR_D_GRADE, 1);
				qs.exitQuest(false, true);
				htmltext = evt;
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
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() < MIN_LEVEL) ? "seer_livina_q0112_0103.html" : "seer_livina_q0112_0101.htm";
				break;
			}
			case Phase.STARTED:
			{
				switch (npc.getId())
				{
					case LIVINA:
					{
						htmltext = "seer_livina_q0112_0105.html";
						break;
					}
					case KARUDA:
					{
						htmltext = "karuda_q0112_0101.html";
						break;
					}
				}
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
