using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>A private store or workshop someone keeps open.</summary>
internal sealed class Stall(int type)
{
    internal const int SELL=1,SELL_SETUP=2,BUY=3,BUY_SETUP=4,CRAFT=5,PACKAGE=8;
    internal readonly int Type=type;
    /// <summary>Blessings are sold here, not goods.</summary>
    internal bool Buffs {get;init;}
}
/// <summary>What a character last offered in its stores. It stays filled in until the session ends.</summary>
internal sealed class Shelf
{
    internal sealed class Offer(ItemStack item,long count,long price)
    {
        /// <summary>The item for sale, or a sample of the item wanted.</summary>
        internal readonly ItemStack Item=item;
        internal long Count=count;
        internal readonly long Price=price;
    }
    internal readonly List<Offer> Sells=[],Buys=[];
    internal readonly SortedDictionary<int,long> Crafts=[];
    /// <summary>Blessings for sale.</summary>
    internal readonly List<(int Skill,long Price)> Buffs=[];
    internal bool Package;
    internal string SellTitle="",BuyTitle="",CraftTitle="";
}
internal static class Stores
{
    const int REACH=150,TITLE=29,MOST_CRAFTS=10;
    static bool Dwarf(Player p)=>p.getRace()==Race.DWARF;
    internal static bool MayOpen(Player p)=>!p.isDead()&&!p.isMounted()&&!p.isInsideZone(ZoneId.NO_STORE)&&!p.isCastingNow()&&!Crowded(p);
    /// <summary>Whether somebody stands or sells too near for a store.</summary>
    static bool Crowded(Player p)=>World.getVisibleObjectsInRange<Creature>(p,1000).Any(c=>
        (c is Player{Sitting:true}?PrivateStoreRangeConfig.SHOP_MIN_RANGE_FROM_PLAYER:c is Npc and not HighFiveWorld.Summon?PrivateStoreRangeConfig.SHOP_MIN_RANGE_FROM_NPC:0) is >0 and var reach&&p.calculateDistance3D(c)<=reach+p.getCollisionRadius()+c.getCollisionRadius());
    static void Open(Player p,int type){p.Stall=new(type);p.Changed();}
    internal static void Close(Player p){if(p.Stall==null)return;p.Stall=null;p.Changed();OfflineTrade.Closed(p);}
    static bool Quit(Player p){Close(p);p.StandUp();return true;}

