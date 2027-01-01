using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>Calling companions, sending them away and bringing them back after a break.</summary>
internal static class PetCalls
{
    const int CALL=2046;
    static bool No(Player p,M id){p.sendPacket(id);return false;}
    /// <summary>A collar was used.</summary>
    internal static bool Use(Player p,ItemStack collar)
    {
        if(p.isOnEvent()||p.isCastingNow()||PetBook.By(collar.Id) is not {} kind||!Zone.Types.ContainsKey(kind.Npc))return false;
        if(p.Sitting)return No(p,M.YOU_CANNOT_MOVE_WHILE_SITTING);
        if(p.hasSummon()||p.isMounted())return No(p,M.YOU_ALREADY_HAVE_A_PET);
        if(p.isAttackingNow()||p.isInCombat())return No(p,M.YOU_CANNOT_SUMMON_DURING_COMBAT);
        if(p.Stall!=null||Barter.Of(p)!=null)return No(p,M.YOU_CANNOT_SUMMON_DURING_A_TRADE_OR_WHILE_USING_A_PRIVATE_STORE);
        if(p.isFlyingMounted())return false;
        if(collar.T!.Skills.FirstOrDefault()?.getSkill() is not {} skill||!SkillCaster.Cast(p,skill))return false;
        p.Desk.Collar=collar.Oid;p.sendPacket(M.SUMMONING_YOUR_PET);
        return true;
    }
    /// <summary>The call has been cast: the animal answers if its collar is still there.</summary>
    internal static void Answer(Player p)
    {
        int oid=p.Desk.Collar;p.Desk.Collar=0;
        if(p.isDead()||p.hasSummon()||p.isMounted())return;
        if(p.P.Bag.Find(oid) is {} collar)Bring(p,collar);
    }
    internal static Pet? Bring(Player p,ItemStack collar)
    {
        if(PetBook.By(collar.Id) is not {} kind||!Zone.Types.ContainsKey(kind.Npc))return null;
        var pet=Pet.Make(p,collar,kind);pet.Come();return pet;
    }
    internal static Servitor? Bring(Player p,Skill skill,EffectDef e)
    {
        if(p.hasSummon()||p.isDead()||!Zone.Types.TryGetValue(e.Int("npcId"),out var species))return null;
        var s=new Servitor(p,species,skill,e);s.Enter(p.X+50,p.Y+100,p.Z);return s;
    }
    /// <summary>Puts away what the character had with it when it leaves the world.</summary>
    internal static void Part(Player p)
    {
        PetRides.StoreFood(p);
        if(p.Beast is Pet pet)
        {
            if(pet.isDead()&&pet.Record.Hp<=0)pet.Record.XpBeforeDeath=pet.Record.Xp;
            pet.Unsummon(true);
        }
        else if(p.Beast is Servitor s)
        {
            if(!s.isDead()&&!s.SiegeWeapon&&PlayerConfig.RESTORE_SERVITOR_ON_RECONNECT)p.P.Servant=s.Written();
            s.Unsummon(true);
        }
    }
    internal static void Return(Player p)
    {
        if(p.isDead()||p.hasSummon()||p.isMounted())return;
        if(p.P.Servant is {} note)
        {
            p.P.Servant=null;
            if(SkillData.getInstance().getSkill(note.Skill,note.Rank) is {} skill&&skill.Effects.FirstOrDefault(e=>e.Name=="Summon") is {} e&&Bring(p,skill,e) is {} s)s.Resume(note);
        }
        else if(p.P.CalledPet!=0)
        {
            if(PlayerConfig.RESTORE_PET_ON_RECONNECT&&p.P.Bag.Find(p.P.CalledPet) is {} collar)Bring(p,collar);else p.P.CalledPet=0;
        }
    }
    /// <summary>What a summoning skill demands before it is cast (conditions CanSummon, CanSummonPet, CanSummonSiegeGolem).</summary>
    internal static bool Allowed(Player p,Skill skill)
    {
        if(!skill.Has("Summon"))return true;
        if(p.isMounted()||p.isFlyingMounted())return false;
        if(p.isInAirShip())return No(p,M.A_SERVITOR_OR_PET_CANNOT_BE_SUMMONED_WHILE_ON_AN_AIRSHIP);
        if(p.hasSummon())return No(p,M.YOU_MAY_NOT_USE_MULTIPLE_PETS_OR_SERVITORS_AT_THE_SAME_TIME);
        if(!skill.Conditions.Any(c=>c.Name=="CanSummonSiegeGolem"))return true;
        if(p.getClan() is not {} clan)return No(p,M.INVALID_TARGET);
        bool castle=CastleManager.getInstance().getCastles().Any(c=>c.getSiege().isInProgress()&&c.getSiege().checkIsAttacker(clan)),fort=FortManager.getInstance().getForts().Any(f=>f.getSiege().isInProgress()&&f.getSiege().checkIsAttacker(clan));
        if(!castle&&!fort||!p.isInsideZone(ZoneId.SIEGE))return No(p,M.INVALID_TARGET);
        if(SignsKeeper.Forbids(p))return No(p,M.DUE_TO_THE_AFFECTS_OF_THE_SEAL_OF_STRIFE_IT_IS_NOT_POSSIBLE_TO_SUMMON_AT_THIS_TIME);
        return !p.isInsideZone(ZoneId.CASTLE)||No(p,M.YOU_MAY_NOT_SUMMON_FROM_YOUR_CURRENT_LOCATION);
    }
    /// <summary>What an effect does to a companion or because of one. False when the effect is not about them.</summary>
    internal static bool Effect(Skill skill,EffectDef e,Creature from,Creature to)
    {
        switch(e.Name)
        {
            case "Summon":if(from is Player caller)Bring(caller,skill,e);return true;
            case "SummonPet":if(from is Player keeper)Answer(keeper);return true;
            case "Unsummon":
                if(to is Servitor s&&Rnd.get(100)<e.Int("chance",100)&&(skill.getMagicLevel()<=0||s.getLevel()-9<=skill.getMagicLevel()))
                {
                    s.Owner.sendPacket(M.YOUR_SERVITOR_HAS_VANISHED_YOU_LL_NEED_TO_SUMMON_A_NEW_ONE);s.Unsummon();
                }
                return true;
            case "UnsummonServitors":if(to.asPlayer()?.Beast is Servitor own)own.Unsummon();return true;
            default:return false;
        }
    }
}

