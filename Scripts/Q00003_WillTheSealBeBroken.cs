#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00003_WillTheSealBeBroken : Quest
{
	
	private const int TALLOTH = 30141;
	
	
	private const int OMEN_BEAST = 20031;
	private const int TAINTED_ZOMBIE = 20041;
	private const int STINK_ZOMBIE = 20046;
	private const int LESSER_SUCCUBUS = 20048;
	private const int LESSER_SUCCUBUS_TUREN = 20052;
	private const int LESSER_SUCCUBUS_TILFO = 20057;
	
	
	private const int OMEN_BEAST_EYE = 1081;
	private const int TAINT_STONE = 1082;
	private const int SUCCUBUS_BLOOD = 1083;
	private const int ENCHANT = 956;
	
	
	private const int MIN_LEVEL = 16;
	
	public Q00003_WillTheSealBeBroken()
	{
		Id=3;
		addStartNpc(TALLOTH);
		addTalkId(TALLOTH);
		addKillId(OMEN_BEAST, TAINTED_ZOMBIE, STINK_ZOMBIE, LESSER_SUCCUBUS, LESSER_SUCCUBUS_TILFO, LESSER_SUCCUBUS_TUREN);
		registerQuestItems(OMEN_BEAST_EYE, TAINT_STONE, SUCCUBUS_BLOOD);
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
			case "30141-03.htm":
			{
				if (!qs.isCreated() || (player.getRace() != Race.DARK_ELF) || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				break;
			}
			case "30141-05.html":
			{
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
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getRace() != Race.DARK_ELF) ? "30141-00.htm" : (player.getLevel() >= MIN_LEVEL) ? "30141-02.htm" : "30141-01.html";
				break;
			}
			case Phase.STARTED:
			{
				if (!hasQuestItems(player, getRegisteredItemIds()))
				{
					htmltext = "30141-04.html";
				}
				else
				{
					giveItems(player, ENCHANT, 1);
					qs.exitQuest(false, true);
					htmltext = "30141-06.html";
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
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		int item;
		switch (npc.getId())
		{
			case OMEN_BEAST:
			{
				item = OMEN_BEAST_EYE;
				break;
			}
			case STINK_ZOMBIE:
			case TAINTED_ZOMBIE:
			{
				item = TAINT_STONE;
				break;
			}
			case LESSER_SUCCUBUS:
			case LESSER_SUCCUBUS_TILFO:
			case LESSER_SUCCUBUS_TUREN:
			{
				item = SUCCUBUS_BLOOD;
				break;
			}
			default:
			{
				return;
			}
		}
		
		Player member = getRandomMemberMissing(player, item);
		if (member == null)
		{
			return;
		}
		
		giveItems(member, item, 1);
		member.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
		if (hasQuestItems(member, getRegisteredItemIds()))
		{
			getQuestState(member, false).setCond(2, true);
		}
	}
	
	
	private Player getRandomMemberMissing(Player player, int item)
	{
		Party party = player.getParty();
		if (party == null)
		{
			QuestState playerQs = getQuestState(player, false);
			return ((playerQs != null) && playerQs.isStarted() && !hasQuestItems(player, item)) ? player : null;
		}
		
		List<Player> candidates = new();
		foreach (Player member in party.getMembers())
		{
			if (member == null)
			{
				continue;
			}
			
			QuestState qs = getQuestState(member, false);
			if ((qs != null) && qs.isStarted() && !hasQuestItems(member, item) && member.isInsideRadius3D(player, 1500) && (member.getInstanceId() == player.getInstanceId()))
			{
				candidates.Add(member);
			}
		}
		
		return (candidates.Count==0) ? null : getRandomEntry(candidates);
	}
}