    // Setting up
    internal static bool Setup(Player p,bool sell,bool package)
    {
        if(SellBuffs.Selling(p))return false;
        if(!MayOpen(p))
        {
            if(p.isInsideZone(ZoneId.NO_STORE)||Crowded(p))p.sendPacket(M.YOU_CANNOT_OPEN_A_PRIVATE_STORE_HERE);
            return false;
        }
        if(Barter.Of(p)!=null)return false;
        bool same=sell?p.Stall?.Type is Stall.SELL or Stall.SELL_SETUP or Stall.PACKAGE:p.Stall?.Type is Stall.BUY or Stall.BUY_SETUP;
        if(same)Close(p);
        if(p.Stall!=null)return true;
        p.StandUp();Open(p,sell?Stall.SELL_SETUP:Stall.BUY_SETUP);
        if(sell)SellSetup(p,package);else BuySetup(p);
        return true;
    }
    static long Usual(ItemStack i)=>(i.T?.getReferencePrice()??0)*2;
    static object[] Priced(Shelf.Offer o)=>[..WorldPackets.Entry(o.Item,o.Count),o.Price,Usual(o.Item)];
    /// <summary>Forgets goods that are gone and trims those that became fewer.</summary>
    static void Refresh(Player p)
    {
        var s=p.Shelf;
        s.Sells.RemoveAll(o=>p.P.Bag.Find(o.Item.Oid)!=o.Item);
        foreach(var o in s.Sells)o.Count=Math.Min(o.Count,o.Item.Count);
    }
    static void SellSetup(Player p,bool package)
    {
        Refresh(p);
        var offered=p.Shelf.Sells;
        var free=ItemDesk.Available(p,true,false).Select(i=>(i,Left:i.Count-(offered.Find(o=>o.Item==i)?.Count??0))).Where(x=>x.Left>0).ToArray();
        p.Post(Packet((int)ServerPackets.PRIVATE_STORE_SELL_MANAGE_LIST,[p.ObjectId,package?1:0,p.getAdena(),free.Length,..free.SelectMany(x=>(object[])[..WorldPackets.Entry(x.i,x.Left),Usual(x.i)]),
            offered.Count,..offered.SelectMany(Priced)]));
    }
    static void BuySetup(Player p)
    {
        var kinds=p.P.Bag.Items.Where(i=>i.Id!=57&&i.T is {IsQuestItem:false}&&ItemDesk.Tradeable(i)).DistinctBy(i=>i.Id).ToArray();var wanted=p.Shelf.Buys;
        p.Post(Packet((int)ServerPackets.PRIVATE_STORE_BUY_MANAGE_LIST,[p.ObjectId,p.getAdena(),kinds.Length,..kinds.SelectMany(i=>(object[])[..WorldPackets.Entry(i),Usual(i)]),
            wanted.Count,..wanted.SelectMany(o=>(object[])[..Priced(o),o.Count])]));
    }
    static bool Fighting(Player p)
    {
        if(!p.isInCombat())return false;
        p.sendPacket(M.WHILE_YOU_ARE_ENGAGED_IN_COMBAT_YOU_CANNOT_OPERATE_A_PRIVATE_STORE_OR_PRIVATE_WORKSHOP);return true;
    }
    /// <summary>Checks both setup windows share. Shows the window again when the store may not open.</summary>
    static bool Allowed(Player p,Action again)
    {
        if(Fighting(p)){again();return false;}
        if(MayOpen(p)&&!Barter.Busy(p))return true;
        again();
        if(p.isInsideZone(ZoneId.NO_STORE)||Crowded(p))p.sendPacket(M.YOU_CANNOT_OPEN_A_PRIVATE_STORE_HERE);
        return false;
    }
    internal static bool SetSell(Player p,bool package,(int Oid,long Count,long Price)[] rows)
    {
        if(rows.Length==0||rows.Any(r=>r.Oid<1||r.Count<1||r.Price<0)){p.sendPacket(M.INCORRECT_ITEM_COUNT);Close(p);return true;}
        void Again()=>SellSetup(p,package);
        if(!Allowed(p,Again))return false;
        if(rows.Length>p.getPrivateSellStoreLimit()){Again();p.sendPacket(M.YOU_HAVE_EXCEEDED_THE_QUANTITY_THAT_CAN_BE_INPUTTED);return true;}
        var s=p.Shelf;s.Sells.Clear();s.Package=package;long total=p.getAdena();
        foreach(var (oid,count,price) in rows)
        {
            if(Inventory.MAX_ADENA/count<price||(total+=count*price)>Inventory.MAX_ADENA){s.Sells.Clear();p.sendPacket(M.YOU_HAVE_EXCEEDED_YOUR_OUT_OF_POCKET_ADENA_LIMIT);return true;}
            if(ItemDesk.Pick(p,oid,count) is {} i&&!i.Worn&&i.T is {IsQuestItem:false}&&ItemDesk.Tradeable(i)&&s.Sells.All(o=>o.Item!=i))s.Sells.Add(new(i,count,price));
        }
        if(s.Sells.Count==0){Close(p);return false;}
        p.SitDown();Open(p,package?Stall.PACKAGE:Stall.SELL);p.broadcastPacket(new RawPacket(Title(p)));return true;
    }
    internal static bool SetBuy(Player p,(int Id,long Count,long Price)[] rows)
    {
        if(rows.Length==0||rows.Any(r=>r.Id<1||r.Count<1||r.Price<0)){Close(p);return true;}
        void Again()=>BuySetup(p);
        if(!Allowed(p,Again))return false;
        if(rows.Length>p.getPrivateBuyStoreLimit()){Again();p.sendPacket(M.YOU_HAVE_EXCEEDED_THE_QUANTITY_THAT_CAN_BE_INPUTTED);return true;}
        var s=p.Shelf;s.Buys.Clear();long total=0;
        foreach(var (id,count,price) in rows)
        {
            if(p.P.Bag.Any(id)?.T is not {} t){s.Buys.Clear();Again();return false;}
            if(Inventory.MAX_ADENA/count<price||(total+=count*price)>Inventory.MAX_ADENA){s.Buys.Clear();return false;}
            if(t.Tradeable&&!t.IsQuestItem&&(count==1||t.isStackable()))s.Buys.Add(new(new ItemStack{Id=id,Count=count},count,price));
        }
        if(total>p.getAdena()){Again();p.sendPacket(M.THE_PURCHASE_PRICE_IS_HIGHER_THAN_THE_AMOUNT_OF_MONEY_THAT_YOU_HAVE_AND_SO_YOU_CANNOT_OPEN_A_PERSONAL_STORE);return true;}
        if(s.Buys.Count==0){Close(p);return false;}
        p.SitDown();Open(p,Stall.BUY);p.broadcastPacket(new RawPacket(Title(p)));return true;
    }
    /// <summary>The line above the seller's head.</summary>
    internal static byte[] Title(Player p)=>p.Stall?.Type switch
    {
        Stall.PACKAGE=>WorldPackets.Extended(ServerPackets.EX_PRIVATE_STORE_PACKAGE_MSG,p.ObjectId,p.Shelf.SellTitle),
        Stall.BUY or Stall.BUY_SETUP=>Packet((int)ServerPackets.PRIVATE_STORE_BUY_MSG,p.ObjectId,p.Shelf.BuyTitle),
        Stall.CRAFT=>Packet((int)ServerPackets.RECIPE_SHOP_MSG,p.ObjectId,p.Shelf.CraftTitle),
        _=>Packet((int)ServerPackets.PRIVATE_STORE_SELL_MSG,p.ObjectId,p.Shelf.SellTitle)
    };
    internal static bool Name(Player p,int kind,string text)
    {
        if(text.Length>TITLE)return false;
        switch(kind)
        {
            case Stall.BUY:p.Shelf.BuyTitle=text;p.Post(Packet((int)ServerPackets.PRIVATE_STORE_BUY_MSG,p.ObjectId,text));break;
            case Stall.CRAFT:p.Shelf.CraftTitle=text;break;
            case Stall.PACKAGE:p.Shelf.SellTitle=text;p.Post(WorldPackets.Extended(ServerPackets.EX_PRIVATE_STORE_PACKAGE_MSG,p.ObjectId,text));break;
            default:p.Shelf.SellTitle=text;p.Post(Packet((int)ServerPackets.PRIVATE_STORE_SELL_MSG,p.ObjectId,text));break;
        }
        return true;
    }
    internal static bool Leave(Player p)=>Quit(p);

