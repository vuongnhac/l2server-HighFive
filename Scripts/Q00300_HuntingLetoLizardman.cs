#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00300_HuntingLetoLizardman : Quest
{
	
	private const int RATH = 30126;
	
	
	private const int BRACELET_OF_LIZARDMAN = 7139;
	private static readonly ItemHolder REWARD_ADENA = new ItemHolder(Inventory.ADENA_ID, 30000);
	private static readonly ItemHolder REWARD_ANIMAL_BONE = new ItemHolder(1872, 50);
	private static readonly ItemHolder REWARD_ANIMAL_SKIN = new ItemHolder(1867, 50);
	
	
	private const int MIN_LEVEL = 34;
	private const int REQUIRED_BRACELET_COUNT = 60;
	
	
	private static readonly Dictionary<int,int> MOBS_SAC = new();
	static Q00300_HuntingLetoLizardman()
 {
		MOBS_SAC.Add(20577, 360); 
		MOBS_SAC.Add(20578, 390); 
		MOBS_SAC.Add(20579, 410); 
		MOBS_SAC.Add(20580, 790); 
		MOBS_SAC.Add(20582, 890); 
	}
	
	public Q00300_HuntingLetoLizardman()
	{
		Id=300;
		addStartNpc(RATH);
		addTalkId(RATH);
		addKillId(MOBS_SAC.Keys.ToArray());
		registerQuestItems(BRACELET_OF_LIZARDMAN);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("30126-03.htm"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
			{
				return null;
			}
			
			qs.startQuest();
			return evt;
		}
		
		if (!evt.Equals("30126-06.html") || !qs.isStarted())
		{
			return null;
		}
		
		if (getQuestItemsCount(player, BRACELET_OF_LIZARDMAN) < REQUIRED_BRACELET_COUNT)
		{
			return "30126-07.html";
		}
		
		takeItems(player, BRACELET_OF_LIZARDMAN, -1);
		int rand = getRandom(1000);
		if (rand < 500)
		{
			giveItems(player, REWARD_ADENA);
		}
		else if (rand < 750)
		{
			giveItems(player, REWARD_ANIMAL_SKIN);
		}
		else
		{
			giveItems(player, REWARD_ANIMAL_BONE);
		}
		
		qs.exitQuest(true, true);
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return (player.getLevel() >= MIN_LEVEL) ? "30126-01.htm" : "30126-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		if (qs.isCond(1))
		{
			return "30126-04.html";
		}
		
		if (qs.isCond(2) && (getQuestItemsCount(player, BRACELET_OF_LIZARDMAN) >= REQUIRED_BRACELET_COUNT))
		{
			return "30126-05.html";
		}
		
		return getNoQuestMsg(player);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, 1, 3, npc);
		if ((qs == null) || (getRandom(1000) >= MOBS_SAC[npc.getId()]))
		{
			return;
		}
		
		Player member = qs.getPlayer();
		giveItems(member, BRACELET_OF_LIZARDMAN, 1);
		if (getQuestItemsCount(member, BRACELET_OF_LIZARDMAN) >= REQUIRED_BRACELET_COUNT)
		{
			qs.setCond(2, true);
		}
		else
		{
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