/// <summary>REQUEST_ACTION_USE for companions: the pet window and the skills on it.</summary>
internal static class PetOrders
{
    const int STANCE=6054,CANNON=4230;
    static bool No(Player p,M id){p.sendPacket(id);return false;}
    /// <summary>Skills by action number: an id or the name of a template parameter, whose they are and at what they aim.</summary>
    enum Aim {TARGET,PLAYER,WALL}
    readonly record struct Order(int Id,string Name,bool Pet,Aim At=Aim.TARGET);
    static readonly Dictionary<int,Order> orders=Table();
    static Dictionary<int,Order> Table()
    {
        var t=new Dictionary<int,Order>();
        void Id(int action,int skill,bool pet=false,Aim at=Aim.TARGET)=>t[action]=new(skill,"",pet,at);
        void Name(int action,string name,bool pet=false,Aim at=Aim.TARGET)=>t[action]=new(0,name,pet,at);
        Name(36,"RangeDebuff");Name(39,"RangeDD");Id(41,CANNON,false,Aim.WALL);Name(42,"HealMagic");
        foreach(int a in new[]{43,44,46,47,48})Name(a,"DDMagic");
        Name(45,"HealMagic",false,Aim.PLAYER);Id(1000,4079,false,Aim.WALL);Name(1003,"PhysicalSpecial",true);Name(1004,"Buff",true,Aim.PLAYER);Name(1005,"DDMagic",true);Name(1006,"Heal",true,Aim.PLAYER);
        foreach(int a in new[]{1007,1010})Name(a,"Buff1",false,Aim.PLAYER);
        foreach(int a in new[]{1008,1011})Name(a,"Buff2",false,Aim.PLAYER);
        foreach(int a in new[]{1009,1012})Name(a,"DDMagic");
        Name(1013,"DeBuff1");Name(1014,"DeBuff2");Name(1015,"Heal");
        foreach(int a in new[]{1016,1031,1034,1036})Name(a,"PhysicalSpecial1");
        foreach(int a in new[]{1017,1032,1035,1037})Name(a,"PhysicalSpecial2");
        foreach(int a in new[]{1033,1038})Name(a,"PhysicalSpecial3");
        Id(1039,5110);Id(1040,5111);Name(1041,"Skill01");Name(1042,"Skill03");Name(1043,"Skill02");Name(1044,"Skill04",true);Id(1045,5584);Id(1046,5585,true);
        for(int a=1047;a<=1050;a++)Id(a,5580+a-1047);
        foreach(int a in new[]{1051,1054,1058})Name(a,"buff3",false,Aim.PLAYER);
        foreach(int a in new[]{1052,1055,1059})Name(a,"buff4",false,Aim.PLAYER);
        foreach(int a in new[]{1053,1056,1060})Name(a,"buff5",false,Aim.PLAYER);
        Name(1057,"buff6",false,Aim.PLAYER);
        for(int a=1061;a<=1064;a++)Id(a,5745+a-1061,true);
        Id(1065,5753,true);for(int a=1066;a<=1069;a++)Id(a,5749+a-1066,true);
        Id(1070,5771,true);Name(1071,"DDMagic",true);
        for(int a=1072;a<=1079;a++)Id(a,6046+a-1072,true);
        for(int a=1080;a<=1083;a++)Id(a,6041+a-1080,true);
        Id(1084,STANCE,true);for(int a=1086;a<=1088;a++)Id(a,6094+a-1086);
        Id(1089,6199,true);for(int a=1090;a<=1092;a++)Id(a,6205+a-1090);
        Id(1093,6618);Id(1094,6681);Id(1095,6619);Id(1096,6682);Id(1097,6683);Id(1098,6684,true);
        Id(5000,23155,true);Id(5001,23167,true);Id(5002,23168,true);for(int a=5003;a<=5005;a++)Id(a,5749+a-5003,true);
        Id(5006,5771,true);for(int a=5007;a<=5014;a++)Id(a,6046+a-5007,true);
        Id(5015,STANCE,true);return t;
    }
    /// <returns>Null when the number is not about companions.</returns>
    internal static bool? Do(Player p,int action,bool force)
    {
        switch(action)
        {
            case 15 or 21:if(Ready(p,action==15,false) is not {} heel)return false;heel.AI.ToggleFollow();return true;
            case 16 or 22:
                if(Ready(p,action==16,true) is not {} hunter)return false;
                if(p.Aim() is not {} prey||!hunter.CanAttack(prey,force))return false;
                hunter.AI.setIntentionAttack(prey);return true;
            case 17 or 23:
                if(Ready(p,action==17,false) is not {} idle)return false;
                if(!idle.isMovementDisabled()){idle.abortAttack();idle.setTarget(null);idle.Halt();idle.AI.setIntentionActive();}
                return true;
            case 19:return Return(p);
            case 32:return Ready(p,false,true) is Servitor siege&&siege.SwitchSiege();
            case 38:return PetRides.Toggle(p);
            case 52:
                if(Ready(p,false,false) is not Servitor s)return false;
                if(s.isAttackingNow()||s.isInCombat()||s.isMovementDisabled())return No(p,M.A_SERVITOR_WHOM_IS_ENGAGED_IN_BATTLE_CANNOT_BE_DE_ACTIVATED);
                s.Unsummon();return true;
            case 53 or 54:
                if(Ready(p,action==54,false) is not {} walker||p.Aim() is not {} goal||goal==walker||walker.isMovementDisabled())return false;
                walker.AI.setIntentionMoveTo(goal.getLocation());return true;
            case 1001:
                if(Ready(p,true,true) is not Pet{} sinner||sinner.getId()!=Penitent.Pet)return false;
                sinner.broadcastSay(ChatType.NPC_GENERAL,NpcStringId.USING_A_SPECIAL_SKILL_HERE_COULD_TRIGGER_A_BLOODBATH);return true;
        }
        return orders.TryGetValue(action,out var order)?Skill(p,order,force):null;
    }
    /// <summary>The companion, if it is of the right kind and willing.</summary>
    static Summon? Ready(Player p,bool pet,bool skilled)
    {
        var s=p.Beast;
        if(s==null||pet&&!s.isPet()&&!s.isServitor()||!pet&&!s.isServitor()){p.sendPacket(pet?M.YOU_DO_NOT_HAVE_A_PET:M.YOU_DO_NOT_HAVE_A_SERVITOR);return null;}
        if(s.isDead())return skilled?null:s;
        return s.Obeys()?s:null;
    }
    static bool Skill(Player p,Order order,bool force)
    {
        if(Ready(p,order.Pet,true) is not {} s||s.isDead())return false;
        Skill? skill;
        if(order.Id!=0)skill=s switch{Pet a=>a.Known(order.Id),Servitor b=>b.Known(order.Id),_=>null};
        else skill=s.Params.contains(order.Name)?s.Params.getObject<SkillHolder>(order.Name)?.getSkill():null;
        if(skill==null)return false;
        bool stance=skill.getId()==STANCE;
        if(!stance&&s is BabyPet{Support:false})return No(p,M.A_PET_ON_AUXILIARY_MODE_CANNOT_USE_SKILLS);
        Creature? on=order.At==Aim.PLAYER?p:p.Aim();
        if(order.At==Aim.WALL)
        {
            if(on is not Door&&(on==null||!Siege.IsCamp(on)))return No(p,M.INVALID_TARGET);
            if(order.Id==CANNON&&s is Servitor weapon&&!weapon.CanFire())return false;
        }
        s.setTarget(on);bool done=s.UseMagic(skill,force);
        if(stance&&s is BabyPet baby)baby.Support=!baby.Support;
        return done||stance;
    }
    static bool Return(Player p)
    {
        if(Ready(p,true,false) is not {} s)return false;
        if(s.isDead())return No(p,M.DEAD_PETS_CANNOT_BE_RETURNED_TO_THEIR_SUMMONING_ITEM);
        if(s.isControlBlocked()||s.isRooted())return No(p,M.YOUR_PET_SERVITOR_IS_CURRENTLY_IN_A_STATE_OF_DISTRESS);
        if(s.isAttackingNow()||s.isInCombat())return No(p,M.A_PET_CANNOT_BE_UNSUMMONED_DURING_BATTLE);
        if(s is not Pet pet)return No(p,M.THE_HUNTING_HELPER_PET_CANNOT_BE_RETURNED_BECAUSE_THERE_IS_NOT_MUCH_TIME_REMAINING_UNTIL_IT_LEAVES);
        if(pet.Fed<pet.MaxFed*.4)return No(p,M.YOU_MAY_NOT_RESTORE_A_HUNGRY_PET);
        pet.Unsummon();return true;
    }
}

