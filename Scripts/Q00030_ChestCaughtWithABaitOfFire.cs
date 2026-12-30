#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00030_ChestCaughtWithABaitOfFire : Quest
{
	
	private const int LINNAEUS = 31577;
	private const int RUKAL = 30629;
	
	
	private const int RED_TREASURE_BOX = 6511;
	private const int RUKAL_MUSICAL = 7628;
	private const int PROTECTION_NECKLACE = 916;
	
	public Q00030_ChestCaughtWithABaitOfFire()
	{
		Id=30;
		addStartNpc(LINNAEUS);
		addTalkId(LINNAEUS, RUKAL);
		registerQuestItems(RUKAL_MUSICAL);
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
			case "31577-02.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "31577-04a.htm":
			{
				if (qs.isCond(1))
				{
					if (hasQuestItems(player, RED_TREASURE_BOX))
					{
						giveItems(player, RUKAL_MUSICAL, 1);
						takeItems(player, RED_TREASURE_BOX, 1);
						qs.setCond(2, true);
						htmltext = "31577-04.htm";
					}
					else
					{
						htmltext = "31577-04a.htm";
					}
				}
				break;
			}
			case "30629-02.htm":
			{
				if (qs.isCond(2))
				{
					if (hasQuestItems(player, RUKAL_MUSICAL))
					{
						giveItems(player, PROTECTION_NECKLACE, 1);
						qs.exitQuest(false, true);
						htmltext = "30629-03.htm";
					}
					else
					{
						htmltext = "30629-02.htm";
					}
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
		
		switch (qs.getState())
		{
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(player);
				break;
			}
			case Phase.CREATED:
			{
				if (npcId == LINNAEUS)
				{
					htmltext = "31577-00.htm";
					
					QuestState qs53 = player.getQuestState("Q00053_LinnaeusSpecialBait");
					if (qs53 != null)
					{
						htmltext = ((player.getLevel() >= 60) && qs53.isCompleted()) ? "31577-01.htm" : htmltext;
					}
				}
				break;
			}
			case Phase.STARTED:
			{
				if (npcId == LINNAEUS)
				{
					if (qs.isCond(1))
					{
						if (hasQuestItems(player, RED_TREASURE_BOX))
						{
							htmltext = "31577-03.htm";
						}
						else
						{
							htmltext = "31577-03a.htm";
						}
					}
					else if (qs.isCond(2))
					{
						htmltext = "31577-05.htm";
					}
				}
				else if (qs.isCond(2) && hasQuestItems(player, RUKAL_MUSICAL))
				{
					htmltext = "30629-01.htm";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