    // Customers
    internal static bool AtCounter(Player p,Player owner)=>owner!=p&&owner.Present&&owner.InstanceId==p.InstanceId&&p.isInsideRadius3D(owner,REACH)&&!p.isCursedWeaponEquipped();
    /// <summary>A click on someone who keeps a store.</summary>
    internal static bool Visit(Player p,Player owner)
    {
        if(owner.Stall==null||!AtCounter(p,owner))return false;
        switch(owner.Stall.Type)
        {
            case Stall.PACKAGE when owner.Stall.Buffs:return SellBuffs.Offer(p,owner,0);
            case Stall.SELL or Stall.PACKAGE:
                Refresh(owner);
                p.Post(Packet((int)ServerPackets.PRIVATE_STORE_SELL_LIST,[owner.ObjectId,owner.Shelf.Package?1:0,p.getAdena(),owner.Shelf.Sells.Count,..owner.Shelf.Sells.SelectMany(Priced)]));return true;
            case Stall.BUY:
                // Every wanted item is shown with the visitor's own copy, if there is one.
                var rows=owner.Shelf.Buys.SelectMany(o=>
                {
                    var own=ItemDesk.Available(p,true,false).FirstOrDefault(i=>i.Id==o.Item.Id);
                    var shown=own??o.Item;
                    return (object[])[..WorldPackets.Entry(shown,own==null?0:Math.Min(own.Count,o.Count)),own?.Oid??0,o.Price,Usual(o.Item),o.Count];
                }).ToArray();
                p.Post(Packet((int)ServerPackets.PRIVATE_STORE_BUY_LIST,[owner.ObjectId,p.getAdena(),owner.Shelf.Buys.Count,..rows]));return true;
            case Stall.CRAFT:Crafting.ShowShop(p,owner);return true;
        }
        return false;
    }
    static void Told(Player seller,Player buyer,ItemStack i,long count)
    {
        bool pile=ItemStack.Stackable(i.Id);
        var sold=new SystemMessage(pile?M.C1_PURCHASED_S3_S2_S:M.C1_PURCHASED_S2).addString(buyer.getName()).addItemName(i.Id);
        var bought=new SystemMessage(pile?M.YOU_HAVE_PURCHASED_S3_S2_S_FROM_C1:M.YOU_HAVE_PURCHASED_S2_FROM_C1).addString(seller.getName()).addItemName(i.Id);
        if(pile){sold.addLong(count);bought.addLong(count);}
        seller.sendPacket(sold);buyer.sendPacket(bought);
    }
    /// <summary>Moves goods one way and money the other.</summary>
    static void Settle(Player seller,Player buyer,List<(Shelf.Offer Offer,ItemStack Item,long Count)> deal,long total,List<Shelf.Offer> list)
    {
        buyer.P.Grant(57,-total);if(total>0)seller.P.Grant(57,total);
        foreach(var (offer,item,count) in deal)
        {
            var moved=seller.P.Bag.Move(item.Oid,count,buyer.P.Bag)!;
            if((offer.Count-=count)<=0)list.Remove(offer);
            Told(seller,buyer,moved,count);
        }
        seller.Changed();buyer.Changed();OfflineTrade.Traded(seller);OfflineTrade.Traded(buyer);
    }
    internal static bool Buy(Player p,int ownerId,(int Oid,long Count,long Price)[] rows)
    {
        if(rows.Length==0||rows.Any(r=>r.Oid<1||r.Count<1||r.Price<0)||People.Playing(ownerId) is not {} owner||!AtCounter(p,owner)||owner.Stall is not {Type:Stall.SELL or Stall.PACKAGE,Buffs:false}||Barter.Of(p)!=null)return false;
        var shelf=owner.Shelf;rows=rows.DistinctBy(r=>r.Oid).ToArray();
        if(owner.Stall.Type==Stall.PACKAGE&&shelf.Sells.Count>rows.Length)return false;
        var deal=new List<(Shelf.Offer,ItemStack,long)>();long total=0;
        foreach(var (oid,wanted,price) in rows)
        {
            if(shelf.Sells.Find(o=>o.Item.Oid==oid&&o.Price==price) is not {} offer){if(shelf.Package)return false;continue;}
            long count=Math.Min(wanted,offer.Count);
            if(shelf.Package&&count!=offer.Count)return false;
            if(Inventory.MAX_ADENA/count<price||(total+=count*price)>Inventory.MAX_ADENA)return false;
            if(ItemDesk.Pick(owner,oid,count)!=offer.Item||offer.Item.Worn||!ItemDesk.Tradeable(offer.Item))return false;
            deal.Add((offer,offer.Item,count));
        }
        if(deal.Count==0)return false;
        if(total>p.getAdena()){p.sendPacket(M.YOU_DO_NOT_HAVE_ENOUGH_ADENA);return false;}
        if(total>Inventory.MAX_ADENA-owner.getAdena()){p.sendPacket(M.YOU_HAVE_EXCEEDED_THE_QUANTITY_THAT_CAN_BE_INPUTTED);return false;}
        if(!ItemDesk.Fits(p,deal.Select(d=>(d.Item2,d.Item3))))return false;
        Settle(owner,p,deal,total,shelf.Sells);
        if(shelf.Sells.Count==0)Close(owner);
        return true;
    }
    internal static bool Sell(Player p,int ownerId,(int Oid,int Id,long Count,long Price)[] rows)
    {
        if(rows.Length==0||rows.Any(r=>r.Oid<1||r.Id<1||r.Count<1||r.Price<0)||People.Playing(ownerId) is not {} owner||!AtCounter(p,owner)||owner.Stall?.Type!=Stall.BUY||Barter.Of(p)!=null)return false;
        var shelf=owner.Shelf;bool any=false;
        foreach(var (oid,id,wanted,price) in rows)
        {
            if(shelf.Buys.Find(o=>o.Item.Id==id) is not {} offer||offer.Price!=price)continue;
            long count=Math.Min(wanted,offer.Count);
            if(Inventory.MAX_ADENA/count<price)break;
            long total=count*price;
            if(owner.getAdena()<total)continue;
            if((ItemDesk.Pick(p,oid,count)??ItemDesk.Available(p,true,false).FirstOrDefault(i=>i.Id==id&&i.Count>=count)) is not {} item)continue;
            if(item.Id!=id)return false;
            if(item.Worn||!ItemDesk.Tradeable(item))continue;
            if(total>Inventory.MAX_ADENA-p.getAdena()||count>long.MaxValue-owner.P.Bag.GetValueOrDefault(id)){p.sendPacket(M.YOU_HAVE_EXCEEDED_THE_QUANTITY_THAT_CAN_BE_INPUTTED);continue;}
            // The owner pays only for what it can carry.
            if(!owner.getInventory().validateCapacity(ItemDesk.Places(owner.P.Bag,[(item,count)])))continue;
            Settle(p,owner,[(offer,item,count)],total,shelf.Buys);any=true;
        }
        if(shelf.Buys.Count==0)Close(owner);
        return any;
    }

