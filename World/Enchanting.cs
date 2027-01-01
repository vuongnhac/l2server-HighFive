using System.Globalization;
using System.Xml.Linq;
using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>Enchant scrolls and the bonus items that go with them.</summary>
internal static class Enchanting
{
    const int FIREWORK=5965,PATIENCE=2000,ENDLESS=65535;
    /// <param name="Items">The only items this scroll works on, each with its group of chances. Empty for ordinary scrolls.</param>
    sealed record Tool(int Id,string Grade,int Max,double Bonus,int Group,HashSet<int> Items)
    {
        string Kind=>ItemData.getInstance().getTemplate(Id)!.EtcType;
        internal bool ForWeapons=>Kind is "ANCIENT_CRYSTAL_ENCHANT_WP" or "BLESS_SCRL_ENCHANT_WP" or "SCRL_ENCHANT_WP" or "SCRL_INC_ENCHANT_PROP_WP";
        internal bool Blessed=>Kind.StartsWith("BLESS_SCRL_");
        internal bool Safe=>Kind.StartsWith("ANCIENT_CRYSTAL_");
        internal bool Suits(ItemStack i)=>i.T is {} t&&Improvable(t)&&(t.getType2() switch{0=>ForWeapons,1 or 2=>!ForWeapons,_=>false})&&(Max==0||i.Enchant<Max)&&t.BaseGrade==Grade;
    }
    static XElement Data(string file)=>XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data",file));
    static readonly Table<(Dictionary<int,Tool> Scrolls,Dictionary<int,Tool> Supports,HashSet<int> Reserved)> tools=new(()=>
    {
        var x=Data("EnchantItemData.xml");
        Tool Read(XElement e)=>new((int)e.Attribute("id")!,(string?)e.Attribute("targetGrade")??"NONE",(int?)e.Attribute("maxEnchant")??ENDLESS,(double?)e.Attribute("bonusRate")??0,(int?)e.Attribute("scrollGroupId")??0,
            e.Elements("item").Select(i=>(int)i.Attribute("id")!).ToHashSet());
        var scrolls=x.Elements("enchant").Select(Read).ToDictionary(t=>t.Id);
        return (scrolls,x.Elements("support").Select(Read).ToDictionary(t=>t.Id),scrolls.Values.SelectMany(s=>s.Items).ToHashSet());
    });
    sealed record Row(string Group,int Mask,bool? Magic,int Item);
    static readonly Table<(Dictionary<string,(int From,int To,double Chance)[]> Rates,Dictionary<int,Row[]> Groups)> chances=new(()=>
    {
        var x=Data("EnchantItemGroups.xml");
        (int,int,double) Range(XElement e){var r=((string)e.Attribute("enchant")!).Split('-');return (int.Parse(r[0]),int.Parse(r[^1]),double.Parse((string)e.Attribute("chance")!,CultureInfo.InvariantCulture));}
        return (x.Elements("enchantRateGroup").ToDictionary(g=>(string)g.Attribute("name")!,g=>g.Elements("current").Select(Range).ToArray()),
            x.Elements("enchantScrollGroup").ToDictionary(g=>(int)g.Attribute("id")!,g=>g.Elements("enchantRate").SelectMany(r=>r.Elements("item").Select(i=>
                new Row((string)r.Attribute("group")!,Mask((string?)i.Attribute("slot")),(bool?)i.Attribute("magicWeapon"),(int?)i.Attribute("itemId")??0))).ToArray()));
    });
    static int Mask(string? slot)=>slot switch
    {
        null=>0,"lhand"=>Part.L_HAND,"rhand"=>Part.R_HAND,"lrhand"=>Part.LR_HAND,"head"=>Part.HEAD,"chest"=>Part.CHEST,"legs"=>Part.LEGS,"feet"=>Part.FEET,"gloves"=>Part.GLOVES,"neck"=>Part.NECK,"rear;lear"=>Part.LR_EAR,
        "rfinger;lfinger"=>Part.LR_FINGER,"belt"=>Part.BELT,"shirt"=>Part.UNDERWEAR,"fullarmor"=>Part.FULL_ARMOR,_=>throw new InvalidDataException("Unknown slot "+slot)
    };
    static readonly HashSet<int> never=[..Enumerable.Range(7816,16),13293,13294,13296];
    static bool Improvable(ItemTemplate t)=>t.Enchantable&&!never.Contains(t.Id);
    /// <summary>Per cent, or -1 when no rule covers the item.</summary>
    static double Chance(Tool scroll,ItemStack i)
    {
        var t=i.T!;
        if(!chances.Value.Groups.TryGetValue(scroll.Group,out var rows))return -1;
        var row=rows.FirstOrDefault(r=>(r.Item==0||r.Item==t.Id)&&(r.Mask==0||(t.getBodyPart()&r.Mask)!=0)&&(r.Magic==null||r.Magic==t.MagicWeapon));
        if(row==null||!chances.Value.Rates.TryGetValue(row.Group,out var rates))return -1;
        foreach(var (from,to,chance) in rates)if(i.Enchant>=from&&i.Enchant<=to)return chance;
        return rates[^1].Chance;
    }
    static bool Works(Tool scroll,ItemStack i,Tool? support)
    {
        if(scroll.Items.Count>0?!scroll.Items.Contains(i.Id):tools.Value.Reserved.Contains(i.Id))return false;
        if(support!=null&&(scroll.Blessed||!support.Suits(i)||support.ForWeapons!=scroll.ForWeapons))return false;
        return scroll.Suits(i);
    }
    static Tool? Scroll(ItemStack? i)=>i==null?null:tools.Value.Scrolls.GetValueOrDefault(i.Id);
    static ItemStack? Here(Player p,ItemStack? i)=>i!=null&&p.P.Bag.Find(i.Oid)==i?i:null;
    static void Result(Player p,int how,int crystal=0,long count=0)=>p.Post(Packet((int)ServerPackets.ENCHANT_RESULT,how,crystal,count));
    internal static bool Stop(Player p,M? why=null){if(why is {} id)p.sendPacket(id);p.Desk.EndEnchant();Result(p,2);return true;}

