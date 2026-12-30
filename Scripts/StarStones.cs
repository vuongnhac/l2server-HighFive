#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class StarStones : NpcScript
{
	
	private static readonly int[] MOBS =
	{
		18684, 18685, 18686, 18687, 18688, 18689, 18690, 18691, 18692
	};
	
	
	private const int COLLECTION_RATE = 1;
	
	
	public StarStones()
	{
		addSkillSeeId(MOBS);
	}
	
	
	
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<object> targets, bool isSummon)
	{
		if (skill.getId() == 932)
		{
			int itemId = 0;
			
			switch (npc.getId())
			{
				case 18684:
				case 18685:
				case 18686:
				{
					
					itemId = 14009;
					break;
				}
				case 18687:
				case 18688:
				case 18689:
				{
					
					itemId = 14010;
					break;
				}
				case 18690:
				case 18691:
				case 18692:
				{
					
					itemId = 14011;
					break;
				}
				default:
				{
					
					return;
				}
			}
			
			if (getRandom(100) < 33)
			{
				caster.sendPacket(SystemMessageId.YOUR_COLLECTION_HAS_SUCCEEDED);
				caster.addItem(ItemProcessType.REWARD, itemId, getRandom(COLLECTION_RATE + 1, 2 * COLLECTION_RATE), null, true);
			}
			else if (((skill.getLevel() == 1) && (getRandom(100) < 15)) || ((skill.getLevel() == 2) && (getRandom(100) < 50)) || ((skill.getLevel() == 3) && (getRandom(100) < 75)))
			{
				caster.sendPacket(SystemMessageId.YOUR_COLLECTION_HAS_SUCCEEDED);
				caster.addItem(ItemProcessType.REWARD, itemId, getRandom(1, COLLECTION_RATE), null, true);
			}
			else
			{
				caster.sendPacket(SystemMessageId.THE_COLLECTION_HAS_FAILED);
			}
			
			npc.deleteMe();
		}
	}
}
