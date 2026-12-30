#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00690_JudesRequest : Quest
{
	
	private const int JUDE = 32356;
	
	
	private const int EVIL_WEAPON = 10327;
	
	
	private const int MIN_LEVEL = 78;
	private const int BULK_COUNT = 200;
	private const int SMALL_COUNT = 5;
	private const int SMALL_REWARD_COUNT = 3;
	
	
	private static readonly Dictionary<int,int> MONSTERS = new();
	static Q00690_JudesRequest()
 {
		MONSTERS.Add(22398, 173); 
		MONSTERS.Add(22399, 246); 
	}
	
	
	private static readonly int[] BULK_REWARDS =
	{
		10373,
		10374,
		10375,
		10376,
		10377,
		10378,
		10379,
		10380,
		10381
	};
	
	
	private static readonly int[] SMALL_REWARDS =
	{
		10397,
		10398,
		10399,
		10400,
		10401,
		10402,
		10403,
		10404,
		10405
	};
	
	public Q00690_JudesRequest()
	{
		Id=690;
		addStartNpc(JUDE);
		addTalkId(JUDE);
		addKillId(MONSTERS.Keys.ToArray());
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("32356-03.htm"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
			{
				return null;
			}
			
			qs.startQuest();
			return evt;
		}
		
		if (!qs.isStarted())
		{
			return null;
		}
		
		switch (evt)
		{
			case "32356-06.htm":
			{
				return evt;
			}
			case "32356-07.htm":
			{
				if (getQuestItemsCount(player, EVIL_WEAPON) < BULK_COUNT)
				{
					return "32356-07a.htm";
				}
				
				giveItems(player, getRandomEntry(BULK_REWARDS), 1);
				takeItems(player, EVIL_WEAPON, BULK_COUNT);
				player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
				return evt;
			}
			case "32356-09.htm":
			{
				if (getQuestItemsCount(player, EVIL_WEAPON) < SMALL_COUNT)
				{
					return "32356-09a.htm";
				}
				
				giveItems(player, getRandomEntry(SMALL_REWARDS), SMALL_REWARD_COUNT);
				takeItems(player, EVIL_WEAPON, SMALL_COUNT);
				player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
				return evt;
			}
			case "32356-08.htm":
			{
				takeItems(player, EVIL_WEAPON, -1);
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
			return player.getLevel() >= MIN_LEVEL ? "32356-01.htm" : "32356-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		long weapons = getQuestItemsCount(player, EVIL_WEAPON);
		if (weapons >= BULK_COUNT)
		{
			return "32356-04.htm";
		}
		
		return weapons < SMALL_COUNT ? "32356-05a.htm" : "32356-05.htm";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, -1, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		if (getRandom(1000) >= MONSTERS[npc.getId()])
		{
			return;
		}
		
		Player member = qs.getPlayer();
		giveItems(member, EVIL_WEAPON, 1);
		member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
}
