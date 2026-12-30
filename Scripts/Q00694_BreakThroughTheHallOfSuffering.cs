#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00694_BreakThroughTheHallOfSuffering : Quest
{
	
	private const int TEPIOS = 32603;
	private const int TEPIOS2 = 32530;
	
	
	private const int MARK = 13691;
	private const int SOE = 736;
	
	
	private const int MIN_LEVEL = 75;
	private const int MAX_LEVEL = 82;
	private const int TEMPLATE_ID = 115;
	private const int ATTACK_STAGE = 1;
	private const int REENTER_HOUR = 6;
	
	
	private static readonly Dictionary<int, string> REWARD_PAGES = new();
	static Q00694_BreakThroughTheHallOfSuffering()
 {
		REWARD_PAGES.Add(13777, "32530-00.html");
		REWARD_PAGES.Add(13778, "32530-01.html");
		REWARD_PAGES.Add(13779, "32530-02.html");
		REWARD_PAGES.Add(13780, "32530-03.html");
		REWARD_PAGES.Add(13781, "32530-04.html");
		REWARD_PAGES.Add(13782, "32530-05.html");
		REWARD_PAGES.Add(13783, "32530-06.html");
		REWARD_PAGES.Add(13784, "32530-07.html");
		REWARD_PAGES.Add(13785, "32530-08.html");
		REWARD_PAGES.Add(13786, "32530-09.html");
	}
	
	public Q00694_BreakThroughTheHallOfSuffering()
	{
		Id=694;
		addStartNpc(TEPIOS);
		addTalkId(TEPIOS, TEPIOS2);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (!evt.Equals("32603-02.html"))
		{
			return null;
		}
		
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		int level = player.getLevel();
		if (!qs.isCreated() || (level < MIN_LEVEL) || (level > MAX_LEVEL))
		{
			return null;
		}
		
		
		if (Scene.Seed.getCurrentStage() != ATTACK_STAGE)
		{
			return "32603-04.html";
		}
		
		qs.startQuest();
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			int level = player.getLevel();
			if (level < MIN_LEVEL)
			{
				return "32603-00.html";
			}
			
			if (level > MAX_LEVEL)
			{
				
				if (!hasQuestItems(player, MARK))
				{
					giveItems(player, MARK, 1);
				}
				
				return "32603-05.html";
			}
			
			return "32603-01.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		if (npc.getId() == TEPIOS)
		{
			return "32603-01a.html";
		}
		
		Instance world = player.World;
		if ((world == null) || (world.getTemplateId() != TEMPLATE_ID))
		{
			return "32530-11.html";
		}
		
		int rewardId = world.Tags.GetValueOrDefault("tag", -1);
		string page = REWARD_PAGES.GetValueOrDefault(rewardId);
		if (page == null)
		{
			return "32530-11.html";
		}
		
		
		Party party = player.getParty();
		if ((party == null) || (party.getLeaderObjectId() != player.getObjectId()))
		{
			return "32530-10.html";
		}
		
		foreach (Player member in party.getMembers())
		{
			QuestState memberState = getQuestState(member, false);
			if (memberState == null||!memberState.isStarted()||!world.containsPlayer(member))
			{
				continue;
			}
			
			if (!hasQuestItems(member, MARK))
			{
				giveItems(member, MARK, 1);
			}
			
			giveItems(member, rewardId, 1);
			giveItems(member, SOE, 1);
			memberState.exitQuest(true);
			member.Sounds.Add("ITEMSOUND_QUEST_FINISH");
		}
		
		world.Tags.Remove("tag");finishInstance(world);
		return page;
	}
	
	private void finishInstance(Instance world)
	{
		var reset=Instance.NextHallReset(DateTime.Now,REENTER_HOUR);
        SystemMessage sm = new SystemMessage(SystemMessageId.INSTANT_ZONE_S1_S_ENTRY_HAS_BEEN_RESTRICTED_YOU_CAN_CHECK_THE_NEXT_POSSIBLE_ENTRY_TIME_BY_USING_THE_COMMAND_INSTANCEZONE);
		sm.addInstanceName(TEMPLATE_ID);
		foreach (Player allowed in world.getAllowed())
		{
			if (allowed == null)
			{
				continue;
			}
			
			allowed.P.InstanceLocks[TEMPLATE_ID]=reset;allowed.Dirty=true;
			if (allowed.World==world)
			{
				allowed.sendPacket(sm);
			}
		}
		
		world.setDuration(5);
	}
}
