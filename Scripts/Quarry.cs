#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Quarry : NpcScript
{
	
	private const int SLAVE = 32299;
	
	
	private static readonly ItemChanceHolder[] DROP_LIST =
	{
		new ItemChanceHolder(9628, 261), 
		new ItemChanceHolder(9630, 175), 
		new ItemChanceHolder(9629, 145), 
		new ItemChanceHolder(1876, 6667), 
		new ItemChanceHolder(1877, 1333), 
		new ItemChanceHolder(1874, 2222), 
	};
	
	
	private const int ZONE = 40107;
	
	
	private const int TRUST = 50;
	
	
	public Quarry()
	{
		addSpawnId(SLAVE);
		addGreetingId(SLAVE);
		addStartNpc(SLAVE);
		addTalkId(SLAVE);
		addKillId(SLAVE);
		addEnterZoneId(ZONE);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "FollowMe":
			{
				if(Scene.Hellbound.Level!=5||npc.Escorted)return null;npc.setIntentionFollow(player);
				npc.setTarget(player);
				npc.setAutoAttackable(true);
				npc.setRHandId(9136);
				npc.setWalking();
				
				if (!hasScriptTimer("TIME_LIMIT", npc))
				{
					startScriptTimer("TIME_LIMIT", 900000, npc); 
				}
				
				htmltext = "32299-02.htm";
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "TIME_LIMIT":
			{
				if(ZoneType.ById(40108).Contains(npc.getLocation())){
            npc.stopFollow();npc.clearAggroList();npc.setAutoAttackable(false);npc.setRHandId(0);
            npc.teleToLocation(npc.getSpawn().getLocation());return;
        }
				
				npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.HUN_HUNGRY);
				npc.doDie(npc);
				break;
			}
			case "DECAY":
			{
				if ((npc != null) && !npc.isDead())
				{
					if (npc.getTarget() is Player saved)
					{
						foreach (ItemChanceHolder item in DROP_LIST)
						{
							if (getRandom(10000) < item.getChance())
							{
								npc.dropItem(saved, item.getId(), (int) item.getCount());
								break;
							}
						}
					}
					
					npc.setAutoAttackable(false);
					
					Scene.Hellbound.updateTrust(TRUST, true);
					npc.deleteMe();
				}
				break;
			}
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		npc.setAutoAttackable(false);
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		if (Scene.Hellbound.getLevel() != 5)
		{
			return "32299.htm";
		}
		
		return "32299-01.htm";
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		npc.setAutoAttackable(false);
	}
	
	
	
	internal void OnEscort(Npc npc){
        if(Scene.Hellbound.Level!=5||!npc.Escorted||npc.isDead()||!ZoneType.ById(ZONE).Contains(npc.getLocation()))return;
        npc.stopFollow();cancelScriptTimer("TIME_LIMIT",npc);
        startScriptTimer("DECAY",1000,npc);
        npc.broadcastSay(ChatType.NPC_GENERAL,NpcStringId.THANK_YOU_FOR_THE_RESCUE_IT_S_A_SMALL_GIFT);
    }
}
