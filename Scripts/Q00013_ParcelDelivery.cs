#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00013_ParcelDelivery : Quest
{
	
	private const int FUNDIN = 31274;
	private const int VULCAN = 31539;
	
	
	private const int PACKAGE = 7263;
	
	public Q00013_ParcelDelivery()
	{
		Id=13;
		addStartNpc(FUNDIN);
		addTalkId(FUNDIN, VULCAN);
		registerQuestItems(PACKAGE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = evt;
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("31274-02.html"))
		{
			if (!qs.isCreated() || (player.getLevel() < 74))
			{
				return null;
			}
			
			qs.startQuest();
			giveItems(player, PACKAGE, 1);
		}
		else if (evt.Equals("31539-01.html"))
		{
			if (!qs.isCond(1))
			{
				return null;
			}
			
			if (hasQuestItems(player, PACKAGE))
			{
				giveAdena(player, 157834, true);
				addExpAndSp(player, 589092, 58794);
				qs.exitQuest(false, true);
			}
			else
			{
				htmltext = "31539-02.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		int npcId = npc.getId();
		
		switch (qs.getState())
		{
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(player);
				break;
			}
			case Phase.CREATED:
			{
				if (npcId == FUNDIN)
				{
					htmltext = (player.getLevel() >= 74) ? "31274-00.htm" : "31274-01.html";
				}
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(1))
				{
					if (npcId == FUNDIN)
					{
						htmltext = "31274-03.html";
					}
					else if ((npcId == VULCAN) && hasQuestItems(player, PACKAGE))
					{
						htmltext = "31539-00.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
}
