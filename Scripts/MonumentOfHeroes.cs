#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class MonumentOfHeroes : NpcScript
{
	
	private static readonly int[] MONUMENTS =
	{
		31690,
		31769,
		31770,
		31771,
		31772
	};
	
	
	private const int WINGS_OF_DESTINY_CIRCLET = 6842;
	private static readonly int[] WEAPONS =
	{
		6611, 
		6612, 
		6613, 
		6614, 
		6615, 
		6616, 
		6617, 
		6618, 
		6619, 
		6620, 
		6621, 
		9388, 
		9389, 
		9390, 
	};
	
	
	private MonumentOfHeroes()
	{
		if (OlympiadMatch.Enabled)
		{
			addStartNpc(MONUMENTS);
			addTalkId(MONUMENTS);
		}
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "HeroWeapon":
			{
				if (player.isHero())
				{
					return hasAtLeastOneQuestItem(player, WEAPONS) ? "already_have_weapon.htm" : "weapon_list.htm";
				}
				
				return "no_hero_weapon.htm";
			}
			case "HeroCirclet":
			{
				if (player.isHero())
				{
					if (!hasQuestItems(player, WINGS_OF_DESTINY_CIRCLET))
					{
						giveItems(player, WINGS_OF_DESTINY_CIRCLET, 1);
					}
					else
					{
						return "already_have_circlet.htm";
					}
				}
				else
				{
					return "no_hero_circlet.htm";
				}
				break;
			}
			default:
			{
				if(!int.TryParse(evt,out int weaponId))return null;
				if (player.isHero() && WEAPONS.Contains(weaponId) && !hasAtLeastOneQuestItem(player, WEAPONS))
				{
					giveItems(player, weaponId, 1);
				}
				break;
			}
		}
		
		return null;
	}
	
	
	
}