/// <summary>Soulshots and spiritshots for companions.</summary>
internal static class BeastShots
{
    static readonly int[] blessed=[6647,20334];
    static bool Beast(int id)=>ItemData.getInstance().getTemplate(id)?.getHandlerName() is "BeastSoulShot" or "BeastSpiritShot";
    internal static bool Load(Player p,ItemStack shot)
    {
        bool auto=p.Desk.AutoShots.Contains(shot.Id);
        bool No(M id){if(!auto)p.sendPacket(id);return false;}
        if(shot.T is not {} t)return false;
        if(p.Beast is not {} s)return No(M.PETS_AND_SERVITORS_ARE_NOT_AVAILABLE_AT_THIS_TIME);
        if(s.isDead())return No(M.SOULSHOTS_AND_SPIRITSHOTS_ARE_NOT_AVAILABLE_FOR_A_DEAD_PET_OR_SERVITOR_SAD_ISN_T_IT);
        bool soul=t.getHandlerName()=="BeastSoulShot";
        int kind=soul?Shots.SOUL:blessed.Contains(shot.Id)?Shots.BLESSED:Shots.SPIRIT,need=soul?s.Soulshots:s.Spiritshots;
        if((s.Loaded&kind)!=0)return false;
        if(shot.Count<need||p.P.Bag.Take(shot,need)==null)
        {
            if(!Shots.StopAuto(p,shot.Id))p.sendPacket(soul?M.YOU_DON_T_HAVE_ENOUGH_SOULSHOTS_NEEDED_FOR_A_PET_SERVITOR:M.YOU_DON_T_HAVE_ENOUGH_SPIRITSHOTS_NEEDED_FOR_A_PET_SERVITOR);
            return false;
        }
        s.Loaded|=kind;
        p.sendPacket(soul?new SystemMessage(M.YOUR_PET_USES_S1).addItemName(shot.Id):new SystemMessage(M.YOUR_PET_USES_SPIRITSHOT));
        if(t.Skills is [var glow,..])s.broadcastPacket(new MagicSkillUse(s,s,glow.Id,glow.Level,0,0));
        p.Changed();return true;
    }
    internal static void Recharge(Player p,bool physical,bool magic)
    {
        foreach(int id in p.Desk.AutoShots.Where(Beast).ToArray())
        {
            if(p.P.Bag.Any(id) is not {T:{} t} shot){p.Desk.AutoShots.Remove(id);continue;}
            if(t.getHandlerName()=="BeastSoulShot"?physical:magic)Load(p,shot);
        }
    }
    internal static bool Spend(Summon s,int kind){if((s.Loaded&kind)==0)return false;s.Loaded&=~kind;return true;}
    internal static void StopAll(Player p){foreach(int id in p.Desk.AutoShots.Where(Beast).ToArray())Shots.StopAuto(p,id);}
}

