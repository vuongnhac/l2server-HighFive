#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00716_PathToBecomingALordRune : Quest
{
	
	private const int FREDERICK = 35509;
	private const int AGRIPEL = 31348;
	private const int INNOCENTIN = 31328;
	
	
	
	private static readonly int[] PAGANS = new int[(22176 - 22136) + 2];
	static Q00716_PathToBecomingALordRune()
 {
		for (int i = 0; i < (PAGANS.Length - 1); i++)
		{
			PAGANS[i] = 22136 + i;
		}
		
		PAGANS[PAGANS.Length - 1] = 22194; 
	}
	
	
	private const int RUNE_CASTLE = 8;
	private const int RUNE_FORT = 110; 
	private const int PAGAN_COUNT = 100;
	
	public Q00716_PathToBecomingALordRune()
	{
		Id=716;
		addStartNpc(FREDERICK);
		addKillId(PAGANS);
		addTalkId(FREDERICK, AGRIPEL, INNOCENTIN);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		Player castleOwner = getCastleOwner();
		if (castleOwner == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "35509-02.html":
			{
				return qs.isCreated() && (castleOwner == player) ? evt : null;
			}
			case "35509-03.html":
			{
				if (!qs.isCreated() || (castleOwner != player))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "31348-02.html":
			{
				return qs.isCond(2) ? evt : null;
			}
			case "31348-03.html":
			{
				if (!qs.isCond(2))
				{
					return null;
				}
				
				qs.setCond(3);
				return evt;
			}
			case "35509-08.html":
			{
				QuestState lordState = getLordState(qs, castleOwner, 4);
				if (lordState == null)
				{
					return "35509-07a.html";
				}
				
				
				lordState.set("confidant", Convert.ToString(player.getObjectId()));
				lordState.setCond(5);
				qs.setState(Phase.STARTED);
				return evt;
			}
			case "31328-02.html":
			{
				return getLordState(qs, castleOwner, 5) == null ? "31328-00a.html" : evt;
			}
			case "31328-03.html":
			{
				QuestState lordState = getLordState(qs, castleOwner, 5);
				if (lordState == null)
				{
					return "31328-00a.html";
				}
				
				lordState.setCond(6);
				return evt;
			}
			case "31348-05.html":
			case "31348-06.html":
			{
				return qs.isCond(7) ? evt : null;
			}
			case "31348-08.html":
			{
				
				if (!qs.isCond(7) || (qs.getInt("paganCount") < PAGAN_COUNT))
				{
					return null;
				}
				
				qs.setCond(8);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		Player castleOwner = getCastleOwner();
		if (castleOwner == null)
		{
			return getNoQuestMsg(player);
		}
		
		QuestState qs = getQuestState(player, true);
		switch (npc.getId())
		{
			case FREDERICK:
			{
				return talkToFrederick(npc, player, qs, castleOwner);
			}
			case AGRIPEL:
			{
				if (qs.isCond(2))
				{
					return "31348-01.html";
				}
				
				if (qs.isCond(7))
				{
					return qs.getInt("paganCount") >= PAGAN_COUNT ? "31348-07.html" : "31348-04.html";
				}
				
				return qs.isCond(8) ? "31348-09.html" : getNoQuestMsg(player);
			}
			case INNOCENTIN:
			{
				if (!qs.isStarted() || !qs.isCond(0))
				{
					return getNoQuestMsg(player);
				}
				
				QuestState lordState = getLordState(qs, castleOwner, 5);
				if (lordState == null)
				{
					return "31328-00a.html";
				}
				
				return lordState.getInt("confidant") == player.getObjectId() ? "31328-01.html" : "31328-00.html";
			}
		}
		
		return getNoQuestMsg(player);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isStarted() || !qs.isCond(0))
		{
			return;
		}
		
		Player castleOwner = getCastleOwner();
		if (castleOwner == null)
		{
			return;
		}
		
		
		QuestState lordState = getLordState(qs, castleOwner, 7);
		if (lordState == null)
		{
			return;
		}
		
		int slain = lordState.getInt("paganCount");
		if (slain < PAGAN_COUNT)
		{
			lordState.set("paganCount", Convert.ToString(slain + 1));
		}
	}
	
	private string talkToFrederick(Npc npc, Player player, QuestState qs, Player castleOwner)
	{
		switch (qs.getCond())
		{
			case 1:
			{
				if (!isCompleted(player, "Q00025_HidingBehindTheTruth") || !isCompleted(player, "Q00021_HiddenTruth"))
				{
					return "35509-03.html";
				}
				
				qs.setCond(2);
				return "35509-04.html";
			}
			case 2:
			{
				return "35509-04a.html";
			}
			case 3:
			{
				qs.setCond(4);
				return "35509-05.html";
			}
			case 4:
			{
				return "35509-06.html";
			}
			case 5:
			{
				return "35509-09.html";
			}
			case 6:
			{
				qs.setCond(7);
				return "35509-10.html";
			}
			case 7:
			{
				return "35509-11.html";
			}
			case 8:
			{
				return crownLord(npc, player, qs, castleOwner);
			}
		}
		
		if (castleOwner == player)
		{
			return "35509-01.html";
		}
		
		
		if (getLordState(qs, castleOwner, 4) != null)
		{
			return castleOwner.calculateDistance2D(npc) <= 200 ? "35509-07.html" : "35509-07a.html";
		}
		
		if (qs.isStarted())
		{
			return "35509-00b.html";
		}
		
		qs.exitQuest(true);
		return "35509-00a.html";
	}
	
	private string crownLord(Npc npc, Player player, QuestState qs, Player castleOwner)
	{
		if (castleOwner != player)
		{
			return getNoQuestMsg(player);
		}
		
		if (Scene.Estates.getCastleById(RUNE_CASTLE).getSiege().isInProgress() || Scene.Estates.isTWInProgress())
		{
			return "35509-13.html";
		}
		
		if (hasIndependentFort())
		{
			return "35509-14.html";
		}
		
		NpcSay packet = new NpcSay(npc.getObjectId(), ChatType.NPC_SHOUT, npc.getId(), NpcStringId.S1_HAS_BECOME_THE_LORD_OF_THE_TOWN_OF_RUNE_MAY_THERE_BE_GLORY_IN_THE_TERRITORY_OF_RUNE);
		packet.addStringParameter(player.getName());
		npc.broadcastPacket(packet);
		qs.exitQuest(true, true);
		return "35509-12.html";
	}
	
	
	private QuestState getLordState(QuestState qs, Player castleOwner, int cond)
	{
		if (castleOwner == qs.getPlayer())
		{
			return null;
		}
		
		QuestState lordState = castleOwner.getQuestState(getName());
		return ((lordState != null) && lordState.isCond(cond)) ? lordState : null;
	}
	
	private static bool isCompleted(Player player, string questName)
	{
		QuestState qs = player.getQuestState(questName);
		return (qs != null) && qs.isCompleted();
	}
	
	private Player getCastleOwner()
	{
		Clan owner = Scene.Estates.getCastleById(RUNE_CASTLE).getOwner();
		if (owner == null)
		{
			return null;
		}
		
		ClanMember leader = owner.getLeader();
		return leader == null ? null : leader.getPlayer();
	}
	
	
	private bool hasIndependentFort()
	{
		Fort fort = Scene.Estates.getFortById(RUNE_FORT);
		return (fort != null) && (fort.getContractedCastleId() != RUNE_CASTLE);
	}
}
