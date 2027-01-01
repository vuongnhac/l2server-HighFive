namespace HighFiveWorld;
using HighFiveQuests;
using M=SystemMessageId;
internal static partial class Admin
{
    static readonly Dictionary<string,int> coins=new(StringComparer.OrdinalIgnoreCase)
        {["adena"]=57,["ancientadena"]=5575,["festivaladena"]=6673,["blueeva"]=4355,["goldeinhasad"]=4356,["silvershilen"]=4357,["bloodypaagrio"]=4358,["fantasyislecoin"]=13067};
    static readonly Dictionary<string,int> worn=new()
        {["h"]=Doll.HEAD,["c"]=Doll.CHEST,["g"]=Doll.GLOVES,["l"]=Doll.LEGS,["b"]=Doll.FEET,["w"]=Doll.RHAND,["s"]=Doll.LHAND,["le"]=Doll.LEAR,["re"]=Doll.REAR,["lf"]=Doll.LFINGER,["rf"]=Doll.RFINGER,["n"]=Doll.NECK,["un"]=Doll.UNDER,["ba"]=Doll.CLOAK,["be"]=Doll.BELT};
    static readonly string[] aspects=["FIRE","WATER","WIND","EARTH","HOLY","DARK"];
    const int UNSTACKED=10,ELEMENT_LIMIT=450,ENCHANT_LIMIT=65535;

