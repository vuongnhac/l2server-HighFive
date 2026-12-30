#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00381_LetsBecomeARoyalMember : Quest
{
	
	private const int SANDRA = 30090;
	private const int SORINT = 30232;
	
	
	private const int COLLECTOR_MEMBERSHIP_1 = 3813;
	private const int KAILS_COIN = 5899;
	private const int FOUR_LEAF_COIN = 7569;
	private const int COIN_ALBUM = 5900;
	
	
	private const int ANCIENT_GARGOYLE = 21018;
	private const int FALLEN_CHIEF_VERGUS = 27316;
	
	
	private const int ROYAL_MEMBERSHIP = 5898;
	
	
	private const int MIN_LEVEL = 55;
	
	public Q00381_LetsBecomeARoyalMember()
	{
		Id=381;
		addStartNpc(SORINT);
		addTalkId(SORINT, SANDRA);
		addKillId(ANCIENT_GARGOYLE, FALLEN_CHIEF_VERGUS);
		registerQuestItems(KAILS_COIN, FOUR_LEAF_COIN);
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
			case "warehouse_keeper_sorint_q0381_03.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					qs.setMemoState(1);
					htmltext = evt;
				}
				break;
			}
			case "sandra_q0381_02.html":
			{
				if (qs.isMemoState(1) && !hasQuestItems(player, COIN_ALBUM))
				{
					qs.setMemoState(2);
					player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
					htmltext = evt;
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
		switch (npc.getId())
		{
			case SORINT:
			{
				if (qs.isCreated())
				{
					if ((talker.getLevel() < MIN_LEVEL) || !hasQuestItems(talker, COLLECTOR_MEMBERSHIP_1))
					{
						htmltext = "warehouse_keeper_sorint_q0381_02.html";
					}
					else if (!hasQuestItems(talker, ROYAL_MEMBERSHIP))
					{
						htmltext = "warehouse_keeper_sorint_q0381_01.htm";
					}
					
					
				}
				else if (qs.isStarted())
				{
					bool hasAlbum = hasQuestItems(talker, COIN_ALBUM);
					bool hasCoin = hasQuestItems(talker, KAILS_COIN);
					if (hasAlbum && hasCoin)
					{
						takeItems(talker, 1, KAILS_COIN, COIN_ALBUM);
						giveItems(talker, ROYAL_MEMBERSHIP, 1);
						qs.exitQuest(false, true);
						htmltext = "warehouse_keeper_sorint_q0381_06.html";
					}
					else
					{
						htmltext = hasAlbum || hasCoin ? "warehouse_keeper_sorint_q0381_05.html" : "warehouse_keeper_sorint_q0381_04.html";
					}
				}
				else
				{
					htmltext = getAlreadyCompletedMsg(talker);
				}
				break;
			}
			case SANDRA:
			{
				switch (qs.getMemoState())
				{
					case 1:
					{
						htmltext = "sandra_q0381_01.html";
						break;
					}
					case 2:
					{
						if (hasQuestItems(talker, COIN_ALBUM))
						{
							htmltext = "sandra_q0381_05.html";
						}
						else if (hasQuestItems(talker, FOUR_LEAF_COIN))
						{
							takeItems(talker, FOUR_LEAF_COIN, 1);
							giveItems(talker, COIN_ALBUM, 1);
							talker.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
							htmltext = "sandra_q0381_04.html";
						}
						else
						{
							htmltext = "sandra_q0381_03.html";
						}
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isStarted() && LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			if (npc.getId() == ANCIENT_GARGOYLE)
			{
				giveItemRandomly(killer, npc, KAILS_COIN, 1, 1, 0.05, true);
			}
			else if (qs.isMemoState(2) && !hasQuestItems(killer, FOUR_LEAF_COIN))
			{
				giveItems(killer, FOUR_LEAF_COIN, 1);
				killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
			}
		}
	}
}
