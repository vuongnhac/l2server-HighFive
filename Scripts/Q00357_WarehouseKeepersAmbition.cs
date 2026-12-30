#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00357_WarehouseKeepersAmbition : Quest
{
	
	private const int SILVA = 30686;
	
	
	private const int JADE_CRYSTAL = 5867;
	
	
	private const int VALLEY_TREANT_ELDER = 20597;
	private static readonly Dictionary<int, Double> DROP_DATA = new();
	static Q00357_WarehouseKeepersAmbition()
 {
		DROP_DATA.Add(20594, 0.577); 
		DROP_DATA.Add(20595, 0.6); 
		DROP_DATA.Add(20596, 0.638); 
		DROP_DATA.Add(VALLEY_TREANT_ELDER, 0.062);
	}
	
	
	private const int MIN_LEVEL = 47;
	
	public Q00357_WarehouseKeepersAmbition()
	{
		Id=357;
		addStartNpc(SILVA);
		addTalkId(SILVA);
		addKillId(DROP_DATA.Keys.ToArray());
		registerQuestItems(JADE_CRYSTAL);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs != null)
		{
			switch (evt)
			{
				case "30686-01.html":
				case "30686-03.htm":
				case "30686-04.htm":
				case "30686-10.html":
				{
					htmltext = evt;
					break;
				}
				case "30686-05.htm":
				{
					if (qs.isCreated())
					{
						qs.startQuest();
						htmltext = evt;
					}
					break;
				}
				case "30686-09.html":
				{
					long crystalCount = getQuestItemsCount(player, JADE_CRYSTAL);
					if (crystalCount > 0)
					{
						long adenaReward = crystalCount * 425;
						if (crystalCount < 100)
						{
							adenaReward += 13500;
							htmltext = "30686-08.html";
						}
						else
						{
							adenaReward += 40500;
							htmltext = evt;
						}
						
						giveAdena(player, adenaReward, true);
						takeItems(player, JADE_CRYSTAL, -1);
					}
					break;
				}
				case "30686-11.html":
				{
					long crystalCount = getQuestItemsCount(player, JADE_CRYSTAL);
					if (crystalCount > 0)
					{
						giveAdena(player, (crystalCount * 425) + ((crystalCount >= 100) ? 40500 : 0), true);
						takeItems(player, JADE_CRYSTAL, -1);
					}
					
					qs.exitQuest(true, true);
					htmltext = evt;
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		string htmltext = getNoQuestMsg(talker);
		if (qs.isCreated())
		{
			htmltext = ((talker.getLevel() < MIN_LEVEL) ? "30686-01.html" : "30686-02.htm");
		}
		else if (qs.isStarted())
		{
			htmltext = (hasQuestItems(talker, JADE_CRYSTAL)) ? "30686-07.html" : "30686-06.html";
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, -1, 3, npc);
		if (qs != null)
		{
			
			int npcId = npc.getId();
			giveItemRandomly(qs.getPlayer(), npc, JADE_CRYSTAL, (npcId == VALLEY_TREANT_ELDER) ? 2 : 1, 0, DROP_DATA[npcId], true);
		}
	}
}
