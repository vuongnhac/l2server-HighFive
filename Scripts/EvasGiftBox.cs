#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class EvasGiftBox : NpcScript
{
	
	private const int BOX = 32342; 
	
	
	private const int BUFF = 1073; 
	
	
	private static readonly ItemHolder CORAL = new ItemHolder(9692, 1); 
	private static readonly ItemHolder CRYSTAL = new ItemHolder(9693, 1); 
	
	
	private EvasGiftBox()
	{
		addKillId(BOX);
		addSpawnId(BOX);
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (killer.isAffectedBySkill(BUFF))
		{
			if (getRandomBoolean())
			{
				npc.dropItem(killer, CRYSTAL);
			}
			
			if (getRandom(100) < 33)
			{
				npc.dropItem(killer, CORAL);
			}
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		npc.setRandomWalking(false);
		npc.setOnKillDelay(0);
	}
	
	
	
}
