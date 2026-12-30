#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class PaganKeys : NpcScript
{
	
	private const int ANTEROOM_KEY = 8273;
	private const int CHAPEL_KEY = 8274;
	private const int KEY_OF_DARKNESS = 8275;
	
	
	private const int ZOMBIE_WORKER = 22140;
	private const int TRIOLS_LAYPERSON = 22142;
	private const int TRIOLS_PRIEST = 22168;
	
	
	private const int ANTEROOM_KEY_CHANCE = 10;
	private const int CHAPEL_KEY_CHANCE = 10;
	private const int KEY_OF_DARKNESS_CHANCE = 10;
	
	
	private PaganKeys()
	{
		addKillId(ZOMBIE_WORKER, TRIOLS_LAYPERSON, TRIOLS_PRIEST);
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		switch (npc.getId())
		{
			case ZOMBIE_WORKER:
			{
				if (getRandom(100) < ANTEROOM_KEY_CHANCE)
				{
					if (true)
					{
						giveItems(killer, ANTEROOM_KEY, 1);
					}
					else
					{
						npc.dropItem(killer, ANTEROOM_KEY, 1);
					}
				}
				break;
			}
			case TRIOLS_LAYPERSON:
			{
				if (getRandom(100) < CHAPEL_KEY_CHANCE)
				{
					if (true)
					{
						giveItems(killer, CHAPEL_KEY, 1);
					}
					else
					{
						npc.dropItem(killer, CHAPEL_KEY, 1);
					}
				}
				break;
			}
			case TRIOLS_PRIEST:
			{
				if (getRandom(100) < KEY_OF_DARKNESS_CHANCE)
				{
					if (true)
					{
						giveItems(killer, KEY_OF_DARKNESS, 1);
					}
					else
					{
						npc.dropItem(killer, KEY_OF_DARKNESS, 1);
					}
				}
				break;
			}
		}
	}
	
	
	
}
