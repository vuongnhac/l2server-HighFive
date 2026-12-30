#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00714_PathToBecomingALordSchuttgart : Quest
{
	
	private const int AUGUST = 35555;
	private const int NEWYEAR = 31961;
	private const int YASHENI = 31958;
	
	
	private static readonly int[] MOBS =
	{
		22809, 
		22810, 
		22811, 
		22812 
	};
	
	
	private const int GOLEM_SHARD_PIECE = 17162;
	
	
	private const int SCHUTTGART_CASTLE = 9;
	private const int SCHUTTGART_FORT = 111; 
	private const int SHARD_COUNT = 300;
	
	public Q00714_PathToBecomingALordSchuttgart()
	{
		Id=714;
		addStartNpc(AUGUST);
		addTalkId(AUGUST, NEWYEAR, YASHENI);
		addKillId(MOBS);
		registerQuestItems(GOLEM_SHARD_PIECE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		Castle castle = Scene.Estates.getCastleById(SCHUTTGART_CASTLE);
		if (getCastleOwner(castle) != player)
		{
			return null;
		}
		
		switch (evt)
		{
			case "35555-02.html":
			{
				return qs.isCreated() ? evt : null;
			}
			case "35555-03.html":
			{
				if (!qs.isCreated())
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "35555-05.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				qs.setCond(2);
				return evt;
			}
			case "31961-02.html":
			{
				return qs.isCond(2) ? evt : null;
			}
			case "31961-03.html":
			{
				if (!qs.isCond(2))
				{
					return null;
				}
				
				qs.setCond(3);
				return evt;
			}
			case "31958-02.html":
			{
				if (!qs.isCond(4))
				{
					return null;
				}
				
				qs.setCond(5);
				return evt;
			}
			case "35555-08.html":
			{
				if (!qs.isCond(7))
				{
					return null;
				}
				
				if (castle.getSiege().isInProgress() || Scene.Estates.isTWInProgress())
				{
					return "35555-09.html";
				}
				
				if (hasIndependentFort())
				{
					return "35555-10.html";
				}
				
				NpcSay packet = new NpcSay(npc.getObjectId(), ChatType.NPC_SHOUT, npc.getId(), NpcStringId.S1_HAS_BECOME_THE_LORD_OF_THE_TOWN_OF_SCHUTTGART_MAY_THERE_BE_GLORY_IN_THE_TERRITORY_OF_SCHUTTGART);
				packet.addStringParameter(player.getName());
				npc.broadcastPacket(packet);
				qs.exitQuest(true, true);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		Player castleOwner = getCastleOwner(Scene.Estates.getCastleById(SCHUTTGART_CASTLE));
		if (castleOwner == null)
		{
			return getNoQuestMsg(player);
		}
		
		QuestState qs = getQuestState(player, true);
		switch (npc.getId())
		{
			case AUGUST:
			{
				return talkToAugust(player, qs, castleOwner);
			}
			case NEWYEAR:
			{
				if (qs.isCond(2))
				{
					return "31961-01.html";
				}
				
				return qs.isCond(3) ? checkPavelChain(player, qs) : getNoQuestMsg(player);
			}
			case YASHENI:
			{
				return talkToYasheni(player, qs);
			}
		}
		
		return getNoQuestMsg(player);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isCond(5) || (getQuestItemsCount(killer, GOLEM_SHARD_PIECE) >= SHARD_COUNT))
		{
			return;
		}
		
		giveItems(killer, GOLEM_SHARD_PIECE, 1);
		if (getQuestItemsCount(killer, GOLEM_SHARD_PIECE) >= SHARD_COUNT)
		{
			qs.setCond(6);
		}
	}
	
	private string talkToAugust(Player player, QuestState qs, Player castleOwner)
	{
		if (qs.isCond(1))
		{
			return "35555-04.html";
		}
		
		if (qs.isCond(2))
		{
			return "35555-06.html";
		}
		
		if (qs.isCond(7))
		{
			return "35555-07.html";
		}
		
		if (!qs.isCond(0))
		{
			return getNoQuestMsg(player);
		}
		
		if (castleOwner == player)
		{
			return "35555-01.html";
		}
		
		qs.exitQuest(true);
		return "35555-00a.html";
	}
	
	private string talkToYasheni(Player player, QuestState qs)
	{
		if (qs.isCond(4))
		{
			return "31958-01.html";
		}
		
		if (qs.isCond(5))
		{
			return "31958-03.html";
		}
		
		if (!qs.isCond(6) || (getQuestItemsCount(player, GOLEM_SHARD_PIECE) < SHARD_COUNT))
		{
			return getNoQuestMsg(player);
		}
		
		takeItems(player, GOLEM_SHARD_PIECE, -1);
		qs.setCond(7);
		return "31958-04.html";
	}
	
	
	private string checkPavelChain(Player player, QuestState qs)
	{
		if (!isCompleted(player, "Q00121_PavelTheGiant"))
		{
			return "31961-04c.html";
		}
		
		if (!isCompleted(player, "Q00114_ResurrectionOfAnOldManager"))
		{
			return "31961-04b.html";
		}
		
		if (!isCompleted(player, "Q00120_PavelsLastResearch"))
		{
			return "31961-04a.html";
		}
		
		qs.setCond(4);
		return "31961-04.html";
	}
	
	private static bool isCompleted(Player player, string questName)
	{
		QuestState qs = player.getQuestState(questName);
		return (qs != null) && qs.isCompleted();
	}
	
	private static Player getCastleOwner(Castle castle)
	{
		Clan owner = castle.getOwner();
		if (owner == null)
		{
			return null;
		}
		
		ClanMember leader = owner.getLeader();
		return leader == null ? null : leader.getPlayer();
	}
	
	
	private bool hasIndependentFort()
	{
		Fort fort = Scene.Estates.getFortById(SCHUTTGART_FORT);
		return (fort != null) && (fort.getContractedCastleId() != SCHUTTGART_CASTLE);
	}
}
