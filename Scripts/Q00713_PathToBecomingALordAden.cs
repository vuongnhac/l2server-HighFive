#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00713_PathToBecomingALordAden : Quest
{
	
	private const int LOGAN = 35274;
	private const int ORVEN = 30857;
	
	
	private static readonly int[] MOBS =
	{
		20666, 
		20669, 
		21345, 
		21371 
	};
	
	
	private const int ADEN_CASTLE = 5;
	private const int KILL_COUNT = 100;
	
	
	private static readonly int[] ADEN_FORTS =
	{
		106, 
		107 
	};
	
	public Q00713_PathToBecomingALordAden()
	{
		Id=713;
		addStartNpc(LOGAN);
		addKillId(MOBS);
		addTalkId(LOGAN, ORVEN);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		Castle castle = Scene.Estates.getCastleById(ADEN_CASTLE);
		if (getCastleOwner(castle) != player)
		{
			return null;
		}
		
		switch (evt)
		{
			case "35274-02.html":
			{
				if (!qs.isCreated())
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "30857-02.html":
			{
				return qs.isCond(1) ? evt : null;
			}
			case "30857-03.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				qs.setCond(2);
				return evt;
			}
			case "35274-05.html":
			{
				if (!qs.isCond(7))
				{
					return null;
				}
				
				if (castle.getSiege().isInProgress() || Scene.Estates.isTWInProgress())
				{
					return "35274-06.html";
				}
				
				if (hasIndependentFort())
				{
					return "35274-07.html";
				}
				
				NpcSay packet = new NpcSay(npc.getObjectId(), ChatType.NPC_SHOUT, npc.getId(), NpcStringId.S1_HAS_BECOME_THE_LORD_OF_THE_TOWN_OF_ADEN_MAY_THERE_BE_GLORY_IN_THE_TERRITORY_OF_ADEN);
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
		Player castleOwner = getCastleOwner(Scene.Estates.getCastleById(ADEN_CASTLE));
		if (castleOwner == null)
		{
			return getNoQuestMsg(player);
		}
		
		QuestState qs = getQuestState(player, true);
		if (npc.getId() == ORVEN)
		{
			if (qs.isCond(1))
			{
				return "30857-01.html";
			}
			
			if (qs.isCond(2))
			{
				return "30857-04.html";
			}
			
			return qs.isCond(7) ? "30857-06.html" : getNoQuestMsg(player);
		}
		
		if (qs.isCond(1))
		{
			return "35274-03.html";
		}
		
		if (qs.isCond(7))
		{
			return "35274-04.html";
		}
		
		if (!qs.isCond(0))
		{
			return getNoQuestMsg(player);
		}
		
		if (castleOwner == player)
		{
			return "35274-01.html";
		}
		
		qs.exitQuest(true);
		return "35274-00a.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isCond(2))
		{
			return;
		}
		
		int kills = qs.getInt("mobs") + 1;
		qs.set("mobs", Convert.ToString(kills));
		if (kills >= KILL_COUNT)
		{
			qs.setCond(7);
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
		foreach (int fortId in ADEN_FORTS)
		{
			Fort fort = Scene.Estates.getFortById(fortId);
			if ((fort != null) && (fort.getContractedCastleId() != ADEN_CASTLE))
			{
				return true;
			}
		}
		
		return false;
	}
}
