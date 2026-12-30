#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00132_MatrasCuriosity : Quest
{
	
	private const int MATRAS = 32245;
	private const int DEMON_PRINCE = 25540;
	private const int RANKU = 25542;
	
	
	private const int FIRE = 10521;
	private const int WATER = 10522;
	private const int EARTH = 10523;
	private const int WIND = 10524;
	private const int DARKNESS = 10525;
	private const int DIVINITY = 10526;
	private const int BLUEPRINT_RANKU = 9800;
	private const int BLUEPRINT_PRINCE = 9801;
	
	public Q00132_MatrasCuriosity()
	{
		Id=132;
		addStartNpc(MATRAS);
		addTalkId(MATRAS);
		addKillId(RANKU, DEMON_PRINCE);
		registerQuestItems(BLUEPRINT_RANKU, BLUEPRINT_PRINCE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return getNoQuestMsg(player);
		}
		
		string htmltext = null;
		if (evt.equalsIgnoreCase("matras_q0132_03.htm") && (player.getLevel() >= 76) && !qs.isCompleted())
		{
			if (qs.isCreated())
			{
				qs.startQuest();
				qs.set("rewarded_prince", "1");
				qs.set("rewarded_ranku", "1");
				htmltext = evt;
			}
			else
			{
				htmltext = "matras_q0132_03a.htm";
			}
		}
		else if (evt.equalsIgnoreCase("matras_q0132_07.htm") && qs.isCond(3) && !qs.isCompleted())
		{
			giveAdena(player, 65884, true);
			addExpAndSp(player, 50541, 5094);
			giveItems(player, FIRE, 1);
			giveItems(player, WATER, 1);
			giveItems(player, EARTH, 1);
			giveItems(player, WIND, 1);
			giveItems(player, DARKNESS, 1);
			giveItems(player, DIVINITY, 1);
			qs.exitQuest(false, true);
			htmltext = evt;
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = (player.getLevel() >= 76) ? "matras_q0132_01.htm" : "matras_q0132_02.htm";
		}
		else if (qs.isCompleted())
		{
			htmltext = getAlreadyCompletedMsg(player);
		}
		else if (qs.isStarted())
		{
			switch (qs.getCond())
			{
				case 1:
				case 2:
				{
					if (hasQuestItems(player, BLUEPRINT_RANKU) && hasQuestItems(player, BLUEPRINT_PRINCE))
					{
						takeItems(player, BLUEPRINT_RANKU, -1);
						takeItems(player, BLUEPRINT_PRINCE, -1);
						qs.setCond(3, true);
						htmltext = "matras_q0132_05.htm";
					}
					else
					{
						htmltext = "matras_q0132_04.htm";
					}
					break;
				}
				case 3:
				{
					htmltext = "matras_q0132_06.htm"; break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		Player pl = null;
		switch (npc.getId())
		{
			case DEMON_PRINCE:
			{
				pl = getRandomPartyMember(player, "rewarded_prince", "1");
				if (pl != null)
				{
					QuestState qs = getQuestState(pl, false);
					giveItems(player, BLUEPRINT_PRINCE, 1);
					qs.set("rewarded_prince", "2");
					if (hasQuestItems(player, BLUEPRINT_RANKU))
					{
						qs.setCond(2, true);
					}
					else
					{
						player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
					}
				}
				break;
			}
			case RANKU:
			{
				pl = getRandomPartyMember(player, "rewarded_ranku", "1");
				if (pl != null)
				{
					QuestState qs = getQuestState(pl, false);
					giveItems(player, BLUEPRINT_RANKU, 1);
					qs.set("rewarded_ranku", "2");
					if (hasQuestItems(player, BLUEPRINT_PRINCE))
					{
						qs.setCond(2, true);
					}
					else
					{
						player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
					}
				}
				break;
			}
		}
	}
}