    /// <summary>Items made out of thin air, taken away and improved.</summary>
    static void Goods(Register On)
    {
        On("itemcreate",null,c=>c.Show("itemcreation.htm"));
        On("create_item","Usage: //create_item <itemId> [amount] [enchant]",c=>
        {
            bool fine=c.Int(1)!=null&&(c.Count<2||c.Long(2)>0)&&(c.Count<3||c.Int(3)>=0);
            if(fine)Create(c,c.GM,c.Int(1)!.Value,c.Long(2)??1,c.Int(3)??0);else c.Say("Specify a valid number.");
            c.Show("itemcreation.htm");return fine;
        });
        On("give_item_target","Usage: //give_item_target <itemId> [amount]",c=>
        {
            if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
            bool fine=c.Int(1)!=null&&(c.Count<2||c.Long(2)>0);
            if(fine)Create(c,p,c.Int(1)!.Value,c.Long(2)??1);else c.Say("Specify a valid number.");
            c.Show("itemcreation.htm");return fine;
        });
        On("create_coin","Usage: //create_coin <name> [amount]",c=>
        {
            bool fine=c.Arg(1) is {} name&&coins.TryGetValue(name,out int id)&&(c.Count<2||c.Long(2)>0)&&Create(c,c.GM,id,c.Long(2)??1);
            c.Show("itemcreation.htm");return fine;
        });
        On("give_item_to_all","Usage: //give_item_to_all <itemId> [amount]",c=>
        {
            if(c.Int(1) is not {} id||c.Count>1&&!(c.Long(2)>0))return false;
            long amount=c.Long(2)??1;
            if(!Exists(c,id,amount,out var t))return true;
            int n=0;
            foreach(var p in World.getPlayers())if(p!=c.GM&&p.isOnline()&&Hand(p,id,amount)!=null){p.sendMessage($"Admin spawned {amount} {t.getName()} in your inventory.");n++;}
            return c.Say($"{n} players rewarded with {t.getName()}");
        });
        On("show_inv inventory",null,c=>Owner(c) is not {} p||Inventory(c.GM,p,c.Int(1)??0,c.Arg(2)));
        On("delete_item",null,c=>
        {
            if(Owner(c) is not {} p)return true;
            if(c.Int(1) is {} oid&&p.P.Bag.Find(oid) is {} i)Throw(p,i,i.Count);else c.GM.sendMessage("Item not found, refreshing list.");
            return Inventory(c.GM,p,c.Int(2)??0,c.Arg(3));
        });
        // The amount field may be left empty, then the page and the category move one place forward.
        On("add_item_count",null,c=>Count(c,c.Count<4?null:c.Long(2),Math.Max(2,c.Count-1)));
        On("item_count_inc",null,c=>Count(c,1,2));
        On("item_count_dec",null,c=>Count(c,-1,2));
        On("destroy_items destroyitems",null,c=>Empty(c,false));
        On("destroy_all_items destroyallitems",null,c=>Empty(c,true));
        On("summon","Usage: //summon <id> [count]",c=>
        {
            if(c.Count==0)return false;
            if(c.Int(1) is not {} id||c.Count>1&&c.Long(2)==null)return c.Say("Incorrect format for command 'summon'");
            long count=c.Long(2)??1;
            if(id<1000000)return id<1||count<1||Also(c.GM,$"create_item {id} {count}");
            c.Say("This is only a temporary spawn. The mob(s) will NOT respawn.");
            return id==1000000||count<1||Also(c.GM,$"spawn_once {id-1000000} {count}");
        });
        On("search",null,Search);
        On("enchant",null,c=>c.Show("enchant.htm"));
        foreach(var (key,slot) in worn)On((key.Length==1?"sete":"set")+key,null,c=>{Improve(c,slot);return c.Show("enchant.htm");});
        foreach(string key in new[]{"h","c","l","g","b","w","s"})On("setl"+key,"Usage: //setl"+key+" <element> <value>[0-450]",c=>Imbue(c,worn[key]));
        On("gmshop",null,c=>c.Show("gmshops.htm"));
        On("buy","Please specify buylist.",c=>{if(c.Int(1) is not {} list)return false;BuyList.Show(null,c.GM,list);c.GM.sendPacket(ActionFailed.STATIC_PACKET);return true;});
    }
    static bool Exists(Call c,int id,long amount,out ItemTemplate t)
    {
        t=ItemData.getInstance().getTemplate(id)!;
        if(t==null){c.Say("This item doesn't exist.");return false;}
        if(amount<=UNSTACKED||t.isStackable())return true;
        c.Say("This item does not stack - Creation aborted.");return false;
    }
    /// <summary>Puts items in a bag. Null when a pile would grow beyond what it can hold.</summary>
    static ItemStack? Hand(Player p,int id,long amount)
    {
        if(amount>(id==57?HighFiveWorld.Inventory.MAX_ADENA:long.MaxValue)-p.P.Bag.GetValueOrDefault(id))return null;
        var made=p.P.Bag.Add(id,amount);p.Changed();return made;
    }
    static bool Create(Call c,Player to,int id,long amount,int enchant=0)
    {
        if(!Exists(c,id,amount,out var t))return true;
        if(Hand(to,id,amount) is not {} made)return c.Tell(M.YOU_HAVE_EXCEEDED_THE_QUANTITY_THAT_CAN_BE_INPUTTED);
        if(enchant>0)
        {
            if(t.Enchantable){made.Enchant=PlayerConfig.OVER_ENCHANT_PROTECTION?Math.Min(enchant,Ceiling(t).Most):enchant;to.Changed();}
            else c.Say("This item is not enchantable, no enchant applied.");
        }
        if(to!=c.GM)to.sendMessage($"Admin spawned {amount} {t.getName()} in your inventory.");
        return c.Say($"You have spawned {amount} {t.getName()}({id}) in {to.getName()} inventory.");
    }
    /// <summary>How far scrolls can take a kind of item, which is also as far as players other than staff may be helped.</summary>
    internal static (string Kind,int Most) Ceiling(ItemTemplate t)=>t.isWeapon()?("weapon",15):t.getType2()==2?("accessory",0):("armor",15);
    static void Improve(Call c,int slot)
    {
        if(c.Count==0){c.Say("Please specify a new enchant value.");return;}
        if(c.Int(1) is not {} level){c.Say("Please specify a valid new enchant value.");return;}
        if(level is <0 or >ENCHANT_LIMIT){c.Say("You must set the enchant level to be between 0-65535.");return;}
        if(c.GM.getTarget()!=null&&c.Target==null){c.Tell(M.INVALID_TARGET);return;}
        var p=TargetOrSelf(c);
        if(p.P.Bag.Worn(slot) is not {T:{} t} i)return;
        var (kind,most)=Ceiling(t);
        if(PlayerConfig.OVER_ENCHANT_PROTECTION&&!p.isGM()&&level>most){c.Say($"Maximum enchantment for {kind} items is {most}.");level=most;}
        int old=i.Enchant;i.Enchant=level;p.Changed();p.broadcastUserInfo();
        c.Say($"Changed enchantment of {p.getName()}'s {t.getName()} from {old} to {level}.");
        p.sendMessage($"Admin has changed the enchantment of your {t.getName()} from {old} to {level}.");
    }
    static bool Imbue(Call c,int slot)
    {
        int type=Array.FindIndex(aspects,a=>a.equalsIgnoreCase(c.Arg(1)??""));
        if(c.Count<2||c.Int(2) is not (>=0 and <=ELEMENT_LIMIT and var power))return false;
        if(c.GM.getTarget()!=null&&c.Target==null)return c.Tell(M.INVALID_TARGET);
        var p=TargetOrSelf(c);
        if(p.P.Bag.Worn(slot) is not {T:{} t} i)return true;
        string Shown()=>t.isWeapon()?i.Element<0?"None":$"{aspects[i.Element]} +{i.Power}":type<0||i.Defence()[type]==0?"None":$"{aspects[type]} +{i.Defence()[type]}";
        string old=Shown();
        if(t.isWeapon()){i.Element=power==0?-1:type;i.Power=i.Element<0?0:power;}
        else if(type<0)i.Guard=null;
        else{var guard=(int[])i.Defence().Clone();guard[type]=power;i.Guard=guard.Any(g=>g>0)?guard:null;}
        p.Changed();
        c.Say($"Changed elemental power of {p.getName()}'s {t.getName()} from {old} to {Shown()}.");
        if(p!=c.GM)p.sendMessage($"{c.GM.getName()} has changed the elemental power of your {t.getName()} from {old} to {Shown()}.");
        return true;
    }
    static void Throw(Player p,ItemStack i,long count)
    {
        if(i.Worn&&count==i.Count)ItemDesk.TakeOff(p,i.Slot,false);
        p.P.Bag.Take(i,count);p.sendPacket(new SystemMessage(M.S2_S1_HAS_DISAPPEARED).addItemName(i.Id).addLong(count));p.Changed();
    }
    static bool Empty(Call c,bool worn)
    {
        var p=c.GM;
        foreach(var i in p.P.Bag.Items.Where(i=>worn||!i.Worn).ToArray()){if(i.Worn)ItemDesk.TakeOff(p,i.Slot,false);p.P.Bag.Take(i,i.Count);}
        p.Changed();return true;
    }

