#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00147_PathtoBecominganEliteMercenary : Quest
{
	
	private static readonly int[] MERC =
	{
		36481,
		36482,
		36483,
		36484,
		36485,
		36486,
		36487,
		36488,
		36489
	};
	
	
	private const int ORDINARY_CERTIFICATE = 13766;
	private const int ELITE_CERTIFICATE = 13767;
	
	public Q00147_PathtoBecominganEliteMercenary()
	{
		Id=147;
		addStartNpc(MERC);
		addTalkId(MERC);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = null;
		if (evt.equalsIgnoreCase("elite-02.htm"))
		{
			if (qs.isCreated())
			{
				if (hasQuestItems(player, ORDINARY_CERTIFICATE))
				{
					return "elite-02a.htm";
				}
				
				giveItems(player, ORDINARY_CERTIFICATE, 1);
				htmltext = evt;
			}
		}
		else if (evt.equalsIgnoreCase("elite-03.htm"))
		{
			htmltext = evt;
		}
		else if (evt.equalsIgnoreCase("elite-04.htm"))
		{
			if (qs.isCreated() && hasQuestItems(player, ORDINARY_CERTIFICATE))
			{
				qs.startQuest();
				htmltext = evt;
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
				Clan clan = player.getClan();
				if ((clan != null) && (clan.getCastleId() > 0))
				{
					htmltext = "castle.htm";
				}
				else
				{
					htmltext = "elite-01.htm";
				}
				break;
			}
			case Phase.STARTED:
			{
				if (qs.getCond() < 4)
				{
					htmltext = "elite-05.htm";
				}
				else if (qs.isCond(4))
				{
					takeItems(player, ORDINARY_CERTIFICATE, -1);
					giveItems(player, ELITE_CERTIFICATE, 1);
					qs.exitQuest(false);
					htmltext = "elite-06.htm";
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
}
