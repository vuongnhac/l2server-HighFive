#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10271_TheEnvelopingDarkness : Quest
{
	
	private const int ORBYU = 32560;
	private const int EL = 32556;
	private const int MEDIBAL_CORPSE = 32528;
	
	
	private const int MEDIBAL_DOCUMENT = 13852;
	
	
	private const int MIN_LEVEL = 75;
	
	public Q10271_TheEnvelopingDarkness()
	{
		Id=10271;
		addStartNpc(ORBYU);
		addTalkId(ORBYU, EL, MEDIBAL_CORPSE);
		registerQuestItems(MEDIBAL_DOCUMENT);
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
			case "32560-04.htm":
			{
				return qs.isCreated() && (player.getLevel() >= MIN_LEVEL) ? evt : null;
			}
			case "32560-05.html":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "32556-03.html":
			case "32556-04.html":
			case "32556-05.html":
			{
				return qs.isCond(1) ? evt : null;
			}
			case "32556-06.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				qs.setCond(2, true);
				return evt;
			}
			case "32556-09.html":
			{
				
				if (!qs.isCond(3) || !hasQuestItems(player, MEDIBAL_DOCUMENT))
				{
					return null;
				}
				
				qs.setCond(4, true);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		switch (npc.getId())
		{
			case ORBYU:
			{
				if (qs.isCompleted())
				{
					return "32560-03.html";
				}
				
				if (qs.isCreated())
				{
					return player.getLevel() >= MIN_LEVEL ? "32560-01.htm" : "32560-02.html";
				}
				
				if (qs.isCond(1))
				{
					return "32560-06.html";
				}
				
				if (qs.isCond(2) || qs.isCond(3))
				{
					return "32560-07.html";
				}
				
				if (!qs.isCond(4) || !hasQuestItems(player, MEDIBAL_DOCUMENT))
				{
					return getNoQuestMsg(player);
				}
				
				giveAdena(player, 62516, true);
				addExpAndSp(player, 377403, 37867);
				qs.exitQuest(false, true);
				return "32560-08.html";
			}
			case EL:
			{
				if (qs.isCompleted())
				{
					return "32556-02.html";
				}
				
				if (qs.isCond(1))
				{
					return "32556-01.html";
				}
				
				if (qs.isCond(2))
				{
					return "32556-07.html";
				}
				
				if (qs.isCond(3))
				{
					return hasQuestItems(player, MEDIBAL_DOCUMENT) ? "32556-08.html" : getNoQuestMsg(player);
				}
				
				return qs.isCond(4) ? "32556-09.html" : getNoQuestMsg(player);
			}
			case MEDIBAL_CORPSE:
			{
				if (qs.isCompleted())
				{
					return "32528-02.html";
				}
				
				if (qs.isCond(3) || qs.isCond(4))
				{
					return "32528-03.html";
				}
				
				if (!qs.isCond(2))
				{
					return getNoQuestMsg(player);
				}
				
				qs.setCond(3, true);
				giveItems(player, MEDIBAL_DOCUMENT, 1);
				return "32528-01.html";
			}
		}
		
		return getNoQuestMsg(player);
	}
}
