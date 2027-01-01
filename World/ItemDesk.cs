using System.Xml.Linq;
using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>The item windows a character has open and the item business it is in the middle of. Nothing here outlives the session.</summary>
internal sealed class Desk
{
    /// <summary>The kind of goods and their order asked for at the warehouse.</summary>
    internal (string Kind,string Order)? Order;
    /// <summary>The enchant scroll in use, the bonus item next to it, and when the target was laid down (0 before that).</summary>
    internal ItemStack? Scroll,Support;
    internal long EnchantSince;
    internal bool Enchanting=>EnchantSince!=0;
    internal void EndEnchant(){Scroll=Support=null;EnchantSince=0;}
    /// <summary>The attribute stone in use.</summary>
    internal ItemStack? Stone;
    /// <summary>The warehouse whose window is open.</summary>
    internal Depot? Depot;
    /// <summary>Goods just sold, which the merchant still gives back.</summary>
    internal readonly Bag Refund=new();
    internal const int REFUND_SIZE=12;
    internal readonly HashSet<int> AutoShots=[];
    /// <summary>The collar whose animal is being called.</summary>
    internal int Collar;
    readonly Dictionary<int,long> reuse=[],groups=[];
    internal long Reuse(ItemStack i)=>Math.Max(0,reuse.GetValueOrDefault(i.Oid)-GameWorld.Now);
    internal long GroupReuse(int group)=>group<=0?0:Math.Max(0,groups.GetValueOrDefault(group)-GameWorld.Now);
    internal void Rest(ItemStack i,int group,long ms){reuse[i.Oid]=GameWorld.Now+ms;if(group>0)groups[group]=GameWorld.Now+ms;}
    internal void Rested(){reuse.Clear();groups.Clear();}
    /// <summary>Items by their object id and groups under negative numbers, with the tick the wait is over.</summary>
    internal IEnumerable<(int Id,long Until)> Waits()=>reuse.Select(r=>(r.Key,r.Value)).Concat(groups.Select(g=>(-g.Key,g.Value))).Where(w=>w.Value>GameWorld.Now);
    internal void Wait(int id,long until){if(id<0)groups[-id]=until;else reuse[id]=until;}
    /// <summary>Clan level, class and rank the worn items were last checked against.</summary>
    internal string Standing="";
    /// <summary>The page of the community board a bookmark would lead to.</summary>
    internal (string Title,string Link)? BoardPage;
    internal long NextUpkeep,NextDice,PreviewUntil,NextLetter,NextHeroVoice;
    /// <summary>The marked place the teleport spell under way leads to.</summary>
    internal int Bookmark;
    /// <summary>The charm that spares its owner in sieges.</summary>
    internal long CharmUntil;
}
/// <summary>Requirements that item templates state in XML.</summary>
internal static class ItemConditions
{
    internal static bool Meets(Player p,ItemTemplate t,bool tell)
    {
        if(p.isGM()&&!GeneralConfig.GM_ITEM_RESTRICTION)return true;
        foreach(var group in t.Conditions)
        {
            if(group.Elements().All(e=>Test(p,e)))continue;
            if(tell)
            {
                if((string?)group.Attribute("msg") is {} text)p.sendMessage(text);
                else if((int?)group.Attribute("msgId") is {} id)
                {
                    var sm=new SystemMessage((M)id);
                    if((int?)group.Attribute("addName")>0)sm.addItemName(t.Id);
                    p.sendPacket(sm);
                }
            }
            return false;
        }
        return true;
    }
    static bool Test(Player p,XElement e)=>e.Name.LocalName switch
    {
        "and"=>e.Elements().All(x=>Test(p,x)),"or"=>e.Elements().Any(x=>Test(p,x)),"not"=>!e.Elements().All(x=>Test(p,x)),
        "player"=>e.Attributes().All(a=>Own(p,a.Name.LocalName,a.Value)),
        // Aimed at a target, which nobody has while putting something on.
        "target"=>p.Target is Creature,
        _=>throw new InvalidDataException("Unknown item condition "+e.Name)
    };
    static int[] Numbers(string v)=>v.Split([',',';'],StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
    static bool Own(Player p,string what,string v)
    {
        var clan=p.getClan();
        switch(what.ToLowerInvariant())
        {
            case "races":return v.Split(',',StringSplitOptions.TrimEntries).Contains(p.getRace().ToString());
            case "level":return p.getLevel()>=int.Parse(v);
            case "levelrange":var l=Numbers(v);return p.getLevel()>=l[0]&&p.getLevel()<=l[1];
            case "sex":return p.isFemale()==(v=="1");
            case "flymounted":return p.isFlyingMounted()==bool.Parse(v);
            case "vehiclemounted":return p.isInVehicle()==bool.Parse(v);
            case "categorytype":return v.Split(',',StringSplitOptions.TrimEntries).Any(c=>HighFiveQuests.Player.InCategory(c,p.getClassId()));
            case "pledgeclass":int rank=int.Parse(v);return clan!=null&&(p.isClanLeader()||rank!=-1&&Rank(p)>=rank);
            case "ishero":return p.isHero()==bool.Parse(v);
            case "isnoble":return p.isNoble()==bool.Parse(v);
            case "pkcount":return p.getPkKills()<=int.Parse(v);
            case "academy":return p.P.AcademyMember;
            case "subclass":return p.isSubClassActive()==bool.Parse(v);
            case "cloakstatus":return GearSheet.Cloak(p.P)==bool.Parse(v);
            case "castle":return Holds(clan?.Castle??0,v);
            case "fort":return Holds(clan?.Fort??0,v);
            case "clanhall":var halls=Numbers(v);return halls is [-1]?clan?.Hideout>0:halls.Contains(clan?.Hideout??0);
            case "instanceid":return p.getWorldInstance() is {} w&&Numbers(v).Contains(w.getTemplateId());
            case "insidezoneid":var ids=Numbers(v);return ZoneManager.getInstance().getZones(p).Any(z=>ids.Contains(z.getId()));
            // Nobody collects karma or a purple name on this server.
            case "chaotic" or "ispvpflagged":return !bool.Parse(v);
            case "siegezone":return Siege(p,int.Parse(v));
            default:throw new InvalidDataException("Unknown item condition "+what);
        }
    }
    static bool Holds(int owned,string v)=>int.Parse(v) is var id&&id==-1?owned>0:owned==id;
    static bool Siege(Player p,int flags)
    {
        const int NOWHERE=1,CASTLE_ATTACK=2,CASTLE_DEFEND=4,CASTLE_NEUTRAL=8,FORT_ATTACK=16,FORT_DEFEND=32,FORT_NEUTRAL=64,CHANNEL=128,WAR=256;
        if((flags&(CHANNEL|WAR))!=0&&!TerritoryWarManager.getInstance().isTWInProgress())return false;
        if(!p.isInsideZone(ZoneId.SIEGE))return (flags&NOWHERE)!=0;
        return p.getSiegeState() switch{1=>(flags&(CASTLE_ATTACK|FORT_ATTACK))!=0,2=>(flags&(CASTLE_DEFEND|FORT_DEFEND))!=0,_=>(flags&(CASTLE_NEUTRAL|FORT_NEUTRAL))!=0};
    }
    /// <summary>The social rank from clan level, unit and titles.</summary>
    internal static int Rank(Player p)
    {
        int rank=0;
        if(p.getClan() is {} clan)
        {
            int unit=p.P.AcademyMember?-1:p.P.ClanUnitId,level=clan.Level;
            int leads=clan.Units.Where(u=>u.Value.Leader==p.ObjectId).Select(u=>u.Key).FirstOrDefault(-1);
            if(level is <4 or >11)rank=1;
            else if(level<6)rank=level-3+(p.isClanLeader()?2:0);
            else if(unit==-1)rank=1;
            else if(unit is 100 or 200)rank=level-4;
            else if(unit>=1000)rank=level-5;
            else rank=p.isClanLeader()?(level==6?5:level):leads is 100 or 200?(level==6?4:level-1):leads>=1000?level-2:level-3;
        }
        if(p.isNoble())rank=Math.Max(rank,5);
        if(p.isHero())rank=Math.Max(rank,8);
        return rank;
    }
}
/// <summary>Putting things on, taking them off, throwing them away, breaking them down and selling them.</summary>
internal static class ItemDesk
{
    const int DROP_RANGE=150,DROP_HEIGHT=50,CRYSTALLIZE=248,INTERACTION=150;
    internal const int COMBAT_FLAG=9819;
    const int FORMAL_WEAR=6408;
    internal static SystemMessage Named(M plain,M enchanted,ItemStack i)=>i.Enchant>0?new SystemMessage(enchanted).addInt(i.Enchant).addItemName(i.Id):new SystemMessage(plain).addItemName(i.Id);
    /// <summary>Whether the character may give this item away or break it right now.</summary>
    internal static bool Movable(Player p,ItemStack? i)=>i!=null&&!p.Locked&&p.P.Bag.Find(i.Oid)==i&&p.Desk.Scroll!=i&&p.Desk.Stone!=i&&!Tied(p,i);
    /// <summary>A collar stays put while its animal is out, ridden or loaded with goods.</summary>
    static bool Tied(Player p,ItemStack i)=>i.T?.EtcType=="PET_COLLAR"&&(p.Beast is Pet pet&&pet.Collar==i||p.Seat?.Collar==i.Oid||p.Desk.Collar==i.Oid||i.Beast?.Items.Count>0||p.Beast==null&&p.hasSummon());
    /// <summary>An item picked by a window, or null when the amount is wrong or the item is tied up.</summary>
    internal static ItemStack? Pick(Player p,int oid,long count)
    {
        var i=p.P.Bag.Find(oid);
        if(!Movable(p,i)||count<0||count>1&&!ItemStack.Stackable(i!.Id)||count>i!.Count)return null;
        return i.Augment!=0&&p.isCastingNow()?null:i;
    }
    /// <summary>What trade, store and warehouse windows offer from the bag.</summary>
    internal static IEnumerable<ItemStack> Available(Player p,bool adena,bool bound,Func<ItemStack,bool>? also=null)=>
        p.P.Bag.Items.Where(i=>!i.Worn&&i.T is {} t&&!t.IsQuestItem&&(adena||i.Id!=57)&&(bound||Tradeable(i))&&Movable(p,i)&&(also==null||also(i)));
    internal static bool Tradeable(ItemStack i)=>i.T is {Tradeable:true}&&(i.Augment==0||PlayerConfig.ALT_ALLOW_AUGMENT_TRADE);
    internal static bool Sellable(ItemStack i)=>i.T is {Sellable:true}&&(i.Augment==0||PlayerConfig.ALT_ALLOW_AUGMENT_TRADE);
    /// <summary>A trade, a request for one, or an open store.</summary>
    internal static bool Occupied(Player p)=>p.Stall!=null||Barter.Busy(p);

