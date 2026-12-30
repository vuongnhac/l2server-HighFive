#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00290_ThreatRemoval : Quest
{
	
	private const int PINAPS = 30201;
	
	
	private const int ENCHANT_WEAPON_S = 959;
	private const int ENCHANT_ARMOR_S = 960;
	private const int FIRE_CRYSTAL = 9552;
	private const int SEL_MAHUM_ID_TAG = 15714;
	
	
	private const int MIN_LEVEL = 82;
	private const int TAG_COUNT = 400;
	
	
	private const int SEL_MAHUM_TRAINING_OFFICER = 22776;
	private static readonly Dictionary<int,int> MOBS_TAG = new();
	static Q00290_ThreatRemoval()
 {
		MOBS_TAG.Add(22775, 932); 
		MOBS_TAG.Add(SEL_MAHUM_TRAINING_OFFICER, 397); 
		MOBS_TAG.Add(22777, 932); 
		MOBS_TAG.Add(22778, 932); 
		MOBS_TAG.Add(22780, 363); 
		MOBS_TAG.Add(22781, 483); 
		MOBS_TAG.Add(22782, 363); 
		MOBS_TAG.Add(22783, 352); 
		MOBS_TAG.Add(22784, 363); 
		MOBS_TAG.Add(22785, 169); 
	}
	
	public Q00290_ThreatRemoval()
	{
		Id=290;
		addStartNpc(PINAPS);
		addTalkId(PINAPS);
		addKillId(MOBS_TAG.Keys.ToArray());
		registerQuestItems(SEL_MAHUM_ID_TAG);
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
			case "30201-02.html":
			{
				if (!qs.isCreated() || !canStart(player))
				{
					break;
				}
				
				qs.startQuest();
				return evt;
			}
			case "30201-06.html":
			{
				if (!qs.isCond(1) || (getQuestItemsCount(player, SEL_MAHUM_ID_TAG) < TAG_COUNT))
				{
					break;
				}
				
				takeItems(player, SEL_MAHUM_ID_TAG, TAG_COUNT);
				switch (getRandom(10))
				{
					case 0:
					{
						rewardItems(player, ENCHANT_WEAPON_S, 1);
						break;
					}
					case 1:
					case 2:
					case 3:
					{
						rewardItems(player, ENCHANT_ARMOR_S, 1);
						break;
					}
					case 4:
					case 5:
					{
						rewardItems(player, ENCHANT_ARMOR_S, 2);
						break;
					}
					case 6:
					{
						rewardItems(player, ENCHANT_ARMOR_S, 3);
						break;
					}
					case 7:
					case 8:
					{
						rewardItems(player, FIRE_CRYSTAL, 1);
						break;
					}
					default:
					{
						rewardItems(player, FIRE_CRYSTAL, 2);
						break;
					}
				}
				
				return evt;
			}
			case "30201-07.html":
			{
				if (!qs.isCond(1))
				{
					break;
				}
				
				return evt;
			}
			case "exit":
			{
				if (!qs.isCond(1))
				{
					break;
				}
				
				if (hasQuestItems(player, SEL_MAHUM_ID_TAG))
				{
					return "30201-08.html";
				}
				
				qs.exitQuest(true, true);
				return "30201-09.html";
			}
			case "30201-10.html":
			{
				if (!qs.isCond(1))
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
			return canStart(player) ? "30201-01.htm" : "30201-03.html";
		}
		
		if (!qs.isCond(1))
		{
			return getNoQuestMsg(player);
		}
		
		return (getQuestItemsCount(player, SEL_MAHUM_ID_TAG) < TAG_COUNT) ? "30201-04.html" : "30201-05.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, 1, 3, npc);
		if (qs == null)
		{
			return;
		}
		
		int npcId = npc.getId();
		Player member = qs.getPlayer();
		if (npcId == SEL_MAHUM_TRAINING_OFFICER)
		{
			giveItems(member, SEL_MAHUM_ID_TAG, 1);
		}
		
		
		if (getRandom(1000) < MOBS_TAG[npcId])
		{
			giveItems(member, SEL_MAHUM_ID_TAG, 1);
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
	
	private static bool canStart(Player player)
	{
		if (player.getLevel() < MIN_LEVEL)
		{
			return false;
		}
		
		QuestState prev = player.getQuestState("Q00251_NoSecrets");
		return (prev != null) && prev.isCompleted();
	}
}
