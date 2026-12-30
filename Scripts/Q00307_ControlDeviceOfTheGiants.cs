#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00307_ControlDeviceOfTheGiants : Quest
{
	
	private const int DROPH = 32711;
	
	
	private const int GORGOLOS = 25681;
	private const int LAST_TITAN_UTENUS = 25684;
	private const int GIANT_MARPANAK = 25680;
	private const int HEKATON_PRIME = 25687;
	
	
	private const int SUPPORT_ITEMS = 14850;
	private const int CET_1_SHEET = 14851;
	private const int CET_2_SHEET = 14852;
	private const int CET_3_SHEET = 14853;
	
	
	private const int MIN_LEVEL = 79;
	private const int RESPAWN_DELAY = 3600000; 
	private static Npc hekaton;
	
	public Q00307_ControlDeviceOfTheGiants()
	{
		Id=307;
		addStartNpc(DROPH);
		addTalkId(DROPH);
		addKillId(GORGOLOS, LAST_TITAN_UTENUS, GIANT_MARPANAK, HEKATON_PRIME);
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
			case "giant_q_dwarf_q0307_03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				break;
			}
			case "giant_q_dwarf_q0307_04.html":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				htmltext = hasQuestItems(player, CET_1_SHEET, CET_2_SHEET, CET_3_SHEET) ? "giant_q_dwarf_q0307_04a.html" : "giant_q_dwarf_q0307_04.html";
				break;
			}
			case "giant_q_dwarf_q0307_05.html":
			case "giant_q_dwarf_q0307_06.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				break;
			}
			case "giant_q_dwarf_q0307_05a.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				player.sendPacket(new RadarControl(0, 2, 186214, 61591, -4152));
				break;
			}
			case "giant_q_dwarf_q0307_05b.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				player.sendPacket(new RadarControl(0, 2, 187554, 60800, -4984));
				break;
			}
			case "giant_q_dwarf_q0307_05c.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				player.sendPacket(new RadarControl(0, 2, 193432, 53922, -4368));
				break;
			}
			case "spawn":
			{
				if (!qs.isCond(1) || !hasQuestItems(player, CET_1_SHEET, CET_2_SHEET, CET_3_SHEET))
				{
					return null;
				}
				
				if ((hekaton != null) && !hekaton.isDead())
				{
					return "giant_q_dwarf_q0307_09.html";
				}
				
				if ((Scene.Globals.getLong("GiantsControlDeviceRespawn", 0) - UtcMillis()) > 0)
				{
					return "giant_q_dwarf_q0307_09a.html";
				}
				
				takeItems(player, CET_1_SHEET, 1);
				takeItems(player, CET_2_SHEET, 1);
				takeItems(player, CET_3_SHEET, 1);
				hekaton = addSpawn(HEKATON_PRIME, 191777, 56197, -7624, 0, false, 0);
				htmltext = "giant_q_dwarf_q0307_09.html";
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
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "giant_q_dwarf_q0307_01.htm" : "giant_q_dwarf_q0307_02.htm";
		}
		else if (qs.isCond(1))
		{
			htmltext = !hasQuestItems(player, CET_1_SHEET, CET_2_SHEET, CET_3_SHEET) ? "giant_q_dwarf_q0307_07.html" : "giant_q_dwarf_q0307_08.html";
		}
		else if (qs.isCond(2))
		{
			giveItems(player, SUPPORT_ITEMS, 1);
			qs.exitQuest(true, true);
			htmltext = "giant_q_dwarf_q0307_10.html";
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		int npcId = npc.getId();
		if (npcId == HEKATON_PRIME)
		{
			Scene.Globals.set("GiantsControlDeviceRespawn", Convert.ToString(UtcMillis() + RESPAWN_DELAY));
		}
		
		
		Player partyMember = getRandomPartyMember(player, 1);
		if (partyMember == null)
		{
			return;
		}
		
		switch (npcId)
		{
			case GORGOLOS:
			{
				giveItems(partyMember, CET_1_SHEET, 1);
				partyMember.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				break;
			}
			case LAST_TITAN_UTENUS:
			{
				giveItems(partyMember, CET_2_SHEET, 1);
				partyMember.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				break;
			}
			case GIANT_MARPANAK:
			{
				giveItems(partyMember, CET_3_SHEET, 1);
				partyMember.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				break;
			}
			case HEKATON_PRIME:
			{
				getQuestState(partyMember, false).setCond(2, true);
				break;
			}
		}
	}
}
