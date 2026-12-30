#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00341_HuntingForWildBeasts : Quest
{
	
	private const int PANO = 30078;
	
	
	private static readonly Dictionary<int,int> MONSTERS = new();
	static Q00341_HuntingForWildBeasts()
 {
		MONSTERS.Add(20203, 99);
		MONSTERS.Add(20310, 87);
		MONSTERS.Add(20021, 83);
		MONSTERS.Add(20335, 87);
	}
	
	
	private const int BEAR_SKIN = 4259;
	
	
	private const int MIN_LEVEL = 20;
	private const int ADENA_COUNT = 3710;
	private const int REQUIRED_COUNT = 20;
	
	public Q00341_HuntingForWildBeasts()
	{
		Id=341;
		addStartNpc(PANO);
		addTalkId(PANO);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(BEAR_SKIN);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs != null)
		{
			switch (evt)
			{
				case "30078-03.htm":
				{
					htmltext = evt;
					break;
				}
				case "30078-04.htm":
				{
					qs.startQuest();
					htmltext = evt;
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = player.getLevel() >= MIN_LEVEL ? "30078-01.html" : "30078-02.htm";
		}
		else if (qs.isStarted())
		{
			if (getQuestItemsCount(player, BEAR_SKIN) >= REQUIRED_COUNT)
			{
				giveAdena(player, ADENA_COUNT, true);
				qs.exitQuest(true, true);
				htmltext = "30078-05.html";
			}
			else
			{
				htmltext = "30078-06.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isPet)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCond(1) || !LocationUtil.checkIfInRange(1500, npc, player, false))
		{
			return;
		}
		
		long skins = getQuestItemsCount(player, BEAR_SKIN);
		if ((skins < REQUIRED_COUNT) && (getRandom(100) <= MONSTERS[npc.getId()]))
		{
			giveItems(player, BEAR_SKIN, 1);
			player.Sounds.Add(((++skins) < REQUIRED_COUNT) ? "ITEMSOUND_QUEST_ITEMGET" : "ITEMSOUND_QUEST_MIDDLE");
		}
	}
}
