#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Nemo : NpcScript
{
	
	private const int NEMO = 32735; 
	private const int MAGUEN = 18839; 
	
	
	private const int COLLECTOR = 15487; 
	
	
	private const int MAXIMUM_MAGUEN = 18; 
	
	
	public Nemo()
	{
		addStartNpc(NEMO);
		addGreetingId(NEMO);
		addTalkId(NEMO);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "32735-01.html":
			{
				htmltext = evt;
				break;
			}
			case "giveCollector":
			{
				if (hasQuestItems(player, COLLECTOR))
				{
					htmltext = "32735-03.html";
				}
				else if (player.P.Bag.Count>=72)
				{
					htmltext = "32735-04.html";
				}
				else
				{
					htmltext = "32735-02.html";
					giveItems(player, COLLECTOR, 1);
				}
				break;
			}
			case "summonMaguen":
			{
				if ((!player.TestingMaguen) && (npc.getScriptValue() < MAXIMUM_MAGUEN))
				{
					Npc maguen = addSpawn(MAGUEN, npc.getLocation(), true, 60000, true); if(maguen.Removed)return null;
					maguen.getVariables().set("SUMMON_PLAYER", player);
					maguen.getVariables().set("SPAWNED_NPC", npc);
					maguen.getVariables().set("TEST_MAGUEN", 1);
					player.TestingMaguen=true;
					maguen.Body.Title=player.getName();
					maguen.setRunning();
					maguen.getAI().setIntentionFollow(player);
					Scene.Out.Add(maguen.Body.Info());
					showOnScreenMsg(player, NpcStringId.MAGUEN_APPEARANCE, 2, 4000);
					var ai=maguenAi(); Scene.Schedule(ai,"DIST_CHECK_TIMER",1000,maguen,player,false); Scene.Schedule(ai,"END_TIMER",59999,maguen,player,false);
					npc.setScriptValue(npc.getScriptValue() + 1);
					htmltext = "32735-05.html";
				}
				else
				{
					htmltext = "32735-06.html";
				}
				break;
			}
			case "DECREASE_COUNT":
			{
				Npc spawnedNpc = npc.getVariables().ObjectValue<Npc>("SPAWNED_NPC");
				if ((spawnedNpc != null) && (spawnedNpc.getScriptValue() > 0))
				{
					player.TestingMaguen=false;
					spawnedNpc.setScriptValue(spawnedNpc.getScriptValue() - 1);
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	private Quest maguenAi()
	{
		return Scene.Handlers.OfType<Maguen>().FirstOrDefault()??new Maguen{Scene=Scene};
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}
}
