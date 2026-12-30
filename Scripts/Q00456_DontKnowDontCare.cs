#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00456_DontKnowDontCare : Quest
{
	
	
	private static readonly int[] SEPARATED_SOUL =
	{
		32864, 32865, 32866, 32867, 32868, 32869, 32870, 32891
	};
	
	private const int DRAKE_LORD_CORPSE = 32884;
	private const int BEHEMOTH_LEADER_CORPSE = 32885;
	private const int DRAGON_BEAST_CORPSE = 32886;
	
	
	private const int DRAKE_LORD_ESSENCE = 17251;
	private const int BEHEMOTH_LEADER_ESSENCE = 17252;
	private const int DRAGON_BEAST_ESSENCE = 17253;
	
	
	private const int MIN_PLAYERS = 18;
	private const int MIN_LEVEL = 80;
	private static readonly Dictionary<int,int> MONSTER_NPCS = new();
	private static readonly Dictionary<int,int> MONSTER_ESSENCES = new();
	static Q00456_DontKnowDontCare()
 {
		MONSTER_NPCS.Add(25725, DRAKE_LORD_CORPSE);
		MONSTER_NPCS.Add(25726, BEHEMOTH_LEADER_CORPSE);
		MONSTER_NPCS.Add(25727, DRAGON_BEAST_CORPSE);
		MONSTER_ESSENCES.Add(DRAKE_LORD_CORPSE, DRAKE_LORD_ESSENCE);
		MONSTER_ESSENCES.Add(BEHEMOTH_LEADER_CORPSE, BEHEMOTH_LEADER_ESSENCE);
		MONSTER_ESSENCES.Add(DRAGON_BEAST_CORPSE, DRAGON_BEAST_ESSENCE);
	}
	
	
	private static readonly int[] WEAPONS =
	{
		15558, 
		15559, 
		15560, 
		15561, 
		15562, 
		15563, 
		15564, 
		15565, 
		15566, 
		15567, 
		15568, 
		15569, 
		15570, 
		15571, 
	};
	private static readonly int[] ARMOR =
	{
		15743, 
		15746, 
		15749, 
		15752, 
		15755, 
		15758, 
		15744, 
		15747, 
		15750, 
		15753, 
		15756, 
		15745, 
		15748, 
		15751, 
		15754, 
		15757, 
		15759, 
	};
	private static readonly int[] ACCESSORIES =
	{
		15763, 
		15764, 
		15765, 
	};
	private static readonly int[] ATTRIBUTE_CRYSTALS =
	{
		9552, 
		9553, 
		9554, 
		9555, 
		9557, 
	};
	
	
	private const int DARK_CRYSTAL = 9556;
	private const int BLESSED_SCROLL_ENCHANT_WEAPON_S = 6577;
	private const int BLESSED_SCROLL_ENCHANT_ARMOR_S = 6578;
	private const int SCROLL_ENCHANT_WEAPON_S = 959;
	private const int GEMSTONE_S = 2134;
	private Dictionary<int, HashSet<int>> allowedPlayerMap = new();
	
	public Q00456_DontKnowDontCare()
	{
		Id=456;
		addStartNpc(SEPARATED_SOUL);
		addTalkId(SEPARATED_SOUL);
		addFirstTalkId(DRAKE_LORD_CORPSE, BEHEMOTH_LEADER_CORPSE, DRAGON_BEAST_CORPSE);
		addTalkId(DRAKE_LORD_CORPSE, BEHEMOTH_LEADER_CORPSE, DRAGON_BEAST_CORPSE);
		addKillId(MONSTER_NPCS.Keys.ToArray());
		registerQuestItems(DRAKE_LORD_ESSENCE, BEHEMOTH_LEADER_ESSENCE, DRAGON_BEAST_ESSENCE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		switch (evt)
		{
			case "32864-04.htm":
			case "32864-05.htm":
			case "32864-06.htm":
			{
				if ((qs != null) && qs.isCreated())
				{
					htmltext = evt;
				}
				break;
			}
			case "32864-07.htm":
			{
				if ((qs != null) && qs.isCreated())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "unspawnRaidCorpse":
			{
				allowedPlayerMap.Remove(npc.getObjectId());
				npc.deleteMe();
				break;
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (SEPARATED_SOUL.Contains(npc.getId()))
		{
			switch (qs.getState())
			{
				case Phase.COMPLETED:
				{
					if (!qs.isNowAvailable())
					{
						htmltext = "32864-02.html";
						break;
					}
					
					qs.setState(Phase.CREATED); goto case Phase.CREATED;
					
				}
				case Phase.CREATED:
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "32864-01.htm" : "32864-03.html";
					break;
				}
				case Phase.STARTED:
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = hasAtLeastOneQuestItem(player, getRegisteredItemIds()) ? "32864-09.html" : "32864-08.html";
							break;
						}
						case 2:
						{
							if (hasQuestItems(player, getRegisteredItemIds()))
							{
								rewardPlayer(player, npc);
								qs.exitQuest(QuestFinishType.DAILY, true);
								htmltext = "32864-10.html";
							}
							break;
						}
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override string onFirstTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		HashSet<int> allowedPlayers = allowedPlayerMap.GetValueOrDefault(npc.getObjectId());
		if ((qs == null) || !qs.isCond(1) || (allowedPlayers == null) || !allowedPlayers.Contains(player.getObjectId()))
		{
			return npc.getId() + "-02.html";
		}
		
		int essence = MONSTER_ESSENCES[npc.getId()];
		string htmltext;
		if (hasQuestItems(player, essence))
		{
			htmltext = npc.getId() + "-03.html";
		}
		else
		{
			giveItems(player, essence, 1);
			htmltext = npc.getId() + "-01.html";
			if (hasQuestItems(player, getRegisteredItemIds()))
			{
				qs.setCond(2, true);
			}
			else
			{
				player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (!killer.isInParty() || !killer.getParty().isInCommandChannel())
		{
			
			return;
		}
		
		CommandChannel cc = killer.getParty().getCommandChannel();
		if (cc.getMemberCount() < MIN_PLAYERS)
		{
			return;
		}
		
		HashSet<int> allowedPlayers = new();
		foreach(Player attacker in npc.Contributors)
        {
            if (attacker.isInParty() 
				&& attacker.getParty().isInCommandChannel() 
				&& attacker.getParty().getCommandChannel().Equals(cc) 
				&& LocationUtil.checkIfInRange(1500, npc, attacker, true))
			{
				allowedPlayers.Add(attacker.getObjectId());
			}
		}
		
		if (allowedPlayers.Count>0)
		{
			
			Npc spawned = addSpawn(MONSTER_NPCS[npc.getId()], npc, true, 0);
			allowedPlayerMap.Add(spawned.getObjectId(), allowedPlayers);
			startScriptTimer("unspawnRaidCorpse", 300000, npc);
		}
	}
	
	private void rewardPlayer(Player player, Npc npc)
	{
		int chance = getRandom(100000);
		int reward;
		int count = 1;
		if (chance < 1700)
		{
			reward = getRandomEntry(ARMOR);
		}
		else if (chance < 2000)
		{
			reward = getRandomEntry(ACCESSORIES);
		}
		else if (chance < 2700)
		{
			reward = getRandomEntry(WEAPONS);
		}
		else if (chance < 3250)
		{
			reward = BLESSED_SCROLL_ENCHANT_WEAPON_S;
		}
		else if (chance < 4250)
		{
			reward = BLESSED_SCROLL_ENCHANT_ARMOR_S;
		}
		else if (chance < 29250)
		{
			reward = getRandomEntry(ATTRIBUTE_CRYSTALS);
		}
		else if (chance < 31250)
		{
			reward = DARK_CRYSTAL;
		}
		else if (chance < 33000)
		{
			reward = SCROLL_ENCHANT_WEAPON_S;
		}
		else
		{
			reward = GEMSTONE_S;
			count = 3;
		}
		
		giveItems(player, reward, count);
		string label=reward switch
        {
            959 => "Scroll: Enchant Weapon (S-Grade)",
            2134 => "Gemstone S",
            6577 => "Blessed Scroll: Enchant Weapon (S-Grade)",
            6578 => "Blessed Scroll: Enchant Armor (S-Grade)",
            9552 => "Fire Crystal",
            9553 => "Water Crystal",
            9554 => "Earth Crystal",
            9555 => "Wind Crystal",
            9556 => "Dark Crystal",
            9557 => "Holy Crystal",
            15558 => "Periel Sword",
            15559 => "Skull Edge",
            15560 => "Vigwik Axe",
            15561 => "Devilish Maul",
            15562 => "Feather Eye Blade",
            15563 => "Octo Claw",
            15564 => "Doubletop Spear",
            15565 => "Rising Star",
            15566 => "Black Visage",
            15567 => "Veniplant Sword",
            15568 => "Skull Carnium Bow",
            15569 => "Gemtail Rapier",
            15570 => "Finale Blade",
            15571 => "Dominion Crossbow",
            15743 => "Sealed Vorpal Helmet",
            15744 => "Sealed Vorpal Leather Helmet",
            15745 => "Sealed Vorpal Circlet",
            15746 => "Sealed Vorpal Breastplate",
            15747 => "Sealed Vorpal Leather Breastplate",
            15748 => "Sealed Vorpal Tunic",
            15749 => "Sealed Vorpal Gaiter",
            15750 => "Sealed Vorpal Leather Legging",
            15751 => "Sealed Vorpal Stockings",
            15752 => "Sealed Vorpal Gauntlet",
            15753 => "Sealed Vorpal Leather Gloves",
            15754 => "Sealed Vorpal Gloves",
            15755 => "Sealed Vorpal Boots",
            15756 => "Sealed Vorpal Leather Boots",
            15757 => "Sealed Vorpal Shoes",
            15758 => "Sealed Vorpal Shield",
            15759 => "Sealed Vorpal Sigil",
            15763 => "Sealed Vorpal Ring",
            15764 => "Sealed Vorpal Earring",
            15765 => "Sealed Vorpal Necklace",
            _=>reward.ToString()
        };
		NpcSay packet = new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.S1_RECEIVED_A_S2_ITEM_AS_A_REWARD_FROM_THE_SEPARATED_SOUL);
		packet.addStringParameter(player.getName());
		packet.addStringParameter(label);
		npc.broadcastPacket(packet);
	}
}
