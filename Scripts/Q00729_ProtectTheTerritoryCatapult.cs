#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00729_ProtectTheTerritoryCatapult : TerritoryWarSuperClass
{
	public Q00729_ProtectTheTerritoryCatapult()
	{
		Id=729;
		NPC_IDS = new int[]
		{
			36499,
			36500,
			36501,
			36502,
			36503,
			36504,
			36505,
			36506,
			36507
		};
		addAttackId(NPC_IDS);
	}
	
	
	public override int getTerritoryIdForThisNPCId(int npcId)
	{
		return npcId - 36418;
	}
}
