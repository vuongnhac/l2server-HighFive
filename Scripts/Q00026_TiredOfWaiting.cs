#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00026_TiredOfWaiting : Quest
{
	
	private const int ISAEL_SILVERSHADOW = 30655;
	private const int KITZKA = 31045;
	
	
	private const int DELIVERY_BOX = 17281;
	
	
	private const int LARGE_DRAGON_BONE = 17248;
	private const int WILL_OF_ANTHARAS = 17266;
	private const int SEALED_BLOOD_CRYSTAL = 17267;
	
	public Q00026_TiredOfWaiting()
	{
		Id=26;
		addStartNpc(ISAEL_SILVERSHADOW);
		addTalkId(ISAEL_SILVERSHADOW, KITZKA);
		registerQuestItems(DELIVERY_BOX);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return htmltext;
		}
		
		switch (evt)
		{
			case "30655-02.htm":
			case "30655-03.htm":
			case "30655-05.html":
			case "30655-06.html":
			case "31045-02.html":
			case "31045-03.html":
			case "31045-05.html":
			case "31045-06.html":
			case "31045-07.html":
			case "31045-08.html":
			case "31045-09.html":
			{
				htmltext = evt;
				break;
			}
			case "30655-04.html":
			{
				if (qs.isCreated())
				{
					giveItems(player, DELIVERY_BOX, 1);
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "31045-04.html":
			{
				if (qs.isStarted())
				{
					takeItems(player, DELIVERY_BOX, -1);
					htmltext = evt;
				}
				break;
			}
			case "31045-10.html":
			{
				if (qs.isStarted())
				{
					giveItems(player, LARGE_DRAGON_BONE, 1);
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
			case "31045-11.html":
			{
				if (qs.isStarted())
				{
					giveItems(player, WILL_OF_ANTHARAS, 1);
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
			case "31045-12.html":
			{
				if (qs.isStarted())
				{
					giveItems(player, SEALED_BLOOD_CRYSTAL, 1);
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
		
		int npcId = npc.getId();
		if (npcId == ISAEL_SILVERSHADOW)
		{
			if (qs.isCreated())
			{
				htmltext = (player.getLevel() >= 80) ? "30655-01.htm" : "30655-00.html";
			}
			else if (qs.isStarted())
			{
				htmltext = "30655-07.html";
			}
			else
			{
				htmltext = "30655-08.html";
			}
		}
		else if (npcId == KITZKA)
		{
			if (qs.isStarted())
			{
				htmltext = hasQuestItems(player, DELIVERY_BOX) ? "31045-01.html" : "31045-09.html";
			}
		}
		
		return htmltext;
	}
}
