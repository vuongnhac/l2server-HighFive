#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00461_RumbleInTheBase : Quest
{
	
	private const int STAN = 30200;
	
	
	private const int SHINY_SALMON = 15503;
	private const int SHOES_STRING_OF_SEL_MAHUM = 16382;
	
	
	private const int SEL_MAHUM_COOKER = 18908;
	private static readonly Dictionary<int,int> MONSTERS = new();
	static Q00461_RumbleInTheBase()
 {
		MONSTERS.Add(22780, 581);
		MONSTERS.Add(22781, 772);
		MONSTERS.Add(22782, 581);
		MONSTERS.Add(22783, 563);
		MONSTERS.Add(22784, 581);
		MONSTERS.Add(22785, 271);
		MONSTERS.Add(SEL_MAHUM_COOKER, 782);
	}
	
	public Q00461_RumbleInTheBase()
	{
		Id=461;
		addStartNpc(STAN);
		addTalkId(STAN);
		addSpawnId(MONSTERS.Keys.ToArray());
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(SHINY_SALMON, SHOES_STRING_OF_SEL_MAHUM);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return htmltext;
		}
		
		if (evt.equalsIgnoreCase("30200-05.htm"))
		{
			qs.startQuest();
			htmltext = evt;
		}
		else if (evt.equalsIgnoreCase("30200-04.htm"))
		{
			htmltext = evt;
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		
		QuestState prev = player.getQuestState("Q00252_ItSmellsDelicious");
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = ((player.getLevel() >= 82) && (prev != null) && prev.isCompleted()) ? "30200-01.htm" : "30200-02.htm";
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(1))
				{
					htmltext = "30200-06.html";
				}
				else
				{
					addExpAndSp(player, 224784, 342528);
					qs.exitQuest(QuestFinishType.DAILY, true);
					htmltext = "30200-07.html";
				}
				break;
			}
			case Phase.COMPLETED:
			{
				if (!qs.isNowAvailable())
				{
					htmltext = "30200-03.htm";
				}
				else
				{
					qs.setState(Phase.CREATED);
					htmltext = ((player.getLevel() >= 82) && (prev != null) && (prev.getState() == Phase.COMPLETED)) ? "30200-01.htm" : "30200-02.htm";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onSpawn(Npc npc)
	{
		
		if ((npc.getId() != SEL_MAHUM_COOKER) && (getRandom(18) < 1))
		{
			npc.setScriptValue(1);
		}
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = null;
		if (getRandom(1000) >= MONSTERS[npc.getId()])
		{
			return;
		}
		
		if (npc.getId() == SEL_MAHUM_COOKER)
		{
			qs = getQuestState(player, false);
			if ((qs != null) && qs.isCond(1) && (getQuestItemsCount(player, SHINY_SALMON) < 5))
			{
				giveItems(player, SHINY_SALMON, 1);
				player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				if ((getQuestItemsCount(player, SHINY_SALMON) >= 5) && (getQuestItemsCount(player, SHOES_STRING_OF_SEL_MAHUM) >= 10))
				{
					qs.setCond(2, true);
				}
			}
		}
		else if (npc.isScriptValue(1))
		{
			Player member = getRandomPartyMember(player, 1);
			if (member == null)
			{
				return;
			}
			
			qs = getQuestState(member, false);
			if (getQuestItemsCount(member, SHOES_STRING_OF_SEL_MAHUM) < 10)
			{
				giveItems(member, SHOES_STRING_OF_SEL_MAHUM, 1);
				member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				if ((getQuestItemsCount(member, SHINY_SALMON) >= 5) && (getQuestItemsCount(member, SHOES_STRING_OF_SEL_MAHUM) >= 10))
				{
					qs.setCond(2, true);
				}
			}
		}
	}
}
