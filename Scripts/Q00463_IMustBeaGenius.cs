#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00463_IMustBeaGenius : Quest
{
	internal class DropInfo
	{
		private int _count;
		private int _chance;
		
		public DropInfo(int count, int chance)
		{
			_count = count;
			_chance = chance;
		}
		
		public int getCount()
		{
			return _count;
		}
		
		public int getSpecialChance()
		{
			return _chance;
		}
	}
	
	
	private const int GUTENHAGEN = 32069;
	
	
	private const int CORPSE_LOG = 15510;
	private const int COLLECTION = 15511;
	
	
	private static readonly Dictionary<int, DropInfo> MOBS = new();
	static Q00463_IMustBeaGenius()
 {
		MOBS.Add(22801, new DropInfo(5, 0));
		MOBS.Add(22802, new DropInfo(5, 0));
		MOBS.Add(22803, new DropInfo(5, 0));
		MOBS.Add(22804, new DropInfo(-2, 1));
		MOBS.Add(22805, new DropInfo(-2, 1));
		MOBS.Add(22806, new DropInfo(-2, 1));
		MOBS.Add(22807, new DropInfo(-1, -1));
		MOBS.Add(22809, new DropInfo(2, 2));
		MOBS.Add(22810, new DropInfo(-3, 3));
		MOBS.Add(22811, new DropInfo(3, -1));
		MOBS.Add(22812, new DropInfo(1, -1));
	}
	
	
	private static readonly int[][] REWARD =
	{
		
		new int[] { 198725, 15892, 8 },
		new int[] { 278216, 22249, 8 },
		new int[] { 317961, 25427, 8 },
		new int[] { 357706, 28606, 9 },
		new int[] { 397451, 31784, 9 },
		new int[] { 596176, 47677, 9 },
		new int[] { 715411, 57212, 10 },
		new int[] { 794901, 63569, 10 },
		new int[] { 914137, 73104, 10 },
		new int[] { 1192352, 95353, 11 }
	};
	
	
	private const int MIN_LEVEL = 70;
	
	public Q00463_IMustBeaGenius()
	{
		Id=463;
		addStartNpc(GUTENHAGEN);
		addTalkId(GUTENHAGEN);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(COLLECTION, CORPSE_LOG);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = evt;
		switch (evt)
		{
			case "collecter_gutenhagen_q0463_05.htm":
			{
				qs.startQuest();
				int number = getRandom(51) + 550;
				qs.set("number", Convert.ToString(number));
				qs.set("chance", Convert.ToString(getRandom(4)));
				htmltext = getHtm(player, evt).Replace("%num%", Convert.ToString(number));
				break;
			}
			case "collecter_gutenhagen_q0463_07.htm":
			{
				htmltext = getHtm(player, evt).Replace("%num%", qs.get("number"));
				break;
			}
			case "reward":
			{
				if (qs.isCond(2))
				{
					int rnd = getRandom(REWARD.Length);
					string str = (REWARD[rnd][2] < 10) ? "0" + REWARD[rnd][2] : Convert.ToString(REWARD[rnd][2]);
					addExpAndSp(player, REWARD[rnd][0], REWARD[rnd][1]);
					qs.exitQuest(QuestFinishType.DAILY, true);
					htmltext = "32069-" + str + ".html";
				}
				break;
			}
			case "collecter_gutenhagen_q0463_04.htm":
			{
				break;
			}
			default:
			{
				htmltext = null;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.COMPLETED:
			{
				if (!qs.isNowAvailable())
				{
					htmltext = "collecter_gutenhagen_q0463_03.htm";
					break;
				}
				
				qs.setState(Phase.CREATED); goto case Phase.CREATED;
				
			}
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() >= MIN_LEVEL) ? "collecter_gutenhagen_q0463_01.htm" : "collecter_gutenhagen_q0463_02.htm";
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(1))
				{
					htmltext = "collecter_gutenhagen_q0463_06.html";
				}
				else if (qs.getInt("var") == 1)
				{
					htmltext = "collecter_gutenhagen_q0463_08a.html";
				}
				else
				{
					takeItems(player, COLLECTION, -1);
					qs.set("var", "1");
					htmltext = "collecter_gutenhagen_q0463_08.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return;
		}
		
		if (qs.isCond(1))
		{
			bool msg = false;
			int number = MOBS[npc.getId()].getSpecialChance() == qs.getInt("chance") ? getRandom(100) + 1 : MOBS[npc.getId()].getCount();
			if (number > 0)
			{
				giveItems(player, CORPSE_LOG, number);
				msg = true;
			}
			else if ((number < 0) && ((getQuestItemsCount(player, CORPSE_LOG) + number) > 0))
			{
				takeItems(player, CORPSE_LOG, Math.Abs(number));
				msg = true;
			}
			
			if (msg)
			{
				NpcSay ns = new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.ATT_ATTACK_S1_RO_ROGUE_S2);
				ns.addStringParameter(player.getName());
				ns.addStringParameter(Convert.ToString(number));
				npc.broadcastPacket(ns);
				
				player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				if (getQuestItemsCount(player, CORPSE_LOG) >= qs.getInt("number"))
				{
					takeItems(player, CORPSE_LOG, -1);
					giveItems(player, COLLECTION, 1);
					qs.setCond(2, true);
				}
			}
		}
	}
}