    // Wearing
    internal static void Discharge(ItemStack i)=>i.Shots=0;
    /// <summary>Takes one position bare and tells the character about it.</summary>
    internal static bool TakeOff(Player p,int slot,bool tell=true)
    {
        if(p.P.Bag.Worn(slot) is not {} item)return false;
        Discharge(item);p.P.Bag.Strip(slot);
        if(tell)p.sendPacket(Named(M.S1_HAS_BEEN_DISARMED,M.THE_EQUIPMENT_S1_S2_HAS_BEEN_REMOVED,item));
        if(item.T?.Unequip is {} last)last.getSkill().applyEffects(p,p);
        TrimTalismans(p);p.Changed();return true;
    }
    /// <summary>Without its bracelet, or with a lesser one, a talisman falls off.</summary>
    static void TrimTalismans(Player p)
    {
        int slots=GearSheet.Talismans(p.P);
        for(int s=Doll.DECO1+slots;s<=Doll.DECO6;s++)if(p.P.Bag.Worn(s)!=null)p.P.Bag.Strip(s);
        if(p.P.Bag.Worn(Doll.CLOAK) is {} cloak&&cloak.T is {} t&&!ItemConditions.Meets(p,t,false))
        {
            p.P.Bag.Strip(Doll.CLOAK);p.sendPacket(M.YOUR_CLOAK_HAS_BEEN_UNEQUIPPED_BECAUSE_YOUR_ARMOR_SET_IS_NO_LONGER_COMPLETE);
        }
    }
    static bool Unfit(Player p){p.sendPacket(M.YOU_DO_NOT_MEET_THE_REQUIRED_CONDITION_TO_EQUIP_THAT_ITEM);return false;}
    /// <summary>Weapons and armor only some races can handle.</summary>
    internal static bool SuitsRace(Player p,ItemTemplate t)
    {
        bool kamael=p.getRace()==Race.KAMAEL;
        if(t.isWeapon())return kamael?t.GearType is not ("" or "NONE"):t.GearType is not ("RAPIER" or "CROSSBOW" or "ANCIENTSWORD");
        return !kamael||t.GearType is not ("HEAVY" or "MAGIC")||t.getBodyPart() is not (Part.CHEST or Part.BACK or Part.GLOVES or Part.FEET or Part.HEAD or Part.FULL_ARMOR or Part.LEGS);
    }
    /// <summary>Puts an item on, or takes it off when it is worn already.</summary>
    static bool Dress(Player p,ItemStack i,ItemTemplate t)
    {
        if(p.isCastingNow()){p.sendPacket(M.YOU_CANNOT_CHANGE_WEAPONS_DURING_AN_ATTACK);return false;}
        int part=t.getBodyPart();
        if(i.Id==COMBAT_FLAG||i.Id==FORMAL_WEAR&&p.isCursedWeaponEquipped())return false;
        if(part is Part.LR_HAND or Part.L_HAND or Part.R_HAND)
        {
            if(p.P.Bag.Worn(Doll.RHAND)?.Id==COMBAT_FLAG||p.isMounted()||p.Effects.Has(EffectFlag.DISARMED))return Unfit(p);
            if(p.isCursedWeaponEquipped())return false;
        }
        if(!i.Worn&&!SuitsRace(p,t))return Unfit(p);
        if(part==Part.DECO&&!i.Worn&&GearSheet.Talismans(p.P)==0)return Unfit(p);
        // A blow already under way is finished with the old weapon.
        if(p.isAttackingNow())ThreadPool.schedule(()=>Swap(p,i,t),p.AttackEnds-GameWorld.Now);else Swap(p,i,t);
        return true;
    }
    /// <summary>A cursed sword or a flag comes into the hands by itself.</summary>
    internal static void Force(Player p,ItemStack i)
    {
        var before=p.P.Bag.Wearing.ToArray();p.P.Bag.Wear(i,GearSheet.Talismans(p.P));
        foreach(var old in before.Where(o=>!o.Worn)){Discharge(old);if(old.T?.Unequip is {} last)last.getSkill().applyEffects(p,p);}
        TrimTalismans(p);p.WearSkills();p.Changed();
    }
    static void Swap(Player p,ItemStack i,ItemTemplate t)
    {
        var bag=p.P.Bag;
        if(!p.Present||p.isDead()||bag.Find(i.Oid)!=i)return;
        if(i.Worn){TakeOff(p,i.Slot);return;}
        var before=bag.Wearing.ToArray();
        if(!bag.Wear(i,GearSheet.Talismans(p.P))){Unfit(p);return;}
        foreach(var old in before.Where(o=>!o.Worn)){Discharge(old);if(old.T?.Unequip is {} last)last.getSkill().applyEffects(p,p);}
        p.sendPacket(Named(M.YOU_HAVE_EQUIPPED_YOUR_S1,M.EQUIPPED_S1_S2,i));
        TrimTalismans(p);
        Wane(p,i);
        if(t.Field("equip_reuse_delay") is >0 and var rest)
            foreach(var s in t.Skills)if(s.getSkill() is {} skill&&!skill.isPassive()&&!p.isSkillDisabled(skill))p.disableSkill(skill,rest*1000L);
        if(t.getBodyPart() is Part.R_HAND or Part.LR_HAND)Shots.Recharge(p,true,true);
        p.Changed();
    }
    /// <summary>REQUEST_UN_EQUIP_ITEM: a body part mask.</summary>
    internal static bool Undress(Player p,int part)
    {
        int slot=Part.Slot(part);
        if(slot<0||p.P.Bag.Worn(slot) is not {T:{} t} item)return false;
        if(p.Locked){p.sendPacket(M.THAT_ITEM_CANNOT_BE_TAKEN_OFF);return false;}
        if(p.isAttackingNow()||p.isCastingNow()){p.sendPacket(M.YOU_CANNOT_CHANGE_WEAPONS_DURING_AN_ATTACK);return false;}
        if(part==Part.L_HAND&&t.isEtcItem()||part==Part.LR_HAND&&(p.isCursedWeaponEquipped()||item.Id==COMBAT_FLAG)||p.isControlBlocked())return false;
        if(t.isWeapon()&&t.ForceEquip){p.sendPacket(M.THAT_ITEM_CANNOT_BE_TAKEN_OFF);return false;}
        return TakeOff(p,slot);
    }

