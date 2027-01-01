using System.Globalization;
using System.Xml.Linq;
using HighFiveQuests;
using static Wire;
namespace HighFiveWorld;

internal static class Inventory
{
    public const int ADENA_ID=57;
    public static long MAX_ADENA=>PlayerConfig.MAX_ADENA;
}
/// <summary>One row of Data/items.tsv.</summary>
internal sealed class ItemTemplate
{
    /// <summary>When a skill of an item works on its own.</summary>
    internal sealed record Trigger(string When,SkillHolder Skill,double Chance);
    internal sealed record Content(int Id,long Min,long Max,double Chance);
    readonly string[] row;
    readonly Dictionary<string,string> fields=[];
    readonly Dictionary<string,double> stats=[];
    internal ItemTemplate(string[] row,string[]? more=null)
    {
        this.row=row;Id=int.Parse(row[0]);
        static IEnumerable<string> Cells(string s)=>s.Split(';',StringSplitOptions.RemoveEmptyEntries);
        if(more==null)return;
        foreach(var f in Cells(more[1])){int at=f.IndexOf('=');fields[f[..at]]=f[(at+1)..];}
        foreach(var f in Cells(more[2])){int at=f.IndexOf('=');stats[f[..at]]=double.Parse(f[(at+1)..],CultureInfo.InvariantCulture);}
        var skills=Cells(more[3]).Select(c=>c.Split(':')).Select(c=>new Trigger(c[0],new(int.Parse(c[1].Split('-')[0]),int.Parse(c[1].Split('-')[1])),double.Parse(c[2],CultureInfo.InvariantCulture))).ToArray();
        Skills=skills.Where(s=>s.When=="NORMAL").Select(s=>s.Skill).ToArray();
        Enchant4=skills.FirstOrDefault(s=>s.When=="ON_ENCHANT_4")?.Skill;Unequip=skills.FirstOrDefault(s=>s.When=="ON_UNEQUIP")?.Skill;
        Triggers=skills.Where(s=>s.When is "ON_CRITICAL_SKILL" or "ON_MAGIC_SKILL").ToArray();
        if(more[4].Length>0)Conditions=XElement.Parse("<all>"+more[4]+"</all>").Elements("conditions").ToArray();
        Contents=Cells(more[5]).Select(c=>c.Split(',')).Select(c=>new Content(int.Parse(c[0]),long.Parse(c[1]),long.Parse(c[2]),double.Parse(c[3],CultureInfo.InvariantCulture))).ToArray();
    }
    internal readonly int Id;
    internal readonly SkillHolder[] Skills=[];
    internal readonly SkillHolder? Enchant4,Unequip;
    internal readonly Trigger[] Triggers=[];
    internal readonly XElement[] Conditions=[];
    /// <summary>What a pack holds.</summary>
    internal readonly Content[] Contents=[];
    internal int Field(string name,int fallback=0)=>fields.TryGetValue(name,out var v)&&int.TryParse(v,out int n)?n:fallback;
    internal string Text(string name)=>fields.GetValueOrDefault(name,"");
    bool Flag(string name,bool fallback=false)=>fields.TryGetValue(name,out var v)?v=="true":fallback;
    internal double Stat(string name,double fallback)=>stats.GetValueOrDefault(name,fallback);
    internal bool IsQuestItem=>getType2()==3||Flag("is_questitem");
    internal int Type1=>isWeapon()||getType2()==2?0:isArmor()?1:4;
    internal int StartEnchant=>Field("enchanted");
    /// <summary>Minutes of wear before a shadow item breaks, -1 for ordinary items.</summary>
    internal int Mana=>Field("duration",-1);
    internal int Minutes=>Field("time",-1);
    internal bool Dropable=>Flag("is_dropable",true);
    internal bool Tradeable=>Flag("is_tradable",true);
    internal bool Sellable=>Flag("is_sellable",true);
    internal bool Depositable=>Flag("is_depositable",true);
    internal bool Destroyable=>Flag("is_destroyable",true);
    internal bool Freightable=>Flag("is_freightable");
    internal bool Enchantable=>Flag("enchant_enabled");
    internal bool Elementable=>Flag("element_enabled");
    internal bool ForceEquip=>Flag("isForceEquip");
    internal bool ForNpc=>Flag("for_npc");
    internal bool MagicWeapon=>Flag("is_magic_weapon");
    internal bool Heroic=>Id is >=6611 and <=6621 or >=9388 and <=9390 or 6842;
    /// <summary>Weakened copies handed out by events. They cannot be improved.</summary>
    internal bool Common=>Id is >=11605 and <=12361;
    internal bool Pvp=>Id is >=10667 and <=10835 or >=12852 and <=12977 or >=14363 and <=14525 or 14528 or 14529 or 14558 or >=15913 and <=16024 or >=16134 and <=16147 or 16149 or 16151 or 16153 or 16155 or 16157 or 16159 or >=16168 and <=16176 or >=16179 and <=16220;
    internal string BaseGrade=>row[12] is "S80" or "S84"?"S":row[12];
    internal int GradeLevel=>Array.IndexOf(Grades,row[12]) is >0 and var g?g:0;
    static readonly string[] Grades=["NONE","D","C","B","A","S","S80","S84"];
    /// <summary>The crystal this item breaks into, 0 for none.</summary>
    internal int CrystalId=>new[]{0,1458,1459,1460,1461,1462,1462,1462}[GradeLevel];
    internal int Crystals=>Field("crystal_count");
    /// <summary>Crystals an enchanted copy is worth.</summary>
    internal int CrystalsAt(int enchant)
    {
        var (armor,weapon)=GradeLevel switch{1=>(11,90),2=>(6,45),3=>(11,67),4=>(20,145),>=5=>(25,250),_=>(0,0)};
        return getType2() switch
        {
            1 or 2=>Crystals+(enchant>3?armor*(3*enchant-6):armor*enchant),
            0=>Crystals+(enchant>3?weapon*(2*enchant-3):weapon*enchant),_=>Crystals
        };
    }
    internal bool Equipable=>getBodyPart()!=0&&EtcType is not ("ARROW" or "BOLT" or "LURE");
    public int getId()=>Id;
    public int getDisplayId()=>Id;
    public string getName()=>row[1];
    public bool isWeapon()=>row[2]=="Weapon";
    public bool isArmor()=>row[2]=="Armor";
    public bool isEtcItem()=>row[2]=="EtcItem";
    public long getReferencePrice()=>long.Parse(row[3]);
    public int getWeight()=>int.Parse(row[4]);
    public bool isStackable()=>row[5]=="1";
    public int getBodyPart()=>int.Parse(row[6]);
    public int getType2()=>int.Parse(row[7]);
    public string getHandlerName()=>row[8];
    internal string EtcType=>row[10];
    internal string GearType=>row[11];
    public string getCrystalType()=>row[12];
    /// <summary>Herbs act on whoever picks them up and never reach the inventory.</summary>
    public bool hasExImmediateEffect()=>row[13]=="1";
    public string getDefaultAction()=>row[14];
    public bool hasImmediateEffect()=>row[15]=="1";
}
internal sealed class ItemData
{
    static readonly Table<Dictionary<int,ItemTemplate>> rows=new(()=>
    {
        var more=File.ReadLines(Path.Combine(AppContext.BaseDirectory,"Data","item_details.tsv")).Select(l=>l.Split('\t')).ToDictionary(r=>int.Parse(r[0]));
        return File.ReadLines(Path.Combine(AppContext.BaseDirectory,"Data","items.tsv")).Select(l=>l.Split('\t')).Select(r=>new ItemTemplate(r,more.GetValueOrDefault(int.Parse(r[0])))).ToDictionary(t=>t.Id);
    });
    internal static IEnumerable<ItemTemplate> All=>rows.Value.Values;
    static readonly ItemData instance=new();
    public static ItemData getInstance()=>instance;
    public ItemTemplate? getTemplate(int id)=>rows.Value.GetValueOrDefault(id);
    internal static string NameOf(int id)=>instance.getTemplate(id)?.getName()??"Item "+id;
}
internal sealed class EtcItem(int id)
{
    readonly ItemTemplate? data=ItemData.getInstance().getTemplate(id);
    public int getId()=>id;
    public string getHandlerName()=>data?.getHandlerName()??"";
    public string getItemType()=>data?.EtcType??"";
    public string getName()=>ItemData.NameOf(id);
    public bool isStackable()=>data?.isStackable()??false;
    public SkillHolder[] getSkills()=>data?.Skills??[];
}
internal interface IItemHandler{bool onItemUse(Creature user,Item item,bool force);}
/// <summary>Uses of items that act on the shared world.</summary>
internal sealed class ItemHandler
{
    static readonly ItemHandler instance=new();
    public static ItemHandler getInstance()=>instance;
    public IItemHandler? getHandler(EtcItem? item)=>item?.getHandlerName() switch{"ItemSkills"=>new Cast(),"ItemSkillsTemplate" or "Elixir"=>new Cast(),var other=>ItemUses.Find(other) is {} use?new Other(use):null};
    sealed class Other(Func<Player,ItemStack,bool> use):IItemHandler
    {
        public bool onItemUse(Creature user,Item item,bool force)=>user.asPlayer() is {} p&&use(p,item.Stack);
    }
    sealed class Cast:IItemHandler
    {
        public bool onItemUse(Creature user,Item item,bool force)
        {
            if(user.asPlayer() is not {} p)return false;
            if(p.isOnEvent()){p.sendPacket(ActionFailed.STATIC_PACKET);return false;}
            var template=ItemData.getInstance().getTemplate(item.getId())!;
            bool used=false,skillPays=item.getEtcItem().getSkills().Any(s=>SkillData.getInstance().getSkill(s.Id,s.Level)?.getItemConsumeId()>0);
            bool pays=!skillPays&&template.getDefaultAction() is "CAPSULE" or "SKILL_REDUCE"&&!skillPays&&template.hasImmediateEffect();
            foreach(var holder in item.getEtcItem().getSkills())
            {
                var skill=holder.getSkill();
                if(p.isSkillDisabled(skill)||p.isDead())continue;
                bool instant=(template.hasImmediateEffect()||template.hasExImmediateEffect())&&skill.isStatic();
                if(!instant&&!SkillCaster.checkUseConditions(p,skill))continue;
                if(!SkillCaster.CanReach(p,skill,force)){p.sendPacket(SystemMessageId.THAT_IS_AN_INCORRECT_TARGET);continue;}
                if(instant)
                {
                    if(skill.getItemConsumeId()>0&&!p.destroyItemByItemId(ItemProcessType.FEE,skill.getItemConsumeId(),Math.Max(1,skill.getItemConsumeCount()),p,true))continue;
                    p.disableSkill(skill,skill.getReuseDelay());
                    SkillCaster.triggerCast(p,skill.TargetsSelf?null:p.Target,skill);
                    used=true;
                }
                else used|=SkillCaster.Cast(p,skill);
            }
            if(used&&pays)p.destroyItem(ItemProcessType.FEE,item,1,p,false);
            return used;
        }
    }
}
/// <summary>An item lying in the shared world until someone takes it.</summary>
/// <summary>Something on the ground as the save keeps it.</summary>
internal sealed class GroundRecord
{
    public int Id {get;set;}
    public long Count {get;set;}
    /// <summary>The very thing, when a player threw it down.</summary>
    public ItemStack? Item {get;set;}
    public int X {get;set;}
    public int Y {get;set;}
    public int Z {get;set;}
    public bool Theirs {get;set;}
}
/// <summary>Puts back what lay on the ground and saves it from time to time (SaveDroppedItem).</summary>
internal sealed class GroundKeeper
{
    internal bool Stale;
    internal static void Open()
    {
        var w=GameWorld.Current;var old=w.Save.Ground;
        if(!GeneralConfig.SAVE_DROPPED_ITEM){if(GeneralConfig.CLEAR_DROPPED_ITEM_TABLE&&old.Count>0){old.Clear();w.SaveRequested=true;}return;}
        foreach(var r in old.ToArray())
        {
            if(r.Item!=null)ItemStack.Reserve(r.Item.Oid);
            _=new DroppedItem(r);
        }
        if(GeneralConfig.EMPTY_DROPPED_ITEM_TABLE_AFTER_LOAD){old.Clear();w.SaveRequested=true;}
        var keeper=w.Service<GroundKeeper>();
        if(GeneralConfig.SAVE_DROPPED_ITEM_INTERVAL>0)ThreadPool.scheduleAtFixedRate(()=>{if(keeper.Stale){keeper.Stale=false;GameWorld.Current.SaveRequested=true;}},GeneralConfig.SAVE_DROPPED_ITEM_INTERVAL,GeneralConfig.SAVE_DROPPED_ITEM_INTERVAL);
    }
}
internal sealed class DroppedItem:WorldObject
{
    const int PROTECTION=15000;
    readonly int id,from;
    readonly long count;
    long freeAt;
    readonly Player? owner;
    readonly ScheduledFuture? decay;
    /// <summary>How long a thing lies there in milliseconds, zero for good. What players throw down stays, unless the settings say otherwise.</summary>
    static long Lasts(bool players,int id)
    {
        var t=ItemData.getInstance().getTemplate(id);
        if(players&&(!GeneralConfig.DESTROY_DROPPED_PLAYER_ITEM||!GeneralConfig.DESTROY_EQUIPABLE_PLAYER_ITEM&&(t?.isWeapon()==true||t?.isArmor()==true)))return 0;
        return !players&&t?.hasExImmediateEffect()==true?GeneralConfig.HERB_AUTO_DESTROY_TIME:GeneralConfig.AUTODESTROY_ITEM_AFTER*1000L;
    }
    /// <summary>The very item a player threw down, enchantment and all. Null for loot, which is made when picked up.</summary>
    readonly ItemStack? stack;
    bool announced;
    /// <summary>The command channel that may take it before anyone else.</summary>
    readonly HighFiveQuests.CommandChannel? finders;
    internal DroppedItem(WorldObject source,int id,long count,Player? owner,bool raid,HighFiveQuests.CommandChannel? finders=null):this(source,id,count,owner,raid,Near(source),null)
    {
        if(finders==null)return;
        this.finders=finders;freeAt=GameWorld.Now+PlayerConfig.LOOT_RAIDS_PRIVILEGE_INTERVAL;
    }
    /// <summary>Something that lay here before the server went down.</summary>
    internal DroppedItem(GroundRecord r):this(null,r.Item?.Id??r.Id,r.Item?.Count??r.Count,null,false,new(r.X,r.Y,r.Z),r.Item)
    {
        Theirs=r.Theirs;
        if(Lasts(Theirs,id) is >0 and var stay)decay=ThreadPool.schedule(()=>decayMe(),stay);
        Record=r;
    }
    internal bool Theirs;
    internal GroundRecord? Record;
    /// <summary>Loot falls beside its owner, but not through a wall.</summary>
    static Location Near(WorldObject o){var at=GeoEngine.getInstance().getValidLocation(o.X,o.Y,o.Z,o.X+Rnd.get(-50,50),o.Y+Rnd.get(-50,50),o.Z,o.InstanceId);return new(at.getX(),at.getY(),at.getZ()+20);}
    internal DroppedItem(Player source,ItemStack part,Location at):this(source,part.Id,part.Count,null,false,at,part){}
    /// <summary>What a monster of somebody's own field leaves behind. It lies in the shared world, near the place of the kill.</summary>
    internal DroppedItem(Player killer,int monster,Location at,int id,long count):this(killer,id,count,killer,false,new(at.getX()+Rnd.get(-50,50),at.getY()+Rnd.get(-50,50),at.getZ()+20),null,monster){}
    /// <summary>Something that has always lain here.</summary>
    internal DroppedItem(Location at,int id):this(null,id,1,null,false,at,null){}
    DroppedItem(WorldObject? source,int id,long count,Player? owner,bool raid,Location at,ItemStack? part,int dropper=0)
    {
        ObjectId=GameWorld.Current.NextId();this.id=id;this.count=count;this.owner=owner;from=dropper==0?source?.ObjectId??0:dropper;stack=part;
        InstanceId=source?.InstanceId??0;X=at.getX();Y=at.getY();Z=at.getZ();
        freeAt=GameWorld.Now+(raid?NpcConfig.RAID_DROP_PROTECTION_TIME:PROTECTION);
        Theirs=part!=null;long stay=Lasts(Theirs,id);
        // Zero keeps what lies on the ground for good. The cursed swords and the flags of the fortresses have their own time.
        if(source==null||Curses.Is(id)||id==ItemDesk.COMBAT_FLAG)stay=0;
        if(stay>0)decay=ThreadPool.schedule(()=>decayMe(),stay);
        GameWorld.Current.Add(this);announced=true;
        if(source!=null&&!Curses.Is(id)&&id!=ItemDesk.COMBAT_FLAG)Keep();
    }
    public override int getId()=>id;
    public override string getName()=>ItemData.NameOf(id);
    public long getCount()=>count;
    public int getOwnerId()=>0;
    public override bool decayMe()
    {
        if(!Present)return false;
        decay?.cancel(false);GameWorld.Current.Remove(this);
        if(Record!=null&&GameWorld.Current.Save.Ground.Remove(Record))GameWorld.Current.Service<GroundKeeper>().Stale=true;
        return true;
    }
    void Keep()
    {
        if(!GeneralConfig.SAVE_DROPPED_ITEM||InstanceId!=0||ItemData.getInstance().getTemplate(id)?.hasExImmediateEffect()==true)return;
        Record=new(){Id=id,Count=count,Item=stack,X=X,Y=Y,Z=Z,Theirs=Theirs};GameWorld.Current.Save.Ground.Add(Record);GameWorld.Current.Service<GroundKeeper>().Stale=true;
    }
    internal override IEnumerable<byte[]> Appearance(Player viewer)
    {
        int stack=ItemData.getInstance().getTemplate(id)?.isStackable()==true?1:0;
        yield return announced?Packet((int)ServerPackets.SPAWN_ITEM,ObjectId,id,X,Y,Z,stack,count,0)
            :Packet((int)ServerPackets.DROP_ITEM,from,ObjectId,id,X,Y,Z,stack,count,1);
    }
    /// <summary>Whether somebody may take it now.</summary>
    internal bool Free(Player p)=>Present&&p.InstanceId==InstanceId&&Allowed(p);
    bool Allowed(Player p)=>owner==null||GameWorld.Now>=freeAt||p==owner||p.Q.Group!=null&&p.Q.Group==owner.Q.Group||finders!=null&&p.Q.Group?.Channel==finders;
    /// <summary>Whether nobody has the first right to it any more.</summary>
    internal bool Unclaimed=>Present&&(owner==null||GameWorld.Now>=freeAt);
    internal void EatenBy(Npc n){n.broadcastPacket(new RawPacket(Packet((int)ServerPackets.GET_ITEM,n.ObjectId,ObjectId,X,Y,Z)));decayMe();}
    /// <summary>A pet takes the item for its master.</summary>
    internal bool PickUp(Pet pet)
    {
        var p=pet.Owner;
        if(!Present||pet.isDead()||pet.InstanceId!=InstanceId||ItemData.getInstance().getTemplate(id) is not {} item)return false;
        if(Curses.Is(id)||id==ItemDesk.COMBAT_FLAG||Mercenaries.CastleOf(id)>0){p.sendPacket(new SystemMessage(SystemMessageId.YOU_HAVE_FAILED_TO_PICK_UP_S1).addItemName(id));return false;}
        if(!Allowed(p)){p.sendPacket(new SystemMessage(SystemMessageId.YOU_HAVE_FAILED_TO_PICK_UP_S1).addItemName(id));return false;}
        bool herb=item.hasExImmediateEffect();
        if(!herb&&!p.isInParty()&&!PetBag.Fits(pet,item,count)){p.sendPacket(SystemMessageId.YOUR_PET_CANNOT_CARRY_ANY_MORE_ITEMS);return false;}
        pet.broadcastPacket(new RawPacket(Packet((int)ServerPackets.GET_ITEM,pet.ObjectId,ObjectId,X,Y,Z)));
        decayMe();
        if(herb)foreach(var holder in item.Skills)holder.getSkill().applyEffects(pet,pet);
        else PetBag.Collect(pet,id,count,stack);
        return true;
    }
    /// <summary>Gives the item to the first player who may take it. A second attempt finds nothing.</summary>
    internal bool PickUp(Player p)
    {
        if(!Present||p.isDead()||p.InstanceId!=InstanceId)return false;
        if(!Allowed(p)){p.sendPacket(new SystemMessage(SystemMessageId.YOU_HAVE_FAILED_TO_PICK_UP_S1).addItemName(id));return false;}
        if(id==ItemDesk.COMBAT_FLAG)return FortFlags.Take(p,this);
        var item=ItemData.getInstance().getTemplate(id);
        bool herb=item?.hasExImmediateEffect()==true;
        if(!herb&&(p.P.Bag.GetValueOrDefault(id)==0||!ItemStack.Stackable(id))&&!p.getInventory().validateCapacity(1)){p.sendPacket(SystemMessageId.YOUR_INVENTORY_IS_FULL);return false;}
        p.broadcastPacket(new RawPacket(Packet((int)ServerPackets.GET_ITEM,p.ObjectId,ObjectId,X,Y,Z)));
        decayMe();Mercenaries.Own.Taken(this);
        if(Curses.Is(id)){p.addItem(ItemProcessType.PICKUP,id,1,this,true);return true;}
        if(!herb&&PartyLoot.Share(p,id,count,stack,this))return true;
        if(stack!=null)
        {
            p.P.Bag.Put(stack);p.Changed();
            p.sendPacket(count>1?new SystemMessage(SystemMessageId.YOU_HAVE_OBTAINED_S2_S1).addItemName(id).addLong(count):stack.Enchant>0?new SystemMessage(SystemMessageId.YOU_HAVE_OBTAINED_S1_S2).addInt(stack.Enchant).addItemName(id):new SystemMessage(SystemMessageId.YOU_HAVE_OBTAINED_S1).addItemName(id));
        }
        else if(herb)foreach(var holder in item!.Skills)holder.getSkill().applyEffects(p,p);
        else p.addItem(ItemProcessType.PICKUP,id,count,this,true);
        return true;
    }
}

