using System.Globalization;
using System.Xml.Linq;
using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>Players who sit down and cast their blessings for money (SellBuffsManager and SellBuffBypassHandler). Off unless SellBuffs.ini allows it.</summary>
internal static class SellBuffs
{
    const string VERB="sellbuff",DIR="data/html/mods/SellBuffs/",PATTERN="<table border=0 cellpadding=0 cellspacing=0 background=\"L2UI_CH3.refinewnd_back_Pattern\"><tr><td><br><br><br></td></tr>";
    const int PAGE=10,LONGEST=40;
    static readonly Lazy<HashSet<int>> allowed=new(()=>[..XElement.Load(DataFile.At("world","SellBuffData.xml")).Descendants("skill").Select(s=>(int)s.Attribute("id")!)]);
    static bool On=>SellBuffsConfig.SELLBUFF_ENABLED;
    internal static bool Selling(Player p)=>p.Stall?.Buffs==true;
    internal static bool Knows(string command)=>On&&(command.StartsWith(VERB,StringComparison.Ordinal)||command=="voice .sellbuff");
    static List<(int Skill,long Price)> List(Player p)=>p.Shelf.Buffs;
    static bool Say(Player p,string text){p.sendMessage(text);return false;}

    /// <summary>The .sellbuff command.</summary>
    internal static bool Menu(Player p)=>Page(p,Selling(p)?"BuffMenu_already.html":"BuffMenu.html","");
    static bool Page(Player p,string file,string list)=>Boards.Send(p,(HtmCache.getInstance().getHtm(p,DIR+file)??"").Replace("%list%",list));
    internal static bool Run(Player p,string command)
    {
        if(command.Any(char.IsControl)||command.Length>100)return false;
        var words=command.Split(' ',StringSplitOptions.RemoveEmptyEntries);
        int Number(int at)=>words.Length>at&&int.TryParse(words[at],NumberStyles.None,CultureInfo.InvariantCulture,out int n)?n:-1;
        switch(words[0])
        {
            case "voice":return Menu(p);
            case VERB+"start":return words.Length>1&&!Selling(p)&&Open(p,"BUFF SELL: "+string.Join(' ',words.Skip(1))+" ");
            case VERB+"stop":
                if(!Selling(p))return false;
                Stores.Leave(p);return Menu(p);
            case VERB+"buymenu":return Seller(p,Number(1)) is {} s&&Offer(p,s,Number(2));
            case VERB+"buyskill" or VERB+"buyskillPet":return Seller(p,Number(1)) is {} from&&Buy(p,from,Number(2),Number(3),words[0].EndsWith("Pet"));
        }
        if(Selling(p))return false;
        int id=Number(1);
        switch(words[0])
        {
            case VERB+"add":return Choice(p,id);
            case VERB+"edit":return Edit(p);
            case VERB+"addskill":
                if(p.getKnownSkill(id) is not {} skill||!allowed.Value.Contains(id)||!Price(p,words,out long price))return false;
                if(List(p).Count>=SellBuffsConfig.SELLBUFF_MAX_BUFFS)return Say(p,"You already reached max count of buffs! Max buffs is: "+SellBuffsConfig.SELLBUFF_MAX_BUFFS);
                if(List(p).Any(b=>b.Skill==id))return false;
                List(p).Add((id,price));p.sendMessage(skill.getName()+" has been added!");return Choice(p,0);
            case VERB+"changeprice":
                int at=List(p).FindIndex(b=>b.Skill==id);
                // Java takes any price here, a negative one as well, which would pay the customer.
                if(at<0||p.getKnownSkill(id) is not {} known||!Price(p,words,out long changed))return false;
                List(p)[at]=(id,changed);p.sendMessage($"Price of {known.getName()} has been changed to {changed}!");return Edit(p);
            case VERB+"remove":
                if(List(p).RemoveAll(b=>b.Skill==id)==0)return false;
                p.sendMessage($"Skill {SkillData.getInstance().getSkill(id,1)?.getName()} has been removed!");return Edit(p);
        }
        return false;
    }
    static bool Price(Player p,string[] words,out long price)
    {
        price=-1;if(words.Length<3)return false;
        if(!long.TryParse(words[2],NumberStyles.None,CultureInfo.InvariantCulture,out price)||price>SellBuffsConfig.SELLBUFF_MAX_PRICE)return Say(p,"Too big price! Maximum price is "+SellBuffsConfig.SELLBUFF_MAX_PRICE);
        return price>=SellBuffsConfig.SELLBUFF_MIN_PRICE||Say(p,"Too small price! Minimum price is "+SellBuffsConfig.SELLBUFF_MIN_PRICE);
    }