    // Use
    /// <summary>USE_ITEM for everything but the items quests handle themselves.</summary>
    internal static bool Use(Player p,ItemStack i,bool force)
    {
        if(i.T is not {} t)return false;
        bool collar=t.EtcType=="PET_COLLAR";
        if(p.Desk is {} desk&&Barter.Of(p)!=null&&!collar){p.sendPacket(M.YOU_CANNOT_PICK_UP_OR_USE_ITEMS_WHILE_TRADING);return false;}
        if(p.Stall!=null&&!collar){p.sendPacket(M.YOU_MAY_NOT_USE_ITEMS_IN_A_PRIVATE_STORE_OR_PRIVATE_WORK_SHOP);return false;}
        if(t.getType2()==3){p.sendPacket(M.YOU_CANNOT_USE_QUEST_ITEMS);return false;}
        if(p.isControlBlocked()||p.isDead()||p.Locked||p.Watching!=null||!i.Worn&&!OlympiadRules.Allows(p,i))return false;
        if(!i.Worn&&!ItemConditions.Meets(p,t,true))return false;
        // Besides fishing shots.
        if(p.isFishing()&&i.Id is <6535 or >6540){p.sendPacket(M.YOU_CANNOT_DO_THAT_WHILE_FISHING_3);return false;}
        int delay=t.Field("reuse_delay"),group=t.Field("shared_reuse_group");
        if(delay>0&&Math.Max(p.Desk.Reuse(i),p.Desk.GroupReuse(group)) is >0 and var left)
        {
            Remaining(p,i.Id,left);Share(p,i.Id,group,left,delay);return false;
        }
        if(t.Equipable)return Dress(p,i,t);
        if(t.EtcType=="LURE"&&p.P.Bag.Worn(Doll.RHAND)?.T?.GearType=="FISHINGROD"){p.P.Bag.Load(i);p.Changed();return true;}
        if(ItemHandler.getInstance().getHandler(new(i.Id)) is not {} handler)return false;
        if(!handler.onItemUse(p,new(i),force))return false;
        if(delay>0){p.Desk.Rest(i,group,delay);Share(p,i.Id,group,delay,delay);}
        return true;
    }
    static void Share(Player p,int id,int group,long left,int total)
    {
        if(group>0)p.Post(WorldPackets.Extended(ServerPackets.EX_USE_SHARED_GROUP_ITEM,id,group,(int)(left/1000),total/1000));
    }
    /// <summary>"There are 2 minutes 5 seconds remaining in the re-use time."</summary>
    internal static void Remaining(Player p,int id,long ms)
    {
        long s=(ms+999)/1000;int hours=(int)(s/3600),minutes=(int)(s%3600/60);
        var sm=new SystemMessage(hours>0?M.THERE_ARE_S2_HOUR_S_S3_MINUTE_S_AND_S4_SECOND_S_REMAINING_IN_S1_S_RE_USE_TIME:
            minutes>0?M.THERE_ARE_S2_MINUTE_S_S3_SECOND_S_REMAINING_IN_S1_S_RE_USE_TIME:M.THERE_ARE_S2_SECOND_S_REMAINING_IN_S1_S_RE_USE_TIME).addItemName(id);
        if(hours>0)sm.addInt(hours);
        if(hours>0||minutes>0)sm.addInt(minutes);
        p.sendPacket(sm.addInt((int)(s%60)));
    }