// Shops
internal sealed class MultisellData
{
    const int PAGE=40;
    internal sealed record Part(int Id,long Count,bool Tax,bool Keep);
    internal sealed record Offer(int Entry,Part[] Costs,Part[] Goods,long Duty)
    {
        internal bool Stackable=>Goods.All(g=>ItemData.getInstance().getTemplate(g.Id)?.isStackable()!=false);
    }
    /// <summary>What a player was shown. Choices are only accepted against it.</summary>
    internal sealed record Shown(int List,Offer[] Offers,Npc? Seller);
    static readonly MultisellData instance=new();
    static readonly Dictionary<int,XElement?> lists=[];
    internal static void Forget()=>lists.Clear();
    public static MultisellData getInstance()=>instance;
    static XElement? Load(int id)
    {
        if(lists.TryGetValue(id,out var known))return known;
        string file=Path.Combine(AppContext.BaseDirectory,"Data","multisell",id+".xml");
        if(!File.Exists(file))file=Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"Data","multisell"),"*.xml",SearchOption.AllDirectories).FirstOrDefault(f=>int.TryParse(Path.GetFileNameWithoutExtension(f),out int n)&&n==id)??"";
        return lists[id]=file.Length==0?null:XElement.Load(file);
    }
    static Part[] Parts(XElement row,string name)=>row.Elements(name).Select(e=>new Part((int)e.Attribute("id")!,(long)e.Attribute("count")!,(bool?)e.Attribute("isTaxIngredient")==true,(bool?)e.Attribute("maintainIngredient")==true)).ToArray();
    public void separateAndSend(int listId,Player p,Npc? npc,bool inventoryOnly)
    {
        if(Load(listId) is not {} list){Java.LOGGER.warning("Missing multisell "+listId);return;}
        var allowed=list.Element("npcs")?.Elements("npc").Select(n=>int.Parse(n.Value.Trim())).ToArray();
        if(allowed!=null&&(npc==null||!allowed.Contains(npc.getId()))){Java.LOGGER.warning($"{p.getName()} may not open multisell {listId} at {npc?.getId()}");return;}
        double rate=(bool?)list.Attribute("applyTaxes")==true&&npc!=null&&npc.isInsideZone(ZoneId.TOWN)&&npc.getCastle().getOwnerId()>0?npc.getCastle().getTaxRate():0;
        var offers=new List<Offer>();int index=0;
        foreach(var row in list.Elements("item"))
        {
            index++;
            var costs=Parts(row,"ingredient");
            if(inventoryOnly&&(costs.Length==0||p.P.Bag.GetValueOrDefault(costs[0].Id)==0))continue;
            // All adena is asked for at once, the castle's share included.
            long duty=costs.Where(c=>c.Id==57&&c.Tax).Sum(c=>(long)Math.Round(c.Count*rate)),adena=costs.Where(c=>c.Id==57&&!c.Tax).Sum(c=>c.Count)+duty;
            var asked=costs.Where(c=>c.Id!=57).ToList();
            if(adena>0)asked.Add(new(57,adena,false,false));
            offers.Add(new(index*100000,[..asked],Parts(row,"production"),duty));
        }
        var shown=new Shown(listId,[..offers],npc);
        for(int at=0;at==0||at<offers.Count;at+=PAGE)p.sendPacket(new RawPacket(Page(shown,at)));
        p.Shop=shown;
    }
    static byte[] Page(Shown shown,int at)
    {
        var fields=new List<object>();
        var page=shown.Offers.Skip(at).Take(PAGE).ToArray();
        fields.AddRange([shown.List,1+at/PAGE,Wired.Flag(at+PAGE>=shown.Offers.Length),PAGE,page.Length]);
        foreach(var o in page)
        {
            fields.AddRange([o.Entry,(byte)(o.Stackable?1:0),(short)0,0,0,unchecked((short)65534),new byte[14],(short)o.Goods.Length,(short)o.Costs.Length]);
            foreach(var g in o.Goods)
            {
                var t=ItemData.getInstance().getTemplate(g.Id);
                fields.AddRange([g.Id,t?.getBodyPart()??0,(short)(t?.getType2()??-1),g.Count,(short)0,0,0,new byte[16]]);
            }
            foreach(var c in o.Costs)
                fields.AddRange([c.Id,(short)(ItemData.getInstance().getTemplate(c.Id)?.getType2()??-1),c.Count,(short)0,0,0,new byte[16]]);
        }
        return Packet((int)ServerPackets.MULTI_SELL_LIST,[..fields]);
    }
    static long Special(Player p,int id)=>id switch{-200=>p.getClan()?.Reputation??0,-300=>p.getFame(),CafePoints.ITEM=>p.P.CafePoints,_=>0};
    /// <summary>Completes a purchase, all or nothing.</summary>
    internal bool Choose(Player p,int listId,int entry,long amount)
    {
        if(p.Shop is not {} shown||shown.List!=listId||amount<1||amount>GeneralConfig.MULTISELL_AMOUNT_LIMIT){p.Shop=null;return false;}
        if(shown.Seller is {} npc&&(!npc.Present||!npc.canInteract(p))){p.Shop=null;return false;}
        if(shown.Offers.FirstOrDefault(o=>o.Entry==entry) is not {} offer||amount>1&&!offer.Stackable)return false;
        if(offer.Goods.Count(g=>g.Id>0&&p.P.Bag.GetValueOrDefault(g.Id)==0) is var slots&&slots>0&&!p.getInventory().validateCapacity(slots)){p.sendPacket(SystemMessageId.YOUR_INVENTORY_IS_FULL);return false;}
        var needs=offer.Costs.GroupBy(c=>c.Id).Select(g=>(Id:g.Key,Count:g.Sum(c=>c.Keep&&!PlayerConfig.ALT_BLACKSMITH_USE_RECIPES?c.Count:c.Count*amount),Keep:g.All(c=>c.Keep))).ToArray();
        foreach(var need in needs)
        {
            if(need.Id<0&&(need.Id==-200&&!p.isClanLeader()||Special(p,need.Id)<need.Count)){p.sendPacket(need.Id==CafePoints.ITEM?SystemMessageId.YOU_ARE_SHORT_OF_ACCUMULATED_POINTS:need.Id==-300?(SystemMessageId)2327:SystemMessageId.THE_CLAN_REPUTATION_SCORE_IS_TOO_LOW);return false;}
            if(need.Id>0&&p.P.Bag.GetValueOrDefault(need.Id)<need.Count)
            {
                p.sendPacket(new SystemMessage(SystemMessageId.S2_UNIT_S_OF_THE_ITEM_S1_IS_ARE_REQUIRED).addItemName(need.Id).addLong(need.Count));return false;
            }
        }
        if(!Trade.Exchange(p.Q,needs.Where(n=>n.Id>0&&!n.Keep).Select(n=>new Trade.Goods(n.Id,n.Count)).ToArray(),offer.Goods.Where(g=>g.Id>0).Select(g=>new Trade.Goods(g.Id,g.Count*amount)).ToArray()))return false;
        foreach(var need in needs)
        {
            if(need.Id==CafePoints.ITEM)CafePoints.Change(p,-need.Count);
            if(need.Id==-300)p.setFame(p.getFame()-(int)need.Count);
            if(need.Id==-200)p.getClan()!.addReputationScore(-(int)need.Count);
        }
        foreach(var g in offer.Goods)
        {
            if(g.Id==-300)p.setFame(p.getFame()+(int)(g.Count*amount));
            else if(g.Id==CafePoints.ITEM)CafePoints.Change(p,g.Count*amount);
            else if(g.Id==-200)p.getClan()?.addReputationScore((int)(g.Count*amount));
            else p.sendPacket(g.Count*amount>1?new SystemMessage(SystemMessageId.YOU_HAVE_EARNED_S2_S1_S).addItemName(g.Id).addLong(g.Count*amount):new SystemMessage(SystemMessageId.YOU_HAVE_EARNED_S1).addItemName(g.Id));
        }
        if(offer.Duty>0)shown.Seller?.getCastle().addToTreasury(offer.Duty*amount);
        p.Changed();return true;
    }
}
/// <summary>Plain adena shops (Data/buylists).</summary>
internal static class BuyList
{
    internal sealed record Goods(int Id,long Price,long Stock,int Restock);
    static readonly Dictionary<int,(int[] Npcs,Goods[] Goods)?> lists=[];
    /// <summary>The lists are read again when a shop next opens. What was bought of the rare goods stays bought.</summary>
    internal static void Forget()=>lists.Clear();
    static readonly Dictionary<GameWorld,Dictionary<(int,int),(long Left,long At)>> stock=[];
    static (int[] Npcs,Goods[] Goods)? Load(int id)
    {
        if(lists.TryGetValue(id,out var known))return known;
        string? file=Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"Data","buylists"),"*.xml",SearchOption.AllDirectories).FirstOrDefault(f=>int.TryParse(Path.GetFileNameWithoutExtension(f),out int n)&&n==id);
        if(file==null)return lists[id]=null;
        var x=XElement.Load(file);
        return lists[id]=(x.Element("npcs")?.Elements("npc").Select(n=>int.Parse(n.Value.Trim())).ToArray()??[],
            x.Elements("item").Select(e=>new Goods((int)e.Attribute("id")!,Fair((int)e.Attribute("id")!,(long?)e.Attribute("price"),x.Element("npcs")!=null),(long?)e.Attribute("count")??-1,(int?)e.Attribute("restock_delay")??0)).ToArray());
    }
    /// <summary>Nothing may cost less than merchants pay for it. Lists without a merchant are left alone.</summary>
    static long Fair(int id,long? price,bool merchant)
    {
        long worth=ItemData.getInstance().getTemplate(id)?.getReferencePrice()??0;
        return price is not {} asked?worth:GeneralConfig.CORRECT_PRICES&&merchant&&asked>-1?Math.Max(asked,worth/2):asked;
    }
    /// <summary>The items on a list, or null when this merchant does not keep it.</summary>
    internal static int[]? Stocked(Npc npc,int listId)=>Load(listId) is {} list&&(list.Npcs.Length==0||list.Npcs.Contains(npc.getId()))?list.Goods.Select(g=>g.Id).ToArray():null;
    /// <summary>Tickets of siege guards have a rate of their own.</summary>
    static double Cost(Goods g)=>g.Id is >=3960 and <=4026?g.Price*RatesConfig.RATE_SIEGE_GUARDS_PRICE:g.Price;
    static double TaxRate(Npc? npc)=>npc?.getCastle() is {} c&&c.getOwnerId()>0?c.getTaxRate():0;
    static long Left(int list,Goods g)
    {
        if(g.Stock<0)return long.MaxValue;
        if(!stock.TryGetValue(GameWorld.Current,out var sold))return g.Stock;
        if(!sold.TryGetValue((list,g.Id),out var row))return g.Stock;
        if(g.Restock>0&&GameWorld.Now-row.At>=g.Restock*60000L){sold.Remove((list,g.Id));return g.Stock;}
        return row.Left;
    }
    /// <summary>Opens a shop. Without a merchant it is the shop of the staff, which may open every list and pays no tax.</summary>
    internal static bool Show(Npc? npc,Player p,int listId)
    {
        if(Load(listId) is not {} list||npc!=null&&list.Npcs.Length>0&&!list.Npcs.Contains(npc.getId())){Java.LOGGER.warning($"Buy list {listId} not available at {npc?.getId()}");p.sendPacket(ActionFailed.STATIC_PACKET);return false;}
        double tax=TaxRate(npc);
        var goods=list.Goods.Where(g=>Left(listId,g)>0).ToArray();
        var fields=new List<object>{0,p.getAdena(),listId,(short)goods.Length};
        foreach(var g in goods)
        {
            var t=ItemData.getInstance().getTemplate(g.Id)!;
            fields.AddRange([g.Id,g.Id,0,g.Stock<0?0L:Left(listId,g),(short)t.getType2(),(short)(t.isWeapon()?0:t.isArmor()?1:4),(short)0,t.getBodyPart(),(short)0,(short)0,0,-1,-9999,new byte[22],(long)(Cost(g)*(1+tax))]);
        }
        p.sendPacket(new RawPacket(WorldPackets.Extended(ServerPackets.EX_BUY_SELL_LIST,[..fields])));
        p.Counter=(npc,listId);p.Post(ItemDesk.SellWindow(p,false));return true;
    }
    internal static bool Buy(Player p,int listId,(int Id,long Count)[] wanted)
    {
        if(!PlayerConfig.ALT_GAME_KARMA_PLAYER_CAN_SHOP&&p.getKarma()>0||p.Counter is not {} counter||counter.List!=listId||(counter.Npc==null?!ItemDesk.Direct(p,listId):!counter.Npc.Present||!counter.Npc.canInteract(p))||Load(listId) is not {} list||wanted.Length is 0 or >100)return false;
        double tax=TaxRate(counter.Npc);long total=0,duty=0;
        foreach(var (id,count) in wanted)
        {
            if(count<1||list.Goods.FirstOrDefault(g=>g.Id==id) is not {} g||g.Price==0&&GeneralConfig.ONLY_GM_ITEMS_FREE&&!p.isGM()||Left(listId,g)<count||count>1&&!ItemData.getInstance().getTemplate(id)!.isStackable())return false;
            try{checked{total+=(long)(Cost(g)*(1+tax))*count;duty+=(long)(Cost(g)*tax)*count;}}catch(OverflowException){return false;}
        }
        if(p.getAdena()<total){p.sendPacket(SystemMessageId.YOU_DO_NOT_HAVE_ENOUGH_ADENA);return false;}
        if(!p.getInventory().validateCapacity(wanted.Count(w=>p.P.Bag.GetValueOrDefault(w.Id)==0))){p.sendPacket(SystemMessageId.YOUR_INVENTORY_IS_FULL);return false;}
        if(!Trade.Exchange(p.Q,[new(57,total)],wanted.Select(w=>new Trade.Goods(w.Id,w.Count)).ToArray()))return false;
        foreach(var (id,count) in wanted)
        {
            var g=list.Goods.First(x=>x.Id==id);
            if(g.Stock<0)continue;
            if(!stock.TryGetValue(GameWorld.Current,out var sold))stock[GameWorld.Current]=sold=[];
            sold[(listId,id)]=(Left(listId,g)-count,sold.TryGetValue((listId,id),out var row)?row.At:GameWorld.Now);
        }
        if(duty>0)counter.Npc!.getCastle().addToTreasury(duty);
        p.Changed();return true;
    }
}
internal enum TeleportType {NORMAL,HUNTING,NOBLES_TOKEN,NOBLES_ADENA,OTHER}
internal sealed record TeleportLocation(int Id,string Name,HighFiveWorld.Location At,int FeeId,long Fee,int[] Castles);
internal sealed class TeleportHolder(string name,TeleportType type,List<TeleportLocation> places)
{
    bool Noble=>type is TeleportType.NOBLES_ADENA or TeleportType.NOBLES_TOKEN;
    bool Normal=>type is TeleportType.NORMAL or TeleportType.HUNTING;
    bool Pays(Player p,TeleportLocation l)=>!Normal||(p.getLevel()>PlayerConfig.MAX_FREE_TELEPORT_LEVEL||p.isSubClassActive())&&l.FeeId!=0&&l.Fee>0;
    long Price(Player p,TeleportLocation l)
    {
        if(!Normal)return l.Fee;
        if(!p.isSubClassActive()&&p.getLevel()<=PlayerConfig.MAX_FREE_TELEPORT_LEVEL)return 0;
        var now=Calendar.getInstance();
        return now.get(Calendar.HOUR_OF_DAY)>=20&&now.get(Calendar.DAY_OF_WEEK) is Calendar.MONDAY or Calendar.TUESDAY?l.Fee/2:l.Fee;
    }
    public void showTeleportList(Player p,Npc npc)=>showTeleportList(p,npc,$"npc_{npc.ObjectId}_teleport");
    public void showTeleportList(Player p,Npc npc,string bypass)
    {
        if(Noble&&!p.isNoble())return;
        var text=string.Concat(places.Select(l=>
        {
            string shown=l.Name;
            if(Pays(p,l)&&Price(p,l) is >0 and var fee)shown+=$" - {fee} {(l.FeeId==57?"Adena":ItemData.NameOf(l.FeeId))}";
            return $"<a action=\"bypass -h {bypass} {name} {l.Id}\" msg=\"811;{l.Name}\">{shown}</a><br1>";
        }));
        var html=new NpcHtmlMessage(npc.ObjectId);
        html.setFile(p,"data/html/teleporter/teleports.htm");html.replace("%locations%",text);p.sendPacket(html);
    }
    public void doTeleport(Player p,Npc npc,int id)
    {
        if(p.isAlikeDead()||Noble&&!p.isNoble()||places.Find(l=>l.Id==id) is not {} l)return;
        if(!PlayerConfig.TELEPORT_WHILE_SIEGE_IN_PROGRESS&&l.Castles.Any(c=>CastleManager.getInstance().getCastleById(c)?.getSiege().isInProgress()==true)){p.sendPacket(SystemMessageId.YOU_CANNOT_TELEPORT_TO_A_VILLAGE_THAT_IS_IN_A_SIEGE);return;}
        if(!PlayerConfig.TELEPORT_WHILE_SIEGE_IN_PROGRESS&&Normal&&npc.getCastle().getSiege().isInProgress())
        {
            var html=new NpcHtmlMessage(npc.ObjectId);
            html.setFile(p,"data/html/teleporter/castleteleporter-busy.htm");html.replace("%npcname%",npc.getName());p.sendPacket(html);return;
        }
        if(!PlayerConfig.ALT_GAME_KARMA_PLAYER_CAN_USE_GK&&p.getKarma()>0){p.sendMessage("Go away, you're not welcome here.");return;}
        if(Pays(p,l)&&Price(p,l) is >0 and var fee&&!p.destroyItemByItemId(ItemProcessType.FEE,l.FeeId,fee,npc,false))
        {
            if(l.FeeId==57)p.sendPacket(SystemMessageId.YOU_DO_NOT_HAVE_ENOUGH_ADENA);else p.sendMessage("You do not have enough "+ItemData.NameOf(l.FeeId)+".");
            return;
        }
        p.teleToLocation(l.At,0);
    }
}
internal sealed class TeleporterData
{
    static readonly TeleporterData instance=new();
    static readonly Table<Dictionary<(int,string),TeleportHolder>> all=new(Load);
    public static TeleporterData getInstance()=>instance;
    static Dictionary<(int,string),TeleportHolder> Load()
    {
        var result=new Dictionary<(int,string),TeleportHolder>();
        foreach(var f in Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"Data","teleporters"),"*.xml",SearchOption.AllDirectories))
        foreach(var npc in XElement.Load(f).Elements("npc"))
        {
            var ids=(npc.Element("npcs")?.Elements("npc").Select(n=>(int)n.Attribute("id")!)??[]).Append((int)npc.Attribute("id")!).ToArray();
            foreach(var t in npc.Elements("teleport"))
            {
                var type=Enum.Parse<TeleportType>((string)t.Attribute("type")!);string name=(string?)t.Attribute("name")??type.ToString();
                var places=t.Elements("location").Select((l,i)=>new TeleportLocation(i,(string?)l.Attribute("name")??"",new((int)l.Attribute("x")!,(int)l.Attribute("y")!,(int)l.Attribute("z")!),
                    (int?)l.Attribute("feeId")??57,(long?)l.Attribute("feeCount")??0,((string?)l.Attribute("castleId")??"").Split(';',StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray())).ToList();
                var holder=new TeleportHolder(name,type,places);
                foreach(int id in ids)result.TryAdd((id,name),holder);
            }
        }
        return result;
    }
    public TeleportHolder? getHolder(int npc,string list)=>all.Value.GetValueOrDefault((npc,list));
}
