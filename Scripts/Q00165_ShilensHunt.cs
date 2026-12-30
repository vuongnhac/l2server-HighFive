#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00165_ShilensHunt : Quest
{
	
	private const int NELSYA = 30348;
	
	
	private static readonly Dictionary<int,int> MONSTERS = new();
	static Q00165_ShilensHunt()
 {
		MONSTERS.Add(20456, 3); 
		MONSTERS.Add(20529, 1); 
		MONSTERS.Add(20532, 1); 
		MONSTERS.Add(20536, 2); 
	}
	
	
	private const int LESSER_HEALING_POTION = 1060;
	private const int DARK_BEZOAR = 1160;
	
	
	private const int MIN_LEVEL = 3;
	private const int REQUIRED_COUNT = 13;
	
	public Q00165_ShilensHunt()
	{
		Id=165;
		addStartNpc(NELSYA);
		addTalkId(NELSYA);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(DARK_BEZOAR);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && evt.equalsIgnoreCase("sentry_nelsya_q0321_03.htm"))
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
				htmltext = (player.getRace() == Race.DARK_ELF) ? (player.getLevel() >= MIN_LEVEL) ? "sentry_nelsya_q0321_02.htm" : "sentry_nelsya_q0321_01.htm" : "sentry_nelsya_q0321_00.htm";
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(2) && (getQuestItemsCount(player, DARK_BEZOAR) >= REQUIRED_COUNT))
				{
					giveItems(player, LESSER_HEALING_POTION, 5);
					addExpAndSp(player, 1000, 0);
					qs.exitQuest(false, true);
					htmltext = "sentry_nelsya_q0321_05.html";
				}
				else
				{
					htmltext = "sentry_nelsya_q0321_04.html";
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(player);
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isCond(1) || (getRandom(3) >= MONSTERS[npc.getId()]))
		{
			return;
		}
		
		giveItems(killer, DARK_BEZOAR, 1);
		if (getQuestItemsCount(killer, DARK_BEZOAR) < REQUIRED_COUNT)
		{
			killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
		else
		{
			qs.setCond(2, true);
		}
	}
}