    // Getting rid of things
    static bool Barred(Player p){if(p.Locked)p.sendMessage("You cannot use this item.");return p.Locked;}
    internal static bool Drop(Player p,int oid,long count,int x,int y,int z)
    {
        if(p.isFishing()){p.sendPacket(M.YOU_CANNOT_DO_THAT_WHILE_FISHING_2);return false;}
        if(Barred(p))return false;
        var i=p.P.Bag.Find(oid);bool any=GeneralConfig.GM_TRADE_RESTRICTED_ITEMS&&p.isGM();
        if(i?.T is not {} t||count==0||!Movable(p,i)||!GeneralConfig.ALLOW_DISCARDITEM&&!p.isGM()||!t.Dropable&&!any||i.Augment!=0&&!PlayerConfig.ALT_ALLOW_AUGMENT_TRADE||p.isInsideZone(ZoneId.NO_ITEM_DROP)||GeneralConfig.JAIL_DISABLE_TRANSACTION&&Penalties.Jailed(p))
        {
            p.sendPacket(i?.Augment>0?M.THE_AUGMENTED_ITEM_CANNOT_BE_DISCARDED:M.THIS_ITEM_CANNOT_BE_DISCARDED);return false;
        }
        if(t.IsQuestItem&&!any)return false;
        if(count>i.Count||p.isInvul()){p.sendPacket(M.THIS_ITEM_CANNOT_BE_DISCARDED);return false;}
        if(count<0||count>1&&!t.isStackable())return false;
        if(Occupied(p)){p.sendPacket(M.WHILE_OPERATING_A_PRIVATE_STORE_OR_WORKSHOP_YOU_CANNOT_DISCARD_DESTROY_OR_TRADE_AN_ITEM);return false;}
        if(p.isFlyingMounted())return false;
        if(p.isCastingNow())
        {
            if(p.Casting is {} c&&c.getItemConsumeId()==i.Id&&i.Count-c.getItemConsumeCount()<count)p.sendPacket(M.THIS_ITEM_CANNOT_BE_DISCARDED);
            else p.sendMessage("You cannot drop an item while casting.");
            return false;
        }
        if(!p.isInsideRadius2D(x,y,0,DROP_RANGE)||Math.Abs(z-p.Z)>DROP_HEIGHT){p.sendPacket(M.YOU_CANNOT_DISCARD_SOMETHING_THAT_FAR_AWAY_FROM_YOU);return false;}
        if(i.Worn)TakeOff(p,i.Slot,false);
        if(p.P.Bag.Take(i,count) is not {} part)return false;
        p.sendPacket(new SystemMessage(M.YOU_HAVE_DROPPED_S1).addItemName(part.Id));
        _=new DroppedItem(p,part,new Location(x,y,z));
        p.Changed();return true;
    }
    internal static bool Destroy(Player p,int oid,long count)
    {
        if(count<1){p.sendPacket(M.YOU_CANNOT_DESTROY_IT_BECAUSE_THE_NUMBER_IS_INCORRECT);return false;}
        if(Occupied(p)){p.sendPacket(M.WHILE_OPERATING_A_PRIVATE_STORE_OR_WORKSHOP_YOU_CANNOT_DISCARD_DESTROY_OR_TRADE_AN_ITEM);return false;}
        if(Barred(p))return false;
        var i=p.P.Bag.Find(oid);
        if(i?.T is not {} t||p.isCastingNow()&&p.Casting?.getItemConsumeId()==i.Id||p.Desk.Scroll==i||p.Desk.Stone==i){p.sendPacket(M.THIS_ITEM_CANNOT_BE_DISCARDED);return false;}
        if(!GeneralConfig.DESTROY_ALL_ITEMS&&(!p.isGM()&&(!t.Destroyable||i.Augment!=0&&!PlayerConfig.ALT_ALLOW_AUGMENT_DESTROY)||Curses.Is(i.Id))){p.sendPacket(t.Heroic?M.HERO_WEAPONS_CANNOT_BE_DESTROYED:M.THIS_ITEM_CANNOT_BE_DISCARDED);return false;}
        if(!t.isStackable()&&count>1)return false;
        if(Tied(p,i)){p.sendPacket(M.AS_YOUR_PET_IS_CURRENTLY_OUT_ITS_SUMMONING_ITEM_CANNOT_BE_DESTROYED);return false;}
        count=Math.Min(count,i.Count);
        if(i.Worn)TakeOff(p,i.Slot);
        if(p.P.Bag.Take(i,count)==null)return false;
        p.sendPacket(count>1?new SystemMessage(M.S2_S1_HAS_DISAPPEARED).addItemName(i.Id).addLong(count):new SystemMessage(M.S1_HAS_DISAPPEARED).addItemName(i.Id));
        p.Changed();return true;
    }
    internal static bool Crystallize(Player p,int oid,long count)
    {
        if(count<1)return false;
        if(p.Stall!=null||Barter.Of(p)!=null){p.sendPacket(M.WHILE_OPERATING_A_PRIVATE_STORE_OR_WORKSHOP_YOU_CANNOT_DISCARD_DESTROY_OR_TRADE_AN_ITEM);return false;}
        int skill=p.getSkillLevel(CRYSTALLIZE);
        if(skill<=0){p.sendPacket(M.YOU_MAY_NOT_CRYSTALLIZE_THIS_ITEM_YOUR_CRYSTALLIZATION_SKILL_LEVEL_IS_TOO_LOW);return false;}
        if(Barred(p))return false;
        var i=p.P.Bag.Find(oid);
        if(i?.T is not {} t||t.Heroic||i.Augment!=0&&!PlayerConfig.ALT_ALLOW_AUGMENT_DESTROY||!Movable(p,i)||i.Mana>=0||i.Expires>0||t.Crystals<=0||t.CrystalId==0)return false;
        if(skill<=t.BaseGrade switch{"C"=>1,"B"=>2,"A"=>3,"S"=>4,_=>0}){p.sendPacket(M.YOU_MAY_NOT_CRYSTALLIZE_THIS_ITEM_YOUR_CRYSTALLIZATION_SKILL_LEVEL_IS_TOO_LOW);return false;}
        int crystals=t.CrystalsAt(i.Enchant);
        if(i.Worn)TakeOff(p,i.Slot);
        if(p.P.Bag.Take(i,Math.Min(count,i.Count))==null)return false;
        p.sendPacket(new SystemMessage(M.S1_HAS_BEEN_CRYSTALLIZED).addItemName(i.Id));
        p.addItem(ItemProcessType.COMPENSATE,t.CrystalId,crystals,p,false);
        p.sendPacket(new SystemMessage(M.YOU_HAVE_EARNED_S2_S1_S).addItemName(t.CrystalId).addLong(crystals));
        return true;
    }

