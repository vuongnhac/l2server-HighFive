#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00726_LightWithinTheDarkness : Quest
{
	
	private const int SEDUCED_KNIGHT = 36562;
	private const int SEDUCED_RANGER = 36563;
	private const int SEDUCED_MAGE = 36564;
	private const int SEDUCED_WARRIOR = 36565;
	private const int KANADIS_GUIDE1 = 25659;
	private const int KANADIS_GUIDE2 = 25660;
	private const int KANADIS_GUIDE3 = 25661;
	private const int KANADIS_FOLLOWER1 = 25662;
	private const int KANADIS_FOLLOWER2 = 25663;
	private const int KANADIS_FOLLOWER3 = 25664;
	
	
	private const int KNIGHTS_EPAULETTE = 9912;
	
	
	private const int MIN_LEVEL = 70;
	private const int EPAULETTE_COUNT = 152;
	private const int PARTY_RANGE = 1000;
	private const long REENTER_DELAY = 14400000; 
	private const int WAVE_DELAY = 8 * 60 * 1000;
	private static readonly int[] ENTER_LOCATION =
	{
		48200,
		-12232,
		-9128
	};
	
	private Dictionary<int, FortDungeon> _fortDungeons = new(32);
	
	public Q00726_LightWithinTheDarkness()
	{
		Id=726;
		_fortDungeons.Add(35666, new FortDungeon(89));
		_fortDungeons.Add(35698, new FortDungeon(90));
		_fortDungeons.Add(35735, new FortDungeon(91));
		_fortDungeons.Add(35767, new FortDungeon(92));
		_fortDungeons.Add(35804, new FortDungeon(93));
		_fortDungeons.Add(35835, new FortDungeon(94));
		_fortDungeons.Add(35867, new FortDungeon(95));
		_fortDungeons.Add(35904, new FortDungeon(96));
		_fortDungeons.Add(35936, new FortDungeon(97));
		_fortDungeons.Add(35974, new FortDungeon(98));
		_fortDungeons.Add(36011, new FortDungeon(99));
		_fortDungeons.Add(36043, new FortDungeon(100));
		_fortDungeons.Add(36081, new FortDungeon(101));
		_fortDungeons.Add(36118, new FortDungeon(102));
		_fortDungeons.Add(36149, new FortDungeon(103));
		_fortDungeons.Add(36181, new FortDungeon(104));
		_fortDungeons.Add(36219, new FortDungeon(105));
		_fortDungeons.Add(36257, new FortDungeon(106));
		_fortDungeons.Add(36294, new FortDungeon(107));
		_fortDungeons.Add(36326, new FortDungeon(108));
		_fortDungeons.Add(36364, new FortDungeon(109));
		
		foreach (int wardenId in _fortDungeons.Keys.ToArray())
		{
			addStartNpc(wardenId);
			addTalkId(wardenId);
		}
		
		addKillId(KANADIS_GUIDE3);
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
			case "FortWarden-02.htm":
			case "FortWarden-03.htm":
			{
				return qs.isCreated() && (player.getLevel() >= MIN_LEVEL) ? evt : null;
			}
			case "FortWarden-04.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.set("kanadis", "0");
				qs.startQuest();
				return evt;
			}
			case "reward":
			{
				if (!qs.isCond(2) || (qs.getInt("done") != 1))
				{
					return null;
				}
				
				giveItems(player, KNIGHTS_EPAULETTE, EPAULETTE_COUNT);
				qs.exitQuest(true, true);
				return null;
			}
			case "Enter":
			{
				return enterInstance(player, _fortDungeons[npc.getId()], checkFortCondition(player, npc, true));
			}
		}
		
		return null;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
        if(Scene?.World?.getTemplateId() is not (>=89 and <=109))return;
        
		switch (evt)
		{
			case "FIRST_WAVE":
			{
				firstWave(player, Scene.World);
				break;
			}
			case "SPAWN_FIRST_STAGE":
			{
				Instance world = Scene.World;
				int instanceId = world.getId();
				addSpawn(SEDUCED_KNIGHT, 49384, -12232, -9384, 0, false, 0, false, instanceId);
				addSpawn(SEDUCED_RANGER, 49192, -12232, -9384, 0, false, 0, false, instanceId);
				addSpawn(SEDUCED_MAGE, 49192, -12456, -9392, 0, false, 0, false, instanceId);
				addSpawn(SEDUCED_WARRIOR, 49192, -11992, -9392, 0, false, 0, false, instanceId);
				addSpawn(KANADIS_GUIDE1, 50536, -12232, -9384, 32768, false, 0, false, instanceId);
				broadcastPacket(world, new ExShowScreenMessage(NpcStringId.BEGIN_STAGE_1, 2, 3000));
				for (int i = 0; i < 10; i++)
				{
					addSpawn(KANADIS_FOLLOWER1, 50536, -12232, -9384, 32768, false, 0, false, instanceId);
				}
				
				startScriptTimer("SECOND_WAVE", WAVE_DELAY, null, player);
				break;
			}
			case "SECOND_WAVE":
			{
				secondWave(player, Scene.World);
				break;
			}
			case "THIRD_WAVE":
			{
				thirdWave(Scene.World);
				break;
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string refusal = checkFortCondition(player, npc, false);
		if (refusal != null)
		{
			return refusal;
		}
		
		
		QuestState hopeState = player.getQuestState("Q00727_HopeWithinTheDarkness");
		if ((hopeState != null) && hopeState.isStarted())
		{
			return "FortWarden-01b.htm";
		}
		
		QuestState qs = getQuestState(player, true);
		if (qs.isStarted())
		{
			return qs.getInt("done") == 1 ? "FortWarden-06.htm" : "FortWarden-05.htm";
		}
		
		if (!qs.isCreated())
		{
			return getNoQuestMsg(player);
		}
		
		if (player.getLevel() >= MIN_LEVEL)
		{
			return "FortWarden-01.htm";
		}
		
		qs.exitQuest(true);
		return "FortWarden-00.htm";
	}
	
	
	public override void onKill(Npc npc, Player player, bool isPet)
	{
        if(Scene?.World?.getTemplateId() is not (>=89 and <=109))return;
		Party party = player.getParty();
		Instance world = npc.getInstanceWorld();
		if ((party == null) || (world == null))
		{
			return;
		}
		
		bool cleared = false;
		foreach (Player member in party.getMembers())
		{
			QuestState qs = getQuestState(member, false);
			if ((qs == null) || !qs.isCond(1) || member.isDead() || !member.isInsideRadius3D(npc, PARTY_RANGE))
			{
				continue;
			}
			
			
			if (qs.getInt("kanadis") == 0)
			{
				qs.set("kanadis", "1");
				continue;
			}
			
			qs.set("done", "1");
			qs.setCond(2, true);
			cleared = true;
		}
		
		if (!cleared)
		{
			return;
		}
		
		world.setDuration(6);
		world.removeNpcs();
	}
	
	private string enterInstance(Player player, FortDungeon dungeon, string refusal)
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
			
			sendToDungeon(player, world);
			return "";
		}
		
		if (refusal != null)
		{
			return refusal;
		}
		
		string blocked = checkConditions(player);
		if (blocked != null)
		{
			return blocked;
		}
		
		if(player.getParty()?.getMembers().Any(m=>m.Session==null||m.World!=null)==true)return "";
        world = new Instance(player,Scene,dungeon.getInstanceId(),player.Position,30);
		dungeon.setReEnterTime(Scene,UtcMillis() + REENTER_DELAY);
		
		
		
		startScriptTimer("FIRST_WAVE", 10000, null, player);
		
		foreach (Player member in player.getParty().getMembers())
		{
			sendToDungeon(member, world);
			world.addAllowed(member);
			if (getQuestState(member, false) == null)
			{
				getQuestState(member,true);
			}
		}
		
		return "";
	}
	
	private void sendToDungeon(Player player, Instance instance)
	{
		player.teleToLocation(ENTER_LOCATION[0], ENTER_LOCATION[1], ENTER_LOCATION[2]);
	}
	
	
	private string checkConditions(Player player)
	{
		Party party = player.getParty();
		if (party == null)
		{
			player.sendPacket(SystemMessageId.YOU_ARE_NOT_CURRENTLY_IN_A_PARTY_SO_YOU_CANNOT_ENTER);
			return "FortWarden-10.htm";
		}
		
		if (party.getLeader() != player)
		{
			player.sendPacket(SystemMessageId.ONLY_A_PARTY_LEADER_CAN_MAKE_THE_REQUEST_TO_ENTER);
			return "";
		}
		
		foreach (Player member in party.getMembers())
		{
			if (!member.isInsideRadius3D(player, PARTY_RANGE))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_IS_IN_A_LOCATION_WHICH_CANNOT_BE_ENTERED_THEREFORE_IT_CANNOT_BE_PROCESSED);
				sm.addPcName(member);
				player.sendPacket(sm);
				return "";
			}
			
			if (member.getLevel() < MIN_LEVEL)
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_S_LEVEL_DOES_NOT_CORRESPOND_TO_THE_REQUIREMENTS_FOR_ENTRY);
				sm.addPcName(member);
				player.sendPacket(sm);
				return "";
			}
		}
		
		return null;
	}
	
	private string checkFortCondition(Player player, Npc npc, bool isEnter)
	{
		Fort fort = npc.getFort();
		FortDungeon dungeon = _fortDungeons[npc.getId()];
		if ((player == null) || (fort == null) || (dungeon == null))
		{
			return "FortWarden-01a.htm";
		}
		
		int fortId = fort.getResidenceId();
		if ((player.getClan() == null) || (player.getClan().getFortId() != fortId))
		{
			return "FortWarden-01.htm";
		}
		
		int fortState = fort.getFortState();
		if (fortState == 0)
		{
			return "FortWarden-07.htm";
		}
		
		if (fortState == 2)
		{
			return "FortWarden-08.htm";
		}
		
		if (isEnter && (dungeon.getReEnterTime(Scene) > UtcMillis()))
		{
			return "FortWarden-09.htm";
		}
		
		Party party = player.getParty();
		if (party == null)
		{
			return "FortWarden-10.htm";
		}
		
		foreach (Player member in party.getMembers())
		{
			if ((member.getClan() == null) || (member.getClan().getFortId() != fortId))
			{
				return getHtm(player, "FortWarden-11.htm").Replace("%player%", member.getName());
			}
		}
		
		return null;
	}
	
	private void firstWave(Player player, Instance world)
	{
		
		
		startScriptTimer("SPAWN_FIRST_STAGE", 10000, null, player);
	}
	
	private void secondWave(Player player, Instance world)
	{
		int instanceId = world.getId();
		broadcastPacket(world, new ExShowScreenMessage(NpcStringId.BEGIN_STAGE_2, 2, 3000));
		addSpawn(KANADIS_GUIDE2, 50536, -12232, -9384, 32768, false, 0, false, instanceId);
		for (int i = 0; i < 10; i++)
		{
			addSpawn(KANADIS_FOLLOWER2, 50536, -12232, -9384, 32768, false, 0, false, instanceId);
		}
		
		
		
		startScriptTimer("THIRD_WAVE", WAVE_DELAY, null, player);
	}
	
	private void thirdWave(Instance world)
	{
		int instanceId = world.getId();
		broadcastPacket(world, new ExShowScreenMessage(NpcStringId.BEGIN_STAGE_3, 2, 3000));
		addSpawn(KANADIS_GUIDE3, 50536, -12232, -9384, 32768, false, 0, false, instanceId);
		addSpawn(KANADIS_GUIDE3, 50536, -12232, -9384, 32768, false, 0, false, instanceId);
		for (int i = 0; i < 10; i++)
		{
			addSpawn(KANADIS_FOLLOWER3, 50536, -12232, -9384, 32768, false, 0, false, instanceId);
		}
	}
	
	private void broadcastPacket(Instance world, ExShowScreenMessage packet)
	{
		int instanceId = world.getId();
		foreach (Player player in world.getAllowed())
		{
			if ((player != null) && player.Session!=null && (player.getInstanceId() == instanceId))
			{
				showOnScreenMsg(player,packet.Msg,packet.Pos,packet.Time);
			}
		}
	}
	
	public class FortDungeon
	{
		private int _instanceId;
		private long _reEnterTime = 0;
		
		public FortDungeon(int instanceId)
		{
			_instanceId = instanceId;
		}
		
		public int getInstanceId()
		{
			return _instanceId;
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
