using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>What has to be true before a skill can be used, or for a passive one to count (handlers/skillconditions).</summary>
internal static class SkillConditions
{
    /// <summary>A corpse about to vanish can no longer be worked on.</summary>
    const int FRESH=2000;
    internal static readonly System.Collections.Concurrent.ConcurrentDictionary<string,int> Unknown=[];
    /// <summary>The first condition not met, null when all are. Tells the player why, as each condition does.</summary>
    internal static string? Fails(Creature who,Skill skill,Creature target)
    {
        if(skill.Conditions.Length==0||who.isGM())return null;
        foreach(var c in skill.Conditions)
        {
            if(Met(who,skill,target,c))continue;
            if(who is Player p&&!(who==target&&skill.isBad()))p.sendPacket(new SystemMessage(M.S1_CANNOT_BE_USED_DUE_TO_UNSUITABLE_TERMS).addSkillName(skill));
            return c.Name;
        }
        return null;
    }
    internal static bool Counts(Creature owner,Skill skill)=>skill.PassiveConditions.All(c=>Met(owner,skill,owner,c));
    static int Numeral(string v)=>int.TryParse(v,out int n)?n:0;
    static bool Share(EffectDef c,double percent)=>c.Text("percentType","MORE")=="LESS"?percent<=c.Int("amount"):percent>=c.Int("amount");
    static ItemTemplate? Arm(Creature who)=>(who as Player)?.P.Bag.Worn(Doll.RHAND)?.T is {} t&&t.isWeapon()?t:null;
    /// <summary>Whether a skill of the given level or a better one works on a creature. Level 0 asks for any.</summary>
    static bool Under(Creature c,EffectDef e)=>c.Effects.getBuffInfoBySkillId(e.Int("skillId")) is {} b?b.getSkill().getLevel()>=e.Int("skillLevel"):e.Int("skillLevel")<=0&&c.isAffectedBySkill(e.Int("skillId"));
    internal static bool Check(Creature who,Skill skill,Creature target,EffectDef c)=>Met(who,skill,target,c);
    static bool Met(Creature who,Skill skill,Creature target,EffectDef c)
    {
        var p=who as Player;
        bool No(M why){p?.sendPacket(why);return false;}
        Creature? Whom(string usual)=>c.Text("affectType",usual) switch{"TARGET"=>target,"SUMMON"=>p?.Beast,_=>who};
        switch(c.Name)
        {
            // Those have a place of their own: Siege.Allows, PetCalls.Allowed and Vessels.Permits.
            case "PossessHolything":case "CanSummonSiegeGolem":case "CanRefuelAirship":case "OpCanNotUseAirship":case "CanSummonPet":return true;
            // The outpost of the territory wars (844) belongs to the session, which knows the war.
            case "BuildCamp":return true;
            case "CanSummon":return p==null||!p.isMounted()&&!p.isFlyingMounted()&&p.Watching==null&&(!p.isInAirShip()||No(M.A_SERVITOR_OR_PET_CANNOT_BE_SUMMONED_WHILE_ON_AN_AIRSHIP));
            case "OpEncumbered":
                if(p==null)return false;
                double Free(double used,double all)=>100-used*100/Math.Max(1,all);
                return Free(p.P.Bag.Used(),p.getInventoryLimit())>=c.Int("slotsPercent")&&Free(p.P.Bag.Weight,p.getMaxLoad())>=c.Int("weightPercent");
            case "CanTransform":
                // Java asks the caster, so its transformation by an npc of the Seed of Annihilation never works; the one to be transformed is meant.
                p??=target as Player;
                if(p==null||p.isAlikeDead()||p.isCursedWeaponEquipped())return false;
                if(p.Sitting)return No(M.YOU_CANNOT_TRANSFORM_WHILE_SITTING);
                if(p.isTransformed()||p.isInStance())return No(M.YOU_ALREADY_POLYMORPHED_AND_CANNOT_POLYMORPH_AGAIN);
                if(p.isInsideZone(ZoneId.WATER))return No(M.YOU_CANNOT_POLYMORPH_INTO_THE_DESIRED_FORM_IN_WATER);
                if(p.isMounted()||p.isFlyingMounted())return No(M.YOU_CANNOT_POLYMORPH_WHILE_RIDING_A_PET);
                if(p.isRegisteredOnEvent()){p.sendMessage("You cannot transform while registered on an event.");return false;}
                return true;
            case "CanUntransform":
                if(p==null||p.isAlikeDead()||p.isCursedWeaponEquipped())return false;
                return !p.isFlyingMounted()||p.isInsideZone(ZoneId.LANDING)||No(M.YOU_ARE_TOO_HIGH_TO_PERFORM_THIS_ACTION_PLEASE_LOWER_YOUR_ALTITUDE_AND_TRY_AGAIN);
            case "EquipWeapon":return p!=null&&c.List("weaponType").Contains(p.getActiveWeaponInstance()?.getItemType()??"FIST");
            case "Op2hWeapon":return Arm(who) is {} both&&both.getBodyPart()==Part.LR_HAND&&(c.List("weaponType") is {Length:0} or null||c.List("weaponType").Contains(both.GearType));
            case "EquipShield":return p?.P.Bag.Worn(Doll.LHAND)?.T?.GearType=="SHIELD";
            case "EquipArmor":
                if(p?.P.Bag.Worn(Doll.CHEST)?.T is not {} chest||!c.List("armorType").Contains(chest.GearType))return false;
                return chest.getBodyPart()==Part.FULL_ARMOR||p.P.Bag.Worn(Doll.LEGS)?.T is {} legs&&c.List("armorType").Contains(legs.GearType);
            case "CheckLevel":return Whom("CASTER") is {} aged&&aged.getLevel()>=c.Int("minLevel",1)&&aged.getLevel()<=c.Int("maxLevel",int.MaxValue);
            case "CheckSex":return p!=null&&p.isFemale()==c.Is("isFemale");
            case "OpNeedAgathion":return p is {Agathion:>0};
            case "OpCheckClassList":return Whom("CASTER") is Player trained&&c.List("classIds").Contains(trained.getPlayerClass().ToString())==c.Is("isWithin",true);
            case "OpCheckFlag":return p!=null&&FortFlags.MayShow(p,skill,target);
            case "OpNotCursed":return p?.isCursedWeaponEquipped()==false;
            case "OpNotAffectedBySkill":return !Under(who,c);
            case "OpAffectedBySkill":return Under(who,c);
            case "TargetAffectedBySkill":return Under(target,c);
            case "TargetNotAffectedBySkill":return !Under(target,c);
            case "OpInZoneList":return c.List("zoneIds").Any(z=>ZoneManager.getInstance().getZoneById(Numeral(z))?.isInsideZone(who)==true)==c.Is("isWithin",true);
            case "OpCanEscape":return !who.isInsideZone(ZoneId.NO_ESCAPE)&&p?.isInDuel()!=true&&p?.isOnEvent()!=true;
            case "OpTargetNpc":return (p?.Aim()??target) is Npc or Door&&c.List("npcIds").Contains((p?.Aim()??target).getId().ToString());
            case "OpExistNpc":
                var kinds=c.List("npcIds");
                return World.getVisibleObjectsInRange<Npc>(who,c.Int("range")).Any(n=>kinds.Contains(n.getId().ToString()))==c.Is("isAround");
            case "OpFlyMounted":return p==null||p.isFlyingMounted()==c.Is("flyMounted",true);
            case "OpResurrection":
                if(target==who)return true;
                if(target is not(Player or Pet))return false;
                if(!target.isDead()){p?.sendPacket(new SystemMessage(M.S1_CANNOT_BE_USED_DUE_TO_UNSUITABLE_TERMS).addSkillName(skill));return false;}
                if(target.Effects.Has(EffectFlag.BLOCK_RESURRECTION))return No(M.REJECT_RESURRECTION);
                return target.asPlayer()?.Offered!=target is Pet||No(M.RESURRECTION_HAS_ALREADY_BEEN_PROPOSED);
            case "OpCheckCastRange":return who.calculateDistance3D(target)>=c.Int("distance");
            case "TargetMyParty":
                if(p==null)return true;
                if(target==who)return c.Is("includeMe");
                return target.isPlayable()&&p.Q.Group is {} group&&target.asPlayer()?.Q.Group==group;
            case "TargetRace":return target is Npc beast?beast.T.Race==c.Text("race"):target is Player someone&&someone.getRace().ToString()==c.Text("race");
            case "RemainHpPer":return Whom("CASTER") is {} hurt&&Share(c,hurt.getCurrentHpPercent());
            case "RemainMpPer":return Whom("CASTER") is {} drained&&Share(c,drained.getCurrentMp()*100/Math.Max(1,drained.getMaxMp()));
            case "RemainCpPer":return Whom("CASTER") is Player shaken&&Share(c,shaken.getCurrentCp()*100/Math.Max(1,shaken.getMaxCp()));
            case "SoulSaved":return p!=null&&p.Souls>=c.Int("amount");
            case "EnergySaved":return p!=null&&p.Charges>=c.Int("amount");
            case "OpEnergyMax":return p!=null&&(p.Charges<c.Int("amount")||No(M.YOUR_FORCE_HAS_REACHED_MAXIMUM_CAPACITY));
            case "OpSkill":return p!=null&&(p.getSkillLevel(c.Int("skillId"))==c.Int("skillLevel"))==c.Is("hasLearned");
            case "OpStrider":return p?.getMountType()==MountType.STRIDER;
            case "OpWyvern":return p?.getMountType()==MountType.WYVERN;
            case "OpSiegeHammer":return p?.isInsideZone(ZoneId.SIEGE)==true;
            case "OpAlignment":return Whom("CASTER") is Player judged&&judged.getKarma()<=0==(c.Text("alignment","LAWFUL")=="LAWFUL");
            case "OpInstantzone":return who.getWorldInstance()?.getTemplateId()==c.Int("instanceId");
            case "OpCheckAbnormal":
                return Whom("TARGET") is {} sick&&sick.Effects.Active.Any(b=>b.getSkill().getAbnormalType().ToString()==c.Text("type")&&b.getSkill().getAbnormalLevel()>=c.Int("level"))==c.Is("hasAbnormal");
            case "OpChangeWeapon":return p!=null&&Arm(who)?.Field("change_weaponId") is >0&&!p.Desk.Enchanting;
            case "OpCallPc":
                if(p==null)return false;
                if(target!=who&&target is Player fallen&&fallen.isDead()){p.sendPacket(new SystemMessage(M.C1_IS_DEAD_AT_THE_MOMENT_AND_CANNOT_BE_SUMMONED).addPcName(fallen));return false;}
                if(p.isInOlympiadMode())return No(M.YOU_CANNOT_SUMMON_PLAYERS_WHO_ARE_CURRENTLY_PARTICIPATING_IN_THE_GRAND_OLYMPIAD);
                if(p.Watching!=null)return false;
                return !p.isOnEvent()&&!p.isInsideZone(ZoneId.NO_SUMMON_FRIEND)&&!p.isInsideZone(ZoneId.JAIL)&&!p.isFlyingMounted()||No(M.YOU_MAY_NOT_SUMMON_FROM_YOUR_CURRENT_LOCATION);
            case "OpSweeper":return p!=null&&Sweepable(p,skill,target);
            // A condition nobody wrote down here must not let a skill through unnoticed.
            default:Unknown.TryAdd(c.Name,0);SkillLog.Note(who.ObjectId,"UNKNOWN condition "+c.Name);return false;
        }
    }
    /// <summary>Whether the last of the corpses in reach may be searched; every other one says why it may not.</summary>
    static bool Sweepable(Player p,Skill skill,Creature target)
    {
        bool can=false;
        foreach(var n in SkillCaster.Targets(p,target,skill).OfType<Npc>().Where(n=>n.isDead()))
        {
            if(n.Spoiler==0){p.sendPacket(M.SWEEPER_FAILED_TARGET_NOT_SPOILED);continue;}
            can=Rewards.Spoiled(p,n,true);
            if(can&&n.CorpseLeft<FRESH){p.sendPacket(M.THE_CORPSE_IS_TOO_OLD_THE_SKILL_CANNOT_BE_USED);can=false;}
            if(can&&n.Sweep is {} loot&&!Rewards.Room(p,loot,true))can=false;
        }
        return can;
    }
}
