#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00737_DenyBlessings : TerritoryWarSuperClass
{
	public Q00737_DenyBlessings()
	{
		Id=737;
		CLASS_IDS = new int[]
		{
			43,
			112,
			30,
			105,
			16,
			97,
			17,
			98,
			52,
			116
		};
		RANDOM_MIN = 3;
		RANDOM_MAX = 8;
		npcString = new NpcStringId[]
		{
			NpcStringId.YOU_HAVE_DEFEATED_S2_OF_S1_HEALERS_AND_BUFFERS,
			NpcStringId.YOU_WEAKENED_THE_ENEMY_S_ATTACK
		};
	}
}