    // The bag of another player
    static readonly string[] shelves=["ALL","EQUIP","SUPPLY","MATERIAL","MISC","QUEST"],shelfNames=["All Items","Equipment","Supplies","Materials","Misc","Quest"];
    static Player? Owner(Call c)
    {
        if(c.Target is {} p)return p;
        c.GM.sendMessage(c.GM.getTarget()==null?"Select a target":"Target need to be player");return null;
    }
    static string Shelf(ItemStack i)=>i.T is not {} t?"MISC":t.Equipable?"EQUIP":t.IsQuestItem?"QUEST":t.EtcType switch{"POTION" or "SCROLL" or "ELIXIR"=>"SUPPLY","MATERIAL" or "RECIPE" or "SEED" or "SEED2"=>"MATERIAL",_=>"MISC"};
    static bool Count(Call c,long? change,int page)
    {
        if(Owner(c) is not {} p)return true;
        if(change is not {} by)c.GM.sendMessage("Invalid quantity.");
        else if(c.Int(1) is not {} oid||p.P.Bag.Find(oid) is not {T:{} t} i)c.GM.sendMessage("Item not found.");
        else if(!t.isStackable())c.GM.sendMessage("Item is not stackable.");
        else if(by<=0&&c.Name=="add_item_count")c.GM.sendMessage("Enter a positive amount to add.");
        else if(by<0)Throw(p,i,Math.Min(i.Count,-by));
        else if(Hand(p,i.Id,by)==null)c.Tell(M.YOU_HAVE_EXCEEDED_THE_QUANTITY_THAT_CAN_BE_INPUTTED);
        return Inventory(c.GM,p,c.Int(page)??0,c.Arg(page+1));
    }
    static bool Inventory(Player gm,Player p,int page,string? shelf)
    {
        int at=Math.Max(0,Array.IndexOf(shelves,shelf));string code=shelves[at];
        int piles=at==0?2:3,copies=at==0?3:5;
        // A page is full once it has its share of piles, which take two lines, or of single items.
        var pages=new List<List<ItemStack>>{new()};int stacked=0,single=0;
        foreach(var i in p.P.Bag.Items.Where(i=>at==0||Shelf(i)==code).OrderBy(i=>i.Oid))
        {
            bool pile=ItemStack.Stackable(i.Id);
            if(pile?stacked>=piles:single>=copies){pages.Add([]);stacked=single=0;}
            pages[^1].Add(i);if(pile)stacked++;else single++;
        }
        page=Math.Clamp(page,0,pages.Count-1);
        string Cell(int width,string text,string more="")=>$"<td width={width}{more}>{text}</td>";
        string rows=string.Concat(pages[page].Select(i=>
        {
            bool pile=ItemStack.Stackable(i.Id);string on=$"{i.Oid} {page} {code}";
            string row="<tr>"+Cell(232,$"<font color=\"LEVEL\">[{i.Id}] {ItemData.NameOf(i.Id)}{(pile?$" ({i.Count})":i.Enchant>0?$" (+{i.Enchant})":"")}</font>")+Cell(38,Button("x","delete_item "+on,18,18)," align=right")+"</tr>";
            if(pile)row+="<tr><td colspan=2 width=270><table cellpadding=0 cellspacing=1 border=0><tr>"+Cell(48,$"<edit var=\"qty_{i.Oid}\" width=45 height=12 type=\"number\">")
                +Cell(32,Button("Add",$"add_item_count {i.Oid} $qty_{i.Oid} {page} {code}",30,18))+Cell(18,Button("+","item_count_inc "+on,18,18))+Cell(18,Button("-","item_count_dec "+on,18,18))+"</tr></table></td></tr>";
            return row+"<tr><td width=232><img src=\"L2UI.SquareGray\" width=1 height=12></td><td width=38></td></tr>";
        }));
        string Leaf(string text,int step)=>Button(text,$"show_inv 0 {shelves[(at+step+shelves.Length)%shelves.Length]}",70);
        return Show(gm,"inventory.htm",("PLAYER_NAME",p.getName()),
            ("CAT_HEADER","<table width=280><tr>"+Cell(90,Leaf("<Cat",-1)," align=center")+Cell(100,$"<font color=\"LEVEL\">{shelfNames[at]}</font>"," align=center")+Cell(90,Leaf("Cat>",1)," align=center")+"</tr></table>"),
            ("ITEMS","<table width=270 border=0 cellpadding=0 cellspacing=1>"+rows+"</table>"),
            ("PREV_BUTTON",page>0?Button("<Prev",$"show_inv {page-1} {code}",70):""),("NEXT_BUTTON",page<pages.Count-1?Button("Next>",$"show_inv {page+1} {code}",70):""),
            ("CURRENT_PAGE",page+1),("MAX_PAGES",pages.Count));
    }

