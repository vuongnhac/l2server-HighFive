#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00710_PathToBecomingALordGiran : Quest
{
	
	private const int SAUL = 35184;
	private const int GESTO = 30511;
	private const int FELTON = 30879;
	private const int CARGO_BOX = 32243;
	
	
	private static readonly int[] MOBS =
	{
		20832, 
		20833, 
		20835, 
		21602, 
		21603, 
		21604, 
		21605, 
		21606, 
		21607, 
		21608, 
		21609 
	};
	
	
	private const int FREIGHT_CHESTS_SEAL = 13014;
	private const int GESTOS_BOX = 13013;
	
	
	private const int GIRAN_CASTLE = 3;
	private const int GIRAN_FORT = 104; 
	private const int BOX_COUNT = 300;
	
	public Q00710_PathToBecomingALordGiran()
	{
		Id=710;
		addStartNpc(SAUL);
		addKillId(MOBS);
		addTalkId(SAUL, GESTO, FELTON, CARGO_BOX);
		registerQuestItems(FREIGHT_CHESTS_SEAL, GESTOS_BOX);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		Castle castle = Scene.Estates.getCastleById(GIRAN_CASTLE);
		if (getCastleOwner(castle) != player)
		{
			return null;
		}
		
		switch (evt)
		{
			case "35184-02.html":
			{
				return qs.isCreated() ? evt : null;
			}
			case "35184-03.html":
			{
				if (!qs.isCreated())
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "30511-02.html":
			{
				return qs.isCond(2) ? evt : null;
			}
			case "30511-03.html":
			{
				if (!qs.isCond(2))
				{
					return null;
				}
				
				qs.setCond(3);
				return evt;
			}
			case "30879-02.html":
			{
				if (!qs.isCond(3))
				{
					return null;
				}
				
				qs.setCond(4);
				return evt;
			}
			case "35184-07.html":
			{
				if (!qs.isCond(9))
				{
					return null;
				}
				
				if (castle.getSiege().isInProgress() || Scene.Estates.isTWInProgress())
				{
					return "35184-08.html";
				}
				
				if (hasIndependentFort())
				{
					return "35184-09.html";
				}
				
				NpcSay packet = new NpcSay(npc.getObjectId(), ChatType.NPC_SHOUT, npc.getId(), NpcStringId.S1_HAS_BECOME_THE_LORD_OF_THE_TOWN_OF_GIRAN_MAY_THERE_BE_GLORY_IN_THE_TERRITORY_OF_GIRAN);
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
		Player castleOwner = getCastleOwner(Scene.Estates.getCastleById(GIRAN_CASTLE));
		if (castleOwner == null)
		{
			return getNoQuestMsg(talker);
		}
		
		QuestState qs = getQuestState(talker, true);
		switch (npc.getId())
		{
			case SAUL:
			{
				return talkToSaul(talker, qs, castleOwner);
			}
			case GESTO:
			{
				return talkToGesto(talker, qs);
			}
			case FELTON:
			{
				if (qs.isCond(3))
				{
					return "30879-01.html";
				}
				
				return qs.isCond(4) ? "30879-03.html" : getNoQuestMsg(talker);
			}
			case CARGO_BOX:
			{
				if (!qs.isCond(4))
				{
					return qs.isCond(5) ? "32243-02.html" : getNoQuestMsg(talker);
				}
				
				qs.setCond(5);
				giveItems(talker, FREIGHT_CHESTS_SEAL, 1);
				return "32243-01.html";
			}
		}
		
		return getNoQuestMsg(talker);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isCond(7) || (getQuestItemsCount(killer, GESTOS_BOX) >= BOX_COUNT))
		{
			return;
		}
		
		giveItems(killer, GESTOS_BOX, 1);
		if (getQuestItemsCount(killer, GESTOS_BOX) >= BOX_COUNT)
		{
			qs.setCond(8);
		}
	}
	
	private string talkToSaul(Player talker, QuestState qs, Player castleOwner)
	{
		if (qs.isCond(1))
		{
			qs.setCond(2);
			return "35184-04.html";
		}
		
		if (qs.isCond(2))
		{
			return "35184-05.html";
		}
		
		if (qs.isCond(9))
		{
			return "35184-06.html";
		}
		
		if (!qs.isCond(0))
		{
			return getNoQuestMsg(talker);
		}
		
		if (castleOwner != talker)
		{
			qs.exitQuest(true);
			return "35184-00a.html";
		}
		
		return "35184-01.html";
	}
	
	private string talkToGesto(Player talker, QuestState qs)
	{
		if (qs.isCond(2))
		{
			return "30511-01.html";
		}
		
		if (qs.isCond(3) || qs.isCond(4))
		{
			return "30511-04.html";
		}
		
		if (qs.isCond(5))
		{
			if (!hasQuestItems(talker, FREIGHT_CHESTS_SEAL))
			{
				return getNoQuestMsg(talker);
			}
			
			takeItems(talker, FREIGHT_CHESTS_SEAL, -1);
			qs.setCond(7);
			return "30511-05.html";
		}
		
		if (qs.isCond(7))
		{
			return "30511-06.html";
		}
		
		if (qs.isCond(9))
		{
			return "30511-07.html";
		}
		
		if (!qs.isCond(8))
		{
			return getNoQuestMsg(talker);
		}
		
		
		if (getQuestItemsCount(talker, GESTOS_BOX) < BOX_COUNT)
		{
			return "30511-06.html";
		}
		
		takeItems(talker, GESTOS_BOX, -1);
		qs.setCond(9);
		return "30511-07.html";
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
		Fort fort = Scene.Estates.getFortById(GIRAN_FORT);
		return (fort != null) && (fort.getContractedCastleId() != GIRAN_CASTLE);
	}
}
