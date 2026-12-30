#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00609_MagicalPowerOfWaterPart1 : Quest
{
	
	private const int WAHKAN = 31371;
	private const int ASEFA = 31372;
	private const int UDANS_BOX = 31561;
	private const int UDANS_EYE = 31684;
	
	
	private static readonly int[] VARKA_MOBS =
	{
		21350, 
		21351, 
		21353, 
		21354, 
		21355, 
		21357, 
		21358, 
		21360, 
		21361, 
		21362, 
		21364, 
		21365, 
		21366, 
		21368, 
		21369, 
		21370, 
		21371, 
		21372, 
		21373, 
		21374, 
		21375, 
	};
	
	
	private const int KEY = 1661;
	private const int STOLEN_GREEN_TOTEM = 7237;
	private const int WISDOM_STONE = 7081;
	private const int GREEN_TOTEM = 7238;
	private static readonly int[] KETRA_MARKS =
	{
		7211, 
		7212, 
		7213, 
		7214, 
		7215, 
	};
	
	
	private static readonly SkillHolder GOW = new SkillHolder(4547, 1); 
	private static readonly SkillHolder DISPEL_GOW = new SkillHolder(4548, 1); 
	
	private const int MIN_LEVEL = 74;
	
	public Q00609_MagicalPowerOfWaterPart1()
	{
		Id=609;
		addStartNpc(WAHKAN);
		addTalkId(ASEFA, WAHKAN, UDANS_BOX);
		addAttackId(VARKA_MOBS);
		registerQuestItems(STOLEN_GREEN_TOTEM);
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
			case "31371-02.html":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasAtLeastOneQuestItem(player, KETRA_MARKS))
				{
					break;
				}
				
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "open_box":
			{
				if (!hasQuestItems(player, KEY))
				{
					htmltext = "31561-02.html";
				}
				else if (qs.isCond(2))
				{
					if (qs.isSet("spawned"))
					{
						takeItems(player, KEY, 1);
						htmltext = "31561-04.html";
					}
					else
					{
						giveItems(player, STOLEN_GREEN_TOTEM, 1);
						takeItems(player, KEY, 1);
						qs.setCond(3, true);
						htmltext = "31561-03.html";
					}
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
			case "eye_despawn":
			{
				npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.UDAN_HAS_ALREADY_SEEN_YOUR_FACE));
				npc.deleteMe();
				break;
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (npc.getId())
		{
			case WAHKAN:
			{
				if (qs.isCreated())
				{
					if (player.getLevel() < MIN_LEVEL)
					{
						htmltext = "31371-00b.html";
					}
					else
					{
						htmltext = hasAtLeastOneQuestItem(player, KETRA_MARKS) ? "31371-01.htm" : "31371-00a.html";
					}
				}
				else if (qs.isCond(1))
				{
					htmltext = "31371-03.html";
				}
				break;
			}
			case ASEFA:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "31372-01.html";
							qs.setCond(2, true);
							break;
						}
						case 2:
						{
							if (qs.isSet("spawned"))
							{
								qs.unset("spawned");
								npc.setTarget(player);
								npc.doCast(DISPEL_GOW.getSkill());
								htmltext = "31372-03.html";
							}
							else
							{
								htmltext = "31372-02.html";
							}
							break;
						}
						case 3:
						{
							giveItems(player, GREEN_TOTEM, 1);
							giveItems(player, WISDOM_STONE, 1);
							qs.exitQuest(true, true);
							htmltext = "31372-04.html";
							break;
						}
					}
				}
				break;
			}
			case UDANS_BOX:
			{
				if (qs.isCond(2))
				{
					htmltext = "31561-01.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		QuestState qs = getQuestState(attacker, false);
		if ((qs == null) || !qs.isCond(2) || qs.isSet("spawned"))
		{
			return;
		}
		
		qs.set("spawned", "1");
		npc.setTarget(attacker);
		npc.doCast(GOW.getSkill());
		
		Npc eye = addSpawn(UDANS_EYE, npc);
		eye.broadcastPacket(new NpcSay(eye, ChatType.NPC_GENERAL, NpcStringId.YOU_CAN_T_AVOID_THE_EYES_OF_UDAN));
		startScriptTimer("eye_despawn", 10000, eye, attacker);
	}
}
