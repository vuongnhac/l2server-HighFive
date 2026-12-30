#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00634_InSearchOfFragmentsOfDimension : Quest
{
	
	private static readonly int[] DIMENSIONAL_GATE_KEEPER =
	{
		31494,
		31495,
		31496,
		31497,
		31498,
		31499,
		31500,
		31501,
		31502,
		31503,
		31504,
		31505,
		31506,
		31507
	};
	
	
	private const int DIMENSIONAL_FRAGMENT = 7079;
	
	
	private const int MIN_LEVEL = 20;
	
	
	private static readonly int[] MOBS =
	{
		21208, 
		21209, 
		21210, 
		21211, 
		21213, 
		21214, 
		21215, 
		21217, 
		21218, 
		21219, 
		21221, 
		21222, 
		21223, 
		21224, 
		21225, 
		21226, 
		21227, 
		21228, 
		21229, 
		21230, 
		21231, 
		21236, 
		21237, 
		21238, 
		21239, 
		21240, 
		21241, 
		21242, 
		21243, 
		21244, 
		21245, 
		21246, 
		21247, 
		21248, 
		21249, 
		21250, 
		21251, 
		21252, 
		21253, 
		21254, 
		21255, 
	};
	
	public Q00634_InSearchOfFragmentsOfDimension()
	{
		Id=634;
		addStartNpc(DIMENSIONAL_GATE_KEEPER);
		addTalkId(DIMENSIONAL_GATE_KEEPER);
		addKillId(MOBS);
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
			case "31494-02.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					break;
				}
				
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "31494-05.html":
			case "31494-06.html":
			{
				if (qs.isStarted())
				{
					htmltext = evt;
				}
				break;
			}
			case "31494-07.html":
			{
				if (qs.isStarted())
				{
					qs.exitQuest(true, true);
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
		if (qs.isCreated())
		{
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "31494-01.htm" : "31494-03.htm";
		}
		else if (qs.isStarted())
		{
			htmltext = "31494-04.html";
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(player, -1, 2, npc);
		if ((qs == null) || (getRandom(100) >= 10))
		{
			return;
		}
		
		
		giveItemRandomly(qs.getPlayer(), npc, DIMENSIONAL_FRAGMENT, (int) ((0.15 * npc.getLevel()) + 1.6), 0, 1, true);
	}
}