/// <summary>Feeding pets and mounts.</summary>
internal static class PetFood
{
    static int Value(ItemStack food)=>food.T?.Skills.Sum(s=>s.getSkill()?.Feed??0)*RatesConfig.PET_FOOD_RATE??0;
    /// <summary>The pet eats one piece from its own bag.</summary>
    internal static bool Eat(Pet pet,ItemStack food)
    {
        if(!pet.Kind.Food.Contains(food.Id)){pet.Owner.sendPacket(M.THIS_PET_CANNOT_USE_THIS_ITEM);return false;}
        int value=Value(food);
        if(value<=0||pet.Record.Items.Take(food,1)==null)return false;
        Show(pet,food);pet.Feed(value);
        pet.Sent([(food.Count>0&&pet.Record.Items.Find(food.Oid)!=null?2:3,food,Math.Max(0,food.Count))]);
        if(pet.Hungry)pet.Owner.sendPacket(M.YOUR_PET_ATE_A_LITTLE_BUT_IS_STILL_HUNGRY);
        return true;
    }
    static void Show(Creature who,ItemStack food){foreach(var s in food.T!.Skills)who.broadcastPacket(new MagicSkillUse(who,who,s.Id,s.Level,0,0));}
    /// <summary>A rider feeds the mount from its own bag.</summary>
    internal static bool Use(Player p,ItemStack food)
    {
        if(p.isMounted()&&PetBook.Of(p.MountId)?.Food.Contains(food.Id)==true&&Value(food) is >0 and var value&&p.P.Bag.Take(food,1)!=null)
        {
            Show(p,food);PetRides.Feed(p,value);p.Changed();return true;
        }
        p.sendPacket(new SystemMessage(M.S1_CANNOT_BE_USED_DUE_TO_UNSUITABLE_TERMS).addItemName(food.Id));return false;
    }
}

