#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00324_SweetestVenom : Quest
{
	
	private const int ASTARON = 30351;
	
	
	private static readonly Dictionary<int,int> MONSTERS = new();
	static Q00324_SweetestVenom()
 {
		MONSTERS.Add(20034, 26);
		MONSTERS.Add(20038, 29);
		MONSTERS.Add(20043, 30);
	}
	
	
	private const int VENOM_SAC = 1077;
	
	
	private const int MIN_LEVEL = 18;
	private const int REQUIRED_COUNT = 10;
	private const int ADENA_COUNT = 5810;
	
	public Q00324_SweetestVenom()
	{
		Id=324;
		addStartNpc(ASTARON);
		addTalkId(ASTARON);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(VENOM_SAC);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCreated() || !evt.Equals("astaron_q0324_04.htm"))
		{
			return null;
		}
		
		qs.startQuest();
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = player.getLevel() < MIN_LEVEL ? "astaron_q0324_02.html" : "astaron_q0324_03.htm";
		}
		else if (qs.isCond(2))
		{
			giveAdena(player, ADENA_COUNT, true);
			qs.exitQuest(true, true);
			htmltext = "astaron_q0324_06.html";
		}
		else if (qs.isStarted())
		{
			htmltext = "astaron_q0324_05.html";
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isPet)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCond(1) || !LocationUtil.checkIfInRange(1500, npc, player, false))
		{
			return;
		}
		
		long sacs = getQuestItemsCount(player, VENOM_SAC);
		if ((sacs >= REQUIRED_COUNT) || (getRandom(100) >= MONSTERS[npc.getId()]))
		{
			return;
		}
		
		giveItems(player, VENOM_SAC, 1);
		if ((++sacs) < REQUIRED_COUNT)
		{
			player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
		else
		{
			qs.setCond(2, true);
		}
	}
}
