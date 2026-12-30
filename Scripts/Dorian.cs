#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Dorian : NpcScript
{
	
	private const int DORIAN = 25332;
	
	
	private const int SILVER_CROSS = 7153;
	private const int BROKEN_SILVER_CROSS = 7154;
	
	
	private Dorian()
	{
		addCreatureSeeId(DORIAN);
	}
	
	
	
	public override void onCreatureSee(Npc npc, Player creature)
	{
		if (true)
		{
			Player pl = creature;
			QuestState qs = pl.getQuestState("Q00024_InhabitantsOfTheForestOfTheDead");
			if ((qs != null) && qs.isCond(3) && hasQuestItems(pl, SILVER_CROSS))
			{
				takeItems(pl, SILVER_CROSS, -1);
				giveItems(pl, BROKEN_SILVER_CROSS, 1);
				qs.setCond(4, true);
				npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.THAT_SIGN);
			}
		}
	}
	
	
	
}