    // Merchants
    /// <summary>The merchant whose counter is open, provided it is still in reach.</summary>
    static Npc? Merchant(Player p,int list)=>p.Counter is {Npc:{} npc} c&&c.List==list&&npc.Present&&npc.InstanceId==p.InstanceId&&npc.isInsideRadius3D(p,INTERACTION+50)?npc:null;
    /// <summary>Whether goods can change hands: at the merchant, or in the shop of the staff.</summary>
    static bool Trading(Player p,int list)=>p.Counter is {Npc:null} c?c.List==list&&Direct(p,list):Merchant(p,list)!=null;
    /// <summary>Shops without a merchant: those of the staff and the one on the community board.</summary>
    internal static bool Direct(Player p,int list)=>p.isGM()||list==Boards.SHOP&&Boards.Sells(p);
    internal static long SellPrice(ItemStack i)=>MerchantZeroSellPriceConfig.MERCHANT_ZERO_SELL_PRICE?0:(i.T?.getReferencePrice()??0)/2;
    /// <summary>The selling half of a shop window: goods to sell and goods to take back.</summary>
    internal static byte[] SellWindow(Player p,bool done)
    {
        var goods=Available(p,false,false).Where(Sellable).ToArray();var back=p.Desk.Refund.Items;
        return WorldPackets.Extended(ServerPackets.EX_BUY_SELL_LIST,[1,(short)goods.Length,..goods.SelectMany(i=>(object[])[..WorldPackets.Entry(i),SellPrice(i)]),
            (short)back.Count,..back.SelectMany((i,n)=>(object[])[..WorldPackets.Entry(i),n,SellPrice(i)*i.Count]),done]);
    }
    internal static bool Sell(Player p,int list,(int Oid,int Id,long Count)[] rows)
    {
        if(!PlayerConfig.ALT_GAME_KARMA_PLAYER_CAN_SHOP&&p.getKarma()>0||rows.Length==0||rows.Any(r=>r.Oid<1||r.Id<1||r.Count<1)||!Trading(p,list))return false;
        long total=0;var goods=new List<(ItemStack Item,long Count)>();
        foreach(var (oid,_,count) in rows)
        {
            if(Pick(p,oid,count) is not {} i||!Sellable(i)||i.Worn||goods.Any(g=>g.Item==i))continue;
            long price=SellPrice(i);
            if(price>0&&Inventory.MAX_ADENA/count<price||(total+=price*count)>Inventory.MAX_ADENA-p.getAdena()){p.sendPacket(M.YOU_HAVE_EXCEEDED_YOUR_OUT_OF_POCKET_ADENA_LIMIT);return false;}
            goods.Add((i,count));
        }
        var back=p.Desk.Refund;
        foreach(var (i,count) in goods)if(p.P.Bag.Take(i,count) is {} part)
        {
            if(!GeneralConfig.ALLOW_REFUND)continue;
            back.Put(part);
            while(back.Items.Count>Desk.REFUND_SIZE)back.Take(back.Items[0],back.Items[0].Count);
        }
        p.addAdena(ItemProcessType.SELL,total,null,false);p.Changed();
        p.Post(SellWindow(p,true));p.sendPacket(M.THE_TRANSACTION_IS_COMPLETE);return true;
    }
    internal static bool TakeBack(Player p,int list,int[] places)
    {
        var goods=p.Desk.Refund.Items.ToArray();
        if(!GeneralConfig.ALLOW_REFUND||places.Length==0||goods.Length==0||!Trading(p,list)||places.Any(i=>(uint)i>=goods.Length)||places.Distinct().Count()!=places.Length)return false;
        var wanted=places.Select(i=>goods[i]).ToArray();
        if(!Fits(p,wanted.Select(i=>(i,i.Count))))return false;
        if(!p.reduceAdena(ItemProcessType.FEE,wanted.Sum(i=>SellPrice(i)*i.Count),null,false)){p.sendPacket(M.YOU_DO_NOT_HAVE_ENOUGH_ADENA);return false;}
        foreach(var i in wanted)if(p.Desk.Refund.Take(i,i.Count) is {} back)p.P.Bag.Put(back);
        p.Changed();p.Post(SellWindow(p,true));return true;
    }
    /// <summary>Places a set of items needs in a bag that may already hold piles of them.</summary>
    internal static int Places(Bag bag,IEnumerable<(ItemStack Item,long Count)> goods)
    {
        var seen=new HashSet<int>();int n=0;
        foreach(var (i,_) in goods)if(!ItemStack.Stackable(i.Id)||seen.Add(i.Id)&&!bag.ContainsKey(i.Id))n++;
        return n;
    }
    /// <summary>Whether the character can carry these on top; says why not.</summary>
    internal static bool Fits(Player p,IEnumerable<(ItemStack Item,long Count)> goods)
    {
        var all=goods.ToArray();
        if(!p.getInventory().validateWeight(all.Sum(g=>(g.Item.T?.getWeight()??0)*g.Count))){p.sendPacket(M.YOU_HAVE_EXCEEDED_THE_WEIGHT_LIMIT);return false;}
        if(!p.getInventory().validateCapacity(Places(p.P.Bag,all))){p.sendPacket(M.YOUR_INVENTORY_IS_FULL);return false;}
        foreach(var g in all.GroupBy(g=>g.Item.Id))
            if(g.Sum(x=>(decimal)x.Count)+p.P.Bag.GetValueOrDefault(g.Key)>(g.Key==57?Inventory.MAX_ADENA:long.MaxValue)){p.sendPacket(M.YOU_HAVE_EXCEEDED_THE_QUANTITY_THAT_CAN_BE_INPUTTED);return false;}
        return true;
    }

