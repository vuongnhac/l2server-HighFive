#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class ArenaManager : NpcScript
{
	
	private static readonly int[] ARENA_MANAGER =
	{
		31226, 
		31225, 
	};
	
	
	private static readonly SkillHolder[] BUFFS =
	{
		new SkillHolder(6805, 1), 
		new SkillHolder(6806, 1), 
		new SkillHolder(6807, 1), 
		new SkillHolder(6808, 1), 
		new SkillHolder(6804, 1), 
		new SkillHolder(6812, 1), 
	};
	private static readonly SkillHolder CP_RECOVERY = new SkillHolder(4380, 1); 
	private static readonly SkillHolder HP_RECOVERY = new SkillHolder(6817, 1); 
	
	private const int CP_COST = 1000;
	private const int HP_COST = 1000;
	private const int BUFF_COST = 2000;
	
	
	private ArenaManager()
	{
		addStartNpc(ARENA_MANAGER);
		addTalkId(ARENA_MANAGER);
		addGreetingId(ARENA_MANAGER);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "CPrecovery":
			{
				if (player.getAdena() >= CP_COST)
				{
					takeItems(player, Inventory.ADENA_ID, CP_COST);
					startScriptTimer("CPrecovery_delay", 2000, npc, player);
				}
				else
				{
					player.sendPacket(SystemMessageId.YOU_DO_NOT_HAVE_ENOUGH_ADENA);
				}
				break;
			}
			case "HPrecovery":
			{
				if (player.getAdena() >= HP_COST)
				{
					takeItems(player, Inventory.ADENA_ID, HP_COST);
					startScriptTimer("HPrecovery_delay", 2000, npc, player);
				}
				else
				{
					player.sendPacket(SystemMessageId.YOU_DO_NOT_HAVE_ENOUGH_ADENA);
				}
				break;
			}
			case "Buff":
			{
				if (player.getAdena() >= BUFF_COST)
				{
					takeItems(player, Inventory.ADENA_ID, BUFF_COST);
					npc.setTarget(player);
					foreach (SkillHolder skill in BUFFS)
					{
						npc.doCast(skill.getSkill());
					}
				}
				else
				{
					player.sendPacket(SystemMessageId.YOU_DO_NOT_HAVE_ENOUGH_ADENA);
				}
				break;
			}
			default:
			{
				break;
			}
		}
		
		return null;
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals("CPrecovery_delay"))
		{
			if ((player != null) && !player.isInsideZone(ZoneId.PVP))
			{
				npc.setTarget(player);
				npc.doCast(CP_RECOVERY.getSkill());
			}
		}
		else if (evt.Equals("HPrecovery_delay"))
		{
			if ((player != null) && !player.isInsideZone(ZoneId.PVP))
			{
				npc.setTarget(player);
				npc.doCast(HP_RECOVERY.getSkill());
			}
		}
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}
	
	
	
}
