#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class SevenSignsDungeonGuard : NpcScript
{
	private static readonly int[] NPCS =
	{
		21139, 
		21140, 
		21141, 
		21142, 
		21143, 
		21144, 
		21145, 
		21146, 
		21147, 
		21148, 
		21149, 
		21150, 
		21151, 
		21152, 
		21153, 
		21154, 
		21155, 
		21156, 
		21157, 
		21158, 
		21159, 
		21160, 
		21161, 
		21162, 
		21163, 
		21164, 
		21165, 
		21166, 
		21167, 
		21168, 
		21169, 
		21170, 
		21171, 
		21172, 
		21173, 
		21174, 
		21175, 
		21176, 
		21177, 
		21178, 
		21179, 
		21180, 
		21181, 
		21182, 
		21183, 
		21184, 
		21185, 
		21186, 
		21187, 
		21188, 
		21189, 
		21190, 
		21191, 
		21192, 
		21193, 
		21194, 
		21195, 
		21196, 
		21197, 
		21198, 
		21199, 
		21200, 
		21201, 
		21202, 
		21203, 
		21204, 
		21205, 
		21206, 
		21207, 
		21208, 
		21209, 
		21210, 
		21211, 
		21213, 
		21214, 
		21215, 
		21217, 
		21218, 
		21219, 
		21221, 
		21222, 
		21223, 
		21224, 
		21225, 
		21226, 
		21227, 
		21228, 
		21229, 
		21230, 
		21231, 
		21236, 
		21237, 
		21238, 
		21239, 
		21240, 
		21241, 
		21242, 
		21243, 
		21244, 
		21245, 
		21246, 
		21247, 
		21248, 
		21249, 
		21250, 
		21251, 
		21252, 
		21253, 
		21254, 
		21255, 
	};
	
	private SevenSignsDungeonGuard()
	{
		addAttackId(NPCS);
		addCreatureSeeId(NPCS);
		addSkillSeeId(NPCS);
	}
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		checkAccess(npc, attacker);
	}
	
	
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<object> targets, bool isSummon)
	{
		checkAccess(npc, caster);
	}
	
	
	public override void onCreatureSee(Npc npc, Player creature)
	{
		if (creature.isPlayable())
		{
			checkAccess(npc, creature);
		}
	}
	
	private void checkAccess(Npc npc, Player player)
	{
		if ((player == null) || player.isGM() || npc.isInsideZone(ZoneId.PEACE))
		{
			return;
		}
		
		
		StatSet parameters = npc.getParameters();
		int seal = parameters.getInt("SSQLoserTeleport", 0);
		if (seal == 0)
		{
			return;
		}
		
		SevenSigns sevenSigns = Scene.Signs;
		int playerCabal = sevenSigns.getPlayerCabal(player.getObjectId());
		if (sevenSigns.isSealValidationPeriod())
		{
			int sealOwner = sevenSigns.getSealOwner(seal);
			if ((sealOwner == SevenSigns.CABAL_NULL) ? (playerCabal != SevenSigns.CABAL_NULL) : (playerCabal == sealOwner))
			{
				return;
			}
		}
		else if (!sevenSigns.isCompetitionPeriod() || (playerCabal != SevenSigns.CABAL_NULL))
		{
			return;
		}
		
		if (npc.isAttackable())
		{
			npc.stopHating(player);
		}
		
		player.teleToLocation(parameters.getInt("SSQTelPosX"), parameters.getInt("SSQTelPosY"), parameters.getInt("SSQTelPosZ"));
	}
	
	
}