    // Wear and tear
    /// <summary>One minute of a shadow item's life. At nothing left it breaks.</summary>
    static void Wane(Player p,ItemStack i)
    {
        if(i.Mana<0)return;
        i.Mana=Math.Max(0,i.Mana-1);i.WaneAt=GameWorld.Now+60000;
        M? note=i.Mana switch{10=>M.S1_S_REMAINING_MANA_IS_NOW_10,5=>M.S1_S_REMAINING_MANA_IS_NOW_5,1=>M.S1_S_REMAINING_MANA_IS_NOW_1_IT_WILL_DISAPPEAR_SOON,0=>M.S1_S_REMAINING_MANA_IS_NOW_0_AND_THE_ITEM_HAS_DISAPPEARED,_=>null};
        if(note is {} id)p.sendPacket(new SystemMessage(id).addItemName(i.Id));
        if(i.Mana==0){if(i.Worn)TakeOff(p,i.Slot,false);p.P.Bag.Take(i,i.Count);}
        p.Changed();
    }
    /// <summary>Runs once a second: shadow items fade, rented items leave, and gear the character lost the right to comes off.</summary>
    internal static void Upkeep(Player p)
    {
        if(GameWorld.Now<p.Desk.NextUpkeep||!p.Present)return;
        p.Desk.NextUpkeep=GameWorld.Now+1000;
        var bag=p.P.Bag;long time=GameWorld.Millis;
        foreach(var i in bag.Items.ToArray())
        {
            if(i.Mana>=0&&i.Worn)
            {
                if(i.WaneAt==0)i.WaneAt=GameWorld.Now+60000;else if(GameWorld.Now>=i.WaneAt)Wane(p,i);
            }
            if(i.Expires>0&&time>=i.Expires&&bag.Find(i.Oid)==i)
            {
                if(i.Worn)TakeOff(p,i.Slot,false);
                bag.Take(i,i.Count);p.sendPacket(M.THE_LIMITED_TIME_ITEM_HAS_DISAPPEARED_BECAUSE_THE_REMAINING_TIME_RAN_OUT);p.Changed();
            }
        }
        foreach(var i in p.P.Warehouse.Items.Where(i=>i.Expires>0&&time>=i.Expires).ToArray())p.P.Warehouse.Take(i,i.Count);
        string standing=$"{p.getClassId()}/{p.P.ClanId}/{p.getClan()?.Level}/{p.getClan()?.Castle}/{p.isClanLeader()}/{p.isHero()}/{p.isNoble()}";
        if(standing==p.Desk.Standing)return;
        p.Desk.Standing=standing;
        foreach(var i in bag.Wearing.ToArray())
            if(i.Worn&&i.T is {} t&&!ItemConditions.Meets(p,t,false))TakeOff(p,i.Slot);
    }

