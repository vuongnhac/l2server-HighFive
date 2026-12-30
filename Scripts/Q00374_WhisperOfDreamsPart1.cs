#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00374_WhisperOfDreamsPart1 : Quest
{
	
	private const int MANAKIA = 30515;
	private const int TORAI = 30557;
	
	
	private const int CAVE_BEAST = 20620;
	private const int DEATH_WAVE = 20621;
	
	
	private const int CAVE_BEAST_TOOTH = 5884;
	private const int DEATH_WAVE_LIGHT = 5885;
	private const int SEALED_MYSTERIOUS_STONE = 5886;
	private const int MYSTERIOUS_STONE = 5887;
	
	
	private static readonly int[][] REWARDS =
	{
		
		new int[] { 5486, 3, 15886 }, 
		new int[] { 5487, 2, 28458 }, 
		new int[] { 5488, 2, 28458 }, 
		new int[] { 5485, 4, 22150 }, 
		new int[] { 5489, 6, 26368 }, 
		
	};
	
	public Q00374_WhisperOfDreamsPart1()
	{
		Id=374;
		registerQuestItems(DEATH_WAVE_LIGHT, CAVE_BEAST_TOOTH, SEALED_MYSTERIOUS_STONE, MYSTERIOUS_STONE);
		addStartNpc(MANAKIA);
		addTalkId(MANAKIA, TORAI);
		addKillId(CAVE_BEAST, DEATH_WAVE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = evt;
		QuestState st = getQuestState(player, false);
		if (st == null)
		{
			return htmltext;
		}
		
		
		if (evt.Equals("30515-03.htm"))
		{
			st.startQuest();
			st.set("condStone", "1");
		}
		else if (evt.StartsWith("30515-06-"))
		{
			if ((getQuestItemsCount(player, CAVE_BEAST_TOOTH) >= 65) && (getQuestItemsCount(player, DEATH_WAVE_LIGHT) >= 65))
			{
				htmltext = "30515-06.htm";
				player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
				
				int[] reward = REWARDS[int.Parse(evt.Substring(9, 10))];
				
				takeItems(player, CAVE_BEAST_TOOTH, -1);
				takeItems(player, DEATH_WAVE_LIGHT, -1);
				
				giveAdena(player, reward[2], true);
				giveItems(player, reward[0], reward[1]);
			}
			else
			{
				htmltext = "30515-07.htm";
			}
		}
		else if (evt.Equals("30515-08.htm"))
		{
			st.exitQuest(true, true);
		}
		
		else if (evt.Equals("30557-02.htm"))
		{
			if (st.isCond(2) && hasQuestItems(player, SEALED_MYSTERIOUS_STONE))
			{
				st.setCond(3, true);
				takeItems(player, SEALED_MYSTERIOUS_STONE, -1);
				giveItems(player, MYSTERIOUS_STONE, 1);
			}
			else
			{
				htmltext = "30557-03.htm";
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = getNoQuestMsg(player);
		QuestState st = getQuestState(player, true);
		
		switch (st.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() < 56) ? "30515-01.htm" : "30515-02.htm";
				break;
			}
			case Phase.STARTED:
			{
				int cond = st.getCond();
				switch (npc.getId())
				{
					case MANAKIA:
					{
						if (!hasQuestItems(player, SEALED_MYSTERIOUS_STONE))
						{
							if ((getQuestItemsCount(player, CAVE_BEAST_TOOTH) >= 65) && (getQuestItemsCount(player, DEATH_WAVE_LIGHT) >= 65))
							{
								htmltext = "30515-05.htm";
							}
							else
							{
								htmltext = "30515-04.htm";
							}
						}
						else
						{
							if (cond == 1)
							{
								htmltext = "30515-09.htm";
								st.setCond(2, true);
							}
							else
							{
								htmltext = "30515-10.htm";
							}
						}
						break;
					}
					case TORAI:
					{
						if ((cond == 2) && hasQuestItems(player, SEALED_MYSTERIOUS_STONE))
						{
							htmltext = "30557-01.htm";
						}
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		
		Player partyMember = getRandomPartyMemberState(player, Phase.STARTED);
		if (partyMember != null)
		{
			int itemId = (npc.getId() == CAVE_BEAST) ? CAVE_BEAST_TOOTH : DEATH_WAVE_LIGHT;
			int chance = (npc.getId() == CAVE_BEAST) ? 60 : 59;
			long count = getQuestItemsCount(partyMember, itemId);
			if ((count < 65) && (getRandom(100) < chance))
			{
				giveItems(partyMember, itemId, 1);
				partyMember.Sounds.Add((count == 64) ? "ITEMSOUND_QUEST_MIDDLE" : "ITEMSOUND_QUEST_ITEMGET");
			}
		}
		
		
		if (player.isInParty())
		{
			foreach (Player member in player.getParty().getMembers())
			{
				rollSealedMysteriousStone(npc, member);
			}
		}
		else
		{
			rollSealedMysteriousStone(npc, player);
		}
	}
	
	private void rollSealedMysteriousStone(Npc npc, Player member)
	{
		QuestState memberState = getQuestState(member, false);
		if ((memberState != null) && "1".Equals(memberState.get("condStone")) && LocationUtil.checkIfInRange(1500, npc, member, true) && (getRandom(1000) < 2))
		{
			giveItems(member, SEALED_MYSTERIOUS_STONE, 1);
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			memberState.unset("condStone");
		}
	}
}
