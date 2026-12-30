#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00511_AwlUnderFoot : Quest
{
	private const long REENTERTIME = 14400000;
	
	private const long RAID_SPAWN_DELAY = 120000;
	
	private Dictionary<int, FortDungeon> _fortDungeons = new(21);
	
	
	private const int DL_MARK = 9797;
	
	
	private const int KNIGHT_EPALUETTE = 9912;
	
	
	private static readonly int[] RAIDS1 =
	{
		25572,
		25575,
		25578
	};
	private static readonly int[] RAIDS2 =
	{
		25579,
		25582,
		25585,
		25588
	};
	private static readonly int[] RAIDS3 =
	{
		25589,
		25592,
		25593
	};
	
	
	private static readonly Dictionary<int, int[]> MARK_REWARD = new();
	static Q00511_AwlUnderFoot()
 {
		MARK_REWARD.Add(25589, new int[]
		{
			143,
			1256
		});
		MARK_REWARD.Add(25592, new int[]
		{
			144,
			1260
		});
		MARK_REWARD.Add(25593, new int[]
		{
			145,
			1264
		});
	}
	
	
	private static readonly SkillHolder RAID_CURSE = new SkillHolder(5456, 1);
	
	
	private const int MIN_LEVEL = 60;
	private static readonly int[] ENTER_LOC =
	{
		53322,
		246380,
		-6580
	};
	
	public Q00511_AwlUnderFoot()
	{
		Id=511;
		_fortDungeons.Add(35666, new FortDungeon(22));
		_fortDungeons.Add(35698, new FortDungeon(23));
		_fortDungeons.Add(35735, new FortDungeon(24));
		_fortDungeons.Add(35767, new FortDungeon(25));
		_fortDungeons.Add(35804, new FortDungeon(26));
		_fortDungeons.Add(35835, new FortDungeon(27));
		_fortDungeons.Add(35867, new FortDungeon(28));
		_fortDungeons.Add(35904, new FortDungeon(29));
		_fortDungeons.Add(35936, new FortDungeon(30));
		_fortDungeons.Add(35974, new FortDungeon(31));
		_fortDungeons.Add(36011, new FortDungeon(32));
		_fortDungeons.Add(36043, new FortDungeon(33));
		_fortDungeons.Add(36081, new FortDungeon(34));
		_fortDungeons.Add(36118, new FortDungeon(35));
		_fortDungeons.Add(36149, new FortDungeon(36));
		_fortDungeons.Add(36181, new FortDungeon(37));
		_fortDungeons.Add(36219, new FortDungeon(38));
		_fortDungeons.Add(36257, new FortDungeon(39));
		_fortDungeons.Add(36294, new FortDungeon(40));
		_fortDungeons.Add(36326, new FortDungeon(41));
		_fortDungeons.Add(36364, new FortDungeon(42));
		
		foreach (int i in _fortDungeons.Keys.ToArray())
		{
			addStartNpc(i);
			addTalkId(i);
		}
		
		addKillId(RAIDS1);
		addKillId(RAIDS2);
		addKillId(RAIDS3);
		
		for (int i = 25572; i <= 25595; i++)
		{
			addAttackId(i);
		}
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals("enter"))
		{
			return enterInstance(player, ENTER_LOC, _fortDungeons[npc.getId()], checkFortCondition(player, npc, true));
		}
		
		QuestState qs = getQuestState(player, true);
		switch (evt)
		{
			case "FortressWarden-10.htm":
			{
				if (!qs.isCond(0) || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				break;
			}
			case "FortressWarden-11.htm":
			case "FortressWarden-12.htm":
			case "FortressWarden-13.htm":
			{
				break;
			}
			case "FortressWarden-15.htm":
			{
				qs.exitQuest(true, true);
				break;
			}
			default:
			{
				return null;
			}
		}
		
		return evt;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
        if(Scene?.World?.getTemplateId() is not (>=22 and <=42))return;
        
		if (evt.StartsWith("SPAWN_RAID_"))
		{
			Instance world = Scene.World;
			try
			{
				int status = world.getStatus();
				int spawnId;
				if (status == 0)
				{
					spawnId = getRandomEntry(RAIDS1);
				}
				else if (status == 1)
				{
					spawnId = getRandomEntry(RAIDS2);
				}
				else
				{
					spawnId = getRandomEntry(RAIDS3);
				}
				
				Npc raid = addSpawn(spawnId, 53319, 245814, -6576, 0, false, 0, false, world.getId());
				if (raid.Body!=null)
				{
					raid.set("raidCurse",0);
				}
			}
			catch (Exception e)
			{
				Console.Error.WriteLine("Fortress AwlUnderFoot Raid Spawn error: " + e);
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string ret = checkFortCondition(player, npc, false);
		if (ret != null)
		{
			return ret;
		}
		
		QuestState qs = getQuestState(player, true);
		if (!_fortDungeons.ContainsKey(npc.getId()))
		{
			return getNoQuestMsg(player);
		}
		
		int cond = qs.getCond();
		if (cond == 0)
		{
			if (player.getLevel() >= MIN_LEVEL)
			{
				return "FortressWarden-09.htm";
			}
			
			qs.exitQuest(true);
			return "FortressWarden-00.htm";
		}
		
		if ((cond != 1) || !qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		long count = getQuestItemsCount(player, DL_MARK);
		if (count == 0)
		{
			return "FortressWarden-10.htm";
		}
		
		takeItems(player, DL_MARK, -1);
		rewardItems(player, KNIGHT_EPALUETTE, count);
		return "FortressWarden-14.htm";
	}
	
	
	public override void onAttack(Npc npc, Player player, int damage, bool isSummon)
	{
        if(Scene?.World?.getTemplateId() is not (>=22 and <=42))return;
		var attacker=player;
		if (((isSummon?player.Summon?.getLevel()??attacker.getLevel():attacker.getLevel()) - npc.getLevel()) < 9)
		{
			return;
		}
		
		if (attacker.Auras.Any(Scene.Now))
		{
			npc.setTarget(attacker);
			castSkill(npc, attacker, RAID_CURSE.getSkill());
			return;
		}
		
		Party party = player.getParty();
		if (party == null)
		{
			return;
		}
		
		foreach (Player pmember in party.getMembers())
		{
			if (pmember.Auras.Any(Scene.Now))
			{
				npc.setTarget(pmember);
				castSkill(npc, pmember, RAID_CURSE.getSkill());
			}
		}
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
        if(Scene?.World?.getTemplateId() is not (>=22 and <=42))return;
		Instance world = npc.getInstanceWorld();
		if (world != null)
		{
			int npcId = npc.getId();
			if (RAIDS3.Contains(npcId))
			{
				int[] marks = MARK_REWARD[npcId];
				Party party = player.getParty();
				if (party == null)
				{
					rewardPlayer(player, marks[0]);
				}
				else
				{
					int questing = 0;
					foreach (Player pl in party.getMembers().Where(world.containsPlayer))
					{
						QuestState memberQs = getQuestState(pl, false);
						if ((memberQs != null) && memberQs.isCond(1))
						{
							questing++;
						}
					}
					
					int amount = (questing > 0) ? (marks[1] / questing) : marks[1];
					foreach (Player pl in party.getMembers().Where(world.containsPlayer))
					{
						rewardPlayer(pl, amount);
					}
				}
				
				world.setDuration(6);
				world.removeNpcs();
			}
			else
			{
				world.incStatus();
				
				
				startScriptTimer("SPAWN_RAID_" + world.getId(), RAID_SPAWN_DELAY, null, world.getFirstPlayer());
			}
		}
	}
	
	private string checkConditions(Player player)
	{
		Party party = player.getParty();
		if (party == null)
		{
			return "FortressWarden-03.htm";
		}
		
		if (party.getLeader() != player)
		{
			return getHtm(player, "FortressWarden-04.htm").Replace("%leader%", party.getLeader().getName());
		}
		
		foreach (Player partyMember in party.getMembers())
		{
			QuestState qs = getQuestState(partyMember, false);
			if ((qs == null) || (qs.getCond() < 1))
			{
				return getHtm(player, "FortressWarden-05.htm").Replace("%player%", partyMember.getName());
			}
			
			if (!LocationUtil.checkIfInRange(1000, player, partyMember, true))
			{
				return getHtm(player, "FortressWarden-06.htm").Replace("%player%", partyMember.getName());
			}
		}
		
		return null;
	}
	
	private string checkFortCondition(Player player, Npc npc, bool isEnter)
	{
		Fort fortress = npc.getFort();
		FortDungeon dungeon = _fortDungeons[npc.getId()];
		if ((player == null) || (fortress == null) || (dungeon == null))
		{
			return "FortressWarden-01.htm";
		}
		
		Clan clan = player.getClan();
		if ((clan == null) || (clan.getFortId() != fortress.getResidenceId()))
		{
			return "FortressWarden-01.htm";
		}
		
		int fortState = fortress.getFortState();
		if (fortState == 0)
		{
			return "FortressWarden-02a.htm";
		}
		
		if (fortState == 2)
		{
			return "FortressWarden-02b.htm";
		}
		
		if (isEnter && (dungeon.getReEnterTime(Scene) > UtcMillis()))
		{
			return "FortressWarden-07.htm";
		}
		
		Party party = player.getParty();
		if (party == null)
		{
			return "FortressWarden-03.htm";
		}
		
		foreach (Player partyMember in party.getMembers())
		{
			Clan memberClan = partyMember.getClan();
			if ((memberClan == null) || (memberClan.getFortId() != fortress.getResidenceId()))
			{
				return getHtm(player, "FortressWarden-05.htm").Replace("%player%", partyMember.getName());
			}
		}
		
		return null;
	}
	
	private string enterInstance(Player player, int[] coords, FortDungeon dungeon, string retValue)
	{
		
		Instance world = player.World;
		
		
		if (world != null)
		{
			bool fortDungeon = false;
			foreach (FortDungeon existing in _fortDungeons.Values)
			{
				if (existing.getInstanceId() == world.getTemplateId())
				{
					fortDungeon = true;
					break;
				}
			}
			
			if (!fortDungeon)
			{
				player.sendPacket(SystemMessageId.YOU_HAVE_ENTERED_ANOTHER_INSTANCE_ZONE_THEREFORE_YOU_CANNOT_ENTER_CORRESPONDING_DUNGEON);
				return "";
			}
			
			teleportPlayer(player, coords, world);
			return "";
		}
		
		
		if (retValue != null)
		{
			return retValue;
		}
		
		string ret = checkConditions(player);
		if (ret != null)
		{
			return ret;
		}
		
		Party party = player.getParty();
		if(player.getParty()?.getMembers().Any(m=>m.Session==null||m.World!=null)==true)return "";
        world = new Instance(player,Scene,dungeon.getInstanceId(),player.Position,30);
		dungeon.setReEnterTime(Scene,UtcMillis() + REENTERTIME);
		Console.WriteLine("Fortress AwlUnderFoot started " + dungeon.getInstanceId() + " Instance: " + world.getId() + " created by player: " + player.getName());
		
		
		startScriptTimer("SPAWN_RAID_" + world.getId(), RAID_SPAWN_DELAY, null, player);
		
		
		if (party == null)
		{
			teleportPlayer(player, coords, world);
			world.addAllowed(player);
		}
		else
		{
			foreach (Player partyMember in party.getMembers())
			{
				teleportPlayer(partyMember, coords, world);
				world.addAllowed(partyMember);
				getQuestState(partyMember, true);
			}
		}
		
		return getHtm(player, "FortressWarden-08.htm").Replace("%clan%", player.getClan().getName());
	}
	
	private void rewardPlayer(Player player, int count)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && qs.isCond(1))
		{
			giveItems(player, DL_MARK, count);
			player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
		}
	}
	
	private void teleportPlayer(Player player, int[] coords, Instance instance)
	{
		player.teleToLocation(coords[0], coords[1], coords[2]);
	}
	
	public class FortDungeon
	{
		private int INSTANCEID;
		private long _reEnterTime = 0;
		
		public FortDungeon(int iId)
		{
			INSTANCEID = iId;
		}
		
		public int getInstanceId()
		{
			return INSTANCEID;
		}
		
		public long getReEnterTime(ScriptScene Scene)
		{
			return Scene.Globals.getLong("fort/"+getInstanceId());
		}
		
		public void setReEnterTime(ScriptScene Scene,long time)
		{
			Scene.Globals.set("fort/"+getInstanceId(),time);
		}
	}
}
