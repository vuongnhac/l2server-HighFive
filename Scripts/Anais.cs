#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Anais : NpcScript
{
	
	private const int ANAIS = 25701;
	private const int DIVINE_BURNER = 18915;
	private const int GRAIL_WARD = 18929;
	
	
	private static readonly SkillHolder DIVINE_NOVA = new SkillHolder(6326, 1);
	
	
	List<Npc> _divineBurners = new(4);
	private Player _nextTarget = null;
	private Npc _current = null;
	private int _pot = 0;
	
	
	private Anais()
	{
		addAttackId(ANAIS);
		addSpawnId(DIVINE_BURNER);
		addKillId(GRAIL_WARD);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "CHECK":
			{
				if (!npc.isAttackingNow())
				{
					cancelScriptTimer("CHECK", npc);return;
				}
				
				if ((_current != null) || (_pot < 4))
				{
					object target = npc.getTarget();
					_nextTarget = target as Player;
					
					if(_nextTarget==null||_pot>=_divineBurners.Count||_pot>=4)return;Npc b=_divineBurners[_pot];
					_pot += 1;
					b.setDisplayEffect(1);
					b.setWalking();
					
					Npc ward = addSpawn(GRAIL_WARD, new Location(b.getX(), b.getY(), b.getZ()), true, 0);
					ward.addDamageHate(_nextTarget, 0, 999);
					ward.setRunning();
					
					
					ward.attack(_nextTarget);
					startScriptTimer("GUARD_ATTACK", 1000, ward, _nextTarget, true);
					startScriptTimer("SUICIDE", 20000, ward);
					ward.attack(_nextTarget);
				}
				break;
			}
			case "GUARD_ATTACK":
			{
				if (_nextTarget != null)
				{
					double distance = _nextTarget.calculateDistance2D(npc);
					if (distance < 100)
					{
						npc.doCast(DIVINE_NOVA.getSkill());
					}
					else if (distance > 2000)
					{
						npc.doDie(null);
						cancelScriptTimer("GUARD_ATTACK", npc, player);
					}
				}
				break;
			}
			case "SUICIDE":
			{
				npc.doCast(DIVINE_NOVA.getSkill());
				cancelScriptTimer("GUARD_ATTACK", npc, _nextTarget);
				if (_current != null)
				{
					_current.setDisplayEffect(2);
					_current.setWalking();
					_current = null;
				}
				
				npc.doDie(null);
				break;
			}
		}
	}
	
	
	private void burnerOnAttack(int pot, Npc anais)
	{
		_divineBurners.RemoveAll(b=>b.Removed);if(pot>=_divineBurners.Count)return;Npc npc=_divineBurners[pot];
		npc.setDisplayEffect(1);
		npc.setWalking();
		if (pot < 4)
		{
			_current = npc;
			if (!hasScriptTimer("CHECK", anais))
			{
				startScriptTimer("CHECK", 3000, anais);
			}
		}
		else
		{
			cancelScriptTimer("CHECK", anais);
		}
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (_pot == 0)
		{
			burnerOnAttack(0, npc);
		}
		else if ((npc.getCurrentHp() <= (npc.getMaxHp() * 0.75)) && (_pot == 1))
		{
			burnerOnAttack(1, npc);
		}
		else if ((npc.getCurrentHp() <= (npc.getMaxHp() * 0.5)) && (_pot == 2))
		{
			burnerOnAttack(2, npc);
		}
		else if ((npc.getCurrentHp() <= (npc.getMaxHp() * 0.25)) && (_pot == 3))
		{
			burnerOnAttack(3, npc);
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		_divineBurners.Add(npc);
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		npc.doCast(DIVINE_NOVA.getSkill());
		cancelScriptTimer("GUARD_ATTACK", npc, _nextTarget);
		cancelScriptTimer("CHECK", npc);
		if (_current != null)
		{
			_current.setDisplayEffect(2);
			_current.setWalking();
			_current = null;
		}
	}
	
	
	
}
