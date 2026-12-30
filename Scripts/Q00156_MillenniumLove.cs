#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00156_MillenniumLove : Quest
{
	
	private const int LILITH = 30368;
	private const int BAENEDES = 30369;
	
	
	private const int LILITHS_LETTER = 1022;
	private const int THEONS_DIARY = 1023;
	private const int GREATER_COMP_SOULSHOUT_PACKAGE_NO_GRADE = 5250;
	
	
	private const int MIN_LEVEL = 15;
	
	public Q00156_MillenniumLove()
	{
		Id=156;
		addStartNpc(LILITH);
		addTalkId(LILITH, BAENEDES);
		registerQuestItems(LILITHS_LETTER, THEONS_DIARY);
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
			case "rylith_q0307_03.html":
			case "rylith_q0307_04.html":
			{
				htmltext = evt;
				break;
			}
			case "rylith_q0307_06.htm":
			{
				if (player.getLevel() >= MIN_LEVEL)
				{
					qs.startQuest();
					giveItems(player, LILITHS_LETTER, 1);
					htmltext = evt;
				}
				else
				{
					htmltext = "rylith_q0307_05.htm";
				}
				break;
			}
			case "master_baenedes_q0307_03.html":
			{
				if (qs.isCond(1) && hasQuestItems(player, LILITHS_LETTER))
				{
					takeItems(player, LILITHS_LETTER, -1);
					if (!hasQuestItems(player, THEONS_DIARY))
					{
						giveItems(player, THEONS_DIARY, 1);
					}
					
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "master_baenedes_q0307_04.html":
			{
				if (qs.isCond(1) && hasQuestItems(player, LILITHS_LETTER))
				{
					addExpAndSp(player, 3000, 0);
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
		if (npc.getId() == BAENEDES)
		{
			if (qs.isCond(1) && hasQuestItems(player, LILITHS_LETTER))
			{
				htmltext = "master_baenedes_q0307_02.html";
			}
			else if (qs.isCond(2) && hasQuestItems(player, THEONS_DIARY))
			{
				htmltext = "master_baenedes_q0307_05.html";
			}
			
			return htmltext;
		}
		
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = "rylith_q0307_02.htm";
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(1) && hasQuestItems(player, LILITHS_LETTER))
				{
					htmltext = "rylith_q0307_07.html";
				}
				else if (qs.isCond(2) && hasQuestItems(player, THEONS_DIARY))
				{
					giveItems(player, GREATER_COMP_SOULSHOUT_PACKAGE_NO_GRADE, 1);
					addExpAndSp(player, 3000, 0);
					qs.exitQuest(false, true);
					htmltext = "rylith_q0307_08.html";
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
