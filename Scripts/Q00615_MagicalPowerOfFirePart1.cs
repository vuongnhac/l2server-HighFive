#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00615_MagicalPowerOfFirePart1 : Quest
{
	
	private const int NARAN = 31378;
	private const int UDAN = 31379;
	private const int ASEFA_BOX = 31559;
	private const int ASEFA_EYE = 31684;
	
	
	private static readonly int[] KETRA_MOBS =
	{
		21324, 
		21325, 
		21327, 
		21328, 
		21329, 
		21331, 
		21332, 
		21334, 
		21335, 
		21336, 
		21338, 
		21339, 
		21340, 
		21342, 
		21343, 
		21344, 
		21345, 
		21346, 
		21347, 
		21348, 
		21349, 
	};
	
	
	private const int KEY = 1661;
	private const int STOLEN_RED_TOTEM = 7242;
	private const int WISDOM_STONE = 7081;
	private const int RED_TOTEM = 7243;
	private static readonly int[] VARKA_MARKS =
	{
		7221, 
		7222, 
		7223, 
		7224, 
		7225, 
	};
	
	
	private static readonly SkillHolder GOW = new SkillHolder(4547, 1); 
	private static readonly SkillHolder DISPEL_GOW = new SkillHolder(4548, 1); 
	
	private const int MIN_LEVEL = 74;
	
	public Q00615_MagicalPowerOfFirePart1()
	{
		Id=615;
		addStartNpc(NARAN);
		addTalkId(UDAN, NARAN, ASEFA_BOX);
		addAttackId(KETRA_MOBS);
		registerQuestItems(STOLEN_RED_TOTEM);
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
			case "31378-02.html":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasAtLeastOneQuestItem(player, VARKA_MARKS))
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
					htmltext = "31559-02.html";
				}
				else if (qs.isCond(2))
				{
					if (qs.isSet("spawned"))
					{
						takeItems(player, KEY, 1);
						htmltext = "31559-04.html";
					}
					else
					{
						giveItems(player, STOLEN_RED_TOTEM, 1);
						takeItems(player, KEY, 1);
						qs.setCond(3, true);
						htmltext = "31559-03.html";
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
				npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.ASEFA_HAS_ALREADY_SEEN_YOUR_FACE));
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
			case NARAN:
			{
				if (qs.isCreated())
				{
					if (player.getLevel() < MIN_LEVEL)
					{
						htmltext = "31378-00b.html";
					}
					else
					{
						htmltext = hasAtLeastOneQuestItem(player, VARKA_MARKS) ? "31378-01.htm" : "31378-00a.html";
					}
				}
				else if (qs.isCond(1))
				{
					htmltext = "31378-03.html";
				}
				break;
			}
			case UDAN:
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				switch (qs.getCond())
				{
					case 1:
					{
						htmltext = "31379-01.html";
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
							htmltext = "31379-03.html";
						}
						else
						{
							htmltext = "31379-02.html";
						}
						break;
					}
					case 3:
					{
						giveItems(player, RED_TOTEM, 1);
						giveItems(player, WISDOM_STONE, 1);
						qs.exitQuest(true, true);
						htmltext = "31379-04.html";
						break;
					}
				}
				break;
			}
			case ASEFA_BOX:
			{
				if (qs.isCond(2))
				{
					htmltext = "31559-01.html";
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
		
		Npc eye = addSpawn(ASEFA_EYE, npc);
		eye.broadcastPacket(new NpcSay(eye, ChatType.NPC_GENERAL, NpcStringId.YOU_CAN_T_AVOID_THE_EYES_OF_ASEFA));
		startScriptTimer("eye_despawn", 10000, eye, attacker);
	}
}