    /// <summary>Using a scroll asks for the item to improve.</summary>
    internal static bool Begin(Player p,ItemStack scroll)
    {
        if(p.isMounted()){p.sendPacket(M.INAPPROPRIATE_ENCHANT_CONDITIONS);return false;}
        if(p.isCastingNow())return false;
        if(p.Desk.Enchanting){p.sendPacket(M.ANOTHER_ENCHANTMENT_IS_IN_PROGRESS_PLEASE_COMPLETE_THE_PREVIOUS_TASK_THEN_TRY_AGAIN);return false;}
        p.Desk.Scroll=scroll;p.Desk.Support=null;
        p.Post(Packet((int)ServerPackets.CHOOSE_INVENTORY_ITEM,scroll.Id));p.sendPacket(M.SELECT_ITEM_TO_ENCHANT);return true;
    }
    internal static bool Lay(Player p,int oid)
    {
        if(p.Desk.Enchanting||Here(p,p.Desk.Scroll) is not {} scroll||p.P.Bag.Find(oid) is not {} item)return false;
        if(Scroll(scroll) is not {} tool||!Works(tool,item,null))
        {
            p.sendPacket(M.DOES_NOT_FIT_STRENGTHENING_CONDITIONS_OF_THE_SCROLL);p.Desk.EndEnchant();
            p.Post(WorldPackets.Extended(ServerPackets.EX_PUT_ENCHANT_TARGET_ITEM_RESULT,0));return true;
        }
        p.Desk.EnchantSince=GameWorld.Now;p.Post(WorldPackets.Extended(ServerPackets.EX_PUT_ENCHANT_TARGET_ITEM_RESULT,oid));return true;
    }
    internal static bool LaySupport(Player p,int supportOid,int oid)
    {
        if(!p.Desk.Enchanting)return false;
        p.Desk.Support=null;
        if(p.P.Bag.Find(oid) is not {} item||Here(p,p.Desk.Scroll) is not {} scroll||p.P.Bag.Find(supportOid) is not {} support){p.sendPacket(M.INAPPROPRIATE_ENCHANT_CONDITIONS);return true;}
        if(Scroll(scroll) is not {} tool||tools.Value.Supports.GetValueOrDefault(support.Id) is not {} help||!Works(tool,item,help))
        {
            p.sendPacket(M.INAPPROPRIATE_ENCHANT_CONDITIONS);p.Post(WorldPackets.Extended(ServerPackets.EX_PUT_ENCHANT_SUPPORT_ITEM_RESULT,0));return true;
        }
        p.Desk.Support=support;p.Post(WorldPackets.Extended(ServerPackets.EX_PUT_ENCHANT_SUPPORT_ITEM_RESULT,supportOid));return true;
    }
    internal static bool Cancel(Player p)=>Stop(p);
    /// <summary>The decisive click: scroll and bonus item are used up, then the dice fall.</summary>
    internal static bool Finish(Player p,int oid)
    {
        if(oid==0)return false;
        if(ItemDesk.Occupied(p)){p.sendPacket(M.YOU_CANNOT_ENCHANT_WHILE_OPERATING_A_PRIVATE_STORE_OR_PRIVATE_WORKSHOP);p.Desk.EndEnchant();return true;}
        var bag=p.P.Bag;
        if(bag.Find(oid) is not {T:{} t} item||Here(p,p.Desk.Scroll) is not {} scroll)return Stop(p,M.YOU_HAVE_CANCELLED_THE_ENCHANTING_PROCESS);
        if(Scroll(scroll) is not {} tool)return false;
        var support=p.Desk.Support;Tool? help=null;
        if(support!=null&&(Here(p,support)==null||(help=tools.Value.Supports.GetValueOrDefault(support.Id))==null))return Stop(p,M.INAPPROPRIATE_ENCHANT_CONDITIONS);
        if(!Works(tool,item,help)||PlayerConfig.DISABLE_OVER_ENCHANTING&&tool.Max>0&&item.Enchant>=tool.Max||Chance(tool,item) is not (>=0 and var chance))return Stop(p,M.INAPPROPRIATE_ENCHANT_CONDITIONS);
        if(!p.Desk.Enchanting||GameWorld.Now-p.Desk.EnchantSince<PATIENCE)return Stop(p);
        p.Desk.EndEnchant();
        bag.Take(scroll,1);if(support!=null)bag.Take(support,1);
        bool lucky=100*Rnd.nextDouble()<Math.Min(chance+tool.Bonus+(help?.Bonus??0),100);
        p.Changed();
        if(lucky)
        {
            if(chance>0)item.Enchant++;
            Result(p,0);
            if(item.Enchant==(t.isArmor()?6:7)||!t.isArmor()&&item.Enchant==15)
            {
                p.broadcastPacket(new SystemMessage(M.C1_HAS_SUCCESSFULLY_ENCHANTED_A_S2_S3).addString(p.getName()).addInt(item.Enchant).addItemName(item.Id));
                if(SkillData.getInstance().getSkill(FIREWORK,1) is {} glow)p.broadcastPacket(new MagicSkillUse(p,glow.getId(),1,glow.getHitTime(),glow.getReuseDelay()));
            }
            return true;
        }
        if(tool.Safe){p.sendPacket(M.ENCHANT_FAILED_THE_ENCHANT_LEVEL_FOR_THE_CORRESPONDING_ITEM_WILL_BE_EXACTLY_RETAINED);Result(p,5);return true;}
        if(item.Worn)ItemDesk.TakeOff(p,item.Slot);
        if(tool.Blessed){p.sendPacket(M.THE_BLESSED_ENCHANT_FAILED_THE_ENCHANT_VALUE_OF_THE_ITEM_BECAME_0);item.Enchant=0;Result(p,3);return true;}
        bag.Take(item,item.Count);
        if(t.CrystalId==0||t.Crystals<=0){Result(p,4);return true;}
        int crystals=Math.Max(1,t.CrystalsAt(item.Enchant)-(t.Crystals+1)/2);
        bag.Add(t.CrystalId,crystals);
        p.sendPacket(new SystemMessage(M.YOU_HAVE_EARNED_S2_S1_S).addItemName(t.CrystalId).addLong(crystals));Result(p,1,t.CrystalId,crystals);return true;
    }
}
/// <summary>Attribute stones, crystals, jewels and energies, numbered fire, water, wind, earth, holy, dark.</summary>
internal static class Attributes
{
    static readonly string[] names=["FIRE","WATER","WIND","EARTH","HOLY","DARK"];
    static readonly string[] kinds=["STONE","ROUGH_ORE","CRYSTAL","JEWEL","ENERGY"];
    static readonly int[] levels=[3,3,6,9,12];
    static readonly double[] chance=[PlayerConfig.ENCHANT_CHANCE_ELEMENT_STONE,PlayerConfig.ENCHANT_CHANCE_ELEMENT_STONE,PlayerConfig.ENCHANT_CHANCE_ELEMENT_CRYSTAL,PlayerConfig.ENCHANT_CHANCE_ELEMENT_JEWEL,PlayerConfig.ENCHANT_CHANCE_ELEMENT_ENERGY];
    static readonly int[] weapon=[0,25,75,150,175,225,300,325,375,450,475,525,600],armor=[0,12,30,60,72,90,120,132,150,180,192,210,240];
    const int FIRST=20,NEXT=5,LAYER=6,MOST=3;
    static readonly Table<Dictionary<int,(int Element,int Kind)>> stones=new(()=>XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","ElementalAttributeData.xml")).Elements("item")
        .ToDictionary(e=>(int)e.Attribute("id")!,e=>(Array.IndexOf(names,(string)e.Attribute("elemental")!),Array.IndexOf(kinds,(string)e.Attribute("type")!))));
    internal static int Opposite(int element)=>element^1;
    internal static bool Begin(Player p,ItemStack stone)
    {
        if(p.isCastingNow()||!stones.Value.TryGetValue(stone.Id,out var s))return false;
        if(p.Desk.Enchanting){p.sendPacket(M.ANOTHER_ENCHANTMENT_IS_IN_PROGRESS_PLEASE_COMPLETE_THE_PREVIOUS_TASK_THEN_TRY_AGAIN);return false;}
        p.Desk.Stone=stone;
        p.Post(WorldPackets.Extended(ServerPackets.EX_CHOOSE_INVENTORY_ATTRIBUTE_ITEM,stone.Id,Enumerable.Range(0,6).Select(i=>i==s.Element?1:0).ToArray(),levels[s.Kind]));return true;
    }
    internal static bool Stop(Player p,M? why=null){p.Desk.Stone=null;if(why is {} id)p.sendPacket(id);return true;}
    internal static bool Apply(Player p,int oid)
    {
        if(oid==-1)return Stop(p,M.ATTRIBUTE_ITEM_USAGE_HAS_BEEN_CANCELLED);
        if(p.Stall!=null)return Stop(p,M.YOU_CANNOT_ADD_ELEMENTAL_POWER_WHILE_OPERATING_A_PRIVATE_STORE_OR_PRIVATE_WORKSHOP);
        if(Barter.Busy(p)){Barter.Cancel(p);p.sendMessage("You cannot add elemental power while trading.");return Stop(p);}
        if(p.P.Bag.Find(oid) is not {T:{} t} item||p.Desk.Stone is not {} stone||p.P.Bag.Find(stone.Oid)!=stone)return Stop(p,M.ATTRIBUTE_ITEM_USAGE_HAS_BEEN_CANCELLED);
        if(!t.Elementable)return Stop(p,M.ELEMENTAL_POWER_ENHANCER_USAGE_REQUIREMENT_IS_NOT_SUFFICIENT);
        var (element,kind)=stones.Value[stone.Id];
        // Armor takes the stone of one element to resist the opposite one.
        bool layer=t.isArmor();int slot=layer?Opposite(element):element;
        var guard=item.Defence();
        if(!layer&&item.Element>=0&&item.Element!=element||layer&&guard[slot]==0&&guard.Count(v=>v>0)>=MOST)
            return Stop(p,M.ANOTHER_ELEMENTAL_POWER_HAS_ALREADY_BEEN_ADDED_THIS_ELEMENTAL_POWER_CANNOT_BE_ADDED);
        if(layer&&guard[Opposite(slot)]>0)return Stop(p);
        int now=layer?guard[slot]:item.Element>=0?item.Power:0;
        int more=Math.Min(layer?LAYER:now==0?FIRST:NEXT,(layer?armor:weapon)[levels[kind]]-now);
        if(more<=0)return Stop(p,M.ATTRIBUTE_ITEM_USAGE_HAS_BEEN_CANCELLED);
        p.Desk.Stone=null;p.P.Bag.Take(stone,1);p.Changed();
        if(Rnd.get(100)<chance[kind])
        {
            bool plain=item.Enchant==0;
            var sm=new SystemMessage(layer?plain?M.THE_S2_S_ATTRIBUTE_WAS_SUCCESSFULLY_BESTOWED_ON_S1_AND_RESISTANCE_TO_S3_WAS_INCREASED:M.THE_S3_S_ATTRIBUTE_WAS_SUCCESSFULLY_BESTOWED_ON_S1_S2_AND_RESISTANCE_TO_S4_WAS_INCREASED
                :plain?M.S2_ELEMENTAL_POWER_HAS_BEEN_ADDED_SUCCESSFULLY_TO_S1:M.S3_ELEMENTAL_POWER_HAS_BEEN_ADDED_SUCCESSFULLY_TO_S1_S2);
            if(!plain)sm.addInt(item.Enchant);
            sm.addItemName(item.Id).addElemental(element);if(layer)sm.addElemental(slot);
            p.sendPacket(sm);
            if(layer){guard[slot]=now+more;item.Guard=guard;}else{item.Element=element;item.Power=now+more;}
        }
        else p.sendPacket(M.YOU_HAVE_FAILED_TO_ADD_ELEMENTAL_POWER);
        p.Post(WorldPackets.Extended(ServerPackets.EX_ATTRIBUTE_ENCHANT_RESULT,more));return true;
    }

