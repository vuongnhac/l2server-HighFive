#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00287_FiguringItOut : Quest
{
	
	private const int LAKI = 32742;
	
	
	private static readonly Dictionary<int, VialDrop> MONSTERS = new();
	static Q00287_FiguringItOut()
 {
		MONSTERS.Add(22768, new VialDrop(0, 509)); 
		MONSTERS.Add(22769, new VialDrop(0, 689)); 
		MONSTERS.Add(22770, new VialDrop(1, 123)); 
		MONSTERS.Add(22771, new VialDrop(1, 159)); 
		MONSTERS.Add(22772, new VialDrop(0, 739)); 
		MONSTERS.Add(22773, new VialDrop(0, 737)); 
		MONSTERS.Add(22774, new VialDrop(1, 261)); 
	}
	
	
	private const int VIAL_OF_TANTA_BLOOD = 15499;
	
	
	
	private static readonly MoiraiReward[] MOIRAI =
	{
		new MoiraiReward(10, new ItemHolder(15776, 1)),
		new MoiraiReward(20, new ItemHolder(15779, 1)),
		new MoiraiReward(30, new ItemHolder(15782, 1)),
		new MoiraiReward(35, new ItemHolder(15785, 1)),
		new MoiraiReward(40, new ItemHolder(15788, 1)),
		new MoiraiReward(44, new ItemHolder(15812, 1)),
		new MoiraiReward(48, new ItemHolder(15813, 1)),
		new MoiraiReward(50, new ItemHolder(15814, 1)),
		new MoiraiReward(60, new ItemHolder(15646, 5)),
		new MoiraiReward(70, new ItemHolder(15649, 5)),
		new MoiraiReward(80, new ItemHolder(15652, 5)),
		new MoiraiReward(85, new ItemHolder(15655, 5)),
		new MoiraiReward(90, new ItemHolder(15658, 5)),
		new MoiraiReward(94, new ItemHolder(15772, 1)),
		new MoiraiReward(97, new ItemHolder(15773, 1)),
		new MoiraiReward(100, new ItemHolder(15774, 1))
	};
	
	private static readonly ItemHolder[] ICARUS =
	{
		new ItemHolder(10381, 1),
		new ItemHolder(10405, 1),
		new ItemHolder(10405, 4),
		new ItemHolder(10405, 4),
		new ItemHolder(10405, 6)
	};
	
	
	private const int MIN_LEVEL = 82;
	private const int MOIRAI_PRICE = 100;
	private const int ICARUS_PRICE = 500;
	
	public Q00287_FiguringItOut()
	{
		Id=287;
		addStartNpc(LAKI);
		addTalkId(LAKI);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(VIAL_OF_TANTA_BLOOD);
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
			case "32742-02.htm":
			{
				if (!qs.isCreated() || !canStart(player))
				{
					break;
				}
				
				return evt;
			}
			case "32742-03.htm":
			{
				if (!qs.isCreated() || !canStart(player))
				{
					break;
				}
				
				qs.startQuest();
				return evt;
			}
			case "Icarus":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				if (getQuestItemsCount(player, VIAL_OF_TANTA_BLOOD) < ICARUS_PRICE)
				{
					return "32742-07.html";
				}
				
				giveItems(player, getRandomEntry(ICARUS));
				takeItems(player, VIAL_OF_TANTA_BLOOD, ICARUS_PRICE);
				player.Sounds.Add("ITEMSOUND_QUEST_FINISH");
				return "32742-06.html";
			}
			case "Moirai":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				if (getQuestItemsCount(player, VIAL_OF_TANTA_BLOOD) < MOIRAI_PRICE)
				{
					return "32742-09.html";
				}
				
				int roll = getRandom(100);
				int index = 0;
				for (;index < MOIRAI.Length-1 && roll >= MOIRAI[index].getRollCeiling();)
				{
					index++;
				}
				
				giveItems(player, MOIRAI[index].getItem());
				takeItems(player, VIAL_OF_TANTA_BLOOD, MOIRAI_PRICE);
				player.Sounds.Add("ITEMSOUND_QUEST_FINISH");
				return "32742-08.html";
			}
			case "32742-10.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				return evt;
			}
			case "32742-11.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				if (hasQuestItems(player, VIAL_OF_TANTA_BLOOD))
				{
					return evt;
				}
				
				qs.exitQuest(true, true);
				return "32742-12.html";
			}
			case "32742-13.html":
			{
				if (!qs.isStarted())
				{
					break;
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
			return canStart(player) ? "32742-01.htm" : "32742-14.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		return (getQuestItemsCount(player, VIAL_OF_TANTA_BLOOD) < MOIRAI_PRICE) ? "32742-04.html" : "32742-05.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, 1, 3, npc);
		if (qs == null)
		{
			return;
		}
		
		VialDrop drop = MONSTERS[npc.getId()];
		Player member = qs.getPlayer();
		int baseCount = drop.getBaseCount();
		if (baseCount > 0)
		{
			giveItems(member, VIAL_OF_TANTA_BLOOD, baseCount);
		}
		
		
		if (getRandom(1000) < drop.getRollCeiling())
		{
			giveItems(member, VIAL_OF_TANTA_BLOOD, 1);
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
	
	private static bool canStart(Player player)
	{
		if (player.getLevel() < MIN_LEVEL)
		{
			return false;
		}
		
		QuestState prev = player.getQuestState("Q00250_WatchWhatYouEat");
		return (prev != null) && prev.isCompleted();
	}
	
	internal class VialDrop
	{
		private int _baseCount;
		private int _rollCeiling;
		
		public VialDrop(int baseCount, int rollCeiling)
		{
			_baseCount = baseCount;
			_rollCeiling = rollCeiling;
		}
		
		public int getBaseCount()
		{
			return _baseCount;
		}
		
		public int getRollCeiling()
		{
			return _rollCeiling;
		}
	}
	
	internal class MoiraiReward
	{
		private int _rollCeiling;
		private ItemHolder _item;
		
		public MoiraiReward(int rollCeiling, ItemHolder item)
		{
			_rollCeiling = rollCeiling;
			_item = item;
		}
		
		public int getRollCeiling()
		{
			return _rollCeiling;
		}
		
		public ItemHolder getItem()
		{
			return _item;
		}
	}
}
