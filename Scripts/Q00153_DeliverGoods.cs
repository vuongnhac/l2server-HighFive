#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00153_DeliverGoods : Quest
{
	
	private const int JACKSON_ID = 30002;
	private const int SILVIA_ID = 30003;
	private const int ARNOLD_ID = 30041;
	private const int RANT_ID = 30054;
	
	
	private const int DELIVERY_LIST_ID = 1012;
	private const int HEAVY_WOOD_BOX_ID = 1013;
	private const int CLOTH_BUNDLE_ID = 1014;
	private const int CLAY_POT_ID = 1015;
	private const int JACKSONS_RECEIPT_ID = 1016;
	private const int SILVIAS_RECEIPT_ID = 1017;
	private const int RANTS_RECEIPT_ID = 1018;
	
	
	private const int SOULSHOT_NO_GRADE_ID = 1835; 
	private const int RING_OF_KNOWLEDGE_ID = 875;
	
	public Q00153_DeliverGoods()
	{
		Id=153;
		addStartNpc(ARNOLD_ID);
		addTalkId(JACKSON_ID, SILVIA_ID, ARNOLD_ID, RANT_ID);
		registerQuestItems(DELIVERY_LIST_ID, HEAVY_WOOD_BOX_ID, CLOTH_BUNDLE_ID, CLAY_POT_ID, JACKSONS_RECEIPT_ID, SILVIAS_RECEIPT_ID, RANTS_RECEIPT_ID);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || (npc.getId() != ARNOLD_ID) || !evt.equalsIgnoreCase("arnold_q0302_04.html"))
		{
			return null;
		}
		
		qs.startQuest();
		if (!hasQuestItems(player, DELIVERY_LIST_ID))
		{
			giveItems(player, DELIVERY_LIST_ID, 1);
		}
		
		if (!hasQuestItems(player, HEAVY_WOOD_BOX_ID))
		{
			giveItems(player, HEAVY_WOOD_BOX_ID, 1);
		}
		
		if (!hasQuestItems(player, CLOTH_BUNDLE_ID))
		{
			giveItems(player, CLOTH_BUNDLE_ID, 1);
		}
		
		if (!hasQuestItems(player, CLAY_POT_ID))
		{
			giveItems(player, CLAY_POT_ID, 1);
		}
		
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		int npcId = npc.getId();
		string htmltext = getNoQuestMsg(player);
		if (npcId == ARNOLD_ID)
		{
			switch (qs.getState())
			{
				case Phase.CREATED:
				{
					htmltext = (player.getLevel() >= 2) ? "arnold_q0302_03.htm" : "arnold_q0302_02.htm";
					break;
				}
				case Phase.STARTED:
				{
					if (qs.isCond(1))
					{
						htmltext = "arnold_q0302_05.html";
					}
					else if (qs.isCond(2) && hasQuestItems(player, JACKSONS_RECEIPT_ID, SILVIAS_RECEIPT_ID, RANTS_RECEIPT_ID))
					{
						takeItems(player, DELIVERY_LIST_ID, -1);
						takeItems(player, JACKSONS_RECEIPT_ID, -1);
						takeItems(player, SILVIAS_RECEIPT_ID, -1);
						takeItems(player, RANTS_RECEIPT_ID, -1);
						giveItems(player, RING_OF_KNOWLEDGE_ID, 2);
						addExpAndSp(player, 600, 0);
						qs.exitQuest(false);
						htmltext = "arnold_q0302_06.html";
					}
					break;
				}
				case Phase.COMPLETED:
				{
					htmltext = getAlreadyCompletedMsg(player);
					break;
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npcId)
			{
				case JACKSON_ID:
				{
					if (hasQuestItems(player, HEAVY_WOOD_BOX_ID))
					{
						takeItems(player, HEAVY_WOOD_BOX_ID, -1);
						if (!hasQuestItems(player, JACKSONS_RECEIPT_ID))
						{
							giveItems(player, JACKSONS_RECEIPT_ID, 1);
						}
						
						htmltext = "jackson_q0302_01.html";
					}
					else if (hasQuestItems(player, JACKSONS_RECEIPT_ID))
					{
						htmltext = "jackson_q0302_02.html";
					}
					break;
				}
				case SILVIA_ID:
				{
					if (hasQuestItems(player, CLOTH_BUNDLE_ID))
					{
						takeItems(player, CLOTH_BUNDLE_ID, -1);
						if (!hasQuestItems(player, SILVIAS_RECEIPT_ID))
						{
							giveItems(player, SILVIAS_RECEIPT_ID, 1);
						}
						
						giveItems(player, SOULSHOT_NO_GRADE_ID, 3);
						htmltext = "silvia_q0302_01.html";
					}
					else if (hasQuestItems(player, SILVIAS_RECEIPT_ID))
					{
						htmltext = "silvia_q0302_02.html";
					}
					break;
				}
				case RANT_ID:
				{
					if (hasQuestItems(player, CLAY_POT_ID))
					{
						takeItems(player, CLAY_POT_ID, -1);
						if (!hasQuestItems(player, RANTS_RECEIPT_ID))
						{
							giveItems(player, RANTS_RECEIPT_ID, 1);
						}
						
						htmltext = "rant_q0302_01.html";
					}
					else if (hasQuestItems(player, RANTS_RECEIPT_ID))
					{
						htmltext = "rant_q0302_02.html";
					}
					break;
				}
			}
			
			if (qs.isCond(1) && hasQuestItems(player, JACKSONS_RECEIPT_ID, SILVIAS_RECEIPT_ID, RANTS_RECEIPT_ID))
			{
				qs.setCond(2, true);
			}
		}
		
		return htmltext;
	}
}
