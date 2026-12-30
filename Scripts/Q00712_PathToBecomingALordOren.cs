#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00712_PathToBecomingALordOren : Quest
{
	
	private const int BRASSEUR = 35226;
	private const int CROOP = 30676;
	private const int MARTY = 30169;
	private const int VALLERIA = 30176;
	
	
	private static readonly int[] OEL_MAHUMS =
	{
		20575, 
		20576 
	};
	
	
	private const int NEBULITE_ORB = 13851;
	
	
	private const int OREN_CASTLE = 4;
	private const int OREN_FORT = 105; 
	private const int ORB_COUNT = 300;
	
	public Q00712_PathToBecomingALordOren()
	{
		Id=712;
		addStartNpc(BRASSEUR, MARTY);
		addKillId(OEL_MAHUMS);
		addTalkId(BRASSEUR, CROOP, MARTY, VALLERIA);
		registerQuestItems(NEBULITE_ORB);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		Castle castle = Scene.Estates.getCastleById(OREN_CASTLE);
		Player castleOwner = getCastleOwner(castle);
		if (castleOwner == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "35226-02.html":
			{
				return qs.isCreated() && (castleOwner == player) ? evt : null;
			}
			case "35226-03.html":
			{
				if (!qs.isCreated() || (castleOwner != player))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "30676-02.html":
			{
				return qs.isCond(2) ? evt : null;
			}
			case "30676-03.html":
			{
				if (!qs.isCond(2))
				{
					return null;
				}
				
				qs.setCond(3);
				return evt;
			}
			case "30169-02.html":
			{
				if (!isLordAvailable(3, qs, castleOwner))
				{
					return null;
				}
				
				
				castleOwner.getQuestState(getName()).setCond(4);
				qs.setState(Phase.STARTED);
				return evt;
			}
			case "30176-02.html":
			{
				if (!isLordAvailable(4, qs, castleOwner))
				{
					return null;
				}
				
				castleOwner.getQuestState(getName()).setCond(5);
				qs.exitQuest(true);
				return evt;
			}
			case "30676-05.html":
			{
				if (!qs.isCond(5))
				{
					return null;
				}
				
				qs.setCond(6);
				return evt;
			}
			case "30676-07.html":
			{
				if (!qs.isCond(7) || (getQuestItemsCount(player, NEBULITE_ORB) < ORB_COUNT))
				{
					return null;
				}
				
				takeItems(player, NEBULITE_ORB, -1);
				qs.setCond(8);
				return evt;
			}
			case "35226-06.html":
			{
				if (!qs.isCond(8) || (castleOwner != player))
				{
					return null;
				}
				
				if (castle.getSiege().isInProgress() || Scene.Estates.isTWInProgress())
				{
					return "35226-07.html";
				}
				
				if (hasIndependentFort())
				{
					return "35226-08.html";
				}
				
				NpcSay packet = new NpcSay(npc.getObjectId(), ChatType.NPC_SHOUT, npc.getId(), NpcStringId.S1_HAS_BECOME_THE_LORD_OF_THE_TOWN_OF_OREN_MAY_THERE_BE_GLORY_IN_THE_TERRITORY_OF_OREN);
				packet.addStringParameter(player.getName());
				npc.broadcastPacket(packet);
				qs.exitQuest(true, true);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		Player castleOwner = getCastleOwner(Scene.Estates.getCastleById(OREN_CASTLE));
		if (castleOwner == null)
		{
			return getNoQuestMsg(talker);
		}
		
		QuestState qs = getQuestState(talker, true);
		switch (npc.getId())
		{
			case BRASSEUR:
			{
				return talkToBrasseur(talker, qs, castleOwner);
			}
			case CROOP:
			{
				return talkToCroop(talker, qs);
			}
			case MARTY:
			{
				if (!qs.isCond(0))
				{
					return getNoQuestMsg(talker);
				}
				
				return isLordAvailable(3, qs, castleOwner) ? "30169-01.html" : "30169-00.html";
			}
			case VALLERIA:
			{
				return qs.isStarted() && isLordAvailable(4, qs, castleOwner) ? "30176-01.html" : getNoQuestMsg(talker);
			}
		}
		
		return getNoQuestMsg(talker);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isCond(6) || (getQuestItemsCount(killer, NEBULITE_ORB) >= ORB_COUNT))
		{
			return;
		}
		
		giveItems(killer, NEBULITE_ORB, 1);
		if (getQuestItemsCount(killer, NEBULITE_ORB) >= ORB_COUNT)
		{
			qs.setCond(7);
		}
	}
	
	private string talkToBrasseur(Player talker, QuestState qs, Player castleOwner)
	{
		if (qs.isCond(1))
		{
			qs.setCond(2);
			return "35226-04.html";
		}
		
		if (qs.isCond(2))
		{
			return "35226-04.html";
		}
		
		if (qs.isCond(8))
		{
			return "35226-05.html";
		}
		
		if (!qs.isCond(0))
		{
			return getNoQuestMsg(talker);
		}
		
		if (castleOwner == talker)
		{
			return "35226-01.html";
		}
		
		
		if (qs.isStarted())
		{
			return getNoQuestMsg(talker);
		}
		
		qs.exitQuest(true);
		return "35226-00a.html";
	}
	
	private string talkToCroop(Player talker, QuestState qs)
	{
		if (qs.isCond(2))
		{
			return "30676-01.html";
		}
		
		if (qs.isCond(3) || qs.isCond(4))
		{
			return "30676-03.html";
		}
		
		if (qs.isCond(5))
		{
			return "30676-04.html";
		}
		
		if (qs.isCond(6))
		{
			return "30676-05.html";
		}
		
		if (qs.isCond(7))
		{
			return "30676-06.html";
		}
		
		return qs.isCond(8) ? "30676-08.html" : getNoQuestMsg(talker);
	}
	
	private bool isLordAvailable(int cond, QuestState qs, Player castleOwner)
	{
		Player player = qs.getPlayer();
		if ((castleOwner == player) || (Scene.Estates.getCastleById(OREN_CASTLE).getOwner() != player.getClan()))
		{
			return false;
		}
		
		QuestState lordState = castleOwner.getQuestState(getName());
		return (lordState != null) && lordState.isCond(cond);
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
		Fort fort = Scene.Estates.getFortById(OREN_FORT);
		return (fort != null) && (fort.getContractedCastleId() != OREN_CASTLE);
	}
}
