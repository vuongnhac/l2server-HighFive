#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00708_PathToBecomingALordGludio : Quest
{
	
	private const int SAYRES = 35100;
	private const int PINTER = 30298;
	private const int BATHIS = 30332;
	
	
	private const int HEADLESS_KNIGHT = 20280;
	private static readonly int[] MOBS =
	{
		20045, 
		20051, 
		20099, 
		HEADLESS_KNIGHT
	};
	
	
	private const int COKES = 1879;
	private const int IRON_ORE = 1869;
	private const int ANIMAL_SKIN = 1867;
	private const int VARNISH = 1865;
	private const int HEADLESS_KNIGHT_ARMOR = 13848;
	
	
	private const int GLUDIO_CASTLE = 1;
	
	
	private static readonly int[] GLUDIO_FORTS =
	{
		101, 
		102 
	};
	
	public Q00708_PathToBecomingALordGludio()
	{
		Id=708;
		addStartNpc(SAYRES);
		addKillId(MOBS);
		addTalkId(SAYRES, PINTER, BATHIS);
		registerQuestItems(HEADLESS_KNIGHT_ARMOR);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		Castle castle = Scene.Estates.getCastleById(GLUDIO_CASTLE);
		Player castleOwner = getCastleOwner(castle);
		if (castleOwner == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "35100-02.html":
			{
				return qs.isCreated() && (castleOwner == player) ? evt : null;
			}
			case "35100-03.html":
			{
				if (!qs.isCreated() || (castleOwner != player))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "35100-05.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				qs.setCond(2);
				return evt;
			}
			case "35100-08.html":
			{
				if (!isLordAvailable(2, qs, castleOwner))
				{
					return "35100-05a.html";
				}
				
				
				QuestState lordState = castleOwner.getQuestState(getName());
				lordState.set("confidant", Convert.ToString(player.getObjectId()));
				lordState.setCond(3);
				qs.setState(Phase.STARTED);
				return evt;
			}
			case "30298-02.html":
			{
				return isLordAvailable(3, qs, castleOwner) ? evt : "30298-03a.html";
			}
			case "30298-03.html":
			{
				if (!isLordAvailable(3, qs, castleOwner))
				{
					return "30298-03a.html";
				}
				
				castleOwner.getQuestState(getName()).setCond(4);
				return evt;
			}
			case "30332-02.html":
			{
				if (!qs.isCond(5))
				{
					return null;
				}
				
				qs.setCond(6);
				return evt;
			}
			case "30332-05.html":
			{
				if (!qs.isCond(7) || !hasQuestItems(player, HEADLESS_KNIGHT_ARMOR))
				{
					return null;
				}
				
				takeItems(player, HEADLESS_KNIGHT_ARMOR, -1);
				qs.setCond(8);
				npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_SHOUT, npc.getId(), NpcStringId.LISTEN_YOU_VILLAGERS_OUR_LIEGE_WHO_WILL_SOON_BECOME_A_LORD_HAS_DEFEATED_THE_HEADLESS_KNIGHT_YOU_CAN_NOW_REST_EASY));
				return evt;
			}
			case "30298-05.html":
			{
				if (!isLordAvailable(8, qs, castleOwner))
				{
					return "30298-03a.html";
				}
				
				if (!hasSupplies(player))
				{
					return "30298-04a.html";
				}
				
				takeItems(player, ANIMAL_SKIN, 100);
				takeItems(player, VARNISH, 100);
				takeItems(player, IRON_ORE, 100);
				takeItems(player, COKES, 50);
				castleOwner.getQuestState(getName()).setCond(9);
				return evt;
			}
			case "35100-12.html":
			{
				if (!qs.isCond(9) || (castleOwner != player))
				{
					return null;
				}
				
				if (castle.getSiege().isInProgress() || Scene.Estates.isTWInProgress())
				{
					return "35100-13.html";
				}
				
				if (hasIndependentFort())
				{
					return "35100-14.html";
				}
				
				NpcSay packet = new NpcSay(npc.getObjectId(), ChatType.NPC_SHOUT, npc.getId(), NpcStringId.S1_HAS_BECOME_LORD_OF_THE_TOWN_OF_GLUDIO_LONG_MAY_HE_REIGN);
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
		Player castleOwner = getCastleOwner(Scene.Estates.getCastleById(GLUDIO_CASTLE));
		if (castleOwner == null)
		{
			return getNoQuestMsg(talker);
		}
		
		QuestState qs = getQuestState(talker, true);
		switch (npc.getId())
		{
			case SAYRES:
			{
				return talkToSayres(npc, talker, qs, castleOwner);
			}
			case PINTER:
			{
				return talkToPinter(talker, qs, castleOwner);
			}
			case BATHIS:
			{
				if (qs.isCond(5))
				{
					return "30332-01.html";
				}
				
				if (qs.isCond(6))
				{
					return "30332-03.html";
				}
				
				return qs.isCond(7) ? "30332-04.html" : getNoQuestMsg(talker);
			}
		}
		
		return getNoQuestMsg(talker);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isCond(6))
		{
			return;
		}
		
		if (npc.getId() != HEADLESS_KNIGHT)
		{
			if (getRandom(9) == 0)
			{
				addSpawn(HEADLESS_KNIGHT, npc, true, 300000);
			}
			
			return;
		}
		
		giveItems(killer, HEADLESS_KNIGHT_ARMOR, 1);
		qs.setCond(7);
	}
	
	private string talkToSayres(Npc npc, Player talker, QuestState qs, Player castleOwner)
	{
		if (qs.isCond(1))
		{
			return "35100-04.html";
		}
		
		if (qs.isCond(2))
		{
			return "35100-06.html";
		}
		
		if (qs.isCond(4))
		{
			qs.setCond(5);
			return "35100-09.html";
		}
		
		if (qs.isCond(5))
		{
			return "35100-10.html";
		}
		
		if (qs.isCond(9))
		{
			return "35100-11.html";
		}
		
		int cond = qs.getCond();
		if ((cond > 5) && (cond < 9))
		{
			return "35100-08.html";
		}
		
		if (cond != 0)
		{
			return getNoQuestMsg(talker);
		}
		
		if (castleOwner == talker)
		{
			return "35100-01.html";
		}
		
		
		if (isLordAvailable(2, qs, castleOwner))
		{
			return castleOwner.calculateDistance2D(npc) <= 200 ? "35100-07.html" : "35100-05a.html";
		}
		
		if (qs.isStarted())
		{
			return "35100-08a.html";
		}
		
		qs.exitQuest(true);
		return "35100-00a.html";
	}
	
	private string talkToPinter(Player talker, QuestState qs, Player castleOwner)
	{
		if (!qs.isStarted() || !qs.isCond(0))
		{
			return getNoQuestMsg(talker);
		}
		
		if (isLordAvailable(3, qs, castleOwner))
		{
			return castleOwner.getQuestState(getName()).getInt("confidant") == talker.getObjectId() ? "30298-01.html" : getNoQuestMsg(talker);
		}
		
		if (isLordAvailable(8, qs, castleOwner))
		{
			return hasSupplies(talker) ? "30298-04.html" : "30298-04a.html";
		}
		
		return isLordAvailable(9, qs, castleOwner) ? "30298-06.html" : getNoQuestMsg(talker);
	}
	
	private bool isLordAvailable(int cond, QuestState qs, Player castleOwner)
	{
		Player player = qs.getPlayer();
		if ((castleOwner == player) || (Scene.Estates.getCastleById(GLUDIO_CASTLE).getOwner() != player.getClan()))
		{
			return false;
		}
		
		QuestState lordState = castleOwner.getQuestState(getName());
		return (lordState != null) && lordState.isCond(cond);
	}
	
	private bool hasSupplies(Player player)
	{
		return (getQuestItemsCount(player, ANIMAL_SKIN) >= 100) && (getQuestItemsCount(player, VARNISH) >= 100) && (getQuestItemsCount(player, IRON_ORE) >= 100) && (getQuestItemsCount(player, COKES) >= 50);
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
		foreach (int fortId in GLUDIO_FORTS)
		{
			Fort fort = Scene.Estates.getFortById(fortId);
			if ((fort != null) && (fort.getContractedCastleId() != GLUDIO_CASTLE))
			{
				return true;
			}
		}
		
		return false;
	}
}
