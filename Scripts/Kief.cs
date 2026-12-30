#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Kief : NpcScript
{
	
	private const int KIEF = 32354;
	
	
	private const int BOTTLE = 9672; 
	private const int DARION_BADGE = 9674; 
	private const int DIM_LIFE_FORCE = 9680; 
	private const int LIFE_FORCE = 9681; 
	private const int CONTAINED_LIFE_FORCE = 9682; 
	private const int STINGER = 10012; 
	
	
	public Kief()
	{
		addGreetingId(KIEF);
		addStartNpc(KIEF);
		addTalkId(KIEF);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "32354-11g.htm":
			{
				htmltext = evt;
				break;
			}
			case "Badges":
			{
				switch (Scene.Hellbound.getLevel())
				{
					case 2:
					case 3:
					{
						if (hasQuestItems(player, DARION_BADGE))
						{
							Scene.Hellbound.updateTrust((int) getQuestItemsCount(player, DARION_BADGE) * 10, true);
							takeItems(player, DARION_BADGE, -1);
							return "32354-10.htm";
						}
						break;
					}
					default:
					{
						htmltext = "32354-10a.htm";
						break;
					}
				}
				break;
			}
			case "Bottle":
			{
				if (Scene.Hellbound.getLevel() >= 7)
				{
					if (getQuestItemsCount(player, STINGER) >= 20)
					{
						takeItems(player, STINGER, 20);
						giveItems(player, BOTTLE, 1);
						htmltext = "32354-11h.htm";
					}
					else
					{
						htmltext = "32354-11i.htm";
					}
				}
				break;
			}
			case "dlf":
			{
				if (Scene.Hellbound.getLevel() == 7)
				{
					if (hasQuestItems(player, DIM_LIFE_FORCE))
					{
						Scene.Hellbound.updateTrust((int) getQuestItemsCount(player, DIM_LIFE_FORCE) * 20, true);
						takeItems(player, DIM_LIFE_FORCE, -1);
						htmltext = "32354-11a.htm";
					}
					else
					{
						htmltext = "32354-11b.htm";
					}
				}
				break;
			}
			case "lf":
			{
				if (Scene.Hellbound.getLevel() == 7)
				{
					if (hasQuestItems(player, LIFE_FORCE))
					{
						Scene.Hellbound.updateTrust((int) getQuestItemsCount(player, LIFE_FORCE) * 80, true);
						takeItems(player, LIFE_FORCE, -1);
						htmltext = "32354-11c.htm";
					}
					else
					{
						htmltext = "32354-11d.htm";
					}
				}
				break;
			}
			case "clf":
			{
				if (Scene.Hellbound.getLevel() == 7)
				{
					if (hasQuestItems(player, CONTAINED_LIFE_FORCE))
					{
						Scene.Hellbound.updateTrust((int) getQuestItemsCount(player, CONTAINED_LIFE_FORCE) * 200, true);
						takeItems(player, CONTAINED_LIFE_FORCE, -1);
						htmltext = "32354-11e.htm";
					}
					else
					{
						htmltext = "32354-11f.htm";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		switch (Scene.Hellbound.getLevel())
		{
			case 1:
			{
				return "32354-01.htm";
			}
			case 2:
			case 3:
			{
				return "32354-01a.htm";
			}
			case 4:
			{
				return "32354-01e.htm";
			}
			case 5:
			{
				return "32354-01d.htm";
			}
			case 6:
			{
				return "32354-01b.htm";
			}
			case 7:
			{
				return "32354-01c.htm";
			}
			default:
			{
				return "32354-01f.htm";
			}
		}
	}
}
