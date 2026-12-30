#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00367_ElectrifyingRecharge : Quest
{
	
	private const int LORAIN = 30673;
	
	
	private const int CATHEROK = 21035;
	
	
	private const int TITAN_LAMP1 = 5875;
	private const int TITAN_LAMP2 = 5876;
	private const int TITAN_LAMP3 = 5877;
	private const int TITAN_LAMP4 = 5878;
	private const int TITAN_LAMP5 = 5879;
	private const int BROKEN_TITAN_LAMP = 5880;
	
	
	private const int MIN_LEVEL = 37;
	
	
	private static readonly Skill NPC_THUNDER_STORM = new SkillHolder(4072, 4).getSkill();
	
	public Q00367_ElectrifyingRecharge()
	{
		Id=367;
		addStartNpc(LORAIN);
		addTalkId(LORAIN);
		addAttackId(CATHEROK);
		registerQuestItems(TITAN_LAMP1, TITAN_LAMP2, TITAN_LAMP3, TITAN_LAMP4, TITAN_LAMP5, BROKEN_TITAN_LAMP);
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
			case "researcher_lorain_q0367_03.htm":
			{
				qs.startQuest();
				giveItems(player, TITAN_LAMP1, 1);
				htmltext = evt;
				break;
			}
			case "researcher_lorain_q0367_09.html":
			{
				htmltext = evt;
				break;
			}
			case "researcher_lorain_q0367_08.html":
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
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "researcher_lorain_q0367_01.htm" : "researcher_lorain_q0367_02.html";
		}
		else if (qs.isStarted())
		{
			if (!hasAtLeastOneQuestItem(player, TITAN_LAMP5, BROKEN_TITAN_LAMP))
			{
				htmltext = "researcher_lorain_q0367_04.html";
			}
			else if (hasQuestItems(player, BROKEN_TITAN_LAMP))
			{
				giveItems(player, TITAN_LAMP1, 1);
				takeItems(player, BROKEN_TITAN_LAMP, -1);
				htmltext = "researcher_lorain_q0367_05.html";
			}
			else if (hasQuestItems(player, TITAN_LAMP5))
			{
				int itemId;
				switch (getRandom(14))
				{
					case 0:
					{
						itemId = 4553; 
						break;
					}
					case 1:
					{
						itemId = 4554; 
						break;
					}
					case 2:
					{
						itemId = 4555; 
						break;
					}
					case 3:
					{
						itemId = 4556; 
						break;
					}
					case 4:
					{
						itemId = 4557; 
						break;
					}
					case 5:
					{
						itemId = 4558; 
						break;
					}
					case 6:
					{
						itemId = 4559; 
						break;
					}
					case 7:
					{
						itemId = 4560; 
						break;
					}
					case 8:
					{
						itemId = 4561; 
						break;
					}
					case 9:
					{
						itemId = 4562; 
						break;
					}
					case 10:
					{
						itemId = 4563; 
						break;
					}
					case 11:
					{
						itemId = 4564; 
						break;
					}
					default:
					{
						itemId = 4445; 
						break;
					}
				}
				
				rewardItems(player, itemId, 1);
				takeItems(player, TITAN_LAMP5, -1);
				giveItems(player, TITAN_LAMP1, 1);
				htmltext = "researcher_lorain_q0367_06.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (npc.isScriptValue(367))
		{
			return;
		}
		
		QuestState qs = getQuestState(attacker, false);
		if ((qs == null) || !qs.isStarted())
		{
			return;
		}
		
		npc.setScriptValue(367);
		
		if ((NPC_THUNDER_STORM != null) 
			&& (NPC_THUNDER_STORM.getMpConsume() < npc.getCurrentMp()) 
			&& (NPC_THUNDER_STORM.getHpConsume() < npc.getCurrentHp()) 
			&& (npc.getSkillRemainingReuseTime(NPC_THUNDER_STORM.getReuseHashCode()) <= 0)) 
		{
			npc.setTarget(attacker);
			npc.doCast(NPC_THUNDER_STORM);
		}
		
		Player luckyPlayer = getRandomPartyMember(attacker, npc);
		if (luckyPlayer == null)
		{
			return;
		}
		
		qs = getQuestState(luckyPlayer, false);
		if ((qs != null) && qs.isStarted() && !hasQuestItems(luckyPlayer, TITAN_LAMP5))
		{
			int random = getRandom(37);
			if (random == 0)
			{
				if (hasQuestItems(luckyPlayer, TITAN_LAMP1))
				{
					giveItems(luckyPlayer, TITAN_LAMP2, 1);
					takeItems(luckyPlayer, TITAN_LAMP1, -1);
					luckyPlayer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
				}
				else if (hasQuestItems(luckyPlayer, TITAN_LAMP2))
				{
					giveItems(luckyPlayer, TITAN_LAMP3, 1);
					takeItems(luckyPlayer, TITAN_LAMP2, -1);
					luckyPlayer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
				}
				else if (hasQuestItems(luckyPlayer, TITAN_LAMP3))
				{
					giveItems(luckyPlayer, TITAN_LAMP4, 1);
					takeItems(luckyPlayer, TITAN_LAMP3, -1);
					luckyPlayer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
				}
				else if (hasQuestItems(luckyPlayer, TITAN_LAMP4))
				{
					giveItems(luckyPlayer, TITAN_LAMP5, 1);
					takeItems(luckyPlayer, TITAN_LAMP4, -1);
					luckyPlayer.getQuestState(getName()).setCond(2, true);
				}
			}
			else if ((random == 1) && !hasQuestItems(luckyPlayer, BROKEN_TITAN_LAMP))
			{
				giveItems(luckyPlayer, BROKEN_TITAN_LAMP, 1);
				takeItems(luckyPlayer, -1, TITAN_LAMP1, TITAN_LAMP2, TITAN_LAMP3, TITAN_LAMP4);
				luckyPlayer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
			}
		}
	}
}
