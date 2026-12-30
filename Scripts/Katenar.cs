#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Katenar : NpcScript
{
	
	private const int KATENAR = 32242;
	
	
	private const int SEALED_DOCUMENT = 9803;
	
	
	private Katenar()
	{
		addStartNpc(KATENAR);
		addTalkId(KATENAR);
		addGreetingId(KATENAR);
		addSpawnId(KATENAR);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		Npc npc0 = npc.getVariables().ObjectValue<Npc>("npc0");
		string htmltext = null;
		switch (evt)
		{
			case "GOOD_LUCK":
			{
				QuestState qs = player.getQuestState("Q00065_CertifiedSoulBreaker");
				if (qs.isMemoState(14))
				{
					if ((npc0 != null) && !npc.getVariables().getBoolean("SPAWNED", false))
					{
						npc0.getVariables().set("SPAWNED", false);
						npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.GOOD_LUCK);
					}
					
					npc.deleteMe();
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		Npc npc0 = npc.getVariables().ObjectValue<Npc>("npc0");
		switch (evt)
		{
			case "CREATED_50":
			{
				if ((npc0 != null) && !npc.getVariables().getBoolean("SPAWNED", false))
				{
					npc0.getVariables().set("SPAWNED", false);
				}
				
				npc.deleteMe();
				break;
			}
		}
	}
	
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = talker.getQuestState("Q00065_CertifiedSoulBreaker");
		string htmltext = getNoQuestMsg(talker);
		if(qs==null)return htmltext; int memoState = qs.getMemoState();
		switch (memoState)
		{
			case 12:
			{
				htmltext = "32242-01.html";
				break;
			}
			case 13:
			{
				Player player = npc.getVariables().ObjectValue<Player>("player0");
				if (player == talker)
				{
					qs.setMemoState(14);
					qs.setCond(13, true);
					htmltext = "32242-02.html";
				}
				else
				{
					qs.setMemoState(14);
					qs.setCond(13, true);
					htmltext = "32242-03.html";
				}
				
				if (!hasQuestItems(player, SEALED_DOCUMENT))
				{
					giveItems(player, SEALED_DOCUMENT, 1);
				}
				break;
			}
			case 14:
			{
				htmltext = "32242-04.html";
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("CREATED_50", 50000, npc);
		Player player = npc.getVariables().ObjectValue<Player>("player0");
		if (player != null)
		{
			npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.I_AM_LATE);
		}
	}
	
	
	
}
