#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00352_HelpRoodRaiseANewPet : Quest
{
	
	private const int ROOD = 31067;
	
	
	private const int LIENRIK_EGG1 = 5860;
	private const int LIENRIK_EGG2 = 5861;
	
	
	private const int MIN_LEVEL = 39;
	
	private static readonly Dictionary<int, DropInfo> MOBS = new();
	static Q00352_HelpRoodRaiseANewPet()
 {
		MOBS.Add(20786, new DropInfo(46, 48)); 
		MOBS.Add(21644, new DropInfo(46, 48)); 
		MOBS.Add(21645, new DropInfo(69, 71)); 
	}
	
	public Q00352_HelpRoodRaiseANewPet()
	{
		Id=352;
		addStartNpc(ROOD);
		addTalkId(ROOD);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(LIENRIK_EGG1, LIENRIK_EGG2);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "31067-02.htm":
			case "31067-03.htm":
			case "31067-07.html":
			case "31067-10.html":
			{
				htmltext = evt;
				break;
			}
			case "31067-04.htm":
			{
				qs.setMemoState(1);
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "31067-08.html":
			{
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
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
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "31067-01.htm" : "31067-05.html";
		}
		else if (qs.isStarted())
		{
			long LienrikEgg1Count = getQuestItemsCount(player, LIENRIK_EGG1);
			long LienrikEgg2Count = getQuestItemsCount(player, LIENRIK_EGG2);
			if ((LienrikEgg1Count == 0) && (LienrikEgg2Count == 0))
			{
				htmltext = "31067-06.html";
			}
			else if ((LienrikEgg1Count >= 1) && (LienrikEgg2Count == 0))
			{
				if (LienrikEgg1Count >= 10)
				{
					giveAdena(player, (LienrikEgg1Count * 34) + 4000, true);
				}
				else
				{
					giveAdena(player, (LienrikEgg1Count * 34) + 2000, true);
				}
				
				takeItems(player, LIENRIK_EGG1, -1);
				htmltext = "31067-10.html";
			}
			else if (LienrikEgg1Count >= 1)
			{
				giveAdena(player, 4000 + ((LienrikEgg1Count * 34) + (LienrikEgg2Count * 1025)), true);
				takeItems(player, LIENRIK_EGG1, -1);
				takeItems(player, LIENRIK_EGG2, -1);
				htmltext = "31067-11.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isStarted() || !LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			return;
		}
		
		DropInfo info = MOBS[npc.getId()];
		int random = getRandom(100);
		if (random < info.getFirstChance())
		{
			giveItemRandomly(killer, npc, LIENRIK_EGG1, 1, 0, 1, true);
		}
		else if (random < info.getSecondChance())
		{
			giveItemRandomly(killer, npc, LIENRIK_EGG2, 1, 0, 1, true);
		}
	}
	
	internal class DropInfo
	{
		public int _firstChance;
		public int _secondChance;
		
		public DropInfo(int firstChance, int secondChance)
		{
			_firstChance = firstChance;
			_secondChance = secondChance;
		}
		
		public int getFirstChance()
		{
			return _firstChance;
		}
		
		public int getSecondChance()
		{
			return _secondChance;
		}
	}
}
