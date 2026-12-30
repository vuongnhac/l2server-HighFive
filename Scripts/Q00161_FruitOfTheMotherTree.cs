#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00161_FruitOfTheMotherTree : Quest
{
	
	private const int ANDELLIA = 30362;
	private const int THALIA = 30371;
	
	
	private const int ANDELLRIAS_LETTER = 1036;
	private const int MOTHERTREE_FRUIT = 1037;
	
	
	private const int MIN_LEVEL = 3;
	
	public Q00161_FruitOfTheMotherTree()
	{
		Id=161;
		addStartNpc(ANDELLIA);
		addTalkId(ANDELLIA, THALIA);
		registerQuestItems(ANDELLRIAS_LETTER, MOTHERTREE_FRUIT);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("andellria_q0312_04.htm"))
		{
			qs.startQuest();
			giveItems(player, ANDELLRIAS_LETTER, 1);
			return evt;
		}
		
		return evt.Equals("thalya_q0312_03.html") ? evt : null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (npc.getId() == THALIA)
		{
			if (qs.isCond(1) && hasQuestItems(player, ANDELLRIAS_LETTER))
			{
				takeItems(player, ANDELLRIAS_LETTER, -1);
				giveItems(player, MOTHERTREE_FRUIT, 1);
				qs.setCond(2, true);
				htmltext = "thalya_q0312_01.html";
			}
			else if (qs.isCond(2) && hasQuestItems(player, MOTHERTREE_FRUIT))
			{
				htmltext = "thalya_q0312_02.html";
			}
			
			return htmltext;
		}
		
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getRace() == Race.ELF) ? (player.getLevel() >= MIN_LEVEL) ? "andellria_q0312_03.htm" : "andellria_q0312_02.htm" : "andellria_q0312_00.htm";
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(1))
				{
					htmltext = "andellria_q0312_05.html";
				}
				else if (qs.isCond(2) && hasQuestItems(player, MOTHERTREE_FRUIT))
				{
					giveAdena(player, 1000, true);
					addExpAndSp(player, 1000, 0);
					qs.exitQuest(false, true);
					htmltext = "andellria_q0312_06.html";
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