    // Try-on
    static long WEAR_PRICE=>GeneralConfig.WEAR_PRICE;
    internal static void TryOnWindow(Player p,Npc npc,int list)
    {
        if(!GeneralConfig.ALLOW_WEAR||BuyList.Stocked(npc,list) is not {} goods){p.sendPacket(ActionFailed.STATIC_PACKET);return;}
        int skill=GearSheet.Expertise(p.getLevel());
        var shown=goods.Select(g=>ItemData.getInstance().getTemplate(g)).Where(t=>t is {Equipable:true}&&t.GradeLevel<=skill).ToArray();
        p.Counter=(npc,list);
        p.Post(Packet((int)ServerPackets.SHOP_PREVIEW_LIST,[(byte)0xC0,(byte)0x13,(byte)0,(byte)0,p.getAdena(),list,(short)shown.Length,
            ..shown.SelectMany(t=>new object[]{t!.Id,(short)t.getType2(),unchecked((short)t.getBodyPart()),WEAR_PRICE})]));
    }
    static readonly int[] previewOrder=[Doll.UNDER,Doll.REAR,Doll.LEAR,Doll.NECK,Doll.RFINGER,Doll.LFINGER,Doll.HEAD,Doll.RHAND,Doll.LHAND,Doll.GLOVES,Doll.CHEST,Doll.LEGS,Doll.FEET,Doll.CLOAK,Doll.RHAND,Doll.HAIR,Doll.HAIR2,Doll.RBRACELET,Doll.LBRACELET];
    internal static bool TryOn(Player p,int list,int[] ids)
    {
        if(!GeneralConfig.ALLOW_WEAR||ids.Length==0||Merchant(p,list) is not {} npc||BuyList.Stocked(npc,list) is not {} goods||ids.Any(i=>!goods.Contains(i)))return false;
        var worn=new int[Doll.TOTAL];
        int n=0;
        foreach(int id in ids)
        {
            if(ItemData.getInstance().getTemplate(id) is not {Equipable:true} t||Part.Slot(t.getBodyPart()) is not (>=0 and var slot)||!SuitsRace(p,t))continue;
            if(worn[slot]!=0){p.sendPacket(M.YOU_CAN_NOT_TRY_THOSE_ITEMS_ON_AT_THE_SAME_TIME);return false;}
            worn[slot]=id;n++;
        }
        if(n==0)return false;
        if(!p.reduceAdena(ItemProcessType.FEE,n*WEAR_PRICE,npc,false)){p.sendPacket(M.YOU_DO_NOT_HAVE_ENOUGH_ADENA);return false;}
        p.Post(Packet((int)ServerPackets.SHOP_PREVIEW_INFO,Doll.TOTAL,previewOrder.Select(s=>worn[s]).ToArray()));
        p.Desk.PreviewUntil=GameWorld.Now+GeneralConfig.WEAR_DELAY*1000L;
        ThreadPool.schedule(()=>{if(p.Present){p.sendPacket(M.YOU_ARE_NO_LONGER_TRYING_ON_EQUIPMENT_2);p.Changed();}},GeneralConfig.WEAR_DELAY*1000L);
        return true;
    }
}
/// <summary>Soulshots, spiritshots and the ammunition of bows and crossbows.</summary>
internal static class Shots
{
    internal const int SOUL=1,SPIRIT=2,BLESSED=4,FISH=8;
    static ItemStack? Weapon(Player p)=>p.P.Bag.Worn(Doll.RHAND) is {T:{} t} w&&t.isWeapon()?w:null;
    internal static bool Charged(Player p,int kind)=>Weapon(p) is {} w&&(w.Shots&kind)!=0;
    /// <summary>Uses a charge up. False when there was none.</summary>
    internal static bool Spend(Player p,int kind)
    {
        if(Weapon(p) is not {} w||(w.Shots&kind)==0)return false;
        w.Shots&=~kind;return true;
    }
    /// <summary>Loads the weapon by hand or by the automatic setting, which keeps quiet about everything but success.</summary>
    internal static bool Load(Player p,ItemStack shot,int kind)
    {
        if(shot.T is not {} t)return false;
        bool soul=kind==SOUL,fish=kind==FISH,auto=p.Desk.AutoShots.Contains(shot.Id);
        var w=Weapon(p);
        bool Say(M id){if(!auto)p.sendPacket(id);return false;}
        if(kind==BLESSED&&p.isInOlympiadMode()&&OlympiadConfig.OLYMPIAD_DISABLE_BLESSED_SPIRITSHOTS)return Say(M.YOU_CANNOT_USE_THAT_ITEM_IN_A_GRAND_OLYMPIAD_MATCH);
        if(fish)
        {
            if(w?.T!.GearType!="FISHINGROD"||(w.Shots&FISH)!=0)return false;
            if(w.T!.BaseGrade!=t.BaseGrade){p.sendPacket(M.THAT_IS_THE_WRONG_GRADE_OF_SOULSHOT_FOR_THAT_FISHING_POLE);return false;}
            if(p.P.Bag.Take(shot,1)==null)return false;
            w.Shots|=FISH;Show(p,t);p.Changed();return true;
        }
        int need=w?.T!.Field(soul?"soulshots":"spiritshots")??0;
        if(w==null||need==0)return Say(soul?M.CANNOT_USE_SOULSHOTS:M.YOU_MAY_NOT_USE_SPIRITSHOTS);
        if(soul&&w.T!.BaseGrade!=t.BaseGrade)return Say(M.THE_SOULSHOT_YOU_ARE_ATTEMPTING_TO_USE_DOES_NOT_MATCH_THE_GRADE_OF_YOUR_EQUIPPED_WEAPON);
        if((w.Shots&kind)!=0)return false;
        if(!soul&&w.T!.BaseGrade!=t.BaseGrade)return Say(M.YOUR_SPIRITSHOT_DOES_NOT_MATCH_THE_WEAPON_S_GRADE);
        // Some weapons are sparing: "19,1" uses one shot instead of the usual number 19 times in a hundred.
        if(soul&&w.T!.Text("reduced_soulshot").Split(',') is [var chance,var few]&&int.Parse(few)>0&&Rnd.get(100)<int.Parse(chance))need=int.Parse(few);
        if(p.P.Bag.Take(shot,need)==null)
        {
            if(!StopAuto(p,shot.Id))p.sendPacket(soul?M.YOU_DO_NOT_HAVE_ENOUGH_SOULSHOTS_FOR_THAT:M.YOU_DO_NOT_HAVE_ENOUGH_SPIRITSHOT_FOR_THAT);
            return false;
        }
        w.Shots|=kind;
        p.sendPacket(soul?M.YOUR_SOULSHOTS_ARE_ENABLED:M.YOUR_SPIRITSHOT_HAS_BEEN_ENABLED);
        Show(p,t);p.Changed();return true;
    }
    static void Show(Player p,ItemTemplate t){if(t.Skills is [var glow,..])p.broadcastPacket(new MagicSkillUse(p,p,glow.Id,glow.Level,0,0));}
    /// <summary>The automatic setting: refills whatever the last blow or spell used up.</summary>
    internal static void Recharge(Player p,bool physical,bool magic)
    {
        foreach(int id in p.Desk.AutoShots.ToArray())
        {
            if(p.P.Bag.Any(id) is not {T:{} t} shot){p.Desk.AutoShots.Remove(id);continue;}
            if(t.getHandlerName() switch{"SoulShots"=>physical?SOUL:0,"SpiritShot"=>magic?SPIRIT:0,"BlessedSpiritShot"=>magic?BLESSED:0,_=>0} is >0 and var kind)Load(p,shot,kind);
        }
    }
    /// <summary>Loads a soulshot, if there is none in the weapon, before a blow or a skill begins. The client drops the glow of a shot that is loaded while the arm swings.</summary>
    internal static void Ready(Creature who)
    {
        who.ReloadAt=0;
        if(who is Player p)Recharge(p,true,false);else if(who is Summon s)BeastShots.Recharge(s.Owner,true,false);else if(who is Npc{T.Look:not null} n)Fakes.Load(n,false);
    }
    /// <summary>The next soulshot is loaded once the swing is over (Java onAttackFinish).</summary>
    internal static void ReadyAfter(Creature who,int ms)
    {
        who.ReloadAt=GameWorld.Now+ms;
        ThreadPool.schedule(()=>{if(who.ReloadAt!=0&&GameWorld.Now>=who.ReloadAt&&who.Present&&!who.isDead())Ready(who);},ms);
    }
    /// <summary>Whether a weapon blow is critical; the rate is in thousandths and never above one half.</summary>
    internal static bool Critical(double rate)=>Rnd.get(1000)<Math.Min(PlayerConfig.MAX_PCRIT_RATE,rate);
    /// <summary>Lets the caster's charges work on everything one skill does, then uses them up and refills them.</summary>
    internal static void Empowered(Creature who,Skill skill,Action apply)
    {
        if(who is Summon s&&!skill.isStatic())
        {
            bool spell=skill.isMagic();
            s.Boost=(!spell&&skill.Has("PhysicalDamage","PhysicalSoulDamage","EnergyDamage","PhysicalDamageHpLink","FatalBlow","Backstab","SoulBlow")&&BeastShots.Spend(s,SOUL),!spell?1:BeastShots.Spend(s,BLESSED)?4:BeastShots.Spend(s,SPIRIT)?2:1);
            try{apply();}
            finally{s.Boost=(false,1);}
            BeastShots.Recharge(s.Owner,!spell,spell);return;
        }
        if(who is Npc{T.Look:not null} n&&!skill.isStatic())
        {
            bool spell=skill.isMagic();Fakes.Load(n,spell);
            n.Boost=(!spell&&n.SoulLit&&skill.Has("PhysicalDamage","PhysicalSoulDamage","EnergyDamage","PhysicalDamageHpLink","FatalBlow","Backstab","SoulBlow"),spell&&n.SpiritLit?2:1);
            try{apply();}
            finally{n.Boost=(false,1);}
            if(spell)n.SpiritLit=false;else n.SoulLit=false;
            return;
        }
        if(who is not Player p||skill.isStatic()){apply();return;}
        bool magic=skill.isMagic(),soul=!magic&&skill.Has("PhysicalDamage","PhysicalSoulDamage","EnergyDamage","PhysicalDamageHpLink","FatalBlow","Backstab","SoulBlow")&&Spend(p,SOUL);
        int spirit=!magic?1:Spend(p,BLESSED)?4:Spend(p,SPIRIT)?2:1;
        p.Boost=(soul,spirit);
        try{apply();}
        finally{p.Boost=(false,1);}
        Recharge(p,!magic,magic);
    }
    static byte[] Switch(int id,int on)=>WorldPackets.Extended(ServerPackets.EX_AUTO_SOULSHOT,id,on);
    /// <summary>The client forgets which shots glow whenever its key bar is sent again.</summary>
    internal static void Resend(Player p){foreach(int id in p.Desk.AutoShots)p.Post(Switch(id,1));}
    internal static bool StopAuto(Player p,int id)
    {
        if(!p.Desk.AutoShots.Remove(id))return false;
        p.Post(Switch(id,0));p.sendPacket(new SystemMessage(M.THE_AUTOMATIC_USE_OF_S1_HAS_BEEN_DEACTIVATED).addItemName(id));return true;
    }
    internal static void Auto(Player p,int id,int on)
    {
        if(p.Stall!=null||Barter.Asked(p)||p.isDead()||p.P.Bag.Any(id) is not {T:{} t} shot)return;
        if(on==0)
        {
            if(!StopAuto(p,id)){p.Post(Switch(id,0));p.sendPacket(new SystemMessage(M.THE_AUTOMATIC_USE_OF_S1_HAS_BEEN_DEACTIVATED).addItemName(id));}
            return;
        }
        if(on!=1||t.getHandlerName() is "FishShots")return;
        if(t.getHandlerName() is "BeastSoulShot" or "BeastSpiritShot")
        {
            if(!p.hasSummon()){p.sendPacket(M.YOU_DO_NOT_HAVE_A_SERVITOR_OR_PET_AND_THEREFORE_CANNOT_USE_THE_AUTOMATIC_USE_FUNCTION);return;}
        }
        else if(t.getHandlerName() is not ("SoulShots" or "SpiritShot" or "BlessedSpiritShot"))return;
        else if(Weapon(p)?.T!.BaseGrade!=t.BaseGrade)
            p.sendPacket(t.getHandlerName()=="SoulShots"?M.THE_SOULSHOT_YOU_ARE_ATTEMPTING_TO_USE_DOES_NOT_MATCH_THE_GRADE_OF_YOUR_EQUIPPED_WEAPON:M.YOUR_SPIRITSHOT_DOES_NOT_MATCH_THE_WEAPON_S_GRADE);
        p.Desk.AutoShots.Add(id);p.Post(Switch(id,1));
        p.sendPacket(new SystemMessage(M.THE_AUTOMATIC_USE_OF_S1_HAS_BEEN_ACTIVATED).addItemName(id));
        Recharge(p,true,true);BeastShots.Recharge(p,true,true);
    }