    // Selling
    /// <summary>Java has these rules too but forgot to ask for them.</summary>
    static bool May(Player p)
    {
        if(p.isAlikeDead())return Say(p,"You can't sell buffs in fake death!");
        if(p.InOlympiad||OlympiadManager.getInstance().isRegistered(p))return Say(p,"You can't sell buffs with Olympiad status!");
        if(p.isRegisteredOnEvent())return Say(p,"You can't sell buffs while registered in an event!");
        if(p.isCursedWeaponEquipped()||p.getKarma()>0)return Say(p,"You can't sell buffs in Chaotic state!");
        if(p.isInDuel())return Say(p,"You can't sell buffs in Duel state!");
        if(p.isFishing())return Say(p,"You can't sell buffs while fishing.");
        if(p.isMounted()||p.isFlyingMounted()||p.isFlying())return Say(p,"You can't sell buffs in Mount state!");
        if(p.isTransformed())return Say(p,"You can't sell buffs in Transform state!");
        if(p.isInsideZone(ZoneId.NO_STORE)||!p.isInsideZone(ZoneId.PEACE)||Penalties.Jailed(p))return Say(p,"You can't sell buffs here!");
        return p.Stall==null&&Barter.Of(p)==null&&!Barter.Busy(p)&&Stores.MayOpen(p);
    }
    static bool Open(Player p,string title)
    {
        if(List(p).Count==0)return Say(p,"Your list of buffs is empty, please add some buffs first!");
        if(title.Length>LONGEST)return Say(p,"Your title cannot exceed 29 characters in length. Please try again.");
        if(!May(p))return false;
        p.SitDown();p.Shelf.SellTitle=title;p.Stall=new(Stall.PACKAGE){Buffs=true};p.Changed();p.broadcastPacket(new RawPacket(Stores.Title(p)));return Menu(p);
    }

    // Buying
    static Player? Seller(Player p,int id)=>People.Playing(id) is {} s&&Selling(s)&&!p.isDead()&&Stores.AtCounter(p,s)?s:null;
    internal static bool Offer(Player p,Player seller,int from)
    {
        if(List(seller).Count==0)return false;
        from=Math.Max(0,from);var rows=List(seller).Skip(from).Take(PAGE).ToArray();string coin=ItemData.getInstance().getTemplate(SellBuffsConfig.SELLBUFF_PAYMENT_ID)?.getName()??"";
        string Push(string verb,int id)=>$"<td align=center fixwidth=\"50\">{Button("Buy Buff",$"{verb} {seller.ObjectId} {id} {from}",85,26)}</td>";
        string list="<br>"+NpcView.Gauge((long)seller.getCurrentMp(),seller.getMaxMp(),"MP")+"<br>"+PATTERN+"<tr><td fixwidth=\"20\"></td>"+Head(("Icon",75),("Name",155),("Level",85),("MP Cost",100),("Price",140),("Player",90),("Pet",90))+"<td fixwidth=\"20\"></td></tr><tr><td><br></td></tr>"
            +string.Concat(rows.Select(r=>seller.getKnownSkill(r.Skill) is not {} s?"":$"<tr><td fixwidth=\"20\"></td>{About(s,"center")}<td align=center> <font color=\"1E90FF\">{Mana(s)}</font></td><td align=center> {Money(r.Price)} <font color=\"LEVEL\"> {coin}</font> </td>{Push(VERB+"buyskill",r.Skill)}{Push(VERB+"buyskillPet",r.Skill)}</tr><tr><td><br><br></td></tr>"))
            +string.Concat(Enumerable.Repeat("<tr><td fixwidth=\"20\" height=\"32\"></td></tr><tr><td><br><br></td></tr>",PAGE-rows.Length))+"</table>"+Turn($"{VERB}buymenu {seller.ObjectId} ",from,List(seller).Count);
        return Page(p,"BuffBuyMenu.html",list);
    }
    static long Mana(Skill s)=>(long)s.getMpConsume()*SellBuffsConfig.SELLBUFF_MP_MULTIPLER;
    static bool Buy(Player p,Player seller,int id,int page,bool pet)
    {
        int at=List(seller).FindIndex(b=>b.Skill==id);
        if(at<0||seller.getKnownSkill(id) is not {} skill)return false;
        string name=skill.getName();long mana=Mana(skill),price=List(seller)[at].Price;int coin=SellBuffsConfig.SELLBUFF_PAYMENT_ID,needs=skill.getItemConsumeId(),count=skill.getItemConsumeCount();
        bool Refuse(string why){p.sendMessage(why);return Offer(p,seller,page);}
        if(seller.getCurrentMp()<mana)return Refuse($"{seller.getName()} has not enough mana for {name}!");
        if(needs>0&&count>0&&seller.P.Bag.GetValueOrDefault(needs)<count)
        {
            string what=ItemData.getInstance().getTemplate(needs)?.getName()??"required item";
            seller.sendMessage($"{p.getName()} tried to buy {name} but you do not have enough {what}!");return Refuse($"{seller.getName()} doesn't have enough {what} to cast {name}!");
        }
        if(pet&&p.Beast==null)return Refuse("You don't have a pet or servitor.");
        if(p.P.Bag.GetValueOrDefault(coin)<price||seller.P.Bag.GetValueOrDefault(coin)>Inventory.MAX_ADENA-price)return Refuse("Not enough items!");
        if(!p.destroyItemByItemId(ItemProcessType.BUY,coin,price,seller,true))return false;
        seller.addItem(ItemProcessType.SELL,coin,price,p,true);
        seller.setCurrentMp(seller.getCurrentMp()-mana);
        if(needs>0&&count>0)seller.destroyItemByItemId(ItemProcessType.FEE,needs,count,p,true);
        skill.applyEffects(seller,pet?p.Beast!:p);seller.Changed();p.Changed();OfflineTrade.Traded(seller);
        return Offer(p,seller,page);
    }