/// <summary>Getting on and off animals, and what it costs them.</summary>
internal static class PetRides
{
    const int REACH=200;
    internal sealed class Saddle{internal int Collar,Fed,Level;internal long Next;internal bool Eats;}
    static bool No(Player p,M id){p.sendPacket(id);return false;}
    internal static MountType TypeOf(int npc)=>HighFiveQuests.Player.InCategory("STRIDER",npc)?MountType.STRIDER:HighFiveQuests.Player.InCategory("WYVERN_GROUP",npc)?MountType.WYVERN:HighFiveQuests.Player.InCategory("WOLF_GROUP",npc)?MountType.WOLF:MountType.NONE;
    static PetLevel? Row(Player p)=>PetBook.Of(p.MountId)?.At(p.Seat?.Level??1);
    internal static bool Hungry(Player p)=>p.Seat is {Eats:true} s&&Row(p) is {} row&&s.Fed<PetBook.Of(p.MountId)!.HungryLimit/100.0*row.MaxFed;
    static int Cost(Player p)=>Math.Max(1,Row(p) is {} row?p.isInCombat()?row.RideFightCost:row.RideRestCost:1);
    static void Gauge(Player p)
    {
        if(p.Seat is not {} s||Row(p) is not {} row)return;
        int cost=Cost(p);
        p.Post(Wired.Plain(ServerPackets.SETUP_GAUGE,p.ObjectId,3,(int)(s.Fed*10000L/cost),(int)(row.MaxFed*10000L/cost)));
    }
    /// <summary>Action 38: on the back of the pet, or down from it.</summary>
    internal static bool Toggle(Player p)
    {
        if(p.isMounted())
        {
            if(p.getMountType()==MountType.WYVERN&&p.isInsideZone(ZoneId.NO_LANDING))return No(p,M.YOU_ARE_NOT_ALLOWED_TO_DISMOUNT_IN_THIS_LOCATION);
            return Hungry(p)?No(p,M.A_HUNGRY_STRIDER_CANNOT_BE_MOUNTED_OR_DISMOUNTED):p.dismount();
        }
        if(p.Beast is not Pet{Mountable:true} pet)return false;
        if(p.isDead())return No(p,M.A_STRIDER_CANNOT_BE_RIDDEN_WHEN_DEAD);
        if(pet.isDead())return No(p,M.A_DEAD_STRIDER_CANNOT_BE_RIDDEN);
        if(pet.isInCombat()||pet.isRooted())return No(p,M.A_STRIDER_IN_BATTLE_CANNOT_BE_RIDDEN);
        if(p.isInCombat())return No(p,M.A_STRIDER_CANNOT_BE_RIDDEN_WHILE_IN_BATTLE);
        if(p.Sitting)return No(p,M.A_STRIDER_CAN_BE_RIDDEN_ONLY_WHEN_STANDING);
        if(p.isFishing())return No(p,M.YOU_CANNOT_DO_THAT_WHILE_FISHING_2);
        if(p.isTransformed()||p.isCursedWeaponEquipped())return false;
        if(p.P.Bag.ContainsKey(ItemDesk.COMBAT_FLAG)){p.sendMessage("You cannot mount a steed while holding a flag.");return false;}
        if(pet.Hungry)return No(p,M.A_HUNGRY_STRIDER_CANNOT_BE_MOUNTED_OR_DISMOUNTED);
        if(!LocationUtil.checkIfInRange(REACH,p,pet,true))return No(p,M.YOU_ARE_TOO_FAR_AWAY_FROM_YOUR_MOUNT_TO_RIDE);
        if(p.isInSiege()&&!(TypeOf(pet.getId())==MountType.STRIDER&&p.isClanLeader()&&p.getClan()!.Castle>0&&CastleManager.getInstance().getCastle(p)?.getResidenceId()==p.getClan()!.Castle)){p.sendMessage("You cannot mount during a siege.");return false;}
        int id=pet.getId(),level=pet.getLevel(),fed=pet.Fed,collar=pet.Collar.Oid;
        pet.Unsummon();
        if(!p.mount(id,collar,true))return false;
        p.Seat!.Fed=fed;p.Seat.Level=level;Apply(p);Gauge(p);return true;
    }
    /// <summary>Sits down in the saddle; hired animals start with a full belly.</summary>
    internal static void Up(Player p,int collar,bool eats)
    {
        foreach(int slot in new[]{Doll.RHAND,Doll.LHAND})if(p.P.Bag.Worn(slot)!=null)ItemDesk.TakeOff(p,slot);
        p.Effects.Remove(b=>b.getSkill().isToggle());
        p.Seat=new(){Collar=collar,Eats=eats,Level=p.getMountLevel(),Next=GameWorld.Now+10000};
        if(Row(p) is {} row)p.Seat.Fed=row.MaxFed;
        Apply(p);if(eats)Gauge(p);
    }
    internal static void Down(Player p)
    {
        StoreFood(p);p.Seat=null;p.P.Mounted=null;
        p.Post(Wired.Plain(ServerPackets.SETUP_GAUGE,p.ObjectId,3,0,0));
    }
    internal static void StoreFood(Player p){if(p.Seat is {Collar:not 0} s&&p.P.Bag.Find(s.Collar)?.Beast is {} record)record.Fed=s.Fed;}
    /// <summary>Riders move as fast as the animal. A hungry one, or one far below its rider, takes only half the pace.</summary>
    static void Apply(Player p)
    {
        if(Row(p) is not {} row||row.RideRun==0){p.P.Mounted=null;return;}
        double pace=(p.getLevel()-(p.Seat?.Level??p.getLevel())>=10?.5:1)*(Hungry(p)?.5:1);
        p.P.Mounted=(row.RideWalk*pace,row.RideRun*pace);
    }
    internal static void Feed(Player p,int change)
    {
        if(p.Seat is not {} s||Row(p) is not {} row)return;
        bool hungry=Hungry(p);
        s.Fed=Math.Clamp(s.Fed+change,0,row.MaxFed);Gauge(p);
        if(hungry!=Hungry(p)){Apply(p);p.Changed();}
    }
    internal static void Tick(Player p)
    {
        if(p.Seat is not {Eats:true} s||GameWorld.Now<s.Next||PetBook.Of(p.MountId) is not {} kind)return;
        s.Next=GameWorld.Now+10000;
        int cost=Cost(p);
        if(s.Fed>cost)Feed(p,-cost);
        else
        {
            s.Fed=0;bool flying=p.getMountType()==MountType.WYVERN;
            if(p.dismount())p.sendPacket(M.YOU_ARE_OUT_OF_FEED_MOUNT_STATUS_CANCELED);
            if(flying)p.teleToLocation(TeleportWhereType.TOWN);
            return;
        }
        if(Hungry(p)&&kind.Food.Select(p.P.Bag.Any).FirstOrDefault(f=>f!=null) is {} meal&&PetFood.Use(p,meal))
            p.sendPacket(new SystemMessage(M.YOUR_PET_WAS_HUNGRY_SO_IT_ATE_S1).addItemName(meal.Id));
    }
}

