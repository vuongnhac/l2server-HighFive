#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class FleeMonsters : NpcScript
{
	
	private static readonly int[] MOBS =
	{
		18150, 
		18151, 
		18152, 
		18153, 
		18154, 
		18155, 
		18156, 
		18157, 
		20002, 
		20432, 
		22228, 
		25604, 
	};
	
	
	private const int FLEE_DISTANCE = 500;
	
	
	private FleeMonsters()
	{
		addAttackId(MOBS);
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		npc.disableCoreAI(true);
		npc.setRunning();
		
		var origin=isSummon && attacker.hasSummon()?attacker.Summon.getLocation():attacker.Position;
        double radians=Math.Atan2(npc.getY()-origin.Y,npc.getX()-origin.X);
        int npcX = npc.getX();
		int posX = (int) (npcX + (FLEE_DISTANCE * Math.Cos(radians)));
		int npcY = npc.getY();
		int posY = (int) (npcY + (FLEE_DISTANCE * Math.Sin(radians)));
		int posZ = npc.getZ();
		Location destination = new Location(posX,posY,posZ);
		npc.setIntentionMoveTo(destination);
	}
	
	
	
}
