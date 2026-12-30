#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00373_SupplierOfReagents : Quest
{
	
	private const int WESLEY = 30166;
	private const int ALCHEMIST_MIXING_URN = 31149;
	
	
	private const int HALLATE_MAID = 20822;
	private const int HALLATE_GUARDIAN = 21061;
	private const int HAMES_ORC_SHAMAN = 21115;
	private const int LAVA_WYRM = 21111;
	private const int CRENDION = 20813;
	private const int PLATINUM_TRIBE_SHAMAN = 20828;
	private const int PLATINUM_GUARDIAN_SHAMAN = 21066;
	
	
	private const int REAGENT_POUNCH1 = 6007;
	private const int REAGENT_POUNCH2 = 6008;
	private const int REAGENT_POUNCH3 = 6009;
	private const int REAGENT_BOX = 6010;
	private const int WYRM_BLOOD = 6011;
	private const int LAVA_STONE = 6012;
	private const int MOONSTONE_SHARD = 6013;
	private const int ROTTEN_BONE = 6014;
	private const int DEMONS_BLOOD = 6015;
	private const int INFERNIUM_ORE = 6016;
	private const int BLOOD_ROOT = 6017;
	private const int VOLCANIC_ASH = 6018;
	private const int QUICKSILVER = 6019;
	private const int SULFUR = 6020;
	private const int DRACOPLASM = 6021;
	private const int MAGMA_DUST = 6022;
	private const int MOON_DUST = 6023;
	private const int NECROPLASM = 6024;
	private const int DEMONPLASM = 6025;
	private const int INFERNO_DUST = 6026;
	private const int DRACONIC_ESSENCE = 6027;
	private const int FIRE_ESSENCE = 6028;
	private const int LUNARGENT = 6029;
	private const int MIDNIGHT_OIL = 6030;
	private const int DEMONIC_ESSENCE = 6031;
	private const int ABYSS_OIL = 6032;
	private const int HELLFIRE_OIL = 6033;
	private const int NIGHTMARE_OIL = 6034;
	private const int PURE_SILVER = 6320;
	private const int MIXING_MANUAL = 6317;
	private const int WESLEYS_MIXING_STONE = 5904;
	
	
	private const int MIN_LEVEL = 57;
	private static readonly Dictionary<string, int> HTML_TO_MEMO_STATE = new(20);
	private static readonly Dictionary<int, ItemHolder> MEMO_STATE_TO_ITEM = new(20);
	private static readonly Dictionary<int, Entry> MEMO_STATE_TO_REWARD = new(15);
	static Q00373_SupplierOfReagents()
 {
		
		HTML_TO_MEMO_STATE.Add("alchemical_mixing_jar_q0373_03.html", 11);
		HTML_TO_MEMO_STATE.Add("alchemical_mixing_jar_q0373_04.html", 12);
		HTML_TO_MEMO_STATE.Add("alchemical_mixing_jar_q0373_05.html", 13);
		HTML_TO_MEMO_STATE.Add("alchemical_mixing_jar_q0373_06.html", 14);
		HTML_TO_MEMO_STATE.Add("alchemical_mixing_jar_q0373_07.html", 15);
		HTML_TO_MEMO_STATE.Add("alchemical_mixing_jar_q0373_08.html", 16);
		HTML_TO_MEMO_STATE.Add("alchemical_mixing_jar_q0373_09.html", 17);
		HTML_TO_MEMO_STATE.Add("alchemical_mixing_jar_q0373_10.html", 18);
		HTML_TO_MEMO_STATE.Add("alchemical_mixing_jar_q0373_11.html", 19);
		HTML_TO_MEMO_STATE.Add("alchemical_mixing_jar_q0373_12.html", 20);
		HTML_TO_MEMO_STATE.Add("alchemical_mixing_jar_q0373_13.html", 21);
		HTML_TO_MEMO_STATE.Add("alchemical_mixing_jar_q0373_14.html", 22);
		HTML_TO_MEMO_STATE.Add("alchemical_mixing_jar_q0373_15.html", 23);
		HTML_TO_MEMO_STATE.Add("alchemical_mixing_jar_q0373_16.html", 24);
		MEMO_STATE_TO_ITEM.Add(11, new ItemHolder(WYRM_BLOOD, 10));
		MEMO_STATE_TO_ITEM.Add(12, new ItemHolder(LAVA_STONE, 10));
		MEMO_STATE_TO_ITEM.Add(13, new ItemHolder(MOONSTONE_SHARD, 10));
		MEMO_STATE_TO_ITEM.Add(14, new ItemHolder(ROTTEN_BONE, 10));
		MEMO_STATE_TO_ITEM.Add(15, new ItemHolder(DEMONS_BLOOD, 10));
		MEMO_STATE_TO_ITEM.Add(16, new ItemHolder(INFERNIUM_ORE, 10));
		MEMO_STATE_TO_ITEM.Add(17, new ItemHolder(DRACOPLASM, 10));
		MEMO_STATE_TO_ITEM.Add(18, new ItemHolder(MAGMA_DUST, 10));
		MEMO_STATE_TO_ITEM.Add(19, new ItemHolder(MOON_DUST, 10));
		MEMO_STATE_TO_ITEM.Add(20, new ItemHolder(NECROPLASM, 10));
		MEMO_STATE_TO_ITEM.Add(21, new ItemHolder(DEMONPLASM, 10));
		MEMO_STATE_TO_ITEM.Add(22, new ItemHolder(INFERNO_DUST, 10));
		MEMO_STATE_TO_ITEM.Add(23, new ItemHolder(FIRE_ESSENCE, 1));
		MEMO_STATE_TO_ITEM.Add(24, new ItemHolder(LUNARGENT, 1));
		
		
		HTML_TO_MEMO_STATE.Add("alchemical_mixing_jar_q0373_19.html", 1100);
		HTML_TO_MEMO_STATE.Add("alchemical_mixing_jar_q0373_20.html", 1200);
		HTML_TO_MEMO_STATE.Add("alchemical_mixing_jar_q0373_21.html", 1300);
		HTML_TO_MEMO_STATE.Add("alchemical_mixing_jar_q0373_22.html", 1400);
		HTML_TO_MEMO_STATE.Add("alchemical_mixing_jar_q0373_23.html", 1500);
		HTML_TO_MEMO_STATE.Add("alchemical_mixing_jar_q0373_24.html", 1600);
		MEMO_STATE_TO_ITEM.Add(1100, new ItemHolder(BLOOD_ROOT, 1));
		MEMO_STATE_TO_ITEM.Add(1200, new ItemHolder(VOLCANIC_ASH, 1));
		MEMO_STATE_TO_ITEM.Add(1300, new ItemHolder(QUICKSILVER, 1));
		MEMO_STATE_TO_ITEM.Add(1400, new ItemHolder(SULFUR, 1));
		MEMO_STATE_TO_ITEM.Add(1500, new ItemHolder(DEMONIC_ESSENCE, 1));
		MEMO_STATE_TO_ITEM.Add(1600, new ItemHolder(MIDNIGHT_OIL, 1));
		
		
		MEMO_STATE_TO_REWARD.Add(1111, new Entry(DRACOPLASM, "alchemical_mixing_jar_q0373_30.html"));
		MEMO_STATE_TO_REWARD.Add(1212, new Entry(MAGMA_DUST, "alchemical_mixing_jar_q0373_31.html"));
		MEMO_STATE_TO_REWARD.Add(1213, new Entry(MOON_DUST, "alchemical_mixing_jar_q0373_32.html"));
		MEMO_STATE_TO_REWARD.Add(1114, new Entry(NECROPLASM, "alchemical_mixing_jar_q0373_33.html"));
		MEMO_STATE_TO_REWARD.Add(1115, new Entry(DEMONPLASM, "alchemical_mixing_jar_q0373_34.html"));
		MEMO_STATE_TO_REWARD.Add(1216, new Entry(INFERNO_DUST, "alchemical_mixing_jar_q0373_35.html"));
		MEMO_STATE_TO_REWARD.Add(1317, new Entry(DRACONIC_ESSENCE, "alchemical_mixing_jar_q0373_36.html"));
		MEMO_STATE_TO_REWARD.Add(1418, new Entry(FIRE_ESSENCE, "alchemical_mixing_jar_q0373_37.html"));
		MEMO_STATE_TO_REWARD.Add(1319, new Entry(LUNARGENT, "alchemical_mixing_jar_q0373_38.html"));
		MEMO_STATE_TO_REWARD.Add(1320, new Entry(MIDNIGHT_OIL, "alchemical_mixing_jar_q0373_39.html"));
		MEMO_STATE_TO_REWARD.Add(1421, new Entry(DEMONIC_ESSENCE, "alchemical_mixing_jar_q0373_40.html"));
		MEMO_STATE_TO_REWARD.Add(1422, new Entry(ABYSS_OIL, "alchemical_mixing_jar_q0373_41.html"));
		MEMO_STATE_TO_REWARD.Add(1523, new Entry(HELLFIRE_OIL, "alchemical_mixing_jar_q0373_42.html"));
		MEMO_STATE_TO_REWARD.Add(1624, new Entry(NIGHTMARE_OIL, "alchemical_mixing_jar_q0373_43.html"));
		MEMO_STATE_TO_REWARD.Add(1324, new Entry(PURE_SILVER, "alchemical_mixing_jar_q0373_46.html"));
	}
	
	public Q00373_SupplierOfReagents()
	{
		Id=373;
		addStartNpc(WESLEY);
		addKillId(HALLATE_GUARDIAN, HALLATE_MAID, HAMES_ORC_SHAMAN, LAVA_WYRM, CRENDION, PLATINUM_GUARDIAN_SHAMAN, PLATINUM_TRIBE_SHAMAN);
		addTalkId(WESLEY, ALCHEMIST_MIXING_URN);
		registerQuestItems(WESLEYS_MIXING_STONE, MIXING_MANUAL);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs == null)
		{
			return htmltext;
		}
		
		switch (evt)
		{
			case "bandor_q0373_03.htm":
			case "bandor_q0373_08.html":
			case "bandor_q0373_04a.html":
			case "bandor_q0373_04b.html":
			case "bandor_q0373_04c.html":
			case "bandor_q0373_04d.html":
			case "alchemical_mixing_jar_q0373_18.html":
			{
				htmltext = evt;
				break;
			}
			case "bandor_q0373_04.html":
			{
				if ((player.getLevel() >= MIN_LEVEL) && qs.isCreated())
				{
					giveItems(player, WESLEYS_MIXING_STONE, 1);
					giveItems(player, MIXING_MANUAL, 1);
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "bandor_q0373_09.html":
			{
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
			case "alchemical_mixing_jar_q0373_02.html":
			{
				qs.setMemoState(0);
				qs.setMemoStateEx(1, 0);
				htmltext = evt;
				break;
			}
			case "alchemical_mixing_jar_q0373_03.html":
			case "alchemical_mixing_jar_q0373_04.html":
			case "alchemical_mixing_jar_q0373_05.html":
			case "alchemical_mixing_jar_q0373_06.html":
			case "alchemical_mixing_jar_q0373_07.html":
			case "alchemical_mixing_jar_q0373_08.html":
			case "alchemical_mixing_jar_q0373_09.html":
			case "alchemical_mixing_jar_q0373_10.html":
			case "alchemical_mixing_jar_q0373_11.html":
			case "alchemical_mixing_jar_q0373_12.html":
			case "alchemical_mixing_jar_q0373_13.html":
			case "alchemical_mixing_jar_q0373_14.html":
			case "alchemical_mixing_jar_q0373_15.html":
			case "alchemical_mixing_jar_q0373_16.html":
			case "alchemical_mixing_jar_q0373_19.html":
			case "alchemical_mixing_jar_q0373_20.html":
			case "alchemical_mixing_jar_q0373_21.html":
			case "alchemical_mixing_jar_q0373_22.html":
			case "alchemical_mixing_jar_q0373_23.html":
			case "alchemical_mixing_jar_q0373_24.html":
			{
				int memoState = HTML_TO_MEMO_STATE[evt];
				if (hasItem(player, MEMO_STATE_TO_ITEM[memoState]))
				{
					
					qs.setMemoState(qs.getMemoState() + memoState);
					htmltext = evt;
					player.Sounds.Add("SKILLSOUND_LIQUID_MIX");
				}
				else
				{
					
					takeItem(player, MEMO_STATE_TO_ITEM[qs.getMemoState()]);
					if (evt.Equals("alchemical_mixing_jar_q0373_19.html"))
					{
						htmltext = "alchemical_mixing_jar_q0373_25.html";
					}
					else
					{
						htmltext = "alchemical_mixing_jar_q0373_17.html";
					}
				}
				break;
			}
			case "alchemical_mixing_jar_q0373_26.html":
			{
				if (qs.isMemoState(1324))
				{
					htmltext = "alchemical_mixing_jar_q0373_26a.html";
				}
				else
				{
					htmltext = evt;
				}
				break;
			}
			case "alchemical_mixing_jar_q0373_27.html":
			{
				qs.setMemoStateEx(1, 1); 
				htmltext = evt;
				break;
			}
			case "alchemical_mixing_jar_q0373_28a.html":
			{
				if (getRandom(100) < 33)
				{
					qs.setMemoStateEx(1, 3); 
				}
				else
				{
					qs.setMemoStateEx(1, 0);
				}
				
				htmltext = evt;
				break;
			}
			case "alchemical_mixing_jar_q0373_29a.html":
			{
				if (getRandom(100) < 20)
				{
					qs.setMemoStateEx(1, 5); 
				}
				else
				{
					qs.setMemoStateEx(1, 0);
				}
				
				htmltext = evt;
				break;
			}
			case "mixitems":
			{
				int memoState = qs.getMemoState();
				ItemHolder item1 = MEMO_STATE_TO_ITEM[memoState % 100];
				ItemHolder item2 = MEMO_STATE_TO_ITEM[(memoState / 100) * 100];
				Entry reward = MEMO_STATE_TO_REWARD.GetValueOrDefault(memoState);
				QuestState q235 = player.getQuestState("Q00235_MimirsElixir");
				if ((reward == null) || qs.isMemoStateEx(1, 0))
				{
					takeItem(player, item1);
					takeItem(player, item2);
					htmltext = (reward == null) ? "alchemical_mixing_jar_q0373_44.html" : "alchemical_mixing_jar_q0373_45.html";
					player.Sounds.Add("SKILLSOUND_LIQUID_FAIL");
				}
				else if ((memoState != 1324) || ((memoState == 1324) && (q235 != null) && q235.isStarted() && !hasQuestItems(player, reward.getItem())))
				{
					if ((item1 != null) && (item2 != null) && hasItem(player, item1) && hasItem(player, item2))
					{
						takeItem(player, item1);
						takeItem(player, item2);
						giveItems(player, reward.getItem(), (memoState == 1324) ? 1 : qs.getMemoStateEx(1));
						qs.setMemoState(0);
						qs.setMemoStateEx(1, 0);
						htmltext = reward.getHtml();
						player.Sounds.Add("SKILLSOUND_LIQUID_SUCCESS");
					}
					else
					{
						htmltext = "alchemical_mixing_jar_q0373_44.html";
						player.Sounds.Add("SKILLSOUND_LIQUID_FAIL");
					}
				}
				else
				{
					htmltext = "alchemical_mixing_jar_q0373_44.html";
				}
				break;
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
			if (talker.getLevel() < MIN_LEVEL)
			{
				htmltext = "bandor_q0373_01.html";
			}
			else
			{
				htmltext = "bandor_q0373_02.htm";
			}
		}
		else if (qs.isStarted())
		{
			if (npc.getId() == WESLEY)
			{
				htmltext = "bandor_q0373_05.html";
			}
			else
			{
				htmltext = "alchemical_mixing_jar_q0373_01.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, -1, 3, npc);
		if (qs != null)
		{
			switch (npc.getId())
			{
				case HALLATE_GUARDIAN:
				{
					int chance = getRandom(1000);
					if (chance < 766)
					{
						giveItemRandomly(qs.getPlayer(), npc, DEMONS_BLOOD, 3, 0, 1, true);
					}
					else if (chance < 876)
					{
						giveItemRandomly(qs.getPlayer(), npc, MOONSTONE_SHARD, 1, 0, 1, true);
					}
					break;
				}
				case HALLATE_MAID:
				{
					int chance = getRandom(100);
					if (chance < 45)
					{
						giveItemRandomly(qs.getPlayer(), npc, REAGENT_POUNCH1, 1, 0, 1, true);
					}
					else if (chance < 65)
					{
						giveItemRandomly(qs.getPlayer(), npc, VOLCANIC_ASH, 1, 0, 1, true);
					}
					break;
				}
				case HAMES_ORC_SHAMAN:
				{
					if (getRandom(1000) < 616)
					{
						giveItemRandomly(qs.getPlayer(), npc, REAGENT_POUNCH3, 1, 0, 1, true);
					}
					break;
				}
				case LAVA_WYRM:
				{
					int chance = getRandom(1000);
					if (chance < 666)
					{
						giveItemRandomly(qs.getPlayer(), npc, WYRM_BLOOD, 1, 0, 1, true);
					}
					else if (chance < 989)
					{
						giveItemRandomly(qs.getPlayer(), npc, LAVA_STONE, 1, 0, 1, true);
					}
					break;
				}
				case CRENDION:
				{
					if (getRandom(1000) < 618)
					{
						giveItemRandomly(qs.getPlayer(), npc, ROTTEN_BONE, 1, 0, 1, true);
					}
					else
					{
						giveItemRandomly(qs.getPlayer(), npc, QUICKSILVER, 1, 0, 1, true);
					}
					break;
				}
				case PLATINUM_GUARDIAN_SHAMAN:
				{
					if (getRandom(1000) < 444)
					{
						giveItemRandomly(qs.getPlayer(), npc, REAGENT_BOX, 1, 0, 1, true);
					}
					break;
				}
				case PLATINUM_TRIBE_SHAMAN:
				{
					if (getRandom(1000) < 658)
					{
						giveItemRandomly(qs.getPlayer(), npc, REAGENT_POUNCH2, 1, 0, 1, true);
					}
					else
					{
						giveItemRandomly(qs.getPlayer(), npc, QUICKSILVER, 2, 0, 1, true);
					}
					break;
				}
			}
		}
	}
	
	internal class Entry
	{
		private int item;
		private string html;
		
		public Entry(int item, string html)
		{
			this.item = item;
			this.html = html;
		}
		
		public int getItem()
		{
			return item;
		}
		
		public string getHtml()
		{
			return html;
		}
	}
}