    static bool Search(Call c)
    {
        const int PER=15,MOST=100;
        if(c.Arg(1) is not {} word)return c.Show("search.htm",("items",""),("pages",""));
        var found=ItemData.All.Where(t=>t.getName().Contains(word,StringComparison.OrdinalIgnoreCase)).OrderBy(t=>t.Id).ToArray();
        string safe=word.Replace("<","&lt;").Replace("\"","");
        if(found.Length==0)return c.Show("search.htm",("items",$"<tr><td>No items found with word {safe}.</td></tr>"),("pages",""));
        int pages=Math.Min(MOST,(found.Length+PER-1)/PER),page=Math.Clamp(c.Int(2)??1,1,pages);
        string Marked(string name){int at=name.IndexOf(word,StringComparison.OrdinalIgnoreCase);return name[..at]+"<font color=\"LEVEL\">"+name.Substring(at,word.Length)+"</font>"+name[(at+word.Length)..];}
        return c.Show("search.htm",
            ("items",string.Concat(found.Skip((page-1)*PER).Take(PER).Select(t=>$"<tr><td align=center>{Button("Add","create_item "+t.Id,32,22)}</td><td>{t.Id}</td><td><font name=\"hs8\" color={(t.isStackable()?"008000":"ff0000")} size=-1>ST</font></td>"
                +$"<td align=center><font name=\"hs8\" color=ae9977 size=-1>{(t.getCrystalType()=="NONE"?"NG":t.getCrystalType())}</font></td><td>{Marked(t.getName())}</td></tr>"))),
            ("pages",string.Concat(Enumerable.Range(1,pages).Select(n=>n==page?n+"&nbsp;":$"<a action=\"bypass -h admin_search {safe} {n}\">{n}</a>&nbsp;"))));
    }
}
