#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00901_HowLavasaurusesAreMade : Quest
{
	
	private const int ROONEY = 32049;
	
	
	
	private static readonly Dictionary<int,int> LAVASAURUSES = new();
	static Q00901_HowLavasaurusesAreMade()
 {
		LAVASAURUSES.Add(18799, 20); 
		LAVASAURUSES.Add(18800, 30); 
		LAVASAURUSES.Add(18801, 50); 
		LAVASAURUSES.Add(18802, 60); 
	}
	
	
	private const int FRAGMENT_STONE = 21909;
	private const int FRAGMENT_HEAD = 21910;
	private const int FRAGMENT_BODY = 21911;
	private const int FRAGMENT_HORN = 21912;
	
	
	private static readonly int[] FRAGMENTS =
	{
		FRAGMENT_STONE,
		FRAGMENT_HEAD,
		FRAGMENT_BODY,
		FRAGMENT_HORN
	};
	
	
	private const int TOTEM_OF_BODY = 21899;
	private const int TOTEM_OF_SPIRIT = 21900;
	private const int TOTEM_OF_COURAGE = 21901;
	private const int TOTEM_OF_FORTITUDE = 21902;
	
	
	private const int MIN_LEVEL = 76;
	private const int FRAGMENT_COUNT = 10;
	
	public Q00901_HowLavasaurusesAreMade()
	{
		Id=901;
		addStartNpc(ROONEY);
		addTalkId(ROONEY);
		addKillId(LAVASAURUSES.Keys.ToArray());
		registerQuestItems(FRAGMENTS);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("32049-03.htm"))
		{
			return qs.isCreated() && (player.getLevel() >= MIN_LEVEL) ? evt : null;
		}
		
		if (evt.Equals("32049-04.htm"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
			{
				return null;
			}
			
			qs.startQuest();
			return evt;
		}
		
		
		if (!qs.isCond(2) || hasAtLeastOneQuestItem(player, FRAGMENTS))
		{
			return null;
		}
		
		switch (evt)
		{
			case "32049-08.html":
			case "32049-09.html":
			case "32049-10.html":
			case "32049-11.html":
			{
				return evt;
			}
			case "32049-12.html":
			{
				giveTotem(qs, TOTEM_OF_BODY);
				return evt;
			}
			case "32049-13.html":
			{
				giveTotem(qs, TOTEM_OF_SPIRIT);
				return evt;
			}
			case "32049-14.html":
			{
				giveTotem(qs, TOTEM_OF_FORTITUDE);
				return evt;
			}
			case "32049-15.html":
			{
				giveTotem(qs, TOTEM_OF_COURAGE);
				return evt;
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
				return "32049-16.html";
			}
			
			qs.setState(Phase.CREATED);
		}
		
		if (qs.isCreated())
		{
			return player.getLevel() >= MIN_LEVEL ? "32049-01.htm" : "32049-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		
		if (!hasAllFragments(player))
		{
			return qs.isCond(2) ? "32049-07.html" : "32049-05.html";
		}
		
		qs.setCond(2, true);
		takeItems(player, -1, FRAGMENTS);
		return "32049-06.html";
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		
		int chance = LAVASAURUSES[npc.getId()];
		Party party = player.getParty();
		if (party == null)
		{
			rollFragment(player, npc, chance);
			return;
		}
		
		foreach (Player member in party.getMembers())
		{
			rollFragment(member, npc, chance);
		}
	}
	
	private void rollFragment(Player player, Npc npc, int chance)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted() || !LocationUtil.checkIfInRange(1500, npc, player, true))
		{
			return;
		}
		
		if (hasAllFragments(player) || (getRandom(100) >= chance))
		{
			return;
		}
		
		
		int fragment = FRAGMENTS[getRandom(FRAGMENTS.Length)];
		if (getQuestItemsCount(player, fragment) >= FRAGMENT_COUNT)
		{
			return;
		}
		
		giveItems(player, fragment, 1);
		player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
		if (hasAllFragments(player))
		{
			qs.setCond(2, true);
		}
	}
	
	private void giveTotem(QuestState qs, int totemId)
	{
		giveItems(qs.getPlayer(), totemId, 1);
		qs.exitQuest(QuestFinishType.DAILY, true);
	}
	
	private bool hasAllFragments(Player player)
	{
		foreach (int fragment in FRAGMENTS)
		{
			if (getQuestItemsCount(player, fragment) < FRAGMENT_COUNT)
			{
				return false;
			}
		}
		
		return true;
	}
}
