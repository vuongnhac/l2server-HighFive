#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00158_SeedOfEvil : Quest
{
	
	private const int BIOTIN = 30031;
	
	
	private const int NERKAS = 27016;
	
	
	private const int ENCHANT_ARMOR_D = 956;
	private const int CLAY_TABLET = 1025;
	
	
	private const int MIN_LEVEL = 21;
	
	public Q00158_SeedOfEvil()
	{
		Id=158;
		addStartNpc(BIOTIN);
		addTalkId(BIOTIN);
		addAttackId(NERKAS);
		addKillId(NERKAS);
		registerQuestItems(CLAY_TABLET);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && evt.equalsIgnoreCase("quilt_q0309_04.htm"))
		{
			qs.startQuest();
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() >= MIN_LEVEL) ? "quilt_q0309_03.htm" : "quilt_q0309_02.html";
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(1))
				{
					htmltext = "quilt_q0309_05.html";
				}
				else if (qs.isCond(2) && hasQuestItems(player, CLAY_TABLET))
				{
					giveItems(player, ENCHANT_ARMOR_D, 1);
					addExpAndSp(player, 17818, 927);
					giveAdena(player, 1495, true);
					qs.exitQuest(false, true);
					htmltext = "quilt_q0309_06.html";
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
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (npc.isScriptValue(0))
		{
			npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.HOW_DARE_YOU_CHALLENGE_ME));
			npc.setScriptValue(1);
		}
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isStarted() && !hasQuestItems(killer, CLAY_TABLET))
		{
			giveItems(killer, CLAY_TABLET, 1);
			qs.setCond(2, true);
		}
		
		npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.THE_POWER_OF_LORD_BELETH_RULES_THE_WHOLE_WORLD));
	}
}
