#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00457_LostAndFound : Quest
{
	
	private const int GUMIEL = 32759;
	private const int ESCORT_CHECKER = 32764;
	private static readonly int[] SOLINA_CLAN =
	{
		22789, 
		22790, 
		22791, 
		22793, 
	};
	
	
	private const int PACKAGED_BOOK = 15716;
	private const int CHANCE_SPAWN = 1; 
	private const int MIN_LV = 82;
	
	
	public Q00457_LostAndFound()
	{
		Id=457;
		addStartNpc(GUMIEL);
		
		addFirstTalkId(GUMIEL);
		addTalkId(GUMIEL);
		addKillId(SOLINA_CLAN);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return getNoQuestMsg(player);
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "32759-06.html":
			{
				if(!qs.isCreated()||player.getLevel()<MIN_LV||npc.getTarget()!=null)return null; npc.setScriptValue(0);
				qs.startQuest();
				npc.setTarget(player);
				npc.setWalking();
				npc.getAI().setIntentionFollow(player);
				startScriptTimer("CHECK", 1000, npc, player, true);
				startScriptTimer("TIME_LIMIT", 600000, npc, player);
				startScriptTimer("TALK_TIME", 120000, npc, player);
				startScriptTimer("TALK_TIME2", 30000, npc, player);
				break;
			}
			default:
			{
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return;
		}
		
		switch (evt)
		{
			case "TALK_TIME":
			{
				broadcastNpcSay(npc, player, NpcStringId.AH_I_THINK_I_REMEMBER_THIS_PLACE, false);
				break;
			}
			case "TALK_TIME2":
			{
				broadcastNpcSay(npc, player, NpcStringId.WHAT_WERE_YOU_DOING_HERE, false);
				startScriptTimer("TALK_TIME3", 10 * 1000, npc, player);
				break;
			}
			case "TALK_TIME3":
			{
				broadcastNpcSay(npc, player, NpcStringId.I_GUESS_YOU_RE_THE_SILENT_TYPE_THEN_ARE_YOU_LOOKING_FOR_TREASURE_LIKE_ME, false);
				break;
			}
			case "TIME_LIMIT":
			{
				startScriptTimer("STOP", 2000, npc, player);
				startScriptTimer("BYE", 3000, npc, player);
				cancelScriptTimer("CHECK",npc,player); qs.exitQuest(true);return;
				break;
			}
			case "CHECK":
			{
				double distance = npc.calculateDistance3D(player);
				if (distance > 1000)
				{
					if (distance > 5000)
					{
						startScriptTimer("STOP", 2000, npc, player);
						startScriptTimer("BYE", 3000, npc, player);
						cancelScriptTimer("CHECK",npc,player); qs.exitQuest(true);return;
					}
					else if (npc.isScriptValue(0))
					{
						broadcastNpcSay(npc, player, NpcStringId.HEY_DON_T_GO_SO_FAST, true);
						npc.setScriptValue(1);
					}
					else if (npc.isScriptValue(1))
					{
						broadcastNpcSay(npc, player, NpcStringId.IT_S_HARD_TO_FOLLOW, true);
						npc.setScriptValue(2);
					}
					else if (npc.isScriptValue(2))
					{
						startScriptTimer("STOP", 2000, npc, player);
						startScriptTimer("BYE", 3000, npc, player);
						cancelScriptTimer("CHECK",npc,player); qs.exitQuest(true);return;
					}
				}
				
				foreach (Npc escort in npc.Nearby(1000,false).Where(n=>n.Id==ESCORT_CHECKER&&!n.isDead()))
				{
					
					if ((escort != null) && npc.isInsideRadius2D(escort.getLocation(), 1000))
					{
						startScriptTimer("STOP", 1000, npc, player);
						startScriptTimer("BYE", 3000, npc, player);
						cancelScriptTimer("CHECK", npc, player);
						npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.AH_FRESH_AIR));
						broadcastNpcSay(npc, player, NpcStringId.AH_FRESH_AIR, false);
						giveItems(player, PACKAGED_BOOK, 1);
						qs.exitQuest(QuestFinishType.DAILY, true);
						break;
					}
				}
				break;
			}
			case "STOP":
			{
				npc.RestoreTarget(null);
				npc.getAI().stopFollow();
				npc.setIntentionActive();
				cancelScriptTimer("CHECK", npc, player);
				cancelScriptTimer("TIME_LIMIT", npc, player);
				cancelScriptTimer("TALK_TIME", npc, player);
				cancelScriptTimer("TALK_TIME2", npc, player);
				break;
			}
			case "BYE":
			{
				npc.deleteMe();
				break;
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = getNoQuestMsg(player);
		QuestState qs = getQuestState(player, true);
		
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() >= MIN_LV) ? "32759-01.htm" : "32759-03.html";
				break;
			}
			case Phase.COMPLETED:
			{
				if (qs.isNowAvailable())
				{
					qs.setState(Phase.CREATED);
					htmltext = (player.getLevel() >= MIN_LV) ? "32759-01.htm" : "32759-03.html";
				}
				else
				{
					htmltext = "32759-02.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onFirstTalk(Npc npc, Player player)
	{
		if (npc.getTarget() != null)
		{
			return npc.getTarget().Equals(player) ? "32759-08.html" : "32759-01a.html";
		}
		
		return "32759.html";
	}
	
	
	private void broadcastNpcSay(Npc npc, Player player, NpcStringId stringId, bool whisper)
	{
		player.sendPacket(new NpcSay(npc.getObjectId(), ((whisper) ? ChatType.WHISPER : ChatType.GENERAL), npc.getId(), stringId));
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		
		QuestState qs = getQuestState(player, true);
		if ((!qs.isStarted() && (qs.isCreated() || qs.isNowAvailable())) && (player.getLevel() >= MIN_LV) && (getRandom(100) < CHANCE_SPAWN))
		{
			addSpawn(GUMIEL, npc);
		}
	}
}
