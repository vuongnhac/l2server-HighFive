#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10283_RequestOfIceMerchant : Quest
{
	
	private const int RAFFORTY = 32020;
	private const int KIER = 32022;
	private const int JINIA = 32760;
	
	
	private const int JINIA_LIFETIME = 180000;
	
	
	private bool isBusy = false;
	private int talker = 0;
	
	public Q10283_RequestOfIceMerchant()
	{
		Id=10283;
		addStartNpc(RAFFORTY);
		addTalkId(RAFFORTY, KIER, JINIA);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "32020-03.htm":
			{
				return (qs.isCreated() && canStart(player)) ? evt : null;
			}
			case "32020-04.htm":
			{
				if (!qs.isCreated() || !canStart(player))
				{
					return null;
				}
				
				qs.startQuest();
				qs.setMemoState(1);
				return evt;
			}
			case "32020-05.html":
			case "32020-06.html":
			{
				return qs.isMemoState(1) ? evt : null;
			}
			case "32020-07.html":
			{
				if (!qs.isMemoState(1))
				{
					return null;
				}
				
				qs.setMemoState(2);
				qs.setCond(2);
				return evt;
			}
			case "32022-02.html":
			{
				if (!qs.isMemoState(2))
				{
					return null;
				}
				
				if (isBusy)
				{
					
					return talker == player.getObjectId() ? evt : "32022-03.html";
				}
				
				isBusy = true;
				talker = player.getObjectId();
				qs.setCond(3);
				startScriptTimer("DESPAWN", JINIA_LIFETIME, addSpawn(JINIA, 104476, -107535, -3688, 44954, false, 0, false));
				return evt;
			}
			case "32760-02.html":
			case "32760-03.html":
			{
				return qs.isMemoState(2) ? evt : null;
			}
			case "32760-04.html":
			{
				if (!qs.isMemoState(2))
				{
					return null;
				}
				
				giveAdena(player, 190000, true);
				addExpAndSp(player, 627000, 50300);
				qs.exitQuest(false, true);
				startScriptTimer("DESPAWN", 2000, npc);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		
		if ("DESPAWN".Equals(evt))
		{
			isBusy = false;
			talker = 0;
			npc.deleteMe();
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		int npcId = npc.getId();
		if (qs.isCompleted())
		{
			switch (npcId)
			{
				case RAFFORTY:
				{
					return "32020-02.html";
				}
				case KIER:
				{
					return "32022-04.html";
				}
				case JINIA:
				{
					return "32760-06.html";
				}
			}
			
			return getNoQuestMsg(player);
		}
		
		if (qs.isCreated())
		{
			return canStart(player) ? "32020-01.htm" : "32020-08.htm";
		}
		
		switch (npcId)
		{
			case RAFFORTY:
			{
				if (qs.isMemoState(1))
				{
					return "32020-09.html";
				}
				
				return qs.isMemoState(2) ? "32020-10.html" : getNoQuestMsg(player);
			}
			case KIER:
			{
				return qs.isMemoState(2) ? "32022-01.html" : getNoQuestMsg(player);
			}
			case JINIA:
			{
				if (!qs.isMemoState(2))
				{
					return getNoQuestMsg(player);
				}
				
				return talker == player.getObjectId() ? "32760-01.html" : "32760-05.html";
			}
		}
		
		return getNoQuestMsg(player);
	}
	
	private static bool canStart(Player player)
	{
		QuestState previous = player.getQuestState("Q00115_TheOtherSideOfTruth");
		return (player.getLevel() >= 82) && (previous != null) && previous.isCompleted();
	}
}