/// <summary>What goes into the pet's bag and out of it.</summary>
internal static class PetBag
{
    internal static int SLOTS=>NpcConfig.INVENTORY_MAXIMUM_PET;
    static bool No(Player p,M id){p.sendPacket(id);return false;}
    internal static bool Fits(Pet pet,ItemTemplate t,long count)
    {
        bool joins=t.isStackable()&&pet.Record.Items.ContainsKey(t.Id);
        return (joins||pet.Record.Items.Used()<SLOTS)&&pet.Record.Items.Weight+t.getWeight()*count<=pet.MaxBurden;
    }
    internal static bool Give(Player p,int oid,long amount)
    {
        if(amount<=0||p.Beast is not Pet pet)return false;
        if(p.Desk.Scroll!=null)
        {
            Enchanting.Stop(p,M.YOU_HAVE_CANCELLED_THE_ENCHANTING_PROCESS);return false;
        }
        if(p.Stall!=null||Barter.Of(p)!=null){p.sendMessage("You cannot give items while trading.");return false;}
        if(p.P.Bag.Find(oid) is not {T:{} t} i||i.Count<amount)return false;
        if(i.Augment!=0||i.Worn||t.IsQuestItem)return false;
        if(t.Heroic||!t.Dropable||!t.Destroyable||!t.Tradeable||t.EtcType is "ARROW" or "BOLT"||t.getDefaultAction() is "SOULSHOT" or "SPIRITSHOT" or "FISHINGSHOT" or "SUMMON_SOULSHOT" or "SUMMON_SPIRITSHOT")return No(p,M.YOUR_PET_CANNOT_CARRY_THIS_ITEM);
        if(i==pet.Collar||!ItemDesk.Movable(p,i))return false;
        if(pet.isDead())return No(p,M.YOUR_PET_IS_DEAD_AND_ANY_ATTEMPT_YOU_MAKE_TO_GIVE_IT_SOMETHING_GOES_UNRECOGNIZED);
        if(!Fits(pet,t,amount))return No(p,M.YOUR_PET_CANNOT_CARRY_ANY_MORE_ITEMS);
        if(p.P.Bag.Take(i,amount) is not {} part)return false;
        Put(pet,part);p.Changed();return true;
    }
    static void Put(Pet pet,ItemStack part)
    {
        var held=pet.Record.Items.Put(part);
        pet.Sent([(held==part?1:2,held,held.Count)]);
    }
    internal static bool Fetch(Player p,int oid,long amount)
    {
        if(amount<=0||p.Beast is not Pet pet||p.Stall!=null||Barter.Of(p)!=null||p.Desk.Scroll!=null)return false;
        if(pet.isDead())return false;
        if(pet.Record.Items.Find(oid) is not {T:{} t} i||i.Count<amount)return false;
        if(!(t.isStackable()&&p.P.Bag.ContainsKey(t.Id))&&!p.getInventory().validateCapacity(1))return No(p,M.YOUR_INVENTORY_IS_FULL);
        if(!p.getInventory().validateWeight(t.getWeight()*amount))return No(p,M.YOU_HAVE_EXCEEDED_THE_WEIGHT_LIMIT);
        if(t.Id==57&&p.getAdena()+amount>Inventory.MAX_ADENA)return No(p,M.YOU_HAVE_EXCEEDED_YOUR_OUT_OF_POCKET_ADENA_LIMIT);
        if(i.Worn)pet.Record.Items.Strip(i.Slot);
        if(pet.Record.Items.Take(i,amount) is not {} part)return false;
        bool left=part!=i;
        pet.Sent([(left?2:3,i,left?i.Count:0)]);pet.broadcastInfo();
        p.P.Bag.Put(part);p.Changed();return true;
    }
    /// <summary>The conditions on pet goods name the animals that can use them.</summary>
    static bool Suits(Pet pet,ItemTemplate t)=>t.ForNpc&&t.Conditions.Length>0&&t.Conditions.All(c=>c.Descendants("player").All(e=>
        ((string?)e.Attribute("categoryType"))?.Split(',',StringSplitOptions.TrimEntries).Any(g=>HighFiveQuests.Player.InCategory(g,pet.getId()))!=false&&((int?)e.Attribute("level")??0)<=pet.getLevel()));
    internal static bool Use(Player p,int oid)
    {
        if(p.Beast is not Pet pet||pet.Record.Items.Find(oid) is not {T:{} t} i)return false;
        if(!t.ForNpc)return No(p,M.THIS_PET_CANNOT_USE_THIS_ITEM);
        if(p.isDead()||pet.isDead()){p.sendPacket(new SystemMessage(M.S1_CANNOT_BE_USED_DUE_TO_UNSUITABLE_TERMS).addItemName(i.Id));return false;}
        if(!Suits(pet,t))return No(p,M.THIS_PET_CANNOT_USE_THIS_ITEM);
        if(t.Equipable)
        {
            if(i.Worn){pet.Record.Items.Strip(i.Slot);p.sendPacket(new SystemMessage(M.YOUR_PET_TOOK_OFF_S1).addItemName(i.Id));}
            else if(pet.Record.Items.Wear(i))p.sendPacket(new SystemMessage(M.YOUR_PET_PUT_ON_S1).addItemName(i.Id));
            else return No(p,M.THIS_PET_CANNOT_USE_THIS_ITEM);
            p.Post(PetPackets.Items(pet));pet.broadcastInfo();return true;
        }
        if(t.getHandlerName()=="PetFood")return PetFood.Eat(pet,i);
        var spells=t.Skills.Select(s=>s.getSkill()).OfType<Skill>().Where(s=>!pet.isSkillDisabled(s)).ToArray();
        if(spells.Length==0||pet.Record.Items.Take(i,1)==null)return No(p,M.THIS_PET_CANNOT_USE_THIS_ITEM);
        foreach(var s in spells){SkillCaster.triggerCast(pet,pet,s);pet.disableSkill(s,s.getReuseDelay());}
        bool gone=pet.Record.Items.Find(oid)==null;pet.Sent([(gone?3:2,i,gone?0:i.Count)]);return true;
    }
    internal static bool PickUp(Player p,int oid)
    {
        if(p.Beast is not Pet pet||World.findObject(oid) is not DroppedItem loot)return false;
        if(pet.isDead()||pet.isControlBlocked()||pet.isCastingNow()||!pet.Obeys())return false;
        pet.AI.Fetch(loot);return true;
    }
    /// <summary>Takes what lies at the pet's feet. Its master's party shares as if the master had found it.</summary>
    internal static void Collect(Pet pet,int id,long count,ItemStack? stack)
    {
        var p=pet.Owner;int enchant=stack?.Enchant??0;
        p.sendPacket(id==57?new SystemMessage(M.YOUR_PET_PICKED_UP_S1_ADENA).addLong(count):enchant>0?new SystemMessage(M.YOUR_PET_PICKED_UP_S1_S2).addInt(enchant).addItemName(id):
            count>1?new SystemMessage(M.YOUR_PET_PICKED_UP_S2_S1_S).addItemName(id).addLong(count):new SystemMessage(M.YOUR_PET_PICKED_UP_S1).addItemName(id));
        if(PartyLoot.Share(p,id,count,stack,pet))return;
        foreach(var part in stack!=null?[stack]:ItemStack.Stackable(id)?[ItemStack.Make(id,count)]:Enumerable.Range(0,(int)count).Select(_=>ItemStack.Make(id,1)))Put(pet,part);
        p.Changed();
    }
    internal static bool Rename(Player p,string name)
    {
        if(p.Beast is not Pet pet)return No(p,M.YOU_DO_NOT_HAVE_A_PET);
        if(pet.Record.Name!=null)return No(p,M.YOU_CANNOT_SET_THE_NAME_OF_THE_PET);
        if(name.Length is 0 or >8)return No(p,M.YOUR_PET_S_NAME_CAN_BE_UP_TO_8_CHARACTERS_IN_LENGTH);
        if(name.Contains(' '))return No(p,M.THERE_IS_A_SPACE_IN_THE_NAME);
        if(!name.All(char.IsLetterOrDigit))return No(p,M.AN_INVALID_CHARACTER_IS_INCLUDED_IN_THE_PET_S_NAME);
        if(!GameWorld.Current.TakePetName(pet.Collar.Id,name))return No(p,M.THIS_IS_ALREADY_IN_USE_BY_ANOTHER_PET);
        pet.Record.Name=name;pet.Collar.Named=true;pet.broadcastInfo();pet.Publish();p.Changed();return true;
    }
}

