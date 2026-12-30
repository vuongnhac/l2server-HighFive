#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00738_DestroyKeyTargets : TerritoryWarSuperClass
{
	public Q00738_DestroyKeyTargets()
	{
		Id=738;
		CLASS_IDS = new int[]
		{
			51,
			115,
			57,
			118
		};
		RANDOM_MIN = 3;
		RANDOM_MAX = 8;
		npcString = new NpcStringId[]
		{
			NpcStringId.YOU_HAVE_DEFEATED_S2_OF_S1_WARSMITHS_AND_OVERLORDS,
			NpcStringId.YOU_DESTROYED_THE_ENEMY_S_PROFESSIONALS
		};
	}
}