    // Taking an attribute off again
    static bool Bears(ItemStack i)=>i.Element>=0||i.Guard?.Any(v=>v>0)==true;
    static long Price(ItemTemplate t)=>t.getCrystalType() switch{"S"=>t.isWeapon()?50000:40000,"S80"=>t.isWeapon()?100000:80000,"S84"=>t.isWeapon()?200000:160000,_=>0};
    internal static bool CancelWindow(Player p)
    {
        var goods=p.P.Bag.Items.Where(i=>Bears(i)&&i.T!=null).ToArray();
        p.Post(WorldPackets.Extended(ServerPackets.EX_SHOW_BASE_ATTRIBUTE_CANCEL_WINDOW,[goods.Length,..goods.SelectMany(i=>new object[]{i.Oid,Price(i.T!)})]));return true;
    }
    internal static bool Remove(Player p,int oid,int element)
    {
        if(p.Stall!=null){p.sendPacket(M.YOU_CANNOT_ADD_ELEMENTAL_POWER_WHILE_OPERATING_A_PRIVATE_STORE_OR_PRIVATE_WORKSHOP);return true;}
        if(Barter.Of(p)!=null){p.sendPacket(M.YOU_CANNOT_PICK_UP_OR_USE_ITEMS_WHILE_TRADING);return true;}
        if(element is <0 or >5||p.P.Bag.Find(oid) is not {T:{} t} item||(t.isArmor()?item.Defence()[element]==0:item.Element!=element))return false;
        if(!p.reduceAdena(ItemProcessType.FEE,Price(t),null,false)){p.sendPacket(M.YOU_DO_NOT_HAVE_ENOUGH_FUNDS_TO_CANCEL_THIS_ATTRIBUTE);return true;}
        bool plain=item.Enchant==0;SystemMessage sm;
        if(t.isArmor())
        {
            item.Guard![element]=0;if(item.Guard.All(v=>v==0))item.Guard=null;
            sm=new(plain?M.S1_S_S2_ATTRIBUTE_WAS_REMOVED_AND_RESISTANCE_TO_S3_WAS_DECREASED:M.S1_S2_S_S3_ATTRIBUTE_WAS_REMOVED_SO_RESISTANCE_TO_S4_WAS_DECREASED);
            if(!plain)sm.addInt(item.Enchant);
            sm.addItemName(item.Id).addElemental(Opposite(element)).addElemental(element);
        }
        else
        {
            item.Element=-1;item.Power=0;
            sm=new(plain?M.S1_S_S2_ATTRIBUTE_HAS_BEEN_REMOVED:M.S1_S2_S_S3_ATTRIBUTE_HAS_BEEN_REMOVED);
            if(!plain)sm.addInt(item.Enchant);
            sm.addItemName(item.Id).addElemental(element);
        }
        p.sendPacket(sm);p.Changed();
        p.Post(WorldPackets.Extended(ServerPackets.EX_BASE_ATTRIBUTE_CANCEL_RESULT,1,oid,element));return true;
    }
}
/// <summary>Life stones and what they do to weapons and jewels.</summary>
internal static class Augmenting
{
    const int ACCESSORY=4;
    static readonly int[] levels=[46,49,52,55,58,61,64,67,70,76,80,82,84,85];
    static readonly HashSet<int> never=[..Enumerable.Range(6656,7),8191,10170,10314,..Enumerable.Range(13740,9),..Enumerable.Range(14592,9),..Enumerable.Range(14664,9),..Enumerable.Range(14801,9),..Enumerable.Range(15282,18),16025,16026,21712,22173,22174,22175];
    /// <summary>Quality (0 plain to 3 top, 4 for jewels) and step of a life stone.</summary>
    internal static (int Grade,int Step)? Stone(int id)=>id switch
    {
        >=8723 and <=8762=>((id-8723)/10,(id-8723)%10),>=9573 and <=9576=>(id-9573,10),>=10483 and <=10486=>(id-10483,11),>=14166 and <=14169=>(id-14166,12),>=16160 and <=16167=>((id-16160)%4,13),
        >=12754 and <=12763=>(ACCESSORY,id-12754),12821 or 12822=>(ACCESSORY,id-12811),>=12840 and <=12851=>(ACCESSORY,id-12840),14008=>(ACCESSORY,12),16177 or 16178=>(ACCESSORY,13),_=>null
    };
    internal static int Gem(string grade)=>grade switch{"C" or "B"=>2130,"A" or "S"=>2131,"S80" or "S84"=>2132,_=>0};
    internal static int Gems(string grade,int quality)=>quality==ACCESSORY?grade switch{"C"=>200,"B"=>300,"A"=>200,"S"=>250,"S80"=>360,"S84"=>480,_=>0}:grade switch{"C"=>20,"B"=>30,"A"=>20,"S"=>25,"S80" or "S84"=>36,_=>0};
    static bool Free(Player p)
    {
        M? why=p.Stall!=null?M.YOU_CANNOT_AUGMENT_ITEMS_WHILE_A_PRIVATE_STORE_OR_PRIVATE_WORKSHOP_IS_IN_OPERATION:Barter.Of(p)!=null?M.YOU_CANNOT_AUGMENT_ITEMS_WHILE_ENGAGED_IN_TRADE_ACTIVITIES:
            p.isDead()?M.YOU_CANNOT_AUGMENT_ITEMS_WHILE_DEAD:p.isParalyzed()?M.YOU_CANNOT_AUGMENT_ITEMS_WHILE_PARALYZED:p.isFishing()?M.YOU_CANNOT_AUGMENT_ITEMS_WHILE_FISHING:p.Sitting?M.YOU_CANNOT_AUGMENT_ITEMS_WHILE_SITTING_DOWN:null;
        if(why is {} id){p.sendPacket(id);return false;}
        return !p.isCursedWeaponEquipped()&&!p.Desk.Enchanting&&!Barter.Busy(p);
    }
    static bool Suits(ItemStack i)
    {
        if(i.T is not {} t||i.Augment!=0||t.Heroic||i.Mana>=0||t.Common||i.Expires>0||t.Pvp&&!PlayerConfig.ALT_ALLOW_AUGMENT_PVP_ITEMS||t.GradeLevel<2||never.Contains(t.Id))return false;
        return t.isWeapon()?t.GearType is not ("NONE" or "" or "FISHINGROD"):t.isArmor()&&t.getBodyPart() is Part.LR_FINGER or Part.LR_EAR or Part.NECK;
    }
    static bool Suits(Player p,ItemStack i,ItemStack stone)=>Suits(i)&&Stone(stone.Id) is {} s&&(i.T!.isWeapon()?s.Grade!=ACCESSORY:s.Grade==ACCESSORY)&&p.getLevel()>=levels[s.Step];
    static bool Say(Player p,M id){p.sendPacket(id);return true;}
    internal static bool PutItem(Player p,int oid)
    {
        if(p.P.Bag.Find(oid) is not {} i)return false;
        if(!Free(p)||!Suits(i))return Say(p,i.Augment!=0?M.ONCE_AN_ITEM_IS_AUGMENTED_IT_CANNOT_BE_AUGMENTED_AGAIN:M.THIS_IS_NOT_A_SUITABLE_ITEM);
        p.Post(WorldPackets.Extended(ServerPackets.EX_PUT_ITEM_RESULT_FOR_VARIATION_MAKE,oid,i.Id,1));return true;
    }
    internal static bool PutStone(Player p,int oid,int stoneOid)
    {
        if(p.P.Bag.Find(oid) is not {} i||p.P.Bag.Find(stoneOid) is not {} stone)return false;
        if(!Free(p)||!Suits(p,i,stone))return Say(p,M.THIS_IS_NOT_A_SUITABLE_ITEM);
        string grade=i.T!.getCrystalType();
        p.Post(WorldPackets.Extended(ServerPackets.EX_PUT_INTENSIVE_RESULT_FOR_VARIATION_MAKE,stoneOid,stone.Id,Gem(grade),(long)Gems(grade,Stone(stone.Id)!.Value.Grade),1));return true;
    }
    internal static bool PutGems(Player p,int oid,int stoneOid,int gemOid,long count)
    {
        if(p.P.Bag.Find(oid) is not {} i||p.P.Bag.Find(stoneOid) is not {} stone||p.P.Bag.Find(gemOid) is not {} gem)return false;
        if(!Free(p)||!Suits(p,i,stone)||!Enough(i,stone,gem))return Say(p,M.THIS_IS_NOT_A_SUITABLE_ITEM);
        if(count!=Gems(i.T!.getCrystalType(),Stone(stone.Id)!.Value.Grade))return Say(p,M.GEMSTONE_QUANTITY_IS_INCORRECT);
        p.Post(WorldPackets.Extended(ServerPackets.EX_PUT_COMMISSION_RESULT_FOR_VARIATION_MAKE,gemOid,gem.Id,count,0,0,1));return true;
    }
    static bool Enough(ItemStack i,ItemStack stone,ItemStack gem)=>i.T!.getCrystalType() is var grade&&gem.Id==Gem(grade)&&gem.Count>=Gems(grade,Stone(stone.Id)!.Value.Grade);
    internal static bool Refine(Player p,int oid,int stoneOid,int gemOid,long count)
    {
        var bag=p.P.Bag;
        if(bag.Find(oid) is not {} i||bag.Find(stoneOid) is not {} stone||bag.Find(gemOid) is not {} gem)return false;
        if(!Free(p)||!Suits(p,i,stone)||!Enough(i,stone,gem)||count!=Gems(i.T!.getCrystalType(),Stone(stone.Id)!.Value.Grade))
        {
            p.Post(WorldPackets.Extended(ServerPackets.EX_VARIATION_RESULT,0,0,0));return Say(p,M.AUGMENTATION_FAILED_DUE_TO_INAPPROPRIATE_CONDITIONS);
        }
        if(i.Worn)ItemDesk.TakeOff(p,i.Slot,false);
        int id=stone.Id;bag.Take(stone,1);bag.Take(gem,count);
        i.Augment=Roll(i.T!,id);p.Changed();
        p.Post(WorldPackets.Extended(ServerPackets.EX_VARIATION_RESULT,i.Augment&0xFFFF,i.Augment>>16,1));return true;
    }

