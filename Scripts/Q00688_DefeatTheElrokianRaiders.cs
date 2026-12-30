#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00688_DefeatTheElrokianRaiders : Quest
{
	
	private const int ELROKI = 22214;
	private const int DINN = 32105;
	
	
	private const int DINOSAUR_FANG_NECKLACE = 8785;
	
	
	private const int MIN_LEVEL = 75;
	private const int DROP_RATE = 448;
	private const int ADENA_PER_NECKLACE = 3000;
	private const int DONATION_COUNT = 100;
	
	public Q00688_DefeatTheElrokianRaiders()
	{
		Id=688;
		addStartNpc(DINN);
		addTalkId(DINN);
		addKillId(ELROKI);
		registerQuestItems(DINOSAUR_FANG_NECKLACE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("32105-02.htm") || evt.Equals("32105-03.html"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
			{
				return null;
			}
			
			
			if (evt.Equals("32105-03.html"))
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
			case "32105-10.html":
			{
				return evt;
			}
			case "32105-06.html":
			{
				long necklaces = getQuestItemsCount(player, DINOSAUR_FANG_NECKLACE);
				if (necklaces == 0)
				{
					return null;
				}
				
				giveAdena(player, ADENA_PER_NECKLACE * necklaces, true);
				takeItems(player, DINOSAUR_FANG_NECKLACE, -1);
				return evt;
			}
			case "donation":
			{
				if (getQuestItemsCount(player, DINOSAUR_FANG_NECKLACE) < DONATION_COUNT)
				{
					return "32105-07.html";
				}
				
				
				bool generous = getRandom(1000) < 500;
				giveAdena(player, generous ? 450000 : 150000, true);
				takeItems(player, DINOSAUR_FANG_NECKLACE, DONATION_COUNT);
				return generous ? "32105-08.html" : "32105-09.html";
			}
			case "32105-11.html":
			{
				long necklaces = getQuestItemsCount(player, DINOSAUR_FANG_NECKLACE);
				if (necklaces > 0)
				{
					giveAdena(player, ADENA_PER_NECKLACE * necklaces, true);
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
			return player.getLevel() >= MIN_LEVEL ? "32105-01.htm" : "32105-04.html";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		return hasQuestItems(player, DINOSAUR_FANG_NECKLACE) ? "32105-05.html" : "32105-12.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, -1, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		if (getRandom(1000) >= DROP_RATE)
		{
			return;
		}
		
		Player member = qs.getPlayer();
		giveItems(member, DINOSAUR_FANG_NECKLACE, 1);
		member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
}
