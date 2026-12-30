#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Maguen : NpcScript
{
	
	private const int MAGUEN = 18839; 
	private static readonly int[] ELITES =
	{
		22750, 
		22751, 
		22752, 
		22753, 
		22757, 
		22758, 
		22759, 
		22763, 
		22764, 
		22765, 
	};
	
	
	private const int MAGUEN_PET = 15488; 
	private const int ELITE_MAGUEN_PET = 15489; 
	
	
	private static readonly SkillHolder MACHINE = new SkillHolder(9060, 1); 
	private static readonly SkillHolder B_BUFF_1 = new SkillHolder(6343, 1); 
	private static readonly SkillHolder B_BUFF_2 = new SkillHolder(6343, 2); 
	private static readonly SkillHolder C_BUFF_1 = new SkillHolder(6365, 1); 
	private static readonly SkillHolder C_BUFF_2 = new SkillHolder(6365, 2); 
	private static readonly SkillHolder R_BUFF_1 = new SkillHolder(6366, 1); 
	private static readonly SkillHolder R_BUFF_2 = new SkillHolder(6366, 2); 
	private static readonly SkillHolder B_PLASMA1 = new SkillHolder(6367, 1); 
	private static readonly SkillHolder B_PLASMA2 = new SkillHolder(6367, 2); 
	private static readonly SkillHolder B_PLASMA3 = new SkillHolder(6367, 3); 
	private static readonly SkillHolder C_PLASMA1 = new SkillHolder(6368, 1); 
	private static readonly SkillHolder C_PLASMA2 = new SkillHolder(6368, 2); 
	private static readonly SkillHolder C_PLASMA3 = new SkillHolder(6368, 3); 
	private static readonly SkillHolder R_PLASMA1 = new SkillHolder(6369, 1); 
	private static readonly SkillHolder R_PLASMA2 = new SkillHolder(6369, 2); 
	private static readonly SkillHolder R_PLASMA3 = new SkillHolder(6369, 3); 
	
	
	public Maguen()
	{
		addKillId(ELITES);
		addSkillSeeId(MAGUEN);
		addSpellFinishedId(MAGUEN);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if ((npc == null) || (player == null))
		{
			return null;
		}
		
		switch (evt)
		{
			case "SPAWN_MAGUEN":
			{
				Npc maguen = addSpawn(MAGUEN, npc.getLocation(), true, 60000, true); if(maguen.Removed)return null;
				maguen.getVariables().set("SUMMON_PLAYER", player);
				maguen.Body.Title=player.getName();
				maguen.setRunning();
				maguen.getAI().setIntentionFollow(player);
				Scene.Out.Add(maguen.Body.Info());
				showOnScreenMsg(player, NpcStringId.MAGUEN_APPEARANCE, 2, 4000);
				startScriptTimer("DIST_CHECK_TIMER", 1000, maguen, player);
				break;
			}
		}
		
		return null;
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if ((npc == null) || (player == null))
		{
			return;
		}
		
		switch (evt)
		{
			case "DIST_CHECK_TIMER":
			{
				if ((npc.calculateDistance3D(player) < 100) && (npc.getVariables().getInt("IS_NEAR_PLAYER") == 0))
				{
					npc.getVariables().set("IS_NEAR_PLAYER", 1);
					startScriptTimer("FIRST_TIMER", 4000, npc, player);
				}
				else
				{
					startScriptTimer("DIST_CHECK_TIMER", 1000, npc, player);
				}
				break;
			}
			case "FIRST_TIMER":
			{
				npc.getAI().stopFollow();
				int randomEffect = getRandom(1, 3);
				npc.setDisplayEffect(randomEffect);
				npc.getVariables().set("NPC_EFFECT", randomEffect);
				startScriptTimer("SECOND_TIMER", 5000 + getRandom(300), npc, player);
				Scene.Out.Add(Packets.SocialAction(npc.getObjectId(),getRandom(1,3)));
				break;
			}
			case "SECOND_TIMER":
			{
				int randomEffect = getRandom(1, 3);
				npc.setDisplayEffect(4);
				npc.setDisplayEffect(randomEffect);
				npc.getVariables().set("NPC_EFFECT", randomEffect);
				startScriptTimer("THIRD_TIMER", 4600 + getRandom(600), npc, player);
				Scene.Out.Add(Packets.SocialAction(npc.getObjectId(),getRandom(1,3)));
				break;
			}
			case "THIRD_TIMER":
			{
				int randomEffect = getRandom(1, 3);
				npc.setDisplayEffect(4);
				npc.setDisplayEffect(randomEffect);
				npc.getVariables().set("NPC_EFFECT", randomEffect);
				startScriptTimer("FORTH_TIMER", 4200 + getRandom(900), npc, player);
				Scene.Out.Add(Packets.SocialAction(npc.getObjectId(),getRandom(1,3)));
				break;
			}
			case "FORTH_TIMER":
			{
				npc.getVariables().set("NPC_EFFECT", 0);
				npc.setDisplayEffect(4);
				startScriptTimer("END_TIMER", 500, npc, player);
				Scene.Out.Add(Packets.SocialAction(npc.getObjectId(),getRandom(1,3)));
				break;
			}
			case "END_TIMER":
			{
				if (npc.getVariables().getInt("TEST_MAGUEN") == 1)
				{
					var effectList = player.Plasma;
					effectList.Remove(B_PLASMA1.Id);
					effectList.Remove(C_PLASMA1.Id);
					effectList.Remove(R_PLASMA1.Id);
					nemoAi().onEvent("DECREASE_COUNT", npc, player);
				}
				
				npc.doDie(null);
				break;
			}
		}
	}
	
	
	
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		var infoB = player.Plasma.Read(B_PLASMA1.Id);
		var infoC = player.Plasma.Read(C_PLASMA1.Id);
		var infoR = player.Plasma.Read(R_PLASMA1.Id);
		int b = infoB;
		int c = infoC;
		int r = infoR;
		if ((b == 3) && (c == 0) && (r == 0))
		{
			showOnScreenMsg(player, NpcStringId.ENOUGH_MAGUEN_PLASMA_BISTAKON_HAVE_GATHERED, 2, 4000);
			player.Plasma.Remove(B_PLASMA1.Id);
			npc.setTarget(player);
			npc.doCast((getRandom(100) < 70) ? B_BUFF_1.getSkill() : B_BUFF_2.getSkill());
			maguenPetChance(player);
			startScriptTimer("END_TIMER", 3000, npc, player);
		}
		else if ((b == 0) && (c == 3) && (r == 0))
		{
			showOnScreenMsg(player, NpcStringId.ENOUGH_MAGUEN_PLASMA_COKRAKON_HAVE_GATHERED, 2, 4000);
			player.Plasma.Remove(C_PLASMA1.Id);
			npc.setTarget(player);
			npc.doCast((getRandom(100) < 70) ? C_BUFF_1.getSkill() : C_BUFF_2.getSkill());
			maguenPetChance(player);
			startScriptTimer("END_TIMER", 3000, npc, player);
		}
		else if ((b == 0) && (c == 0) && (r == 3))
		{
			showOnScreenMsg(player, NpcStringId.ENOUGH_MAGUEN_PLASMA_LEPTILIKON_HAVE_GATHERED, 2, 4000);
			player.Plasma.Remove(R_PLASMA1.Id);
			npc.setTarget(player);
			npc.doCast((getRandom(100) < 70) ? R_BUFF_1.getSkill() : R_BUFF_2.getSkill());
			maguenPetChance(player);
			startScriptTimer("END_TIMER", 3000, npc, player);
		}
		else if ((b + c + r) == 3)
		{
			if ((b == 1) && (c == 1) && (r == 1))
			{
				var effectList = player.Plasma;
				effectList.Remove(B_PLASMA1.Id);
				effectList.Remove(C_PLASMA1.Id);
				effectList.Remove(R_PLASMA1.Id);
				showOnScreenMsg(player, NpcStringId.THE_PLASMAS_HAVE_FILLED_THE_AEROSCOPE_AND_ARE_HARMONIZED, 2, 4000);
				SkillHolder skillToCast = null;
				switch (getRandom(3))
				{
					case 0:
					{
						skillToCast = (getRandom(100) < 70) ? B_BUFF_1 : B_BUFF_2;
						break;
					}
					case 1:
					{
						skillToCast = (getRandom(100) < 70) ? C_BUFF_1 : C_BUFF_2;
						break;
					}
					case 2:
					{
						skillToCast = (getRandom(100) < 70) ? R_BUFF_1 : R_BUFF_2;
						break;
					}
				}
				
				if (skillToCast != null)
				{
					npc.setTarget(player);
					npc.doCast(skillToCast.getSkill());
				}
				
				maguenPetChance(player);
				startScriptTimer("END_TIMER", 3000, npc, player);
			}
			else
			{
				showOnScreenMsg(player, NpcStringId.THE_PLASMAS_HAVE_FILLED_THE_AEROSCOPE_BUT_THEY_ARE_RAMMING_INTO_EACH_OTHER_EXPLODING_AND_DYING, 2, 4000);
				var effectList = player.Plasma;
				effectList.Remove(B_PLASMA1.Id);
				effectList.Remove(C_PLASMA1.Id);
				effectList.Remove(R_PLASMA1.Id);
			}
		}
		else
		{
			startScriptTimer("END_TIMER", 1000, npc, player);
		}
		
		npc.setDisplayEffect(4);
	}
	
	
	
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<object> targets, bool isSummon)
	{
		int npcEffect = npc.getVariables().getInt("NPC_EFFECT");
		if (((skill == MACHINE.getSkill()) && (caster == npc.getVariables().ObjectValue<Player>("SUMMON_PLAYER"))) 
			&& ((npcEffect != 0) && (npc.getVariables().getInt("BLOCKED_SKILLSEE") == 0)))
		{
			var info1 = caster.Plasma.Read(B_PLASMA1.Id);
			var info2 = caster.Plasma.Read(C_PLASMA1.Id);
			var info3 = caster.Plasma.Read(R_PLASMA1.Id);
			int i1 = info1;
			int i2 = info2;
			int i3 = info3;
			caster.Plasma.Remove(B_PLASMA1.Id);
			caster.Plasma.Remove(C_PLASMA1.Id);
			caster.Plasma.Remove(R_PLASMA1.Id);
			cancelScriptTimer("FIRST_TIMER", npc, caster);
			cancelScriptTimer("SECOND_TIMER", npc, caster);
			cancelScriptTimer("THIRD_TIMER", npc, caster);
			cancelScriptTimer("FORTH_TIMER", npc, caster);
			npc.getVariables().set("BLOCKED_SKILLSEE", 1);
			SkillHolder skillToCast = null;
			switch (npcEffect)
			{
				case 1:
				{
					switch (i1)
					{
						case 0:
						{
							skillToCast = B_PLASMA1;
							break;
						}
						case 1:
						{
							skillToCast = B_PLASMA2;
							break;
						}
						case 2:
						{
							skillToCast = B_PLASMA3;
							break;
						}
					}
					break;
				}
				case 2:
				{
					switch (i2)
					{
						case 0:
						{
							skillToCast = C_PLASMA1;
							break;
						}
						case 1:
						{
							skillToCast = C_PLASMA2;
							break;
						}
						case 2:
						{
							skillToCast = C_PLASMA3;
							break;
						}
					}
					break;
				}
				case 3:
				{
					switch (i3)
					{
						case 0:
						{
							skillToCast = R_PLASMA1;
							break;
						}
						case 1:
						{
							skillToCast = R_PLASMA2;
							break;
						}
						case 2:
						{
							skillToCast = R_PLASMA3;
							break;
						}
					}
					break;
				}
			}
			
			if (skillToCast != null)
			{
				npc.setTarget(caster);
				npc.doCast(skillToCast.getSkill());
			}
		}
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (killer.isInParty())
		{
			Player partyMember = getRandomPartyMember(killer,npc);
			int i0 = 10 + (10 * killer.getParty().getMemberCount());
			if ((getRandom(1000) < i0) && (npc.calculateDistance3D(killer) < 2000) && (npc.calculateDistance3D(partyMember) < 2000))
			{
				onEvent("SPAWN_MAGUEN", npc, partyMember);
			}
		}
	}
	
	
	private void maguenPetChance(Player player)
	{
		int chance1 = getRandom(10000);
		int chance2 = getRandom(20);
		if ((chance1 == 0) && (chance2 != 0))
		{
			giveItems(player, MAGUEN_PET, 1);
		}
		else if (chance1 == 0)
		{
			giveItems(player, ELITE_MAGUEN_PET, 1);
		}
	}
	
	
	private Quest nemoAi()
	{
		return new Nemo{Scene=Scene};
	}
}
