#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Hude : NpcScript
{
	
	private const int HUDE = 32298;
	
	
	private const int BASIC_CERT = 9850;
	private const int STANDART_CERT = 9851;
	private const int PREMIUM_CERT = 9852;
	private const int MARK_OF_BETRAYAL = 9676;
	private const int LIFE_FORCE = 9681;
	private const int CONTAINED_LIFE_FORCE = 9682;
	private const int MAP = 9994;
	private const int STINGER = 10012;
	
	
	public Hude()
	{
		addGreetingId(HUDE);
		addStartNpc(HUDE);
		addTalkId(HUDE);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "scertif":
			{
				if ((Scene.Hellbound.getLevel() > 3) && hasQuestItems(player, BASIC_CERT) && (getQuestItemsCount(player, MARK_OF_BETRAYAL) >= 30) && (getQuestItemsCount(player, STINGER) >= 60))
				{
					takeItems(player, MARK_OF_BETRAYAL, 30);
					takeItems(player, STINGER, 60);
					takeItems(player, BASIC_CERT, 1);
					giveItems(player, STANDART_CERT, 1);
					return "32298-04a.htm";
				}
				
				return "32298-04b.htm";
			}
			case "pcertif":
			{
				if ((Scene.Hellbound.getLevel() > 6) && hasQuestItems(player, STANDART_CERT) && (getQuestItemsCount(player, LIFE_FORCE) >= 56) && (getQuestItemsCount(player, CONTAINED_LIFE_FORCE) >= 14))
				{
					takeItems(player, LIFE_FORCE, 56);
					takeItems(player, CONTAINED_LIFE_FORCE, 14);
					takeItems(player, STANDART_CERT, 1);
					giveItems(player, PREMIUM_CERT, 1);
					giveItems(player, MAP, 1);
					return "32298-06a.htm";
				}
				
				return "32298-06b.htm";
			}
			default:return Trade.Hude(player,npc,evt);
        }
        return null;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = null;
		if (!hasAtLeastOneQuestItem(player, BASIC_CERT, STANDART_CERT, PREMIUM_CERT))
		{
			htmltext = "32298-01.htm";
		}
		else if (hasQuestItems(player, BASIC_CERT) && !hasAtLeastOneQuestItem(player, STANDART_CERT, PREMIUM_CERT))
		{
			htmltext = "32298-03.htm";
		}
		else if (hasQuestItems(player, STANDART_CERT) && !hasQuestItems(player, PREMIUM_CERT))
		{
			htmltext = "32298-05.htm";
		}
		else if (hasQuestItems(player, PREMIUM_CERT))
		{
			htmltext = "32298-07.htm";
		}
		
		return htmltext;
	}
}
