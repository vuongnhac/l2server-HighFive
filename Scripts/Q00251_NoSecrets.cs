#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00251_NoSecrets : Quest
{
	private const int PINAPS = 30201;
	private const int DIARY = 15508;
	private const int TABLE = 15509;
	
	
	private const int MIN_LEVEL = 82;
	private const int DIARY_COUNT = 10;
	private const int TABLE_COUNT = 5;
	
	
	private static readonly Dictionary<int,int> DIARY_MOBS = new();
	private static readonly Dictionary<int,int> TABLE_MOBS = new();
	static Q00251_NoSecrets()
 {
		DIARY_MOBS.Add(22780, 484); 
		DIARY_MOBS.Add(22781, 643); 
		DIARY_MOBS.Add(22782, 484); 
		DIARY_MOBS.Add(22783, 469); 
		DIARY_MOBS.Add(22784, 484); 
		DIARY_MOBS.Add(22785, 226); 
		
		TABLE_MOBS.Add(22775, 870); 
		TABLE_MOBS.Add(22777, 870); 
		TABLE_MOBS.Add(22778, 870); 
	}
	
	public Q00251_NoSecrets()
	{
		Id=251;
		addStartNpc(PINAPS);
		addTalkId(PINAPS);
		addKillId(DIARY_MOBS.Keys.ToArray());
		addKillId(TABLE_MOBS.Keys.ToArray());
		registerQuestItems(DIARY, TABLE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if ("pinaps_q0251_04.htm".Equals(evt))
		{
			return evt;
		}
		
		if ("pinaps_q0251_05.htm".Equals(evt) && qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
		{
			qs.startQuest();
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() >= MIN_LEVEL) ? "pinaps_q0251_01.htm" : "pinaps_q0251_02.htm";
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(1))
				{
					htmltext = "pinaps_q0251_06.htm";
				}
				else if ((qs.isCond(2)) && (getQuestItemsCount(player, DIARY) >= DIARY_COUNT) && (getQuestItemsCount(player, TABLE) >= TABLE_COUNT))
				{
					htmltext = "pinaps_q0251_07.htm";
					giveAdena(player, 313355, true);
					addExpAndSp(player, 56787, 160578);
					qs.exitQuest(false, true);
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = "pinaps_q0251_03.htm";
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override bool checkPartyMember(Player member, Npc npc)
	{
		QuestState qs = getQuestState(member, false);
		if ((qs == null) || !qs.isCond(1))
		{
			return false;
		}
		
		return DIARY_MOBS.ContainsKey(npc.getId()) ? (getQuestItemsCount(member, DIARY) < DIARY_COUNT) : (getQuestItemsCount(member, TABLE) < TABLE_COUNT);
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		Player member = getRandomPartyMember(player, npc);
		if (member == null)
		{
			return;
		}
		
		int npcId = npc.getId();
		if (DIARY_MOBS.TryGetValue(npcId,out var diaryChance))
		{
			if (getRandom(1000) >= diaryChance)
			{
				return;
			}
			
			giveItems(member, DIARY, 1);
		}
		else
		{
			if (getRandom(1000) >= TABLE_MOBS[npcId])
			{
				return;
			}
			
			giveItems(member, TABLE, 1);
		}
		
		if ((getQuestItemsCount(member, DIARY) >= DIARY_COUNT) && (getQuestItemsCount(member, TABLE) >= TABLE_COUNT))
		{
			getQuestState(member, false).setCond(2, true);
		}
		else
		{
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