/// <summary>The pet managers in town: tickets for young animals, growing up and going back.</summary>
/// <summary>Animals to ride for a while, for adena (RentPet).</summary>
internal static class PetStable
{
    const int WYVERN=12621,STRIDER=12526,GAUGE=3,STRIDERS=10;
    static readonly (int Seconds,long Price)[] offers=[(30,1800),(60,7200),(600,720000),(1800,6480000)];
    internal static bool Keeps(Npc n)=>GeneralConfig.ALLOW_RENTPET&&n.T.Kind is "Merchant" or "PetManager"&&NpcConfig.PetStables.Contains(n.getId());
    internal static bool Run(Player p,Npc n,string rest)
    {
        if(!Keeps(n))return false;
        if(rest.Length==0)
        {
            string Cell(int row,bool strider)=>$"<td><a action=\"bypass -h npc_{n.ObjectId}_RentPet {row+(strider?STRIDERS:0)}\">{(offers[row-1].Seconds<60?"30 sec":offers[row-1].Seconds/60+" min")}/{offers[row-1].Price/(strider?2:1)} adena</a></td>";
            p.sendPacket(new NpcHtmlMessage(n.ObjectId,"<html><body>Pet Manager:<br>You can rent a wyvern or strider for adena.<br>My prices:<br1><table border=0><tr><td>Ride</td></tr><tr><td>Wyvern</td><td>Strider</td></tr>"
                +string.Concat(Enumerable.Range(1,offers.Length).Select(r=>$"<tr>{Cell(r,false)}{Cell(r,true)}</tr>"))+"</table></body></html>"));
            return true;
        }
        if(!int.TryParse(rest,out int want))return false;
        bool half=want>STRIDERS;if(half)want-=STRIDERS;
        if(want<1||want>offers.Length)return false;
        if(p.Beast!=null||p.isMounted()||p.isTransformed()||p.isCursedWeaponEquipped())return true;
        var (seconds,price)=offers[want-1];
        if(!p.reduceAdena(ItemProcessType.FEE,half?price/2:price,n,true)||!p.mount(half?STRIDER:WYVERN,0,false))return true;
        p.Post(Packets.SetupGauge(p.ObjectId,GAUGE,seconds*1000,seconds*1000));
        p.Hire=ThreadPool.schedule(()=>End(p),seconds*1000);return true;
    }
    /// <summary>The time is over. Nobody falls where landing is forbidden: the wyvern carries its rider to town first.</summary>
    static void End(Player p)
    {
        if(!p.Present||!p.isMounted())return;
        if(p.getMountType()==MountType.WYVERN&&p.isInsideZone(ZoneId.NO_LANDING))p.teleToLocation(TeleportWhereType.TOWN,null);
        p.dismount();
    }
}
internal static class PetManager
{
    const int SPARKLE=2046;
    static readonly (int From,int To)[] tickets=[(7585,6650),(7583,6648),(7584,6649)];
    static readonly (int From,int To,int Level)[] grown=[(2375,9882,55),(9882,10426,70),(6648,10311,55),(6650,10313,55),(6649,10312,55)],back=[(10307,9882,55),(10611,10426,70),(10308,4422,55),(10309,4423,55),(10310,4424,55)];
    static void Page(Player p,Npc npc,string name)=>npc.showChatWindow(p,"data/html/petmanager/"+name+".htm");
    internal static bool Run(Player p,Npc npc,string verb,string rest)
    {
        if(!int.TryParse(rest,out int row)||row<1)return false;
        switch(verb)
        {
            case "exchange" when row<=tickets.Length:
                var (ticket,animal)=tickets[row-1];
                if(!p.destroyItemByItemId(ItemProcessType.FEE,ticket,1,npc,true)){Page(p,npc,"exchange_no");return true;}
                p.addItem(ItemProcessType.BUY,animal,1,npc,true);npc.showChatWindow(p,0);return true;
            case "evolve" when row<=grown.Length:if(!Evolve(p,npc,grown[row-1]))Page(p,npc,"evolve_no");return true;
            case "restore" when row<=back.Length:if(!Restore(p,npc,back[row-1]))Page(p,npc,"restore_no");return true;
        }
        return false;
    }
    internal static bool Evolve(Player p,Npc npc,(int From,int To,int Level) step)
    {
        if(p.Beast is not Pet pet||pet.isDead()||pet.Collar.Id!=step.From||pet.getLevel()<step.Level||PetBook.By(step.To) is not {} kind)return false;
        long xp=Math.Max(pet.Record.Xp,kind.XpFor(step.Level));string? name=pet.Record.Name;var (x,y,z)=(pet.X,pet.Y,pet.Z);
        pet.HandBack();var old=pet.Collar;pet.Unsummon();
        if(p.P.Bag.Take(old,1)==null)return false;
        var collar=p.addItem(ItemProcessType.REWARD,step.To,1,npc,true)!.Stack;
        var record=collar.Beast=new(){Name=name,Xp=xp,Level=kind.LevelFor(xp),Hp=double.MaxValue,Mp=double.MaxValue,Fed=int.MaxValue};collar.Named=name!=null;collar.Enchant=record.Level;
        p.broadcastPacket(new MagicSkillUse(npc,npc,SPARKLE,1,1000,600000));p.sendPacket(M.SUMMONING_YOUR_PET);
        if(PetCalls.Bring(p,collar) is {} made)made.teleToLocation(x,y,z,p.Heading,0);
        return true;
    }
    static bool Restore(Player p,Npc npc,(int From,int To,int Level) step)
    {
        if(p.hasSummon()||p.P.Bag.Any(step.From) is not {} old||PetBook.By(step.To) is not {} kind)return false;
        int level=Math.Clamp(Math.Max(old.Enchant,step.Level),kind.MinLevel,kind.MaxLevel);
        if(p.P.Bag.Take(old,1)==null)return false;
        p.sendPacket(new SystemMessage(M.S1_HAS_DISAPPEARED).addItemName(old.Id));
        var collar=p.addItem(ItemProcessType.REWARD,step.To,1,npc,true)!.Stack;
        collar.Beast=new(){Name=old.Beast?.Name,Xp=kind.XpFor(level),Level=level,Hp=double.MaxValue,Mp=double.MaxValue,Fed=int.MaxValue};collar.Named=collar.Beast.Name!=null;collar.Enchant=level;
        p.broadcastPacket(new MagicSkillUse(npc,npc,SPARKLE,1,1000,600000));p.sendPacket(M.SUMMONING_YOUR_PET);
        PetCalls.Bring(p,collar);return true;
    }
}

