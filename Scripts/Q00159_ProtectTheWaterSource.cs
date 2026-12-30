#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00159_ProtectTheWaterSource : Quest
{
	
	private const int ASTERIOS = 30154;
	
	
	private const int PLAGUE_ZOMBIE = 27017;
	
	
	private const int PLAGUE_DUST = 1035;
	private const int HYACINTH_CHARM = 1071;
	private const int HYACINTH_CHARM2 = 1072;
	
	
	private const int MIN_LEVEL = 12;
	
	public Q00159_ProtectTheWaterSource()
	{
		Id=159;
		addStartNpc(ASTERIOS);
		addTalkId(ASTERIOS);
		addKillId(PLAGUE_ZOMBIE);
		registerQuestItems(PLAGUE_DUST, HYACINTH_CHARM, HYACINTH_CHARM2);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !evt.Equals("ozzy_q0310_04.htm"))
		{
			return null;
		}
		
		qs.startQuest();
		if (!hasQuestItems(player, HYACINTH_CHARM))
		{
			giveItems(player, HYACINTH_CHARM, 1);
		}
		
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getRace() == Race.ELF) ? (player.getLevel() >= MIN_LEVEL ? "ozzy_q0310_03.htm" : "ozzy_q0310_02.htm") : "ozzy_q0310_00.htm";
				break;
			}
			case Phase.STARTED:
			{
				switch (qs.getCond())
				{
					case 1:
					{
						if (hasQuestItems(player, HYACINTH_CHARM) && !hasQuestItems(player, PLAGUE_DUST))
						{
							htmltext = "ozzy_q0310_05.html";
						}
						break;
					}
					case 2:
					{
						if (hasQuestItems(player, HYACINTH_CHARM, PLAGUE_DUST))
						{
							takeItems(player, HYACINTH_CHARM, -1);
							takeItems(player, PLAGUE_DUST, -1);
							if (!hasQuestItems(player, HYACINTH_CHARM2))
							{
								giveItems(player, HYACINTH_CHARM2, 1);
							}
							
							qs.setCond(3, true);
							htmltext = "ozzy_q0310_06.html";
						}
						break;
					}
					case 3:
					{
						if (hasQuestItems(player, HYACINTH_CHARM2))
						{
							htmltext = "ozzy_q0310_07.html";
						}
						break;
					}
					case 4:
					{
						if (hasQuestItems(player, HYACINTH_CHARM2) && (getQuestItemsCount(player, PLAGUE_DUST) >= 5))
						{
							giveAdena(player, 18250, true);
							qs.exitQuest(false, true);
							htmltext = "ozzy_q0310_08.html";
						}
						break;
					}
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(player);
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if (qs == null)
		{
			return;
		}
		
		if (qs.isCond(1))
		{
			if ((getRandom(100) < 40) && hasQuestItems(killer, HYACINTH_CHARM) && !hasQuestItems(killer, PLAGUE_DUST))
			{
				giveItems(killer, PLAGUE_DUST, 1);
				qs.setCond(2, true);
			}
		}
		else if (qs.isCond(3))
		{
			long dust = getQuestItemsCount(killer, PLAGUE_DUST);
			if ((getRandom(100) < 40) && (dust < 5) && hasQuestItems(killer, HYACINTH_CHARM2))
			{
				giveItems(killer, PLAGUE_DUST, 1);
				if ((++dust) >= 5)
				{
					qs.setCond(4, true);
				}
				else
				{
					killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				}
			}
		}
	}
}
