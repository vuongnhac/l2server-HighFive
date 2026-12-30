#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00730_ProtectTheSuppliesSafe : TerritoryWarSuperClass
{
	public Q00730_ProtectTheSuppliesSafe()
	{
		Id=730;
		NPC_IDS = new int[]
		{
			36591,
			36592,
			36593,
			36594,
			36595,
			36596,
			36597,
			36598,
			36599
		};
		addAttackId(NPC_IDS);
	}
	
	
	public override int getTerritoryIdForThisNPCId(int npcId)
	{
		return npcId - 36510;
	}
}
