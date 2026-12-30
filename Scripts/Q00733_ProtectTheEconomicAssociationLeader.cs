#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00733_ProtectTheEconomicAssociationLeader : TerritoryWarSuperClass
{
	public Q00733_ProtectTheEconomicAssociationLeader()
	{
		Id=733;
		NPC_IDS = new int[]
		{
			36513,
			36519,
			36525,
			36531,
			36537,
			36543,
			36549,
			36555,
			36561
		};
		addAttackId(NPC_IDS);
	}
	
	
	public override int getTerritoryIdForThisNPCId(int npcId)
	{
		return 81 + ((npcId - 36513) / 6);
	}
}
