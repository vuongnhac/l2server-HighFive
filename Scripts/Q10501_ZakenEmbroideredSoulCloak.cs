#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10501_ZakenEmbroideredSoulCloak : Quest
{
	
	private const int OLF_ADAMS = 32612;
	
	
	private const int ZAKEN = 29181;
	
	
	private const int ZAKENS_SOUL_FRAGMENT = 21722;
	private const int SOUL_CLOAK_OF_ZAKEN = 21719;
	
	
	private const int MIN_LEVEL = 78;
	private const int FRAGMENT_COUNT = 20;
	
	public Q10501_ZakenEmbroideredSoulCloak()
	{
		Id=10501;
		addStartNpc(OLF_ADAMS);
		addTalkId(OLF_ADAMS);
		addKillId(ZAKEN);
		registerQuestItems(ZAKENS_SOUL_FRAGMENT);
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCond(1) || !LocationUtil.checkIfInRange(1500, npc, player, false))
		{
			return;
		}
		
		long missing = FRAGMENT_COUNT - getQuestItemsCount(player, ZAKENS_SOUL_FRAGMENT);
		if (missing <= 0)
		{
			return;
		}
		
		long count = Math.Min(missing, getRandom(1, 2));
		giveItems(player, ZAKENS_SOUL_FRAGMENT, count);
		if (count == missing)
		{
			qs.setCond(2, true);
			return;
		}
		
		player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && qs.isCreated() && (player.getLevel() >= MIN_LEVEL) && evt.Equals("32612-04.html"))
		{
			qs.startQuest();
			return evt;
		}
		
		return null;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		executeForEachPlayer(killer, npc, isSummon, true, true);
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() < MIN_LEVEL) ? "32612-02.html" : "32612-01.htm";
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(1))
				{
					htmltext = "32612-05.html";
				}
				else if (qs.isCond(2) && (getQuestItemsCount(player, ZAKENS_SOUL_FRAGMENT) >= FRAGMENT_COUNT))
				{
					giveItems(player, SOUL_CLOAK_OF_ZAKEN, 1);
					player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
					qs.exitQuest(false, true);
					htmltext = "32612-06.html";
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = "32612-03.html";
				break;
			}
		}
		
		return htmltext;
	}
}
