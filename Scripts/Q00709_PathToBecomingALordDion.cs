#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00709_PathToBecomingALordDion : Quest
{
	
	private const int CROSBY = 35142;
	private const int ROUKE = 31418;
	private const int SOPHYA = 30735;
	
	
	private const int BLOODY_AXE_AIDE = 27392;
	private static readonly int[] OL_MAHUMS =
	{
		20208, 
		20209, 
		20210, 
		20211, 
		BLOODY_AXE_AIDE
	};
	
	private static readonly int[] MANDRAGORAS =
	{
		20154, 
		20155, 
		20156 
	};
	
	
	private const int MANDRAGORA_ROOT = 13849;
	private const int BLOODY_AXE_BLACK_EPAULETTE = 13850;
	
	
	private const int DION_CASTLE = 2;
	private const int DION_FORT = 103; 
	private const int ROOT_COUNT = 100;
	
	public Q00709_PathToBecomingALordDion()
	{
		Id=709;
		addStartNpc(CROSBY);
		addKillId(OL_MAHUMS);
		addKillId(MANDRAGORAS);
		addTalkId(CROSBY, SOPHYA, ROUKE);
		registerQuestItems(BLOODY_AXE_BLACK_EPAULETTE, MANDRAGORA_ROOT);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		Castle castle = Scene.Estates.getCastleById(DION_CASTLE);
		Player castleOwner = getCastleOwner(castle);
		if (castleOwner == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "35142-02.html":
			{
				return qs.isCreated() && (castleOwner == player) ? evt : null;
			}
			case "35142-03.html":
			{
				if (!qs.isCreated() || (castleOwner != player))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "35142-06.html":
			{
				if (!isLordAvailable(2, qs, castleOwner))
				{
					return "35142-05a.html";
				}
				
				
				QuestState lordState = castleOwner.getQuestState(getName());
				lordState.set("confidant", Convert.ToString(player.getObjectId()));
				lordState.setCond(3);
				qs.setState(Phase.STARTED);
				return evt;
			}
			case "31418-02.html":
			{
				return isLordAvailable(3, qs, castleOwner) ? evt : "35142-05a.html";
			}
			case "31418-03.html":
			{
				if (!isLordAvailable(3, qs, castleOwner))
				{
					return "35142-05a.html";
				}
				
				castleOwner.getQuestState(getName()).setCond(4);
				return evt;
			}
			case "30735-02.html":
			{
				if (!qs.isCond(5))
				{
					return null;
				}
				
				qs.setCond(6);
				return evt;
			}
			case "30735-05.html":
			{
				if (!qs.isCond(7) || !hasQuestItems(player, BLOODY_AXE_BLACK_EPAULETTE))
				{
					return null;
				}
				
				takeItems(player, BLOODY_AXE_BLACK_EPAULETTE, -1);
				qs.setCond(8);
				return evt;
			}
			case "31418-05.html":
			{
				if (!isLordAvailable(8, qs, castleOwner))
				{
					return "35142-05a.html";
				}
				
				if (getQuestItemsCount(player, MANDRAGORA_ROOT) < ROOT_COUNT)
				{
					return "31418-04a.html";
				}
				
				takeItems(player, MANDRAGORA_ROOT, -1);
				castleOwner.getQuestState(getName()).setCond(9);
				return evt;
			}
			case "35142-10.html":
			{
				if (!qs.isCond(9) || (castleOwner != player))
				{
					return null;
				}
				
				if (castle.getSiege().isInProgress() || Scene.Estates.isTWInProgress())
				{
					return "35142-11.html";
				}
				
				if (hasIndependentFort())
				{
					return "35142-12.html";
				}
				
				NpcSay packet = new NpcSay(npc.getObjectId(), ChatType.NPC_SHOUT, npc.getId(), NpcStringId.S1_HAS_BECOME_LORD_OF_THE_TOWN_OF_DION_LONG_MAY_HE_REIGN);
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
		Player castleOwner = getCastleOwner(Scene.Estates.getCastleById(DION_CASTLE));
		if (castleOwner == null)
		{
			return getNoQuestMsg(talker);
		}
		
		QuestState qs = getQuestState(talker, true);
		switch (npc.getId())
		{
			case CROSBY:
			{
				return talkToCrosby(npc, talker, qs, castleOwner);
			}
			case ROUKE:
			{
				return talkToRouke(talker, qs, castleOwner);
			}
			case SOPHYA:
			{
				if (qs.isCond(5))
				{
					return "30735-01.html";
				}
				
				if (qs.isCond(6))
				{
					return "30735-03.html";
				}
				
				if (qs.isCond(7))
				{
					return "30735-04.html";
				}
				
				return qs.isCond(8) ? "30735-06.html" : getNoQuestMsg(talker);
			}
		}
		
		return getNoQuestMsg(talker);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if (qs == null)
		{
			return;
		}
		
		int npcId = npc.getId();
		if (qs.isCond(6) && OL_MAHUMS.Contains(npcId))
		{
			if (npcId != BLOODY_AXE_AIDE)
			{
				if (getRandom(9) == 0)
				{
					addSpawn(BLOODY_AXE_AIDE, npc, true, 300000);
				}
				
				return;
			}
			
			giveItems(killer, BLOODY_AXE_BLACK_EPAULETTE, 1);
			qs.setCond(7);
			return;
		}
		
		
		if (!qs.isStarted() || !qs.isCond(0) || !MANDRAGORAS.Contains(npcId))
		{
			return;
		}
		
		Player castleOwner = getCastleOwner(Scene.Estates.getCastleById(DION_CASTLE));
		if ((castleOwner == null) || !isLordAvailable(8, qs, castleOwner) || (getQuestItemsCount(killer, MANDRAGORA_ROOT) >= ROOT_COUNT))
		{
			return;
		}
		
		giveItems(killer, MANDRAGORA_ROOT, 1);
	}
	
	private string talkToCrosby(Npc npc, Player talker, QuestState qs, Player castleOwner)
	{
		if (qs.isCond(1))
		{
			qs.setCond(2);
			return "35142-04.html";
		}
		
		if (qs.isCond(2) || qs.isCond(3))
		{
			return "35142-04a.html";
		}
		
		if (qs.isCond(4))
		{
			qs.setCond(5);
			return "35142-07.html";
		}
		
		if (qs.isCond(5))
		{
			return "35142-07.html";
		}
		
		if (qs.isCond(9))
		{
			return "35142-09.html";
		}
		
		int cond = qs.getCond();
		if ((cond > 5) && (cond < 9))
		{
			return "35142-08.html";
		}
		
		if (cond != 0)
		{
			return getNoQuestMsg(talker);
		}
		
		if (castleOwner == talker)
		{
			return "35142-01.html";
		}
		
		
		if (isLordAvailable(2, qs, castleOwner))
		{
			return castleOwner.calculateDistance2D(npc) <= 200 ? "35142-05.html" : "35142-05a.html";
		}
		
		
		if (qs.isStarted())
		{
			return getNoQuestMsg(talker);
		}
		
		qs.exitQuest(true);
		return "35142-00a.html";
	}
	
	private string talkToRouke(Player talker, QuestState qs, Player castleOwner)
	{
		if (!qs.isStarted() || !qs.isCond(0))
		{
			return getNoQuestMsg(talker);
		}
		
		if (isLordAvailable(3, qs, castleOwner))
		{
			return castleOwner.getQuestState(getName()).getInt("confidant") == talker.getObjectId() ? "31418-01.html" : getNoQuestMsg(talker);
		}
		
		if (isLordAvailable(8, qs, castleOwner))
		{
			return getQuestItemsCount(talker, MANDRAGORA_ROOT) >= ROOT_COUNT ? "31418-04.html" : "31418-04a.html";
		}
		
		return isLordAvailable(9, qs, castleOwner) ? "31418-06.html" : getNoQuestMsg(talker);
	}
	
	private bool isLordAvailable(int cond, QuestState qs, Player castleOwner)
	{
		Player player = qs.getPlayer();
		if ((castleOwner == player) || (Scene.Estates.getCastleById(DION_CASTLE).getOwner() != player.getClan()))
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
		Fort fort = Scene.Estates.getFortById(DION_FORT);
		return (fort != null) && (fort.getContractedCastleId() != DION_CASTLE);
	}
}