    // Workshops
    internal static bool CraftSetup(Player p,bool dwarven)
    {
        if(p.isDead()||dwarven&&p.isMounted()||Barter.Of(p)!=null)return false;
        Close(p);p.StandUp();
        var known=Crafting.Known(p,dwarven&&p.getSkillLevel(Crafting.DWARVEN)>0);var s=p.Shelf;
        foreach(int id in s.Crafts.Keys.ToArray())if(!p.P.Recipes.Contains(id)||Crafting.Find(id)?.Dwarven!=dwarven)s.Crafts.Remove(id);
        p.Post(Packet((int)ServerPackets.RECIPE_SHOP_MANAGE_LIST,[p.ObjectId,(int)Math.Min(int.MaxValue,p.getAdena()),dwarven?0:1,known.Length,..known.SelectMany((r,i)=>new object[]{r.Id,i+1}),
            s.Crafts.Count,..s.Crafts.SelectMany(c=>new object[]{c.Key,0,c.Value})]));
        return true;
    }
    internal static bool SetCrafts(Player p,(int Id,long Price)[] rows)
    {
        if(rows.Length is 0 or >MOST_CRAFTS||rows.Any(r=>r.Price<0)){Close(p);return true;}
        if(Fighting(p))return false;
        if(p.isInsideZone(ZoneId.NO_STORE)||Crowded(p)){p.sendPacket(M.YOU_CANNOT_OPEN_A_PRIVATE_WORKSHOP_HERE);return false;}
        if(!MayOpen(p)||Barter.Busy(p)||rows.Any(r=>!p.P.Recipes.Contains(r.Id)||r.Price>Inventory.MAX_ADENA))return false;
        p.Shelf.Crafts.Clear();foreach(var (id,price) in rows)p.Shelf.Crafts[id]=price;
        p.SitDown();Open(p,Stall.CRAFT);p.broadcastPacket(new RawPacket(Title(p)));return true;
    }
}
