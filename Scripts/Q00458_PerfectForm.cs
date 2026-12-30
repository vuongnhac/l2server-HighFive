#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00458_PerfectForm : Quest
{
	
	private const int KELLEYIA = 32768;
	
	
	
	private static readonly int[] KOOKABURRAS =
	{
		18878,
		18879
	};
	private static readonly int[] COUGARS =
	{
		18885,
		18886
	};
	private static readonly int[] BUFFALOS =
	{
		18892,
		18893
	};
	private static readonly int[] GRENDELS =
	{
		18899,
		18900
	};
	
	
	
	
	private static readonly int[] ICARUS_WEAPON_RECIPES =
	{
		10373, 10374, 10375, 10376, 10377, 10378, 10379, 10380, 10381
	};
	
	private static readonly int[] ICARUS_WEAPON_PIECES =
	{
		10397, 10398, 10399, 10400, 10401, 10402, 10403, 10404, 10405
	};
	
	
	public Q00458_PerfectForm()
	{
		Id=458;
		addStartNpc(KELLEYIA);
		addTalkId(KELLEYIA);
		addKillId(KOOKABURRAS);
		addKillId(COUGARS);
		addKillId(BUFFALOS);
		addKillId(GRENDELS);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string noQuest = getNoQuestMsg(player);
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return noQuest;
		}
		
		string htmltext = evt;
		int overHits = 0;
		bool overHitHtml = false;
		
		switch (evt)
		{
			case "keleia_q0458_12.htm":
			{
				qs.startQuest();
				break;
			}
			case "results1":
			{
				if (qs.isCond(2))
				{
					int overhitsTotal = qs.getInt("overhitsTotal");
					if (overhitsTotal >= 35)
					{
						htmltext = "keleia_q0458_16a.html";
					}
					else if (overhitsTotal >= 10)
					{
						htmltext = "keleia_q0458_16b.html";
					}
					else
					{
						htmltext = "keleia_q0458_16c.html";
					}
					
					overHits = overhitsTotal;
					overHitHtml = true;
				}
				else
				{
					htmltext = noQuest;
				}
				break;
			}
			case "results2":
			{
				if (qs.isCond(2))
				{
					int overhitsCritical = qs.getInt("overhitsCritical");
					if (overhitsCritical >= 30)
					{
						htmltext = "keleia_q0458_17a.html";
					}
					else if (overhitsCritical >= 5)
					{
						htmltext = "keleia_q0458_17b.html";
					}
					else
					{
						htmltext = "keleia_q0458_17c.html";
					}
					
					overHits = overhitsCritical;
					overHitHtml = true;
				}
				else
				{
					htmltext = noQuest;
				}
				break;
			}
			case "results3":
			{
				if (qs.isCond(2))
				{
					int overhitsConsecutive = qs.getInt("overhitsConsecutive");
					if (overhitsConsecutive >= 20)
					{
						htmltext = "keleia_q0458_18a.html";
					}
					else if (overhitsConsecutive >= 7)
					{
						htmltext = "keleia_q0458_18b.html";
					}
					else
					{
						htmltext = "keleia_q0458_18c.html";
					}
					
					overHits = overhitsConsecutive;
					overHitHtml = true;
				}
				else
				{
					htmltext = noQuest;
				}
				break;
			}
			case "keleia_q0458_19.html":
			{
				if (qs.isCond(2))
				{
					int overhitsConsecutive = qs.getInt("overhitsConsecutive");
					if (overhitsConsecutive >= 20)
					{
						rewardItems(player, getRandomEntry(ICARUS_WEAPON_RECIPES), 1);
					}
					else if (overhitsConsecutive >= 7)
					{
						rewardItems(player, getRandomEntry(ICARUS_WEAPON_PIECES), 5);
					}
					else
					{
						int rnd = getRandom(ICARUS_WEAPON_PIECES.Length);
						rewardItems(player, ICARUS_WEAPON_PIECES[rnd], 2);
						
						
						giveItems(player, 15482, 10); 
						giveItems(player, 15483, 10); 
					}
					
					qs.exitQuest(QuestFinishType.DAILY, true);
				}
				else
				{
					htmltext = noQuest;
				}
				break;
			}
		}
		
		if (overHitHtml)
		{
			htmltext = getHtm(player, htmltext);
			htmltext = htmltext.Replace("<?number?>", Convert.ToString(overHits));
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.COMPLETED:
			{
				if (!qs.isNowAvailable())
				{
					htmltext = "keleia_q0458_02.htm";
					break;
				}
				
				qs.setState(Phase.CREATED); goto case Phase.CREATED;
				
			}
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() > 81) ? "keleia_q0458_01.htm" : "keleia_q0458_03.htm";
				break;
			}
			case Phase.STARTED:
			{
				switch (qs.getCond())
				{
					case 1:
					{
						if ((qs.getInt("18879") == 0) && (qs.getInt("18886") == 0) && (qs.getInt("18893") == 0) && (qs.getInt("18900") == 0))
						{
							htmltext = "keleia_q0458_13.html";
						}
						else
						{
							htmltext = "keleia_q0458_14.html";
						}
						break;
					}
					case 2:
					{
						htmltext = "keleia_q0458_15.html";
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && qs.isCond(1))
		{
			int npcId = npc.getId();
			if ((npcId == KOOKABURRAS[0]) || (npcId == COUGARS[0]) || (npcId == BUFFALOS[0]) || (npcId == GRENDELS[0]))
			{
				npcId++;
			}
			
			string variable = Convert.ToString(npcId); 
			int currentValue = qs.getInt(variable);
			if (currentValue < 10)
			{
				qs.set(variable, Convert.ToString(currentValue + 1)); 
				
				Npc mob = npc;
				if (mob.isOverhit())
				{
					qs.set("overhitsTotal", Convert.ToString(qs.getInt("overhitsTotal") + 1)); 
					int maxHp = mob.getMaxHp();
					
					
					double overhitPercentage = (maxHp + mob.getOverhitDamage()) / maxHp;
					if (overhitPercentage >= 1.2)
					{
						qs.set("overhitsCritical", Convert.ToString(qs.getInt("overhitsCritical") + 1)); 
					}
					
					qs.set("overhitsConsecutive", Convert.ToString(qs.getInt("overhitsConsecutive") + 1)); 
					
				}
				
				else if (qs.getInt("overhitsConsecutive") > 0)
				{
					
					qs.set("overhitsConsecutive", "0");
				}
				
				if ((qs.getInt("18879") == 10) && (qs.getInt("18886") == 10) && (qs.getInt("18893") == 10) && (qs.getInt("18900") == 10))
				{
					qs.setCond(2, true);
					
				}
				else
				{
					player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				}
				
				ExQuestNpcLogList log = new ExQuestNpcLogList(getId());
				log.addNpc(18879, qs.getInt("18879"));
				log.addNpc(18886, qs.getInt("18886"));
				log.addNpc(18893, qs.getInt("18893"));
				log.addNpc(18900, qs.getInt("18900"));
				player.sendPacket(log);
			}
		}
	}
}
