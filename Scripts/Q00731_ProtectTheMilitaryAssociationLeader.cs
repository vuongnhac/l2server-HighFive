#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00731_ProtectTheMilitaryAssociationLeader : TerritoryWarSuperClass
{
	public Q00731_ProtectTheMilitaryAssociationLeader()
	{
		Id=731;
		NPC_IDS = new int[]
		{
			36508,
			36514,
			36520,
			36526,
			36532,
			36538,
			36544,
			36550,
			36556
		};
		addAttackId(NPC_IDS);
	}
	
	
	public override int getTerritoryIdForThisNPCId(int npcId)
	{
		return 81 + ((npcId - 36508) / 6);
	}
}
