#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00645_GhostsOfBatur : Quest
{
	
	private const int KARUDA = 32017;
	
	
	private const int CURSED_GRAVE_GOODS = 8089; 
	private const int CURSED_BURIAL_ITEMS = 14861; 
	
	
	private const int MIN_LEVEL = 80;
	
	
	private static readonly Dictionary<int,int> MONSTER_DROP_CHANCES = new();
	static Q00645_GhostsOfBatur()
 {
		MONSTER_DROP_CHANCES.Add(22703, 516); 
		MONSTER_DROP_CHANCES.Add(22704, 664); 
		MONSTER_DROP_CHANCES.Add(22705, 686); 
	}
	
	public Q00645_GhostsOfBatur()
	{
		Id=645;
		addStartNpc(KARUDA);
		addTalkId(KARUDA);
		addKillId(MONSTER_DROP_CHANCES.Keys.ToArray());
		registerQuestItems(CURSED_GRAVE_GOODS);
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
			case "32017-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "32017-06.html":
			case "32017-08.html":
			{
				return qs.isStarted() ? evt : null;
			}
			case "32017-09.html":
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
			return player.getLevel() >= MIN_LEVEL ? "32017-01.htm" : "32017-02.html";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		
		long count = getQuestItemsCount(player, CURSED_GRAVE_GOODS);
		if ((count > 0) && (count < 180))
		{
			giveAdena(player, 56000 + (count * 64), false);
			addExpAndSp(player, 138000, 7997);
			qs.exitQuest(true, true);
			return "32017-07.html";
		}
		
		return hasQuestItems(player, CURSED_BURIAL_ITEMS) ? "32017-04.html" : "32017-05.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, 1, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		if (getRandom(1000) >= MONSTER_DROP_CHANCES[npc.getId()])
		{
			return;
		}
		
		Player member = qs.getPlayer();
		giveItems(member, CURSED_BURIAL_ITEMS, 1);
		member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
}
