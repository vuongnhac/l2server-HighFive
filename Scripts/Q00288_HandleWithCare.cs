#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00288_HandleWithCare : Quest
{
	
	private const int ANKUMI = 32741;
	
	
	private const int HIGH_GRADE_LIZARD_SCALE = 15497;
	private const int MIDDLE_GRADE_LIZARD_SCALE = 15498;
	private const int SCROLL_ENCHANT_WEAPON_S_GRADE = 959;
	private const int SCROLL_ENCHANT_ARMOR_S_GRADE = 960;
	private const int HOLY_CRYSTAL = 9557;
	private static readonly ItemHolder[] SCROLL_REWARDS =
	{
		new ItemHolder(SCROLL_ENCHANT_WEAPON_S_GRADE, 1),
		new ItemHolder(SCROLL_ENCHANT_ARMOR_S_GRADE, 1),
		new ItemHolder(SCROLL_ENCHANT_ARMOR_S_GRADE, 2),
		new ItemHolder(SCROLL_ENCHANT_ARMOR_S_GRADE, 3)
	};
	
	
	private const int MIN_LEVEL = 82;
	
	public Q00288_HandleWithCare()
	{
		Id=288;
		addStartNpc(ANKUMI);
		addTalkId(ANKUMI);
		registerQuestItems(HIGH_GRADE_LIZARD_SCALE, MIDDLE_GRADE_LIZARD_SCALE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "32741-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					break;
				}
				
				return evt;
			}
			case "32741-04.html":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					break;
				}
				
				qs.startQuest();
				return evt;
			}
			case "32741-08.html":
			{
				if (!qs.isCond(2) && !qs.isCond(3))
				{
					break;
				}
				
				if (hasQuestItems(player, HIGH_GRADE_LIZARD_SCALE))
				{
					takeItems(player, HIGH_GRADE_LIZARD_SCALE, -1);
					
					
					int roll = getRandom(10);
					if (roll == 0)
					{
						giveItems(player, SCROLL_REWARDS[0]);
					}
					else if (roll < 5)
					{
						giveItems(player, SCROLL_REWARDS[1]);
					}
					else if (roll < 8)
					{
						giveItems(player, SCROLL_REWARDS[2]);
					}
					else
					{
						giveItems(player, SCROLL_REWARDS[3]);
					}
					
					giveItems(player, HOLY_CRYSTAL, 1);
				}
				else if (hasQuestItems(player, MIDDLE_GRADE_LIZARD_SCALE))
				{
					takeItems(player, MIDDLE_GRADE_LIZARD_SCALE, -1);
					
					
					int roll = getRandom(6);
					if (roll == 0)
					{
						giveItems(player, SCROLL_REWARDS[0]);
					}
					else if (roll < 4)
					{
						giveItems(player, SCROLL_REWARDS[1]);
					}
					else
					{
						giveItems(player, SCROLL_REWARDS[2]);
					}
				}
				else
				{
					break;
				}
				
				qs.exitQuest(true, true);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return (player.getLevel() < MIN_LEVEL) ? "32741-01.html" : "32741-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		if (qs.isCond(2) && hasQuestItems(player, MIDDLE_GRADE_LIZARD_SCALE))
		{
			return "32741-06.html";
		}
		
		if (qs.isCond(3) && hasQuestItems(player, HIGH_GRADE_LIZARD_SCALE))
		{
			return "32741-07.html";
		}
		
		return qs.isCond(1) ? "32741-05.html" : getNoQuestMsg(player);
	}
}