    // Which options come out
    static readonly Table<Dictionary<(bool Magic,int Stone),(int Variation,double Category,int Id,double Chance)[]>> table=new(()=>
    {
        static double N(XElement e,string a)=>double.Parse((string)e.Attribute(a)!,CultureInfo.InvariantCulture);
        return new[]{"retailchances.xml","retailchances_accessory.xml"}.SelectMany(f=>XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","augmentation",f)).Elements("weapon"))
            .SelectMany(w=>w.Elements("stone").Select(s=>(Magic:(string)w.Attribute("type")! =="mage",Stone:s))).GroupBy(x=>(x.Magic,(int)x.Stone.Attribute("id")!))
            .ToDictionary(g=>g.Key,g=>g.SelectMany(x=>x.Stone.Elements("variation").SelectMany(v=>v.Elements("category").SelectMany(c=>c.Elements("augment").Select(a=>((int)v.Attribute("id")!,N(c,"probability"),(int)a.Attribute("id")!,N(a,"chance")))))).ToArray());
    });
    /// <summary>Walks down the list until the roll is used up; the last option reached counts.</summary>
    static int Draw(IEnumerable<(int Variation,double Category,int Id,double Chance)> options)
    {
        int roll=Rnd.get(10000),id=0;double left=10000;
        foreach(var o in options){if(left<=roll)break;left-=o.Chance*100;id=o.Id;}
        return id;
    }
    static int Roll(ItemTemplate t,int stone)
    {
        if(!(t.isWeapon()?PlayerConfig.RETAIL_LIKE_AUGMENTATION:PlayerConfig.RETAIL_LIKE_AUGMENTATION_ACCESSORY))return t.isWeapon()?Mixed(Stone(stone)!.Value):Strung(t.getBodyPart(),Math.Min(Stone(stone)!.Value.Step,9));
        if(!table.Value.TryGetValue((t.isWeapon()&&t.MagicWeapon,stone),out var all))throw new InvalidDataException("No options for life stone "+stone);
        int c=Rnd.get(100);
        // The colours are named after their usual chances in the table.
        int[] odds=t.isWeapon()?PlayerConfig.AUGMENT_CHANCES[Math.Clamp(Stone(stone)!.Value.Grade,0,3)]:[];
        c=t.isWeapon()?c<odds[0]?55:c<odds[0]+odds[1]?35:c<odds[0]+odds[1]+odds[2]?7:3:c<55?55:c<90?35:c<99?9:1;
        int first=Draw(all.Where(o=>o.Variation==1)),second=Draw(all.Where(o=>o.Variation!=1&&(int)o.Category==c));
        return (second<<16)+first;
    }

    // The older rules, with chances of their own (RetailLikeAugmentation = False)
    const int BLOCK=3640,SUB=91,FIRST_SKILL=14561,SKILLS=178,STR=16341,MEN=16344;
    /// <summary>Skills by colour (1 blue, 2 purple, 3 red) and step of the life stone.</summary>
    static readonly Table<ILookup<(int Colour,int Step),int>> skills=new(()=>XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","augmentation","augmentation_skillmap.xml")).Elements("augmentation")
        .Select(a=>(Id:(int)a.Attribute("id")!,Colour:((string?)a.Element("type")?.Attribute("val"))?.ToLowerInvariant() switch{null or "blue"=>1,"purple"=>2,_=>3})).ToLookup(a=>(a.Colour,(a.Id-FIRST_SKILL)/SKILLS),a=>a.Id));
    static bool Luck(int percent)=>Rnd.get(1,100)<=percent;
    internal static int Mixed((int Grade,int Step) stone)
    {
        int step=Math.Min(stone.Step,9),grade=stone.Grade;
        bool skill=Luck(grade switch{0=>PlayerConfig.AUGMENTATION_NG_SKILL_CHANCE,1=>PlayerConfig.AUGMENTATION_MID_SKILL_CHANCE,2=>PlayerConfig.AUGMENTATION_HIGH_SKILL_CHANCE,_=>PlayerConfig.AUGMENTATION_TOP_SKILL_CHANCE});
        bool glow=Luck(grade switch{0=>PlayerConfig.AUGMENTATION_NG_GLOW_CHANCE,1=>PlayerConfig.AUGMENTATION_MID_GLOW_CHANCE,2=>PlayerConfig.AUGMENTATION_HIGH_GLOW_CHANCE,_=>PlayerConfig.AUGMENTATION_TOP_GLOW_CHANCE});
        int second=!skill&&Luck(PlayerConfig.AUGMENTATION_BASESTAT_CHANCE)?Rnd.get(STR,MEN):0,colour=Rnd.get(0,100);
        colour=second==0&&!skill?colour<=15*grade+40?1:0:colour<=10*grade+5||second!=0?3:colour<=10*grade+10?1:2;
        if(skill&&skills.Value[(colour,step)].ToArray() is {Length:>0} choice)second=choice[Rnd.get(choice.Length)];
        int first;
        if(second==0)
        {
            int half=Rnd.get(2,3);
            second=Rnd.get(0,SUB-1)+step*SUB+colour*10*SUB+half*BLOCK+1;
            first=step*SUB+(half-2)*BLOCK+(glow&&grade>=2?grade:Rnd.get(0,1))*10*SUB+1;
        }
        else first=step*SUB+Rnd.get(0,1)*BLOCK+(glow?(grade+colour)/2*10*SUB:0)+1;
        return (second<<16)+first+Rnd.get(0,SUB-1);
    }
    internal static int Strung(int part,int step)
    {
        const int STATS=21,RING=16669;int own=part==Part.NECK?24:18,size=own+4*STATS,ears=RING+10*(18+4*STATS);
        int start=(part==Part.LR_FINGER?RING:part==Part.LR_EAR?ears:ears+10*(18+4*STATS))+size*step;
        int colour=Rnd.get(0,3),first=Rnd.get(STATS),second=0;
        if(Luck(PlayerConfig.AUGMENTATION_ACC_SKILL_CHANCE)&&start+Rnd.get(own) is var won&&GearData.HasSkill(won))second=won;
        int plain=start+own+STATS*colour;
        if(second==0)second=plain+(first+1+Rnd.get(STATS-1))%STATS;
        return (second<<16)+plain+first;
    }

    // Taking an augmentation off
    static long Price(ItemStack i)
    {
        int crystals=i.T!.CrystalsAt(i.Enchant);
        return i.T.getCrystalType() switch
        {
            "C"=>crystals<1720?95000:crystals<2452?150000:210000,"B"=>crystals<1746?240000:270000,"A"=>crystals<2160?330000:crystals<2824?390000:420000,"S"=>480000,"S80" or "S84"=>920000,_=>0
        };
    }
    internal static bool PutCancel(Player p,int oid)
    {
        if(!Free(p)||p.P.Bag.Find(oid) is not {T:{} t} i)return false;
        if(i.Augment==0)return Say(p,M.AUGMENTATION_REMOVAL_CAN_ONLY_BE_DONE_ON_AN_AUGMENTED_ITEM);
        if(t.Pvp&&!PlayerConfig.ALT_ALLOW_AUGMENT_PVP_ITEMS)return Say(p,M.THIS_IS_NOT_A_SUITABLE_ITEM);
        if(Price(i) is not (>0 and var price))return false;
        p.Post(WorldPackets.Extended(ServerPackets.EX_PUT_ITEM_RESULT_FOR_VARIATION_CANCEL,oid,i.Id,(int)(short)i.Augment,i.Augment>>16,price,1));return true;
    }
    internal static bool Cancel(Player p,int oid)
    {
        bool End(int how){p.Post(WorldPackets.Extended(ServerPackets.EX_VARIATION_CANCEL_RESULT,how));return true;}
        if(p.P.Bag.Find(oid) is not {T:{} t} i)return End(0);
        if(i.Augment==0){p.sendPacket(M.AUGMENTATION_REMOVAL_CAN_ONLY_BE_DONE_ON_AN_AUGMENTED_ITEM);return End(0);}
        if(!Free(p)||t.Pvp&&!PlayerConfig.ALT_ALLOW_AUGMENT_PVP_ITEMS||Price(i) is not (>0 and var price)||!p.reduceAdena(ItemProcessType.FEE,price,null,true))return End(0);
        if(i.Worn)ItemDesk.TakeOff(p,i.Slot,false);
        i.Augment=0;p.Changed();return End(1);
    }
}