    // Pages
    static string Money(long n)=>n.ToString("#,##0",CultureInfo.InvariantCulture);
    static string Button(string text,string command,int width,int height)=>$"<button value=\"{text}\" action=\"bypass -h {command}\" width=\"{width}\" height=\"{height}\" back=\"L2UI_ct1.button_df\" fore=\"L2UI_ct1.button_df\">";
    static string Head(params (string Text,int Width)[] all)=>string.Concat(all.Select(h=>$"<td> <button action=\"\" value=\"{h.Text}\" width={h.Width} height=23 back=\"L2UI_CT1.OlympiadWnd_DF_Watch_Down\" fore=\"L2UI_CT1.OlympiadWnd_DF_Watch\"> </td>"));
    static string About(Skill s,string align)=>$"<td align=center><img src=\"{NpcView.Icon("skill",s.getId(),"icon.skill0000")}\" width=\"32\" height=\"32\"></td><td align={align}>{s.getName()}{(s.Rank>100?$"<font color=\"LEVEL\"> + {s.Rank%100}</font>":"")}</td><td align=center>{s.getLevel()}</td>";
    static string Turn(string command,int from,int all)=>"<table width=\"250\" border=\"0\"><tr>"+(from>=PAGE?$"<td align=left>{Button("Previous Page",command+(from-PAGE),100,30)}</td>":"")+(all>from+PAGE?$"<td align=right>{Button("Next Page",command+(from+PAGE),100,30)}</td>":"")+"</tr></table>";
    static bool Edit(Player p)
    {
        string rows=string.Concat(List(p).Select(b=>p.getKnownSkill(b.Skill) is not {} s?"":$"<tr><td fixwidth=\"20\"></td>{About(s,"left")}<td align=center> {Money(b.Price)} </td><td align=center><edit var=\"price_{b.Skill}\" width=120 type=\"number\"></td><td align=center>{Button("Edit",$"{VERB}changeprice {b.Skill} $price_{b.Skill}",85,26)}</td><td align=center>{Button(" X ",$"{VERB}remove {b.Skill}",26,26)}</td></tr><tr><td><br><br></td></tr>"));
        return Page(p,"BuffChoice.html",PATTERN+"<tr><td fixwidth=\"10\"></td>"+Head(("Icon",75),("Name",150),("Level",75),("Old Price",100),("New Price",125),("Action",125),("Remove",85))+"<td fixwidth=\"20\"></td></tr>"+rows+"</table>"+(rows==""?"<br><br><br>You don't have added any buffs yet!":""));
    }
    static bool Choice(Player p,int from)
    {
        from=Math.Max(0,from);var free=p.getAllSkills().Where(s=>allowed.Value.Contains(s.getId())&&List(p).All(b=>b.Skill!=s.getId())).OrderBy(s=>s.getId()).ToArray();
        string rows=string.Concat(free.Skip(from).Take(PAGE).Select(s=>$"<tr><td fixwidth=\"20\"></td>{About(s,"left")}<td align=center><edit var=\"price_{s.getId()}\" width=120 type=\"number\"></td><td align=center fixwidth=\"50\">{Button("Add Buff",$"{VERB}addskill {s.getId()} $price_{s.getId()}",85,26)}</td></tr><tr><td><br><br></td></tr>"));
        return Page(p,"BuffChoice.html",PATTERN+"<tr><td fixwidth=\"10\"></td>"+Head(("Icon",100),("Name",175),("Level",150),("Price",150),("Action",125))+"<td fixwidth=\"20\"></td></tr>"+rows+"</table>"+(rows==""?"<br><br><br>At this moment you cannot add any buffs!":"")+Turn(VERB+"add ",from,free.Length));
    }
}
