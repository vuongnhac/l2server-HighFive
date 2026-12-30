#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00693_DefeatingDragonkinRemnants : Quest
{
	private const int EDRIC = 32527;
	private const int MIN_LEVEL = 75;
	private const int FIRST_INSTANCE_ID = 123;
	private const int LAST_INSTANCE_ID = 126;
	private static readonly Location ENTER_TELEPORT_LOC = new Location(-242754, 219982, -10011);
	
	public Q00693_DefeatingDragonkinRemnants()
	{
		Id=693;
		addStartNpc(EDRIC);
		addFirstTalkId(EDRIC);
		addTalkId(EDRIC);
	}
	
	
	public override string onFirstTalk(Npc npc, Player player)
	{
		if (Scene.Globals.DestructionStage(UtcMillis()) == 2)
		{
			return "32527-00.html";
		}
		
		return "32527-00a.html";
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		if (npc.getId() != EDRIC)
		{
			return getNoQuestMsg(talker);
		}
		
		if (talker.getLevel() < MIN_LEVEL)
		{
			return "32527-lowlevel.htm";
		}
		
		QuestState qs = getQuestState(talker, true);
		int memoState = qs.getMemoState();
		if (memoState < 1)
		{
			return "32527-01.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(talker);
		}
		
		
		if (memoState >= 3)
		{
			string htmltext = (memoState == 3) && rewardPlayer(qs, qs.getInt("difficulty"), qs.getInt("members")) ? "32527-reward.html" : "32527-noreward.html";
			qs.unset("difficulty");
			qs.unset("members");
			talker.Sounds.Add("ITEMSOUND_QUEST_FINISH");
			qs.exitQuest(true);
			return htmltext;
		}
		
		if (memoState == 2)
		{
			return "32527-11.html";
		}
		
		Party party = talker.getParty();
		if (party == null)
		{
			return "32527-noparty.html";
		}
		
		Player leader = party.getLeader();
		if (!leader.Equals(talker))
		{
			return getHtm(talker, "32527-noleader.html").Replace("%leader%", leader.getName());
		}
		
		
		foreach (Player member in party.getMembers())
		{
			QuestState memberState = getQuestState(member, false);
			if ((memberState == null) || !memberState.isStarted() || !memberState.isMemoState(1))
			{
				return getHtm(talker, "32527-noquest.html").Replace("%member%", member.getName());
			}
		}
		
		return "32527-06.htm";
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if(evt is "32527-07.html" or "32527-08.html" or "32527-09.html" or "32527-10.html")return qs.isMemoState(1)?evt:null; if (evt.Equals("32527-05.htm"))
		{
			if (!checkInstances(player))
			{
				return "32527-12.html";
			}
			
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
			{
				return null;
			}
			
			qs.startQuest();
			qs.setMemoState(1);
			player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
			return evt;
		}
		
		if (!evt.Equals("reenter") || (qs.getInt("difficulty") < 1))
		{
			return null;
		}
		
		
		Instance world = player.World;
		if (world == null)
		{
			qs.unset("difficulty");
			qs.unset("members");
			player.Sounds.Add("ITEMSOUND_QUEST_FINISH");
			qs.exitQuest(true);
			return "32527-noreward.html";
		}
		
		int templateId = world.getTemplateId();
		if ((templateId >= FIRST_INSTANCE_ID) && (templateId <= LAST_INSTANCE_ID))
		{
			player.teleToLocation(ENTER_TELEPORT_LOC,true);
		}
		else
		{
			player.sendPacket(SystemMessageId.YOU_HAVE_ENTERED_ANOTHER_INSTANCE_ZONE_THEREFORE_YOU_CANNOT_ENTER_CORRESPONDING_DUNGEON);
		}
		
		return "";
	}
	
	private bool checkInstances(Player talker)
	{
		long now = UtcMillis();
		for (int templateId = FIRST_INSTANCE_ID; templateId <= LAST_INSTANCE_ID; templateId++)
		{
			if (now < talker.P.InstanceLocks.GetValueOrDefault(templateId))
			{
				return false;
			}
		}
		
		return true;
	}
	
	private bool rewardPlayer(QuestState qs, int difficulty, int memberCount)
	{
		if(memberCount<1||difficulty<1||difficulty>4)return false; if (getRandom(1000) >= ((10000 / (memberCount * 10)) * (1 + (difficulty * 2))))
		{
			return false;
		}
		
		switch (difficulty)
		{
			case 1:
			{
				giveItems(qs.getPlayer(), 14635, 1); 
				break;
			}
			case 2:
			{
				giveItems(qs.getPlayer(), 14636, 1); 
				break;
			}
			case 3:
			{
				giveItems(qs.getPlayer(), 14637, 1); 
				break;
			}
			case 4:
			{
				giveItems(qs.getPlayer(), 14638, 1); 
				break;
			}
		}
		
		return true;
	}
}
