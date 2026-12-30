#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00450_GraveRobberRescue : Quest
{
	
	private const int KANEMIKA = 32650;
	private const int WARRIOR = 32651;
	
	
	private const int WARRIOR_MON = 22741;
	
	
	private const int EVIDENCE_OF_MIGRATION = 14876;
	
	
	private const int MIN_LEVEL = 80;
	
	public Q00450_GraveRobberRescue()
	{
		Id=450;
		addStartNpc(KANEMIKA);
		addTalkId(KANEMIKA, WARRIOR);
		registerQuestItems(EVIDENCE_OF_MIGRATION);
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
			case "32650-04.htm":
			case "32650-05.htm":
			case "32650-06.html":
			{
				break;
			}
			case "32650-07.htm":
			{
				qs.startQuest();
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
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (getQuestState(player, false) == null)
		{
			return;
		}
		
		switch (evt)
		{
			case "despawn":
			{
				npc.setBusy(false);
				npc.deleteMe();
				break;
			}
			case "transform":
			{
				
				Npc monster = addSpawn(WARRIOR_MON, npc.getX(), npc.getY(), npc.getZ(), npc.getHeading(), true, 600000);
				monster.setRunning();
				monster.addDamageHate(player, 0, 999);
				monster.attack(player);
				showOnScreenMsg(player, NpcStringId.THE_GRAVE_ROBBER_WARRIOR_HAS_BEEN_FILLED_WITH_DARK_ENERGY_AND_IS_ATTACKING_YOU, 5, 5000);
				npc.deleteMe();
				break;
			}
			default:
			{
				break;
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (npc.getId() == KANEMIKA)
		{
			switch (qs.getState())
			{
				case Phase.COMPLETED:
				{
					if (!qs.isNowAvailable())
					{
						htmltext = "32650-03.html";
						break;
					}
					
					qs.setState(Phase.CREATED); goto case Phase.CREATED;
					
				}
				case Phase.CREATED:
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "32650-01.htm" : "32650-02.htm";
					break;
				}
				case Phase.STARTED:
				{
					if (qs.isCond(1))
					{
						htmltext = !hasQuestItems(player, EVIDENCE_OF_MIGRATION) ? "32650-08.html" : "32650-09.html";
					}
					else
					{
						giveAdena(player, 65000, true); 
						qs.exitQuest(QuestFinishType.DAILY, true);
						htmltext = "32650-10.html";
					}
					break;
				}
			}
		}
		else if (qs.isCond(1))
		{
			if (npc.isBusy())
			{
				return null;
			}
			
			if (getRandom(1000) < 666)
			{
				giveItems(player, EVIDENCE_OF_MIGRATION, 1);
				player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				npc.getAI().setIntentionMoveTo(new Location(npc.getX() + 100, npc.getY() + 100, npc.getZ()));
				npc.setBusy(true);
				
				startScriptTimer("despawn", 3000, npc, player);
				if (getQuestItemsCount(player, EVIDENCE_OF_MIGRATION) >= 10)
				{
					qs.setCond(2, true);
				}
				
				htmltext = "32651-01.html";
			}
			else
			{
				if (getRandom(100) < 50)
				{
					npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.GRUNT_OH));
				}
				else
				{
					npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.GRUNT_WHAT_S_WRONG_WITH_ME));
				}
				
				npc.setBusy(true);
				startScriptTimer("transform", 1500, npc, player);
				htmltext = null;
			}
		}
		
		return htmltext;
	}
}
