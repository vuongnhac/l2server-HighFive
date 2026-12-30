#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class ValleyMoraleBoost : NpcScript
{
	
	private const int MESMER_DRAKE = 22820;
	private const int DRAKOS_WARRIOR = 22822;
	private const int DRAKOS_ASSASSIN = 22823;
	private const int DRAKOS_GUARDIAN = 22824;
	private const int GIANT_SCORPION_BONES = 22825;
	private const int SCORPION_BONES = 22826;
	private const int BATWING_DRAKE = 22827;
	private const int PARASITIC_LEECH = 22828;
	private const int EMERALD_DRAKE = 22829;
	private const int GEM_DRAGON = 22830;
	private const int DRAGON_TRACKER_OF_THE_VALLEY = 22831;
	private const int DRAGON_SCOUT_OF_THE_VALLEY = 22832;
	private const int SAND_DRAKE_TRACKER = 22833;
	private const int DUST_DRAGON_TRACKER = 22834;
	private const int MAGMA_DRAKE_MOTHER = 22835;
	private const int MAGMA_DRAKE_HATCHLING = 22836;
	private const int GEM_DRAGON_HATCHLING = 22837;
	private const int HOWL = 22859;
	private const int HUNGRY_PARASITIC_LEECH = 22860;
	private const int HARD_SCORPION_BONES = 22861;
	private const int DRAKOS_HUNTER = 22862;
	private static readonly int[] SPOIL_REACT_MONSTER =
	{
		MESMER_DRAKE,
		DRAKOS_WARRIOR,
		DRAKOS_ASSASSIN,
		DRAKOS_GUARDIAN,
		GIANT_SCORPION_BONES,
		SCORPION_BONES,
		BATWING_DRAKE,
		PARASITIC_LEECH,
		EMERALD_DRAKE,
		GEM_DRAGON,
		DRAGON_TRACKER_OF_THE_VALLEY,
		DRAGON_SCOUT_OF_THE_VALLEY,
		SAND_DRAKE_TRACKER,
		DUST_DRAGON_TRACKER,
		MAGMA_DRAKE_MOTHER,
		MAGMA_DRAKE_HATCHLING,
		GEM_DRAGON_HATCHLING,
		HOWL,
		HUNGRY_PARASITIC_LEECH,
		HARD_SCORPION_BONES,
		DRAKOS_HUNTER,
	};
	
	
	private const int GREATER_HERB_OF_MANA = 8604;
	private const int SUPERIOR_HERB_OF_MANA = 8605;
	
	
	private static readonly SkillHolder MORALE_BOOST1 = new SkillHolder(6885, 1);
	private static readonly SkillHolder MORALE_BOOST2 = new SkillHolder(6885, 2);
	private static readonly SkillHolder MORALE_BOOST3 = new SkillHolder(6885, 3);
	
	
	private const int MIN_DISTANCE = 1500;
	private const int MIN_MEMBERS = 3;
	private const int MIN_LEVEL = 80;
	private const int CLASS_LEVEL = 3;
	private static readonly Dictionary<PlayerClass,double> CLASS_POINTS = new();
	static ValleyMoraleBoost()
 {
		CLASS_POINTS.Add(PlayerClass.ADVENTURER, 0.2);
		CLASS_POINTS.Add(PlayerClass.ARCANA_LORD, 1.5);
		CLASS_POINTS.Add(PlayerClass.ARCHMAGE, 0.3);
		CLASS_POINTS.Add(PlayerClass.CARDINAL, -0.6);
		CLASS_POINTS.Add(PlayerClass.DOMINATOR, 0.2);
		CLASS_POINTS.Add(PlayerClass.DOOMBRINGER, 0.2);
		CLASS_POINTS.Add(PlayerClass.DOOMCRYER, 0.1);
		CLASS_POINTS.Add(PlayerClass.DREADNOUGHT, 0.7);
		CLASS_POINTS.Add(PlayerClass.DUELIST, 0.2);
		CLASS_POINTS.Add(PlayerClass.ELEMENTAL_MASTER, 1.4);
		CLASS_POINTS.Add(PlayerClass.EVA_SAINT, -0.6);
		CLASS_POINTS.Add(PlayerClass.EVA_TEMPLAR, 0.8);
		CLASS_POINTS.Add(PlayerClass.FEMALE_SOUL_HOUND, 0.4);
		CLASS_POINTS.Add(PlayerClass.FORTUNE_SEEKER, 0.9);
		CLASS_POINTS.Add(PlayerClass.GHOST_HUNTER, 0.2);
		CLASS_POINTS.Add(PlayerClass.GHOST_SENTINEL, 0.2);
		CLASS_POINTS.Add(PlayerClass.GRAND_KHAVATARI, 0.2);
		CLASS_POINTS.Add(PlayerClass.HELL_KNIGHT, 0.6);
		CLASS_POINTS.Add(PlayerClass.HIEROPHANT, 0.0);
		CLASS_POINTS.Add(PlayerClass.JUDICATOR, 0.1);
		CLASS_POINTS.Add(PlayerClass.MOONLIGHT_SENTINEL, 0.2);
		CLASS_POINTS.Add(PlayerClass.MAESTRO, 0.7);
		CLASS_POINTS.Add(PlayerClass.MALE_SOUL_HOUND, 0.4);
		CLASS_POINTS.Add(PlayerClass.MYSTIC_MUSE, 0.3);
		CLASS_POINTS.Add(PlayerClass.PHOENIX_KNIGHT, 0.6);
		CLASS_POINTS.Add(PlayerClass.SAGITTARIUS, 0.2);
		CLASS_POINTS.Add(PlayerClass.SHILLIEN_SAINT, -0.6);
		CLASS_POINTS.Add(PlayerClass.SHILLIEN_TEMPLAR, 0.8);
		CLASS_POINTS.Add(PlayerClass.SOULTAKER, 0.3);
		CLASS_POINTS.Add(PlayerClass.SPECTRAL_DANCER, 0.4);
		CLASS_POINTS.Add(PlayerClass.SPECTRAL_MASTER, 1.4);
		CLASS_POINTS.Add(PlayerClass.STORM_SCREAMER, 0.3);
		CLASS_POINTS.Add(PlayerClass.SWORD_MUSE, 0.4);
		CLASS_POINTS.Add(PlayerClass.TITAN, 0.3);
		CLASS_POINTS.Add(PlayerClass.TRICKSTER, 0.5);
		CLASS_POINTS.Add(PlayerClass.WIND_RIDER, 0.2);
	}
	
	
	private ValleyMoraleBoost()
	{
		addKillId(SPOIL_REACT_MONSTER);
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (npc.isSpoiled())
		{
			npc.dropItem(killer, getRandom(GREATER_HERB_OF_MANA, SUPERIOR_HERB_OF_MANA), 1);
			manageMoraleBoost(killer, npc);
		}
	}
	
	
	private void manageMoraleBoost(Player player, Npc npc)
	{
		Party party = player.getParty();
		if ((party == null) || (party.getMemberCount() < MIN_MEMBERS))
		{
			return;
		}
		
		double points = 0;
		int moraleBoostLv = 0;
		foreach (Player member in party.getMembers())
		{
			if ((member.getLevel() >= MIN_LEVEL) && (member.classTier() >= CLASS_LEVEL) && (npc.calculateDistance3D(member) < MIN_DISTANCE))
			{
				double classPoints = CLASS_POINTS.GetValueOrDefault(member.getPlayerClass());
				if (classPoints != 0)
				{
					points += classPoints;
				}
			}
		}
		
		if (points >= 3)
		{
			moraleBoostLv = 3;
		}
		else if (points >= 2)
		{
			moraleBoostLv = 2;
		}
		else if (points >= 1)
		{
			moraleBoostLv = 1;
		}
		
		foreach (Player member in party.getMembers())
		{
			if (npc.calculateDistance3D(member) < MIN_DISTANCE)
			{
				switch (moraleBoostLv)
				{
					case 1:
					{
						MORALE_BOOST1.getSkill().applyEffects(member, member);
						break;
					}
					case 2:
					{
						MORALE_BOOST2.getSkill().applyEffects(member, member);
						break;
					}
					case 3:
					{
						MORALE_BOOST3.getSkill().applyEffects(member, member);
						break;
					}
				}
			}
		}
	}
	
	
	
}
