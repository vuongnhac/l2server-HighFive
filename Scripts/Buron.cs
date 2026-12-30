#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Buron : NpcScript
{
	private const int BURON = 32345;
	private const int HELMET = 9669;
	private const int TUNIC = 9670;
	private const int PANTS = 9671;
	private const int DARION_BADGE = 9674;
	
	
	public Buron()
	{
		addGreetingId(BURON);
		addStartNpc(BURON);
		addTalkId(BURON);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext;
		if ("Rumor".equalsIgnoreCase(evt))
		{
			htmltext = "32345-" + Scene.Hellbound.getLevel() + "r.htm";
		}
		else
		{
			if (Scene.Hellbound.getLevel() < 2)
			{
				htmltext = "32345-lowlvl.htm";
			}
			else
			{
				if (getQuestItemsCount(player, DARION_BADGE) >= 10)
				{
					takeItems(player, DARION_BADGE, 10);
					if (evt.equalsIgnoreCase("Tunic"))
					{
						player.addItem(ItemProcessType.QUEST, TUNIC, 1, npc, true);
					}
					else if (evt.equalsIgnoreCase("Helmet"))
					{
						player.addItem(ItemProcessType.QUEST, HELMET, 1, npc, true);
					}
					else if (evt.equalsIgnoreCase("Pants"))
					{
						player.addItem(ItemProcessType.QUEST, PANTS, 1, npc, true);
					}
					
					htmltext = null;
				}
				else
				{
					htmltext = "32345-noitems.htm";
				}
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		getQuestState(player, true);
		switch (Scene.Hellbound.getLevel())
		{
			case 1:
			{
				return "32345-01.htm";
			}
			case 2:
			case 3:
			case 4:
			{
				return "32345-02.htm";
			}
			default:
			{
				return "32345-01a.htm";
			}
		}
	}
}
