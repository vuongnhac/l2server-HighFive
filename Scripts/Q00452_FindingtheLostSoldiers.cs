#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00452_FindingtheLostSoldiers : Quest
{
	private const int JAKAN = 32773;
	private const int TAG_ID = 15513;
	private static readonly int[] SOLDIER_CORPSES =
	{
		32769,
		32770,
		32771,
		32772
	};
	
	public Q00452_FindingtheLostSoldiers()
	{
		Id=452;
		addStartNpc(JAKAN);
		addTalkId(JAKAN);
		addTalkId(SOLDIER_CORPSES);
		registerQuestItems(TAG_ID);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return getNoQuestMsg(player);
		}
		
		string htmltext = evt;
		if (npc.getId() == JAKAN)
		{
			if (evt.Equals("32773-3.htm"))
			{
				qs.startQuest();
			}
		}
		else if (qs.isCond(1))
		{
			
			if (getRandom(10) < 5)
			{
				giveItems(player, TAG_ID, 1);
				qs.setCond(2, true);
			}
			else
			{
				htmltext = "corpse-3.html";
			}
			
			npc.deleteMe();
		}
		else
		{
			htmltext = "corpse-3.html";
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (npc.getId() == JAKAN)
		{
			switch (qs.getState())
			{
				case Phase.CREATED:
				{
					htmltext = (player.getLevel() < 84) ? "32773-0.html" : "32773-1.htm";
					break;
				}
				case Phase.STARTED:
				{
					if (qs.isCond(1))
					{
						htmltext = "32773-4.html";
					}
					else if (qs.isCond(2))
					{
						htmltext = "32773-5.html";
						takeItems(player, TAG_ID, -1);
						giveAdena(player, 95200, true);
						addExpAndSp(player, 435024, 50366);
						qs.exitQuest(QuestFinishType.DAILY, true);
					}
					break;
				}
				case Phase.COMPLETED:
				{
					if (qs.isNowAvailable())
					{
						qs.setState(Phase.CREATED);
						htmltext = (player.getLevel() < 84) ? "32773-0.html" : "32773-1.htm";
					}
					else
					{
						htmltext = "32773-6.html";
					}
					break;
				}
			}
		}
		else if (qs.isCond(1))
		{
			htmltext = "corpse-1.html";
		}
		
		return htmltext;
	}
}
