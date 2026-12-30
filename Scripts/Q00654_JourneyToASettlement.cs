#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00654_JourneyToASettlement : Quest
{
	
	private const int NAMELESS_SPIRIT = 31453;
	
	
	private const int ANTELOPE_SKIN = 8072;
	private const int FRINTEZZAS_SCROLL = 8073;
	
	
	private const int MIN_LEVEL = 74;
	
	
	private static readonly Dictionary<int,int> MOBS_SKIN = new();
	static Q00654_JourneyToASettlement()
 {
		MOBS_SKIN.Add(21294, 840); 
		MOBS_SKIN.Add(21295, 893); 
	}
	
	public Q00654_JourneyToASettlement()
	{
		Id=654;
		addStartNpc(NAMELESS_SPIRIT);
		addTalkId(NAMELESS_SPIRIT);
		addKillId(MOBS_SKIN.Keys.ToArray());
		registerQuestItems(ANTELOPE_SKIN);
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
			case "31453-02.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasLaidThePrinceToRest(player))
				{
					return null;
				}
				
				qs.startQuest();
				qs.setMemoState(1);
				return evt;
			}
			case "31453-03.html":
			{
				if (!qs.isMemoState(1))
				{
					return null;
				}
				
				qs.setMemoState(2);
				qs.setCond(2, true);
				return evt;
			}
			case "31453-07.html":
			{
				if (!qs.isMemoState(2) || !hasQuestItems(player, ANTELOPE_SKIN))
				{
					return null;
				}
				
				giveItems(player, FRINTEZZAS_SCROLL, 1);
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
			return (player.getLevel() >= MIN_LEVEL) && hasLaidThePrinceToRest(player) ? "31453-01.htm" : "31453-04.htm";
		}
		
		if (qs.isMemoState(1))
		{
			qs.setMemoState(2);
			qs.setCond(2, true);
			return "31453-03.html";
		}
		
		if (qs.isMemoState(2))
		{
			return hasQuestItems(player, ANTELOPE_SKIN) ? "31453-06.html" : "31453-05.html";
		}
		
		return getNoQuestMsg(player);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, 2, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		if (getRandom(1000) >= MOBS_SKIN[npc.getId()])
		{
			return;
		}
		
		Player member = qs.getPlayer();
		giveItems(member, ANTELOPE_SKIN, 1);
		member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		qs.setCond(3);
	}
	
	private static bool hasLaidThePrinceToRest(Player player)
	{
		QuestState qs = player.getQuestState("Q00119_LastImperialPrince");
		return (qs != null) && qs.isCompleted();
	}
}
