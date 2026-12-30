#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Amaskari : NpcScript
{
	
	private const int AMASKARI = 22449;
	private const int AMASKARI_PRISONER = 22450;
	
	
	
	private const int BUFF_ID = 4632;
	private static readonly SkillHolder[] BUFF =
	{
		new SkillHolder(BUFF_ID, 1),
		new SkillHolder(BUFF_ID, 2),
		new SkillHolder(BUFF_ID, 3)
	};
	
	
	private static readonly NpcStringId[] AMASKARI_NPCSTRING_ID =
	{
		NpcStringId.I_LL_MAKE_EVERYONE_FEEL_THE_SAME_SUFFERING_AS_ME,
		NpcStringId.HA_HA_YES_DIE_SLOWLY_WRITHING_IN_PAIN_AND_AGONY,
		NpcStringId.MORE_NEED_MORE_SEVERE_PAIN,
		NpcStringId.SOMETHING_IS_BURNING_INSIDE_MY_BODY
	};
	private static readonly NpcStringId[] MINIONS_NPCSTRING_ID =
	{
		NpcStringId.AHH_MY_LIFE_IS_BEING_DRAINED_OUT,
		NpcStringId.THANK_YOU_FOR_SAVING_ME,
		NpcStringId.IT_WILL_KILL_EVERYONE,
		NpcStringId.EEEK_I_FEEL_SICK_YOW
	};
	
	
	public Amaskari()
	{
		addKillId(AMASKARI, AMASKARI_PRISONER);
		addAttackId(AMASKARI);
		addSpawnId(AMASKARI_PRISONER);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.equalsIgnoreCase("stop_toggle"))
		{
			npc.broadcastSay(ChatType.NPC_GENERAL, AMASKARI_NPCSTRING_ID[2]);
			npc.clearAggroList();
			npc.getAI().setIntentionActive();
			npc.Body.Invulnerable=false;
			
		}
		else if (evt.equalsIgnoreCase("onspawn_msg") && (npc != null) && !npc.isDead())
		{
			if (getRandom(100) > 20)
			{
				npc.broadcastSay(ChatType.NPC_GENERAL, MINIONS_NPCSTRING_ID[2]);
			}
			else if (getRandom(100) > 40)
			{
				npc.broadcastSay(ChatType.NPC_GENERAL, MINIONS_NPCSTRING_ID[3]);
			}
			
			startScriptTimer("onspawn_msg", (getRandom(8) + 1) * 30000, npc);
		}
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon, Skill skill)
	{
		if ((npc.getId() == AMASKARI) && (getRandom(1000) < 25))
		{
			npc.broadcastSay(ChatType.NPC_GENERAL, AMASKARI_NPCSTRING_ID[0]);
			foreach (Npc minion in npc.getMinionList().getSpawnedMinions())
			{
				if ((minion != null) && !minion.isDead() && (getRandom(10) == 0))
				{
					minion.broadcastSay(ChatType.NPC_GENERAL, MINIONS_NPCSTRING_ID[0]);
					double currentHp = minion.getCurrentHp();
					minion.setCurrentHpMp((int)(currentHp*0.8),minion.Body.Mp);
				}
			}
		}
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		int npcId = npc.getId();
		if (npcId == AMASKARI_PRISONER)
		{
			Npc master = npc.getLeader();
			if ((master != null) && !master.isDead())
			{
				master.broadcastSay(ChatType.NPC_GENERAL, AMASKARI_NPCSTRING_ID[1]);
				int info=master.Body.PainLevel;
				if ((info != 0) && (info == 3) && master.Body.Invulnerable)
				{
					double currentHp = master.getCurrentHp();
					master.setCurrentHpMp((int)(currentHp*1.2),master.Body.Mp);
				}
				else
				{
					master.clearAggroList();
					master.getAI().setIntentionActive();
					if (info == 0)
					{
						master.doCast(BUFF[0].getSkill());
					}
					else if (info < 3)
					{
						master.doCast(BUFF[info].getSkill());
					}
					else
					{
						master.broadcastSay(ChatType.NPC_GENERAL, AMASKARI_NPCSTRING_ID[3]);
						
						master.Body.Invulnerable=true;
						startScriptTimer("stop_toggle", 10000, master);
					}
				}
			}
		}
		else if (npcId == AMASKARI)
		{
			foreach (Npc minion in npc.getMinionList().getSpawnedMinions())
			{
				if ((minion != null) && !minion.isDead())
				{
					if (getRandom(1000) > 300)
					{
						minion.broadcastSay(ChatType.NPC_GENERAL, MINIONS_NPCSTRING_ID[1]);
					}
					
					Scene.Hellbound.updateTrust(30, true);
					minion.deleteMe();
				}
			}
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("onspawn_msg", (getRandom(3) + 1) * 30000, npc);
	}
}
