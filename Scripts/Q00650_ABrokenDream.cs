#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00650_ABrokenDream : Quest
{
	
	private const int GHOST_OF_A_RAILROAD_ENGINEER = 32054;
	
	
	private const int REMNANTS_OF_OLD_DWARVES_DREAMS = 8514;
	
	
	private const int MIN_LEVEL = 39;
	
	
	private static readonly Dictionary<int,int> MONSTER_DROP_CHANCES = new();
	static Q00650_ABrokenDream()
 {
		MONSTER_DROP_CHANCES.Add(22027, 575); 
		MONSTER_DROP_CHANCES.Add(22028, 515); 
	}
	
	public Q00650_ABrokenDream()
	{
		Id=650;
		addStartNpc(GHOST_OF_A_RAILROAD_ENGINEER);
		addTalkId(GHOST_OF_A_RAILROAD_ENGINEER);
		addKillId(MONSTER_DROP_CHANCES.Keys.ToArray());
		registerQuestItems(REMNANTS_OF_OLD_DWARVES_DREAMS);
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
			case "32054-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "32054-07.html":
			case "32054-08.html":
			{
				return qs.isStarted() ? evt : null;
			}
			case "32054-09.html":
			{
				if (!qs.isStarted())
				{
					return null;
				}
				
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
			if (player.getLevel() < MIN_LEVEL)
			{
				return "32054-02.htm";
			}
			
			QuestState oceanState = player.getQuestState("Q00117_TheOceanOfDistantStars");
			return (oceanState != null) && oceanState.isCompleted() ? "32054-01.htm" : "32054-04.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		return hasQuestItems(player, REMNANTS_OF_OLD_DWARVES_DREAMS) ? "32054-05.html" : "32054-06.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, 1, 1, npc);
		if (qs == null)
		{
			return;
		}
		
		if (getRandom(1000) >= MONSTER_DROP_CHANCES[npc.getId()])
		{
			return;
		}
		
		Player member = qs.getPlayer();
		giveItems(member, REMNANTS_OF_OLD_DWARVES_DREAMS, 1);
		member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
}
