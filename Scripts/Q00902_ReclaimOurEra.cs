#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00902_ReclaimOurEra : Quest
{
	
	private const int MATHIAS = 31340;
	
	
	private const int SHATTERED_BONES = 21997;
	private const int CANNIBALISTIC_STAKATO_LDR_CLAW = 21998;
	private const int ANAIS_SCROLL = 21999;
	private const int PROOF_OF_CHALLENGE = 21750;
	
	
	
	private static readonly Dictionary<int, int[]> RAIDS = new();
	static Q00902_ReclaimOurEra()
 {
		RAIDS.Add(25309, new int[]
		{
			SHATTERED_BONES,
			2
		}); 
		RAIDS.Add(25312, new int[]
		{
			SHATTERED_BONES,
			2
		}); 
		RAIDS.Add(25315, new int[]
		{
			SHATTERED_BONES,
			2
		}); 
		RAIDS.Add(25299, new int[]
		{
			SHATTERED_BONES,
			2
		}); 
		RAIDS.Add(25302, new int[]
		{
			SHATTERED_BONES,
			2
		}); 
		RAIDS.Add(25305, new int[]
		{
			SHATTERED_BONES,
			2
		}); 
		RAIDS.Add(25667, new int[]
		{
			CANNIBALISTIC_STAKATO_LDR_CLAW,
			3
		}); 
		RAIDS.Add(25668, new int[]
		{
			CANNIBALISTIC_STAKATO_LDR_CLAW,
			3
		}); 
		RAIDS.Add(25669, new int[]
		{
			CANNIBALISTIC_STAKATO_LDR_CLAW,
			3
		}); 
		RAIDS.Add(25670, new int[]
		{
			CANNIBALISTIC_STAKATO_LDR_CLAW,
			3
		}); 
		RAIDS.Add(25701, new int[]
		{
			ANAIS_SCROLL,
			4
		}); 
	}
	
	
	private const int MIN_LEVEL = 80;
	
	public Q00902_ReclaimOurEra()
	{
		Id=902;
		addStartNpc(MATHIAS);
		addTalkId(MATHIAS);
		addKillId(RAIDS.Keys.ToArray());
		registerQuestItems(SHATTERED_BONES, CANNIBALISTIC_STAKATO_LDR_CLAW, ANAIS_SCROLL);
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
			case "31340-04.htm":
			{
				return qs.isCreated() ? evt : null;
			}
			case "31340-05.html":
			{
				if (!qs.isCreated())
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "31340-06.html":
			{
				return chooseHunt(qs, 2, evt);
			}
			case "31340-07.html":
			{
				return chooseHunt(qs, 3, evt);
			}
			case "31340-08.html":
			{
				return chooseHunt(qs, 4, evt);
			}
			case "31340-10.html":
			{
				return qs.isCond(1) ? evt : null;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCompleted())
		{
			if (!qs.isNowAvailable())
			{
				return "31340-02.htm";
			}
			
			qs.setState(Phase.CREATED);
		}
		
		if (qs.isCreated())
		{
			return player.getLevel() >= MIN_LEVEL ? "31340-01.htm" : "31340-03.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		switch (qs.getCond())
		{
			case 1:
			{
				return "31340-09.html";
			}
			case 2:
			{
				return "31340-11.html";
			}
			case 3:
			{
				return "31340-12.html";
			}
			case 4:
			{
				return "31340-13.html";
			}
			case 5:
			{
				return payTrophy(qs, player);
			}
		}
		
		return getNoQuestMsg(player);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		int[] drop = RAIDS[npc.getId()];
		Party party = killer.getParty();
		if (party == null)
		{
			giveTrophy(npc, killer, drop);
			return;
		}
		
		foreach (Player member in party.getMembers())
		{
			giveTrophy(npc, member, drop);
		}
	}
	
	private void giveTrophy(Npc npc, Player player, int[] drop)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCond(drop[1]) || hasQuestItems(player, drop[0]) || !LocationUtil.checkIfInRange(1500, npc, player, true))
		{
			return;
		}
		
		giveItems(player, drop[0], 1);
		qs.setCond(5, true);
	}
	
	private string chooseHunt(QuestState qs, int cond, string page)
	{
		if (!qs.isCond(1))
		{
			return null;
		}
		
		qs.setCond(cond, true);
		return page;
	}
	
	private string payTrophy(QuestState qs, Player player)
	{
		if (hasQuestItems(player, SHATTERED_BONES))
		{
			giveItems(player, PROOF_OF_CHALLENGE, 1);
			giveAdena(player, 134038, true);
		}
		else if (hasQuestItems(player, CANNIBALISTIC_STAKATO_LDR_CLAW))
		{
			giveItems(player, PROOF_OF_CHALLENGE, 3);
			giveAdena(player, 210119, true);
		}
		else if (hasQuestItems(player, ANAIS_SCROLL))
		{
			giveItems(player, PROOF_OF_CHALLENGE, 3);
			giveAdena(player, 348155, true);
		}
		else
		{
			
			return getNoQuestMsg(player);
		}
		
		qs.exitQuest(QuestFinishType.DAILY, true);
		return "31340-14.html";
	}
}
