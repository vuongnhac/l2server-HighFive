using System.Collections;
using System.Text.Json;
using System.Text.Json.Serialization;
using ItemTemplate=HighFiveWorld.ItemTemplate;
namespace HighFiveQuests;

/// <summary>Paperdoll positions, numbered as the game client and the Java server number them.</summary>
internal static class Doll
{
    internal const int UNDER=0,HEAD=1,HAIR=2,HAIR2=3,NECK=4,RHAND=5,CHEST=6,LHAND=7,REAR=8,LEAR=9,GLOVES=10,LEGS=11,FEET=12,RFINGER=13,LFINGER=14,LBRACELET=15,RBRACELET=16,DECO1=17,DECO6=22,CLOAK=23,BELT=24,TOTAL=25;
}
/// <summary>Body part masks as items carry them.</summary>
internal static class Part
{
    internal const int UNDERWEAR=1,R_EAR=2,L_EAR=4,LR_EAR=6,NECK=8,R_FINGER=16,L_FINGER=32,LR_FINGER=48,HEAD=64,R_HAND=128,L_HAND=256,GLOVES=512,CHEST=1024,LEGS=2048,FEET=4096,BACK=8192,LR_HAND=16384,FULL_ARMOR=32768,
        HAIR=0x10000,ALLDRESS=0x20000,HAIR2=0x40000,HAIRALL=0x80000,R_BRACELET=0x100000,L_BRACELET=0x200000,DECO=0x400000,BELT=0x10000000;
    /// <summary>Where a body part sits on the paperdoll, -1 for none.</summary>
    internal static int Slot(int part)=>part switch
    {
        UNDERWEAR=>Doll.UNDER,R_EAR=>Doll.REAR,L_EAR=>Doll.LEAR,NECK=>Doll.NECK,R_FINGER=>Doll.RFINGER,L_FINGER=>Doll.LFINGER,HEAD=>Doll.HEAD,R_HAND or LR_HAND=>Doll.RHAND,L_HAND=>Doll.LHAND,
        GLOVES=>Doll.GLOVES,CHEST or FULL_ARMOR or ALLDRESS=>Doll.CHEST,LEGS=>Doll.LEGS,FEET=>Doll.FEET,BACK=>Doll.CLOAK,HAIR or HAIRALL=>Doll.HAIR,HAIR2=>Doll.HAIR2,R_BRACELET=>Doll.RBRACELET,L_BRACELET=>Doll.LBRACELET,
        DECO=>Doll.DECO1,BELT=>Doll.BELT,_=>-1
    };
}
/// <summary>One item, or one pile of a stackable item.</summary>
internal sealed class ItemStack
{
    static int last=0x70000000;
    internal static int NextId()=>Interlocked.Increment(ref last);
    /// <summary>Keeps new object ids above the ones a save already uses.</summary>
    internal static void Reserve(int used)
    {
        for(int seen=last;used>seen;seen=last)if(Interlocked.CompareExchange(ref last,used,seen)==seen)return;
    }
    public int Oid {get;set;}
    public int Id {get;set;}
    public long Count {get;set;}=1;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Enchant {get;set;}
    /// <summary>What the client shows of lottery and race tickets (Java customType1 and customType2).</summary>
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Kind1 {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Kind2 {get;set;}
    /// <summary>The item whose look it wears (Java transmogId).</summary>
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Look {get;set;}
    /// <summary>Paperdoll position, -1 in the bag.</summary>
    public int Slot {get;set;}=-1;
    /// <summary>The cell of the bag window the player put it in. Worn and newly received items have none, as in Java.</summary>
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Place {get;set;}
    /// <summary>Attack attribute 0-5 (fire, water, wind, earth, holy, dark), -1 for none.</summary>
    public int Element {get;set;}=-1;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Power {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int[]? Guard {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Augment {get;set;}
    /// <summary>Minutes a shadow item may still be worn, -1 for ordinary items.</summary>
    public int Mana {get;set;}=-1;
    /// <summary>Unix milliseconds at which a rented item vanishes, 0 for never.</summary>
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public long Expires {get;set;}
    /// <summary>The pet a collar calls keeps its name and progress here.</summary>
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Named {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public HighFiveWorld.PetRecord? Beast {get;set;}
    [JsonIgnore] internal ItemTemplate? T=>HighFiveWorld.ItemData.getInstance().getTemplate(Id);
    [JsonIgnore] internal bool Worn=>Slot>=0;
    [JsonIgnore] internal bool Equipped=>Worn;
    /// <summary>Soulshot, spiritshot and blessed spiritshot charges.</summary>
    [JsonIgnore] internal int Shots;
    /// <summary>When a worn shadow item loses its next minute.</summary>
    [JsonIgnore] internal long WaneAt;
    internal static ItemStack Make(int id,long count)
    {
        var made=new ItemStack{Oid=NextId(),Id=id,Count=count};
        if(made.T is {} t)
        {
            made.Enchant=t.StartEnchant;made.Mana=t.Mana;
            if(t.Minutes>0)made.Expires=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()+t.Minutes*60000L;
        }
        return made;
    }
    /// <summary>Part of a pile under its own object id.</summary>
    internal ItemStack Split(long count){Count-=count;var part=(ItemStack)MemberwiseClone();part.Oid=NextId();part.Count=count;part.Slot=-1;part.Place=0;part.Guard=(int[]?)Guard?.Clone();return part;}
    internal static bool Stackable(int id)=>HighFiveWorld.ItemData.getInstance().getTemplate(id)?.isStackable()!=false;
    internal int[] Defence()=>Guard??new int[6];
}
/// <summary>
/// Everything a character carries, or a warehouse holds. Reads by item id give the total of all copies, so quest scripts can
/// treat it as a table of counts while the inventory windows see every single item.
/// </summary>
[JsonConverter(typeof(BagFormat))]
internal sealed class Bag:IEnumerable<KeyValuePair<int,long>>
{
    readonly List<ItemStack> items=[];
    internal IReadOnlyList<ItemStack> Items=>items;
    /// <summary>Raised for every item that changes, so the client can be told about exactly those.</summary>
    internal int Version;
    void Touch()=>Version++;
    internal ItemStack? Find(int oid)=>items.Find(i=>i.Oid==oid);
    internal ItemStack? Any(int id)=>items.Find(i=>i.Id==id);
    internal ItemStack? Worn(int slot)=>items.Find(i=>i.Slot==slot);
    internal IEnumerable<ItemStack> Wearing=>items.Where(i=>i.Slot>=0);
    internal void Bare(ItemStack made){items.Add(made);Touch();}
    /// <summary>Places used up. Quest items have their own allowance.</summary>
    internal int Used(bool quest=false)=>items.Count(i=>(i.T?.IsQuestItem==true)==quest);
    internal long Weight=>items.Sum(i=>(i.T?.getWeight()??0)*i.Count);

    // Counts by item id
    public int Count=>items.Count;
    public IReadOnlyCollection<int> Keys=>items.Select(i=>i.Id).Distinct().ToArray();
    public IReadOnlyCollection<long> Values=>this.Select(p=>p.Value).ToArray();
    public long GetValueOrDefault(int id,long fallback=0){long n=0;bool any=false;foreach(var i in items)if(i.Id==id){n+=i.Count;any=true;}return any?n:fallback;}
    public bool ContainsKey(int id)=>items.Exists(i=>i.Id==id);
    public bool TryGetValue(int id,out long count){count=GetValueOrDefault(id);return ContainsKey(id);}
    public long this[int id]
    {
        get=>TryGetValue(id,out long n)?n:throw new KeyNotFoundException("Item "+id);
        set{long now=GetValueOrDefault(id);if(value<=0)Remove(id);else if(value>now)Add(id,value-now);else if(value<now)Take(id,now-value);}
    }
    public bool Remove(int id){bool gone=items.RemoveAll(i=>i.Id==id)>0;if(gone)Touch();return gone;}
    public void Clear(){items.Clear();Touch();}
    public IEnumerator<KeyValuePair<int,long>> GetEnumerator()=>items.GroupBy(i=>i.Id).Select(g=>KeyValuePair.Create(g.Key,g.Sum(i=>i.Count))).ToList().GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator()=>GetEnumerator();

    // Changes
    /// <summary>Most copies of a single unstackable item one call may create.</summary>
    const int MOST_COPIES=1000;
    /// <summary>Adds items and returns the pile or the last copy.</summary>
    internal ItemStack Add(int id,long count)
    {
        if(count<=0)throw new ArgumentOutOfRangeException(nameof(count));
        Touch();
        if(ItemStack.Stackable(id))
        {
            if(Any(id) is {} pile){pile.Count=checked(pile.Count+count);return pile;}
            var made=ItemStack.Make(id,count);items.Add(made);return made;
        }
        if(count>MOST_COPIES)throw new ArgumentOutOfRangeException(nameof(count),$"{count} copies of item {id}");
        ItemStack one=null!;
        for(long n=0;n<count;n++)items.Add(one=ItemStack.Make(id,1));
        return one;
    }
    /// <summary>Puts an existing item in. A pile joins the pile already here.</summary>
    internal ItemStack Put(ItemStack item)
    {
        Touch();item.Slot=-1;item.Place=0;
        if(ItemStack.Stackable(item.Id)&&Any(item.Id) is {} pile){pile.Count=checked(pile.Count+item.Count);return pile;}
        items.Add(item);return item;
    }
    /// <summary>Takes an amount by item id: loose copies before worn ones, plain copies before enchanted ones.</summary>
    internal bool Take(int id,long count)
    {
        if(count<0||GetValueOrDefault(id)<count)return false;
        foreach(var i in items.Where(i=>i.Id==id).OrderBy(i=>i.Worn).ThenBy(i=>i.Enchant).ThenBy(i=>i.Augment!=0).ToArray())
        {
            if(count==0)break;
            long part=Math.Min(count,i.Count);count-=part;Take(i,part);
        }
        return true;
    }
    /// <summary>Takes an amount of one particular item out of the bag. Null if it is not there.</summary>
    internal ItemStack? Take(ItemStack item,long count)
    {
        if(count<1||count>item.Count||!items.Contains(item))return null;
        Touch();
        if(count<item.Count)return item.Split(count);
        items.Remove(item);item.Slot=-1;return item;
    }
    /// <summary>Hands an amount over to another bag, enchantment and all.</summary>
    internal ItemStack? Move(int oid,long count,Bag to)=>Find(oid) is {} item&&Take(item,count) is {} part?to.Put(part):null;
    /// <summary>Remembers the cells the player moved the items to.</summary>
    internal void Settle(IReadOnlyList<(int Oid,int At)> cells)
    {
        foreach(var (oid,at) in cells)if(Find(oid) is {Worn:false} item)item.Place=Math.Max(0,at);
        Arrange(cells.OrderBy(c=>c.At).Select(c=>c.Oid).ToArray());
    }
    /// <summary>Puts the items in the order the player arranged them.</summary>
    internal void Arrange(IReadOnlyList<int> order)
    {
        var place=order.Select((oid,i)=>(oid,i)).GroupBy(x=>x.oid).ToDictionary(g=>g.Key,g=>g.First().i);
        var sorted=items.OrderBy(i=>place.GetValueOrDefault(i.Oid,int.MaxValue)).ToArray();
        items.Clear();items.AddRange(sorted);Touch();
    }

    // Paperdoll
    void Off(int slot){if(Worn(slot) is {} old){old.Slot=-1;Touch();}}
    void On(int slot,ItemStack item){Off(slot);item.Slot=slot;item.Place=0;Touch();}
    static bool Feeds(ItemStack weapon,ItemStack ammunition)=>(weapon.T?.GearType,ammunition.T?.EtcType) is ("BOW","ARROW") or ("CROSSBOW","BOLT") or ("FISHINGROD","LURE");
    /// <summary>Wears an item and takes off whatever is in its way. False when it cannot be worn at all.</summary>
    internal bool Wear(ItemStack item,int talismans=0)
    {
        if(item.T is not {} t||!items.Contains(item))return false;
        int part=t.getBodyPart();
        if(item.Id!=21163&&Worn(Doll.CHEST)?.T?.getBodyPart()==Part.ALLDRESS&&part is Part.LR_HAND or Part.L_HAND or Part.R_HAND or Part.LEGS or Part.FEET or Part.GLOVES or Part.HEAD)return false;
        switch(part)
        {
            case Part.LR_HAND:Off(Doll.LHAND);On(Doll.RHAND,item);break;
            case Part.L_HAND:
                if(Worn(Doll.RHAND) is {} held&&held.T?.getBodyPart()==Part.LR_HAND&&!Feeds(held,item))Off(Doll.RHAND);
                On(Doll.LHAND,item);break;
            case Part.L_EAR or Part.R_EAR or Part.LR_EAR:On(Worn(Doll.LEAR)!=null&&Worn(Doll.REAR)==null?Doll.REAR:Doll.LEAR,item);break;
            case Part.L_FINGER or Part.R_FINGER or Part.LR_FINGER:On(Worn(Doll.LFINGER)!=null&&Worn(Doll.RFINGER)==null?Doll.RFINGER:Doll.LFINGER,item);break;
            case Part.FULL_ARMOR:Off(Doll.LEGS);On(Doll.CHEST,item);break;
            case Part.LEGS:if(Worn(Doll.CHEST)?.T?.getBodyPart()==Part.FULL_ARMOR)Off(Doll.CHEST);On(Doll.LEGS,item);break;
            case Part.HAIR:On(Doll.HAIR,item);break;
            case Part.HAIR2:if(Worn(Doll.HAIR)?.T?.getBodyPart()==Part.HAIRALL)Off(Doll.HAIR);On(Doll.HAIR2,item);break;
            case Part.HAIRALL:Off(Doll.HAIR2);On(Doll.HAIR,item);break;
            case Part.ALLDRESS:foreach(int slot in new[]{Doll.LEGS,Doll.LHAND,Doll.RHAND,Doll.HEAD,Doll.FEET,Doll.GLOVES})Off(slot);On(Doll.CHEST,item);break;
            case Part.DECO:
                var places=Enumerable.Range(Doll.DECO1,Math.Clamp(talismans,0,6)).ToArray();
                if(places.Length==0)return false;
                // The same talisman replaces itself, then comes the first free place, then the first of all.
                int at=places.FirstOrDefault(s=>Worn(s)?.Id==item.Id,-1);
                if(at<0)at=places.FirstOrDefault(s=>Worn(s)==null,-1);
                On(at<0?Doll.DECO1:at,item);break;
            default:
                if(Part.Slot(part) is >=0 and var only)On(only,item);else return false;
                break;
        }
        return true;
    }
    /// <summary>Puts arrows, bolts or a lure in the left hand.</summary>
    internal bool Load(ItemStack ammunition){if(!items.Contains(ammunition))return false;On(Doll.LHAND,ammunition);return true;}
    /// <summary>Takes off what is worn at a position. Talismans fall off together with their bracelet.</summary>
    internal bool Strip(int slot)
    {
        if(Worn(slot) is not {} item)return false;
        Off(slot);
        if(slot==Doll.RBRACELET)for(int s=Doll.DECO1;s<=Doll.DECO6;s++)Off(s);
        // Ammunition leaves the hand together with the weapon that shoots it.
        if(slot==Doll.RHAND&&Worn(Doll.LHAND) is {} other&&Feeds(item,other))Off(Doll.LHAND);
        return true;
    }
    internal IEnumerable<int> ObjectIds=>items.Select(i=>i.Oid);
}
/// <summary>Reads both the list of items and the older table of counts by item id.</summary>
internal sealed class BagFormat:JsonConverter<Bag>
{
    public override Bag Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options)
    {
        var bag=new Bag();
        if(reader.TokenType==JsonTokenType.StartArray)
        {
            foreach(var item in JsonSerializer.Deserialize<List<ItemStack>>(ref reader,options)!)
                if(item.Id>0&&item.Count>0){ItemStack.Reserve(item.Oid);bag.Bare(item);}
        }
        else foreach(var (id,count) in JsonSerializer.Deserialize<Dictionary<int,long>>(ref reader,options)!)if(count>0)bag.Add(id,count);
        return bag;
    }
    public override void Write(Utf8JsonWriter writer,Bag value,JsonSerializerOptions options)=>JsonSerializer.Serialize(writer,value.Items,options);
}
