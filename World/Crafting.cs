using System.Xml.Linq;
using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>Recipe books and making items from them, for oneself or for customers of a workshop.</summary>
internal static class Crafting
{
    internal const int DWARVEN=172,COMMON=1320;
    const int REACH=150;
    internal sealed record Recipe(int Id,int ScrollId,int Level,bool Dwarven,int Chance,(int Id,long Count)[] Needs,(int Id,long Count) Makes,(int Id,long Count,int Chance)? Rare,int Hp,int Mp);
    static readonly Table<Dictionary<int,Recipe>> all=new(()=>XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","Recipes.xml")).Elements("item").Select(e=>
    {
        int Use(string stat)=>e.Elements("statUse").Where(s=>(string)s.Attribute("name")! ==stat).Sum(s=>(int)s.Attribute("value")!);
        (int,long) Pile(XElement x)=>((int)x.Attribute("id")!,(long)x.Attribute("count")!);
        var rare=e.Element("productionRare");
        return new Recipe((int)e.Attribute("id")!,(int)e.Attribute("recipeId")!,(int)e.Attribute("craftLevel")!,((string)e.Attribute("type")!).Equals("dwarven",StringComparison.OrdinalIgnoreCase),(int)e.Attribute("successRate")!,
            e.Elements("ingredient").Select(Pile).ToArray(),Pile(e.Element("production")!),rare==null?null:((int)rare.Attribute("id")!,(long)rare.Attribute("count")!,(int)rare.Attribute("rarity")!),Use("HP"),Use("MP"));
    }).ToDictionary(r=>r.Id));
    internal static Recipe? Find(int id)=>all.Value.GetValueOrDefault(id);
    static readonly Table<Dictionary<int,Recipe>> scrolls=new(()=>all.Value.Values.GroupBy(r=>r.ScrollId).ToDictionary(g=>g.Key,g=>g.First()));
    internal static Recipe? ByScroll(int item)=>scrolls.Value.GetValueOrDefault(item);
    internal static Recipe[] Known(Player p,bool dwarven)=>p.P.Recipes.Select(Find).OfType<Recipe>().Where(r=>r.Dwarven==dwarven).ToArray();

    // Book
    internal static bool Learn(Player p,ItemStack scroll)
    {
        if(all.Value.Values.FirstOrDefault(r=>r.ScrollId==scroll.Id) is not {} r)return false;
        if(p.P.Recipes.Contains(r.Id)){p.sendPacket(M.THAT_RECIPE_IS_ALREADY_REGISTERED);return false;}
        int skill=p.getSkillLevel(r.Dwarven?DWARVEN:COMMON);
        if(skill<=0){p.sendPacket(M.THE_RECIPE_CANNOT_BE_REGISTERED_YOU_DO_NOT_HAVE_THE_ABILITY_TO_CREATE_ITEMS);return false;}
        if(r.Level>skill){p.sendPacket(M.YOUR_CREATE_ITEM_LEVEL_IS_TOO_LOW_TO_REGISTER_THIS_RECIPE);return false;}
        if(Known(p,r.Dwarven).Length>=p.getRecipeLimit(r.Dwarven)){p.sendPacket(new SystemMessage(M.UP_TO_S1_RECIPES_CAN_BE_REGISTERED).addInt(p.getRecipeLimit(r.Dwarven)));return false;}
        if(p.P.Bag.Take(scroll,1)==null)return false;
        p.P.Recipes.Add(r.Id);p.sendPacket(new SystemMessage(M.S1_HAS_BEEN_ADDED).addItemName(scroll.Id));p.Changed();return true;
    }
    internal static bool Open(Player p,bool dwarven)
    {
        if(p.isCastingNow()){p.sendPacket(M.YOUR_RECIPE_BOOK_MAY_NOT_BE_ACCESSED_WHILE_USING_A_SKILL);return true;}
        if(Barter.Asked(p)){p.sendMessage("You may not alter your recipe book while trading.");return true;}
        Book(p,dwarven);return true;
    }
    internal static void Book(Player p,bool dwarven)
    {
        var known=Known(p,dwarven);
        p.Post(Packet((int)ServerPackets.RECIPE_BOOK_ITEM_LIST,[dwarven?0:1,p.getMaxMp(),known.Length,..known.SelectMany((r,i)=>new object[]{r.Id,i+1})]));
    }
    internal static bool Forget(Player p,int id)
    {
        if(Find(id) is not {} r||!p.P.Recipes.Remove(id))return false;
        p.Shelf.Crafts.Remove(id);
        foreach(var k in p.P.Keys(p.Q.InitialJob).Where(k=>k.Kind==ShortcutKind.RECIPE&&k.Id==id).ToArray())Shortcuts.Delete(p,k.Slot);
        Book(p,r.Dwarven);p.Changed();return true;
    }

    // Making
    internal static void Describe(Player p,int id,int result=-1)
    {
        if(Find(id) is {} r)p.Post(Packet((int)ServerPackets.RECIPE_ITEM_MAKE_INFO,id,r.Dwarven?0:1,(int)p.getCurrentMp(),p.getMaxMp(),result));
    }
    static void DescribeShop(Player p,Player maker,int id,int result=-1)=>
        p.Post(Packet((int)ServerPackets.RECIPE_SHOP_ITEM_INFO,maker.ObjectId,id,(int)maker.getCurrentMp(),maker.getMaxMp(),result));
    internal static bool MakeOwn(Player p,int id)
    {
        if(p.Stall!=null){p.sendMessage("You cannot create items while trading.");return true;}
        if(p.isInCombat()&&!PlayerConfig.CRAFTING_IN_COMBAT||p.isInDuel()){p.sendPacket(M.WHILE_YOU_ARE_ENGAGED_IN_COMBAT_YOU_CANNOT_OPERATE_A_PRIVATE_STORE_OR_PRIVATE_WORKSHOP);return true;}
        if(Find(id) is not {} r||!p.P.Recipes.Contains(id))return false;
        return Slowly(p,p,r,()=>{if(Make(p,p,r,0) is {} good)Describe(p,id,good?1:0);else Describe(p,id,0);});
    }
    /// <summary>The prices a visitor was last shown. A maker cannot raise them unseen.</summary>
    sealed record Shown(Player Maker,Dictionary<int,long> Prices);
    internal static void ShowShop(Player p,Player maker)
    {
        var crafts=maker.Shelf.Crafts;
        p.addScript(new Shown(maker,new(crafts)));
        p.Post(Packet((int)ServerPackets.RECIPE_SHOP_SELL_LIST,[maker.ObjectId,(int)maker.getCurrentMp(),maker.getMaxMp(),p.getAdena(),crafts.Count,..crafts.SelectMany(c=>new object[]{c.Key,0,c.Value})]));
    }
    static bool SamePrice(Player p,Player maker,int id)
    {
        if(p.getScript<Shown>() is {} s&&s.Maker==maker&&s.Prices.TryGetValue(id,out long seen)&&maker.Shelf.Crafts.TryGetValue(id,out long now)&&seen==now)return true;
        p.sendPacket(M.THE_OWNER_OF_THE_PRIVATE_MANUFACTURING_STORE_HAS_CHANGED_THE_PRICE_FOR_CREATING_THIS_ITEM_PLEASE_CHECK_THE_NEW_PRICE_BEFORE_TRYING_AGAIN);
        ShowShop(p,maker);return false;
    }
    static Player? Maker(int id)=>People.Playing(id) is {Stall.Type:Stall.CRAFT} m?m:null;
    internal static bool ShopInfo(Player p,int maker,int id)
    {
        if(Maker(maker) is not {} m)return false;
        if(SamePrice(p,m,id))DescribeShop(p,m,id);
        return true;
    }
    internal static bool Back(Player p,int maker)
    {
        if(p.isDead()||(maker>0?People.Playing(maker):p.Target as Player) is not {Stall.Type:Stall.CRAFT} m||m.InstanceId!=p.InstanceId)return false;
        ShowShop(p,m);return true;
    }
    internal static bool MakeFor(Player p,int maker,int id)
    {
        if(Maker(maker) is not {} m||m==p||m.InstanceId!=p.InstanceId)return false;
        if(p.Stall!=null){p.sendMessage("You cannot create items while trading.");return true;}
        if(!p.isInsideRadius3D(m,REACH)||Find(id) is not {} r||!m.P.Recipes.Contains(id))return false;
        if(!SamePrice(p,m,id))return true;
        long price=m.Shelf.Crafts[id];
        return Slowly(m,p,r,()=>{if(Make(m,p,r,price) is {} good)DescribeShop(p,m,id,good?1:0);else DescribeShop(p,m,id);});
    }
    /// <summary>Who is at work on something (AltGameCreation), by the character that makes it.</summary>
    sealed class Workshop{internal readonly Dictionary<int,Recipe> Busy=[];}
    /// <summary>At once as usual; under AltGameCreation the work takes time, the longer the more goes into it.</summary>
    static bool Slowly(Player maker,Player customer,Recipe r,Action make)
    {
        if(!PlayerConfig.ALT_GAME_CREATION){make();return true;}
        var busy=GameWorld.Current.Service<Workshop>().Busy;
        if(busy.ContainsKey(maker.ObjectId))
        {
            if(maker==customer)customer.sendPacket(new SystemMessage(M.S2_S1).addString("You are busy creating.").addItemName(r.Makes.Id));
            else customer.sendPacket(M.PLEASE_CLOSE_THE_SETUP_WINDOW_FOR_YOUR_PRIVATE_MANUFACTURING_STORE_OR_PRIVATE_STORE_AND_TRY_AGAIN);
            return true;
        }
        if(Cannot(maker,customer,r))return true;
        busy[maker.ObjectId]=r;
        var spell=SkillData.getInstance().getSkill(r.Dwarven?DWARVEN:COMMON,1);
        // Every pass takes up as many items as the level of the maker's skill.
        long passes=Math.Max(1,(r.Needs.Sum(n=>n.Count)+maker.getSkillLevel(r.Dwarven?DWARVEN:COMMON)-1)/Math.Max(1,maker.getSkillLevel(r.Dwarven?DWARVEN:COMMON)));
        int pause=(int)(PlayerConfig.ALT_GAME_CREATION_SPEED*maker.Effects.Modify("mReuse",1)*1000);
        void Pass(long left)
        {
            if(maker.Leaving||customer.Leaving||maker.isDead()||customer.isDead()||maker!=customer&&maker.Stall?.Type!=Stall.CRAFT)
            {
                busy.Remove(maker.ObjectId);
                if(maker==customer)maker.sendMessage("Item creation aborted");else {customer.sendMessage("Manufacture aborted");maker.sendMessage("Manufacture aborted");}
                return;
            }
            if(left==0){busy.Remove(maker.ObjectId);make();return;}
            if(spell!=null)maker.broadcastPacket(new MagicSkillUse(maker,maker,spell.getId(),Math.Max(1,maker.getSkillLevel(spell.getId())),pause,0));
            maker.Post(Packets.SetupGauge(maker.ObjectId,0,pause,pause));ThreadPool.schedule(()=>Pass(left-1),100+pause);
        }
        Pass(passes);return true;
    }
    /// <summary>Whether something stands in the way of the work before it is begun.</summary>
    static bool Cannot(Player maker,Player customer,Recipe r)
    {
        if(!PlayerConfig.IS_CRAFTING_ENABLED){customer.sendMessage("Item creation is currently disabled.");return true;}
        foreach(var (id,count) in r.Needs)
            if(customer.P.Bag.Items.Where(i=>i.Id==id&&!i.Worn).Sum(i=>i.Count) is var has&&has<count)
            {
                customer.sendPacket(new SystemMessage(M.YOU_ARE_MISSING_S2_S1_REQUIRED_TO_CREATE_THAT).addItemName(id).addLong(count-has));return true;
            }
        if(maker.getCurrentMp()<r.Mp){customer.sendPacket(M.NOT_ENOUGH_MP);return true;}
        return false;
    }
    /// <summary>Slow work teaches: more the dearer the thing, less the further one is above the recipe.</summary>
    static void Teach(Player maker,Recipe r,int made,long amount)
    {
        double exp=ItemData.getInstance().getTemplate(made)!.getReferencePrice()*(double)amount/Math.Max(1,r.Level),sp=exp/10;
        if(made==r.Rare?.Id){exp*=PlayerConfig.ALT_GAME_CREATION_RARE_XPSP_RATE;sp*=PlayerConfig.ALT_GAME_CREATION_RARE_XPSP_RATE;}
        double less=Math.Pow(4,Math.Max(0,maker.getSkillLevel(r.Dwarven?DWARVEN:COMMON)-r.Level));
        maker.addExpAndSp((long)(exp/less*PlayerConfig.ALT_GAME_CREATION_XP_RATE*PlayerConfig.ALT_GAME_CREATION_SPEED),(int)(sp/less*PlayerConfig.ALT_GAME_CREATION_SP_RATE*PlayerConfig.ALT_GAME_CREATION_SPEED));
    }
    /// <summary>Works once through a recipe: the maker spends mana, the customer pays and brings the materials.</summary>
    /// <returns>Null when nothing was used up, otherwise whether the item came out.</returns>
    static bool? Make(Player maker,Player customer,Recipe r,long price)
    {
        if(!PlayerConfig.IS_CRAFTING_ENABLED){customer.sendMessage("Item creation is currently disabled.");return null;}
        if(maker.isDead()||customer.isDead()||Barter.Busy(maker)||Barter.Busy(customer)||r.Needs.Length==0||maker.getSkillLevel(r.Dwarven?DWARVEN:COMMON)<r.Level){customer.sendPacket(ActionFailed.STATIC_PACKET);return null;}
        if(customer.getAdena()<price){customer.sendPacket(M.YOU_DO_NOT_HAVE_ENOUGH_ADENA);return null;}
        foreach(var (id,count) in r.Needs)
            if(customer.P.Bag.Items.Where(i=>i.Id==id&&!i.Worn).Sum(i=>i.Count) is var has&&has<count)
            {
                customer.sendPacket(new SystemMessage(M.YOU_ARE_MISSING_S2_S1_REQUIRED_TO_CREATE_THAT).addItemName(id).addLong(count-has));return null;
            }
        if(r.Hp>0&&maker.getCurrentHp()<=r.Hp){customer.sendPacket(M.NOT_ENOUGH_HP);return null;}
        if(maker.getCurrentMp()<r.Mp){customer.sendPacket(M.NOT_ENOUGH_MP);return null;}
        if(r.Hp>0)maker.setCurrentHp(maker.getCurrentHp()-r.Hp);
        maker.setCurrentMp(maker.getCurrentMp()-r.Mp);
        bool own=maker==customer;
        if(!own&&price>0){customer.P.Grant(57,-price);maker.addAdena(ItemProcessType.TRANSFER,price,customer,false);}
        foreach(var (id,count) in r.Needs)
        {
            customer.P.Bag.Take(id,count);
            customer.sendPacket(count>1?new SystemMessage(M.S2_S1_HAS_DISAPPEARED).addItemName(id).addLong(count):new SystemMessage(M.S1_HAS_DISAPPEARED).addItemName(id));
        }
        customer.Changed();maker.Changed();
        if(Rnd.get(100)>=r.Chance)
        {
            if(own){customer.sendPacket(M.YOU_FAILED_AT_MIXING_THE_ITEM);return false;}
            maker.sendPacket(new SystemMessage(M.YOUR_ATTEMPT_TO_CREATE_S2_FOR_C1_AT_THE_PRICE_OF_S3_ADENA_HAS_FAILED).addString(customer.getName()).addItemName(r.Makes.Id).addLong(price));
            customer.sendPacket(new SystemMessage(M.C1_HAS_FAILED_TO_CREATE_S2_AT_THE_PRICE_OF_S3_ADENA).addString(maker.getName()).addItemName(r.Makes.Id).addLong(price));return false;
        }
        var (made,amount)=r.Rare is {} rare&&(rare.Id==r.Makes.Id||PlayerConfig.CRAFT_MASTERWORK)&&Rnd.get(100)<rare.Chance*PlayerConfig.CRAFT_MASTERWORK_CHANCE_RATE?(rare.Id,rare.Count):r.Makes;
        customer.P.Bag.Add(made,amount);
        if(!own)
        {
            if(amount==1)
            {
                maker.sendPacket(new SystemMessage(M.S2_HAS_BEEN_CREATED_FOR_C1_AFTER_THE_PAYMENT_OF_S3_ADENA_WAS_RECEIVED).addString(customer.getName()).addItemName(made).addLong(price));
                customer.sendPacket(new SystemMessage(M.C1_CREATED_S2_AFTER_RECEIVING_S3_ADENA).addString(maker.getName()).addItemName(made).addLong(price));
            }
            else
            {
                maker.sendPacket(new SystemMessage(M.S2_S3_HAVE_BEEN_CREATED_FOR_C1_AT_THE_PRICE_OF_S4_ADENA).addString(customer.getName()).addInt((int)amount).addItemName(made).addLong(price));
                customer.sendPacket(new SystemMessage(M.C1_CREATED_S2_S3_AT_THE_PRICE_OF_S4_ADENA).addString(maker.getName()).addInt((int)amount).addItemName(made).addLong(price));
            }
        }
        customer.sendPacket(amount>1?new SystemMessage(M.YOU_HAVE_EARNED_S2_S1_S).addItemName(made).addLong(amount):new SystemMessage(M.YOU_HAVE_EARNED_S1).addItemName(made));
        if(PlayerConfig.ALT_GAME_CREATION)Teach(maker,r,made,amount);
        return true;
    }
}