/// <summary>Being brought back to life is an offer the fallen may turn down.</summary>
internal static class Revival
{
    const M OFFER=M.C1_IS_MAKING_AN_ATTEMPT_TO_RESURRECT_YOU_IF_YOU_CHOOSE_THIS_PATH_S2_EXPERIENCE_POINTS_WILL_BE_RETURNED_TO_YOU_DO_YOU_WANT_TO_BE_RESURRECTED;
    /// <summary>The wits of the healer add to what a spell returns, but never more than twenty points.</summary>
    static double Restores(Player by,double power)
    {
        if(power is 0 or 100)return power;
        return Math.Clamp(Math.Min(power*GearData.Bonus("WIT",Math.Max(1,by.BaseStat("WIT"))),power+20),power,90);
    }
    internal static void Offer(Player by,Creature fallen,double power)
    {
        var pet=fallen as Pet;
        if(fallen.asPlayer() is not {} who||!fallen.isDead())return;
        if(who.Asked(OFFER)&&who.Offered is {} standing)
        {
            by.sendPacket(standing==(pet!=null)?M.RESURRECTION_HAS_ALREADY_BEEN_PROPOSED:pet!=null?M.YOU_CANNOT_RESURRECT_A_PET_WHILE_THEIR_OWNER_IS_BEING_RESURRECTED:M.WHILE_A_PET_IS_BEING_RESURRECTED_IT_CANNOT_HELP_IN_RESURRECTING_ITS_MASTER);
            return;
        }
        double percent=Restores(by,power);long back=pet==null?0:(long)Math.Round(Math.Max(0,pet.Record.XpBeforeDeath-pet.Record.Xp)*percent/100);
        who.Offered=pet!=null;
        who.Ask(new SystemMessage(OFFER).addPcName(by).addString(back.ToString()),0,0,yes=>
        {
            who.Offered=null;
            if(!yes||!fallen.isDead())return;
            if(pet!=null){if(!pet.Gone)pet.Revive(percent);}else who.doRevive(percent);
        });
    }
    internal static void Forget(Player p){p.Offered=null;p.Unask(OFFER);}
}
