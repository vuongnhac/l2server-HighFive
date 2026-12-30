#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00148_PathtoBecominganExaltedMercenary : Quest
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
	
	
	private const int ELITE_CERTIFICATE = 13767;
	private const int TOP_ELITE_CERTIFICATE = 13768;
	
	public Q00148_PathtoBecominganExaltedMercenary()
	{
		Id=148;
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
		if (evt.equalsIgnoreCase("exalted-00b.htm"))
		{
			if (qs.isCreated() && !hasQuestItems(player, ELITE_CERTIFICATE))
			{
				giveItems(player, ELITE_CERTIFICATE, 1);
				htmltext = evt;
			}
		}
		else if (evt.equalsIgnoreCase("exalted-02.htm"))
		{
			htmltext = evt;
		}
		else if (evt.equalsIgnoreCase("exalted-03.htm"))
		{
			if (qs.isCreated() && hasQuestItems(player, ELITE_CERTIFICATE))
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
				QuestState prev = player.getQuestState("Q00147_PathtoBecominganEliteMercenary");
				Clan clan = player.getClan();
				if ((clan != null) && (clan.getCastleId() > 0))
				{
					htmltext = "castle.htm";
				}
				else if (hasQuestItems(player, ELITE_CERTIFICATE))
				{
					htmltext = "exalted-01.htm";
				}
				else
				{
					if ((prev != null) && prev.isCompleted())
					{
						htmltext = "exalted-00a.htm";
					}
					else
					{
						htmltext = "exalted-00.htm";
					}
				}
				break;
			}
			case Phase.STARTED:
			{
				if (qs.getCond() < 4)
				{
					htmltext = "exalted-04.htm";
				}
				else if (qs.isCond(4))
				{
					takeItems(player, ELITE_CERTIFICATE, -1);
					giveItems(player, TOP_ELITE_CERTIFICATE, 1);
					qs.exitQuest(false);
					htmltext = "exalted-05.htm";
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
