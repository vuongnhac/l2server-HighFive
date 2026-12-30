#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00691_MatrasSuspiciousRequest : Quest
{
	
	private const int MATRAS = 32245;
	
	
	private const int RED_GEM = 10372;
	private const int DYNASTY_SOUL_II = 10413;
	
	
	private const int MIN_LEVEL = 76;
	private const int GEMS_PER_SOUL = 744;
	private const int ADENA_PER_GEM = 10000;
	private const string SUBMITTED_GEMS = "submitted_gems";
	
	
	
	private static readonly Dictionary<int, int[]> MONSTERS = new();
	static Q00691_MatrasSuspiciousRequest()
 {
		
		MONSTERS.Add(22363, new int[] { 897, 1, 0 }); 
		MONSTERS.Add(22364, new int[] { 261, 1, 0 }); 
		MONSTERS.Add(22365, new int[] { 560, 1, 0 }); 
		MONSTERS.Add(22366, new int[] { 560, 1, 0 }); 
		MONSTERS.Add(22367, new int[] { 190, 1, 0 }); 
		MONSTERS.Add(22368, new int[] { 129, 3, 2 }); 
		MONSTERS.Add(22369, new int[] { 210, 1, 0 }); 
		MONSTERS.Add(22370, new int[] { 787, 1, 0 }); 
		MONSTERS.Add(22371, new int[] { 257, 1, 0 }); 
		MONSTERS.Add(22372, new int[] { 656, 1, 0 }); 
		
	}
	
	public Q00691_MatrasSuspiciousRequest()
	{
		Id=691;
		addStartNpc(MATRAS);
		addTalkId(MATRAS);
		addKillId(MONSTERS.Keys.ToArray());
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("32245-02.htm") || evt.Equals("32245-04.htm"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
			{
				return null;
			}
			
			
			if (evt.Equals("32245-04.htm"))
			{
				qs.startQuest();
			}
			
			return evt;
		}
		
		if (!qs.isStarted())
		{
			return null;
		}
		
		switch (evt)
		{
			case "32245-11.html":
			{
				return evt;
			}
			case "32245-08.html":
			{
				long brought = getQuestItemsCount(player, RED_GEM);
				int submitted = qs.getInt(SUBMITTED_GEMS) + (int) brought;
				takeItems(player, RED_GEM, brought);
				qs.set(SUBMITTED_GEMS, Convert.ToString(submitted));
				return getHtm(player, evt).Replace("%itemcount%", Convert.ToString(submitted));
			}
			case "take_reward":
			{
				int submitted = qs.getInt(SUBMITTED_GEMS);
				if (submitted < GEMS_PER_SOUL)
				{
					return getHtm(player, "32245-10.html").Replace("%itemcount%", Convert.ToString(submitted));
				}
				
				qs.set(SUBMITTED_GEMS, Convert.ToString(submitted - GEMS_PER_SOUL));
				giveItems(player, DYNASTY_SOUL_II, 1);
				return "32245-09.html";
			}
			case "32245-12.html":
			{
				giveAdena(player, (long) qs.getInt(SUBMITTED_GEMS) * ADENA_PER_GEM, true);
				qs.exitQuest(true, true);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return player.getLevel() >= MIN_LEVEL ? "32245-01.htm" : "32245-03.html";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		if (hasQuestItems(player, RED_GEM))
		{
			return "32245-05.html";
		}
		
		int submitted = qs.getInt(SUBMITTED_GEMS);
		if (submitted == 0)
		{
			return "32245-06.html";
		}
		
		return getHtm(player, "32245-07.html").Replace("%itemcount%", Convert.ToString(submitted));
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, 1, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		
		int[] drop = MONSTERS[npc.getId()];
		int count = getRandom(1000) <= drop[0] ? drop[1] : drop[2];
		if (count == 0)
		{
			return;
		}
		
		Player member = qs.getPlayer();
		giveItems(member, RED_GEM, count);
		member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
}
