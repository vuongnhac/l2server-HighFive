#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10503_FrintezzaEmbroideredSoulCloak : Quest
{
	
	private const int OLF_ADAMS = 32612;
	
	
	private const int SCARLET_VAN_HALISHA = 29047;
	
	
	private const int FRINTEZZAS_SOUL_FRAGMENT = 21724;
	private const int SOUL_CLOAK_OF_FRINTEZZA = 21721;
	
	
	private const int MIN_LEVEL = 80;
	private const int FRAGMENT_COUNT = 20;
	
	public Q10503_FrintezzaEmbroideredSoulCloak()
	{
		Id=10503;
		addStartNpc(OLF_ADAMS);
		addTalkId(OLF_ADAMS);
		addKillId(SCARLET_VAN_HALISHA);
		registerQuestItems(FRINTEZZAS_SOUL_FRAGMENT);
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCond(1) || !LocationUtil.checkIfInRange(1500, npc, player, false))
		{
			return;
		}
		
		long missing = FRAGMENT_COUNT - getQuestItemsCount(player, FRINTEZZAS_SOUL_FRAGMENT);
		if (missing <= 0)
		{
			return;
		}
		
		long count = Math.Min(missing, getRandom(1, 2));
		giveItems(player, FRINTEZZAS_SOUL_FRAGMENT, count);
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
				else if (qs.isCond(2) && (getQuestItemsCount(player, FRINTEZZAS_SOUL_FRAGMENT) >= FRAGMENT_COUNT))
				{
					giveItems(player, SOUL_CLOAK_OF_FRINTEZZA, 1);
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
