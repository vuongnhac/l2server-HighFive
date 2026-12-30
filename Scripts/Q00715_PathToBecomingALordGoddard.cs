#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00715_PathToBecomingALordGoddard : Quest
{
	
	private const int ALFRED = 35363;
	
	
	private const int WATER_SPIRIT_ASHUTAR = 25316;
	private const int FIRE_SPIRIT_NASTRON = 25306;
	
	
	private const int GODDARD_CASTLE = 7;
	private const int GODDARD_FORT = 109; 
	
	public Q00715_PathToBecomingALordGoddard()
	{
		Id=715;
		addStartNpc(ALFRED);
		addKillId(WATER_SPIRIT_ASHUTAR, FIRE_SPIRIT_NASTRON);
		addTalkId(ALFRED);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		Castle castle = Scene.Estates.getCastleById(GODDARD_CASTLE);
		if (getCastleOwner(castle) != player)
		{
			return null;
		}
		
		switch (evt)
		{
			case "35363-02.html":
			{
				return qs.isCreated() ? evt : null;
			}
			case "35363-03.html":
			{
				if (!qs.isCreated())
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "35363-04a.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				qs.setCond(3);
				return evt;
			}
			case "35363-04b.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				qs.setCond(2);
				return evt;
			}
			case "35363-08.html":
			{
				if (!qs.isCond(8) && !qs.isCond(9))
				{
					return null;
				}
				
				if (castle.getSiege().isInProgress() || Scene.Estates.isTWInProgress())
				{
					return "35363-09.html";
				}
				
				if (hasIndependentFort())
				{
					return "35363-10.html";
				}
				
				NpcSay packet = new NpcSay(npc.getObjectId(), ChatType.NPC_SHOUT, npc.getId(), NpcStringId.S1_HAS_BECOME_THE_LORD_OF_THE_TOWN_OF_GODDARD_MAY_THERE_BE_GLORY_IN_THE_TERRITORY_OF_GODDARD);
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
		Player castleOwner = getCastleOwner(Scene.Estates.getCastleById(GODDARD_CASTLE));
		if (castleOwner == null)
		{
			return getNoQuestMsg(talker);
		}
		
		QuestState qs = getQuestState(talker, true);
		if (qs.isCond(1))
		{
			return "35363-03.html";
		}
		
		if (qs.isCond(2))
		{
			return "35363-05b.html";
		}
		
		if (qs.isCond(3))
		{
			return "35363-05a.html";
		}
		
		
		if (qs.isCond(4))
		{
			qs.setCond(6);
			return "35363-06b.html";
		}
		
		if (qs.isCond(5))
		{
			qs.setCond(7);
			return "35363-06a.html";
		}
		
		if (qs.isCond(6))
		{
			return "35363-06b.html";
		}
		
		if (qs.isCond(7))
		{
			return "35363-06a.html";
		}
		
		if (qs.isCond(8) || qs.isCond(9))
		{
			return "35363-07.html";
		}
		
		if (!qs.isCond(0))
		{
			return getNoQuestMsg(talker);
		}
		
		if (castleOwner == talker)
		{
			return "35363-01.html";
		}
		
		qs.exitQuest(true);
		return "35363-00a.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if (qs == null)
		{
			return;
		}
		
		
		if (npc.getId() == FIRE_SPIRIT_NASTRON)
		{
			if (qs.isCond(2))
			{
				qs.setCond(4);
			}
			else if (qs.isCond(7))
			{
				qs.setCond(8);
			}
			
			return;
		}
		
		if (qs.isCond(3))
		{
			qs.setCond(5);
		}
		else if (qs.isCond(6))
		{
			qs.setCond(9);
		}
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
		Fort fort = Scene.Estates.getFortById(GODDARD_FORT);
		return (fort != null) && (fort.getContractedCastleId() != GODDARD_CASTLE);
	}
}
