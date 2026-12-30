#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00508_AClansReputation : Quest
{
	
	private const int SIR_ERIC_RODEMAI = 30868;
	
	private static readonly Dictionary<int, List<int>> REWARD_POINTS = new();
	static Q00508_AClansReputation()
 {
		REWARD_POINTS.Add(1, Arrays.asList(25252, 8277, 560)); 
		REWARD_POINTS.Add(2, Arrays.asList(25478, 14883, 584)); 
		REWARD_POINTS.Add(3, Arrays.asList(25255, 8280, 602)); 
		REWARD_POINTS.Add(4, Arrays.asList(25245, 8281, 784)); 
		REWARD_POINTS.Add(5, Arrays.asList(25051, 8282, 558)); 
		REWARD_POINTS.Add(6, Arrays.asList(25524, 8494, 768)); 
	}
	
	
	private const int CLAN_MIN_LEVEL = 5;
	
	public Q00508_AClansReputation()
	{
		Id=508;
		addStartNpc(SIR_ERIC_RODEMAI);
		addTalkId(SIR_ERIC_RODEMAI);
		foreach (List<int> rewardPoints in REWARD_POINTS.Values)
		{
			addKillId(rewardPoints[0]);
		}
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return getNoQuestMsg(player);
		}
		
		switch (evt)
		{
			case "30868-0c.htm":
			{
				if (!qs.isCreated() || !player.isClanLeader() || (player.getClan().getLevel() < CLAN_MIN_LEVEL))
				{
					return null;
				}
				
				break;
			}
			case "30868-0.html":
			{
				if (qs.isCreated())
				{
					if (!player.isClanLeader() || (player.getClan().getLevel() < CLAN_MIN_LEVEL))
					{
						return null;
					}
					
					qs.startQuest();
				}
				else
				{
					qs.set("raid", "0");
				}
				break;
			}
			case "30868-1.html":
			{
				if (!canSelectRaid(qs, player))
				{
					return null;
				}
				
				qs.set("raid", "1");
				player.sendPacket(new RadarControl(0, 2, 192376, 22087, -3608));
				break;
			}
			case "30868-2.html":
			{
				if (!canSelectRaid(qs, player))
				{
					return null;
				}
				
				qs.set("raid", "2");
				player.sendPacket(new RadarControl(0, 2, 168288, 28368, -3632));
				break;
			}
			case "30868-3.html":
			{
				if (!canSelectRaid(qs, player))
				{
					return null;
				}
				
				qs.set("raid", "3");
				player.sendPacket(new RadarControl(0, 2, 170048, -24896, -3440));
				break;
			}
			case "30868-4.html":
			{
				if (!canSelectRaid(qs, player))
				{
					return null;
				}
				
				qs.set("raid", "4");
				player.sendPacket(new RadarControl(0, 2, 188809, 47780, -5968));
				break;
			}
			case "30868-5.html":
			{
				if (!canSelectRaid(qs, player))
				{
					return null;
				}
				
				qs.set("raid", "5");
				player.sendPacket(new RadarControl(0, 2, 117760, -9072, -3264));
				break;
			}
			case "30868-6.html":
			{
				if (!canSelectRaid(qs, player))
				{
					return null;
				}
				
				qs.set("raid", "6");
				player.sendPacket(new RadarControl(0, 2, 144600, -5500, -4100));
				break;
			}
			case "30868-7.html":
			{
				if (!qs.isStarted())
				{
					return null;
				}
				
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
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = (!player.isClanLeader() || (player.getClan().getLevel() < CLAN_MIN_LEVEL)) ? "30868-0a.htm" : "30868-0b.htm";
		}
		else if (qs.isStarted())
		{
			if (!player.isClanLeader())
			{
				qs.exitQuest(true);
				return "30868-8.html";
			}
			
			int raid = qs.getInt("raid");
			List<int> rewardPoints = REWARD_POINTS[raid];
			if (rewardPoints == null)
			{
				return "30868-0.html";
			}
			
			if (!hasQuestItems(player, rewardPoints[1]))
			{
				return "30868-" + raid + "a.html";
			}
			
			htmltext = "30868-" + raid + "b.html";
			player.Sounds.Add("ITEMSOUND_QUEST_FANFARE_1");
			takeItems(player, rewardPoints[1], -1);
			
			Clan clan = player.getClan();
			int rep = rewardPoints[2];
			clan.addReputationScore(rep);
			player.sendPacket(new SystemMessage(SystemMessageId.YOU_HAVE_SUCCESSFULLY_COMPLETED_A_CLAN_QUEST_S1_POINTS_HAVE_BEEN_ADDED_TO_YOUR_CLAN_S_REPUTATION_SCORE).addInt(rep));
			clan.broadcastToOnlineMembers(new PledgeShowInfoUpdate(clan));
			qs.set("raid", "0");
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		Clan clan = player.getClan();
		if (clan == null)
		{
			return;
		}
		
		Player leader = clan.getLeader().getPlayer();
		if ((leader == null) || !leader.isInsideRadius3D(npc, 1500))
		{
			return;
		}
		
		QuestState qs = leader.getQuestState(getName());
		if ((qs == null) || !qs.isStarted())
		{
			return;
		}
		
		List<int> rewardPoints = REWARD_POINTS.GetValueOrDefault(qs.getInt("raid"));
		if ((rewardPoints == null) || (npc.getId() != rewardPoints[0]) || hasQuestItems(leader, rewardPoints[1]))
		{
			return;
		}
		
		rewardItems(leader, rewardPoints[1], 1);
		leader.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
	
	
	private static bool canSelectRaid(QuestState qs, Player player)
	{
		return qs.isStarted() && player.isClanLeader() && !REWARD_POINTS.ContainsKey(qs.getInt("raid"));
	}
}