    /// <summary>What a heal gains from magic power, which shots and the grade of the weapon multiply.</summary>
    internal static double Healing(Player p,Skill skill)
    {
        int spirit=p.Boost.Spirit;
        if(spirit>1&&p.isMageClass())return skill.getMpConsume()*(spirit==4?2.4:1)+Math.Sqrt((double)spirit*p.getMAtk());
        int grade=Weapon(p)?.T!.GradeLevel switch{7=>4,6=>2,_=>1};
        return Math.Sqrt((spirit==4?grade*4:Weapon(p)==null&&spirit==1?1:grade+(spirit==2?1:0))*(double)p.getMAtk());
    }

    // Bows
    internal static bool Shoots(Player p)=>Weapon(p)?.T!.GearType is "BOW" or "CROSSBOW";
    /// <summary>Distance at which the weapon in hand still hits, measured between the edges of both bodies.</summary>
    internal static int Reach(Progress p)=>Math.Max(40,(int)(p.Shape is {} form&&(form.Of(p.Female)?.Own("pAtkRange",p.Level)is >0 and var own?own:form.UsesWeapon?0:40) is >0 and var limb?limb:p.Bag.Worn(Doll.RHAND)?.T?.Stat("pAtkRange",40)??40));
    /// <summary>Everything a blow costs before it is struck: arrows and the mana of the bow. False when there is not enough.</summary>
    internal static bool Draw(Player p)
    {
        if(Weapon(p) is not {T:{} t}||t.GearType is not ("BOW" or "CROSSBOW"))return true;
        bool bolts=t.GearType=="CROSSBOW";var bag=p.P.Bag;
        if(bag.Worn(Doll.LHAND) is not {} load)
        {
            load=bag.Items.FirstOrDefault(i=>i.T is {} a&&a.EtcType==(bolts?"BOLT":"ARROW")&&a.BaseGrade==t.BaseGrade);
            if(load==null){p.sendPacket(bolts?M.NOT_ENOUGH_BOLTS:M.YOU_HAVE_RUN_OUT_OF_ARROWS);return false;}
            bag.Load(load);
        }
        int mana=t.Field("mp_consume");
        if(t.Text("reduced_mp_consume").Split(',') is [var chance,var less]&&int.Parse(less)>0&&Rnd.get(100)<int.Parse(chance))mana=int.Parse(less);
        if(p.getCurrentMp()<mana){p.sendPacket(M.NOT_ENOUGH_MP);return false;}
        if(mana>0)p.setCurrentMp(p.getCurrentMp()-mana);
        bag.Take(load,1);p.Changed();
        if(bolts)p.sendPacket(M.YOUR_CROSSBOW_IS_PREPARING_TO_FIRE);
        const int RED=1;int pause=Pause(p);p.Post(Packets.SetupGauge(p.ObjectId,RED,pause,pause));
        return true;
    }
    /// <summary>How long a bow or crossbow needs from one shot to the next; the swing itself may take longer.</summary>
    internal static int Pause(Player p)=>p.Template is {} form&&form.AttackType is not("BOW" or "CROSSBOW")?0:Weapon(p)?.T is {} t&&t.GearType is "BOW" or "CROSSBOW"?(int)(Weapon(p)!.T!.Field("reuse_delay")*333.0/Math.Max(1,p.getPAtkSpd())):0;
    /// <summary>What the attack packet shows: whether shots were used and of which grade. S80 and S84 count as S (Java getCrystalTypePlus): the client has no light for higher numbers.</summary>
    internal static byte Mark(Player p,bool used)=>used?(byte)(16|Math.Min(5,Weapon(p)?.T!.GradeLevel??0)):(byte)0;

    // Skills that weapons and augmentations set off
    static IEnumerable<(Skill Skill,double Chance,string When)> Triggers(Player p)
    {
        if(Weapon(p) is not {T:{} t})yield break;
        foreach(var s in t.Triggers)if(s.Skill.getSkill() is {} k)yield return (k,s.Chance,s.When=="ON_CRITICAL_SKILL"?"critical_skill":"magic_skill");
        foreach(var i in p.P.Bag.Wearing.ToArray())
            if((i.Augment!=0||i.Enchant>0)&&i.T?.GradeLevel<=GearSheet.Expertise(p.getLevel()))
                foreach(var o in GearData.OptionsOf(i))foreach(var s in o.Triggers)if(s.Skill.getSkill() is {} k)yield return (k,s.Chance,s.When);
    }
    static void Fire(Player p,Creature on,string when,Skill? cause)
    {
        foreach(var (skill,chance,at) in Triggers(p).ToArray())
            if(at==when&&!on.isDead()&&(cause==null||cause.isBad()==skill.isBad())&&(!PlayerConfig.ALT_VALIDATE_TRIGGER_SKILLS||!skill.isBad()||!on.isPlayable()||on!=p&&!Outlaws.Peaceful(p,on)&&on.asPlayer()?.isAutoAttackable(p)==true)&&Rnd.nextDouble()*100<chance)SkillCaster.triggerCast(p,skill.isBad()?on:null,skill);
    }
    internal static void Struck(Player p,Creature on,bool critical)=>Fire(p,on,critical?"critical_skill":"attack_skill",null);
    internal static void Spelled(Player p,Creature on,Skill cause){if(cause.isMagic()&&!cause.isToggle())Fire(p,on,"magic_skill",cause);}
}
