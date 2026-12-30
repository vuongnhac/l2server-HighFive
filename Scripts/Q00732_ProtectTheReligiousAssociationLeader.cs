#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00732_ProtectTheReligiousAssociationLeader : TerritoryWarSuperClass
{
	public Q00732_ProtectTheReligiousAssociationLeader()
	{
		Id=732;
		NPC_IDS = new int[]
		{
			36510,
			36516,
			36522,
			36528,
			36534,
			36540,
			36546,
			36552,
			36558
		};
		addAttackId(NPC_IDS);
	}
	
	
	public override int getTerritoryIdForThisNPCId(int npcId)
	{
		return 81 + ((npcId - 36510) / 6);
	}
}
