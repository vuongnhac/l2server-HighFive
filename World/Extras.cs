using System.Security.Cryptography;
using System.Xml.Linq;
using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

internal sealed class DimensionalItem{public int Id {get;set;} public long Count {get;set;} public string Sender {get;set;}="";}
/// <summary>The shop for game points (PrimeShop). The shipped configuration keeps it closed; its windows are then empty.</summary>
internal static class PrimeShop
{
    internal static bool Open=false;
    internal sealed record Product(int Id,int Category,int Price,int Item,int Count);
    const int OK=1,POOR=-1,WRONG=-2,FULL=-4,MOST=99;
    static readonly Lazy<Product[]> goods=new(()=>XElement.Load(DataFile.At("PrimeShop.xml")).Elements("product").Select(p=>new Product((int)p.Attribute("id")!,(int)p.Attribute("category")!,(int)p.Attribute("points")!,(int)p.Attribute("item")!,(int)p.Attribute("count")!)).DistinctBy(p=>p.Id).ToArray());
    internal static Product[] Goods=>Open?goods.Value:[];
    static Dictionary<string,long> Purses=>GameWorld.Current.Save.GamePoints;
    /// <summary>Points belong to the account, so all its characters share them.</summary>
    static string Purse(Player p)=>Penalties.Account(p.ObjectId)??p.ObjectId.ToString();
    internal static long Points(Player p)=>Purses.GetValueOrDefault(Purse(p));
    internal static void Set(Player p,long points){Purses[Purse(p)]=Math.Max(0,points);GameWorld.Current.SaveRequested=true;}
    internal static bool Balance(Player p){p.Post(Packets.ExBrGamePoint(p.ObjectId,Points(p)));return true;}
    static readonly object[] always=[0,0,(byte)0,(byte)0,(byte)0,(byte)0,(byte)0,0,0];
    internal static bool List(Player p)
    {
        p.Post(WorldPackets.Extended(ServerPackets.EX_BR_PRODUCT_LIST,[Goods.Length,..Goods.SelectMany(g=>new object[]{g.Id,(short)g.Category,g.Price,g.Category switch{6=>1,7=>2,8=>3,_=>0}}.Concat(always))]));return true;
    }
    internal static bool Recent(Player p)
    {
        var bought=(GameWorld.Current.Save.Purchases.GetValueOrDefault(p.ObjectId)??[]).AsEnumerable().Reverse().Distinct().Select(id=>Goods.FirstOrDefault(g=>g.Id==id)).OfType<Product>().ToArray();
        if(bought.Length>0)p.Post(WorldPackets.Extended(ServerPackets.EX_BR_RECENT_PRODUCT_LIST,[bought.Length,..bought.SelectMany(g=>new object[]{g.Id,(short)g.Category,g.Price,0}.Concat(always))]));
        return true;
    }
    internal static bool Describe(Player p,int id)
    {
        if(Goods.FirstOrDefault(g=>g.Id==id) is not {} g||ItemData.getInstance().getTemplate(g.Item) is not {} t)return false;
        p.Post(WorldPackets.Extended(ServerPackets.EX_BR_PRODUCT_INFO,g.Id,g.Price,1,g.Item,g.Count,t.getWeight(),t.Tradeable?1:0));return true;
    }
    internal static bool Buy(Player p,int id,int count)
    {
        bool Answer(int how){p.Post(Packets.ExBrBuyProduct(how));return how==OK;}
        if(count is <1 or >MOST)return false;
        if(Goods.FirstOrDefault(g=>g.Id==id) is not {} g||ItemData.getInstance().getTemplate(g.Item) is not {} t)return Answer(WRONG);
        long price=(long)g.Price*count,amount=(long)g.Count*count;
        if(price>Points(p))return Answer(POOR);
        if(!p.getInventory().validateCapacity(t.isStackable()?1:amount)||!p.getInventory().validateWeight(t.getWeight()*amount))return Answer(FULL);
        Set(p,Points(p)-price);p.addItem(ItemProcessType.BUY,g.Item,amount,p,true);
        var book=GameWorld.Current.Save.Purchases;if(!book.TryGetValue(p.ObjectId,out var own))book[p.ObjectId]=own=[];
        own.Remove(id);own.Add(id);Balance(p);return Answer(OK);
    }
}
/// <summary>Requests of single windows that belong to no larger part of the game.</summary>
internal static class Extras
{
    // Dimensional items
    internal static bool Parcels(Player p)
    {
        if(p.P.Dimensional.Count==0){p.sendPacket(M.THERE_ARE_NO_MORE_DIMENSIONAL_ITEMS_TO_BE_FOUND);return false;}
        p.Post(WorldPackets.Extended(ServerPackets.EX_GET_PREMIUM_ITEM_LIST,[p.P.Dimensional.Count,..p.P.Dimensional.SelectMany(i=>new object[]{i.Key,p.ObjectId,i.Value.Id,i.Value.Count,0,i.Value.Sender})]));return true;
    }
    internal static bool Unwrap(Player p,int place,int owner,long count)
    {
        if(count<1||owner!=p.ObjectId||!p.P.Dimensional.TryGetValue(place,out var item)||item.Count<count)return false;
        if(p.getWeightPenalty()>=3||!p.isInventoryUnder90(false)){p.sendPacket(M.YOU_CANNOT_RECEIVE_THE_DIMENSIONAL_ITEM_BECAUSE_YOU_HAVE_EXCEED_YOUR_INVENTORY_WEIGHT_QUANTITY_LIMIT);return false;}
        if(ItemDesk.Occupied(p)){p.sendPacket(M.YOU_CANNOT_RECEIVE_A_DIMENSIONAL_ITEM_DURING_AN_EXCHANGE);return false;}
        item.Count-=count;if(item.Count==0)p.P.Dimensional.Remove(place);
        p.addItem(ItemProcessType.TRANSFER,item.Id,count,p,true);
        if(p.P.Dimensional.Count==0)p.sendPacket(M.THERE_ARE_NO_MORE_DIMENSIONAL_ITEMS_TO_BE_FOUND);else Parcels(p);
        return true;
    }

    // Maps
    static readonly Lazy<int[]> cursed=new(()=>XElement.Load(DataFile.At("CursedWeapons.xml")).Elements("item").Select(i=>(int)i.Attribute("id")!).ToArray());
    internal static bool CursedWeapons(Player p){p.Post(WorldPackets.Extended(ServerPackets.EX_CURSED_WEAPON_LIST,[cursed.Value.Length,..cursed.Value.Cast<object>()]));return true;}
    internal static bool SeedMap(Player p)
    {
        p.Post(WorldPackets.Extended(ServerPackets.EX_SHOW_SEED_MAP_INFO,2,-246857,251960,4331,2770+SeedOfDestructionManager.getInstance().getSoDState(),-213770,210760,4400,2765+GameWorld.Current.Infinity.getCurrentStage()));return true;
    }
    internal static bool Fortresses(Player p)
    {
        foreach(var f in FortManager.getInstance().getForts())
        {
            var siege=f.getSiege();if(!siege.isInProgress())continue;
            int all=siege.Barracks.Length,left=siege.Standing;
            object[] taken=all switch{3=>[3-left],4=>[5-left],0=>[..new int[f.Size].Cast<object>()],_=>[]};
            p.Post(WorldPackets.Extended(ServerPackets.EX_SHOW_FORTRESS_SIEGE_INFO,[f.getResidenceId(),f.Size,..taken]));
        }
        return true;
    }
    internal static bool Fortress(Player p,int id)
    {
        if(FortManager.getInstance().getFortById(id) is not {} f)return false;
        var siege=f.getSiege();var barracks=siege.Barracks;var marks=new List<object>();
        if(barracks.Length>0&&siege.isInProgress())
        {
            // The control room in front of the last barracks always counts as taken.
            if(barracks.Length is 3 or 4)for(int i=0;i<barracks.Length;i++){if(i==3)marks.Add(1);marks.Add(siege.Stands(barracks[i])?0:1);}
        }
        else marks.AddRange(new int[f.Size].Cast<object>());
        p.Post(WorldPackets.Extended(ServerPackets.EX_SHOW_FORTRESS_MAP_INFO,[id,siege.isInProgress()?1:0,f.Size,..marks]));return true;
    }

    // Pictures and places
    /// <summary>The film is over: what stands around has to be shown again.</summary>
    internal static bool FilmOver(Player p,int film)
    {
        if(film==0||p.Film!=film)return false;
        p.Film=0;p.Changed();Around(p);GameWorld.Current.Reshow(p);return true;
    }
    static void Around(Player p){foreach(var o in p.Visible.Keys.ToArray())foreach(var packet in o.Appearance(p))p.Post(packet);}
    internal static bool Again(Player p){p.Changed();Around(p);return true;}
    /// <summary>The client ran into something on its way. The character stands where the client says, unless that is farther than a step.</summary>
    internal static bool Blocked(Player p,int x,int y,int z,int heading)
    {
        if(p.isDead()||p.Vessel!=null||p.isMovementDisabled()||!p.isInsideRadius2D(x,y,z,p.Session.Reach)||Math.Abs((long)z-p.Z)>500)return false;
        p.Session.Shift(new(x,y,z,heading&65535));p.Heading=heading&65535;p.broadcastPacket(new RawPacket(Packets.StopMove(p.ObjectId,x,y,z,p.Heading)));return true;
    }
    /// <summary>A skill thrown at a place instead of a creature.</summary>
    internal static bool Throw(Player p,int x,int y,int z,int id,bool force)
    {
        if(p.getKnownSkill(id) is not {Target:"GROUND"} skill||skill.isPassive()||p.isDead()||p.Watching!=null||p.Sitting||p.Stall!=null)return false;
        var spot=new Location(x,y,z);
        if(skill.getCastRange()>0&&p.calculateDistance2D(spot)>skill.getCastRange()+p.getCollisionRadius()){p.sendPacket(M.YOUR_TARGET_IS_OUT_OF_RANGE);return false;}
        if(skill.isBad()&&p.InstanceId==0&&ZoneManager.getInstance().getZones(spot).Any(q=>q.isEnabled()&&q.Marks.Contains(ZoneId.PEACE))){p.sendPacket(M.A_MALICIOUS_SKILL_CANNOT_BE_USED_IN_A_PEACE_ZONE);return false;}
        p.Spot=spot;p.Heading=LocationUtil.calculateHeadingFrom(p.X,p.Y,x,y);p.broadcastPacket(new RawPacket(Packet((int)ServerPackets.VALIDATE_LOCATION,p.ObjectId,p.X,p.Y,p.Z,p.Heading)));
        if(!SkillCaster.Cast(p,skill))return false;
        if(skill.isBad())p.FightUntil=GameWorld.Now+15000;
        return true;
    }

    // The client
    static readonly byte[] seal=[0x88,0x40,0x1c,0xa7,0x83,0x42,0xe9,0x15,0xde,0xc3,0x68,0xf6,0x2d,0x23,0xf1,0x3f,0xee,0x68,0x5b,0xc5];
    /// <summary>The answer of the anti-cheat module. It is recorded; nothing depends on it, as in the original server.</summary>
    internal static bool Guarded(Player p,byte[] first,byte[] last){p.Guarded=SHA1.HashData([..first,..last]).AsSpan().SequenceEqual(seal);return true;}
    internal static bool Hardware(Player p,BinaryReader r)
    {
        string mac=r.Text(256);int[] windows=[r.ReadInt32(),r.ReadInt32(),r.ReadInt32(),r.ReadInt32()];r.ReadBytes(8+16);
        string processor=r.Text(256);r.ReadBytes(4+1+4+4+4+4+4+4+1+4+4+2);
        p.Machine=new(mac,string.Join('.',windows),processor,r.Text(256));return true;
    }
    internal static bool Noted(Player p,string what){Java.LOGGER.info($"{p.getName()} [{p.ObjectId}] {what}");return true;}
    /// <summary>The fishing contest. Nobody can fish on this server yet, so the table has no names.</summary>
    internal static bool FishTable(Player p)
    {
        var page=new NpcHtmlMessage();page.setFile(p,"data/html/fisherman/championship/fish_event002.htm");
        page.replace("%TABLE%",string.Concat(Enumerable.Range(1,5).Select(i=>$"<tr><td width=70 align=center>{i}</td><td width=110 align=center>None</td><td width=80 align=center>0</td></tr>")));
        page.replace("%prizeItem%",ItemData.getInstance().getTemplate(57)!.getName());
        foreach(var (place,prize) in new[]{("First",800000),("Two",500000),("Three",300000),("Four",200000),("Five",100000)})page.replace("%prize"+place+"%",prize);
        p.sendPacket(page);return true;
    }
}
internal sealed record Machine(string Mac,string Windows,string Processor,string Graphics);
/// <summary>The Seven Signs record window (SSQStatus).</summary>
internal static class SignsWindow
{
    const int RETAIN=10,CLAIM=35;
    static readonly int[] festivals=[60,70,100,120,150];
    static int Percent(long part,long all)=>all==0?0:(int)Math.Round(part*100.0/all,MidpointRounding.AwayFromZero);
    internal static bool Show(Player p,int page)
    {
        var s=GameWorld.Current.Signs;int period=s.getCurrentPeriod();
        const int dawn=HighFiveQuests.SevenSigns.CABAL_DAWN,dusk=HighFiveQuests.SevenSigns.CABAL_DUSK;
        if(page is <1 or >4||page==4&&period>=HighFiveQuests.SevenSigns.PERIOD_COMP_RESULTS)return false;
        List<object> f=[(byte)page,(byte)period];
        switch(page)
        {
            case 1:
                long dawnStones=s.Score(dawn),duskStones=s.Score(dusk),stones=dawnStones+duskStones;
                // Stones are worth up to 500 points. The Festival of Darkness is not held here, so it adds none.
                long Worth(long own)=>stones==0?0:(long)Math.Round(own*500.0/stones,MidpointRounding.AwayFromZero);
                long dawnTotal=Worth(dawnStones),duskTotal=Worth(duskStones),total=dawnTotal+duskTotal;
                f.AddRange([s.Round,(int)(period switch{0=>M.THIS_IS_THE_INITIAL_PERIOD,1=>M.THE_SSQ_COMPETITION_PERIOD_IS_UNDERWAY,2=>M.THIS_IS_A_PERIOD_WHEN_SERVER_STATISTICS_ARE_CALCULATED,_=>M.THIS_IS_THE_SEAL_VALIDATION_PERIOD}),
                    (int)(period is 0 or 2?M.UNTIL_TODAY_AT_6_00_P_M:M.UNTIL_NEXT_MONDAY_AT_6_00_P_M),(byte)s.getPlayerCabal(p.ObjectId),(byte)s.getPlayerSeal(p.ObjectId),s.Stones(p.ObjectId),0L,
                    duskTotal,0L,duskTotal,(byte)Percent(duskTotal,total),dawnTotal,0L,dawnTotal,(byte)Percent(dawnTotal,total)]);break;
            case 2:
                f.AddRange([(short)1,(byte)5]);
                for(int i=0;i<5;i++)f.AddRange([(byte)(i+1),festivals[i],0L,(byte)1,"",0L,(byte)1,""]);
                break;
            case 3:
                f.AddRange([(byte)RETAIN,(byte)CLAIM,(byte)3]);
                for(int seal=1;seal<=3;seal++)f.AddRange([(byte)seal,(byte)s.getSealOwner(seal),(byte)Percent(s.Choosing(seal,dusk),s.Members(dusk)),(byte)Percent(s.Choosing(seal,dawn),s.Members(dawn))]);
                break;
            case 4:
                int ahead=s.getCabalHighestScore();f.AddRange([(byte)ahead,(byte)3]);
                for(int seal=1;seal<=3;seal++){var (side,why)=Forecast(s.getSealOwner(seal),ahead,c=>Percent(s.Choosing(seal,c),s.Members(c)));f.AddRange([(byte)seal,(byte)side,(int)why]);}
                break;
        }
        p.Post(Packet((int)ServerPackets.SSQ_STATUS,[..f]));return true;
    }
    /// <summary>Who would get a seal if the competition ended now: the leading side needs 35 percent to claim it, the owner 10 to keep it.</summary>
    internal static (int Side,M Why) Forecast(int owner,int ahead,Func<int,int> share)
    {
        const M tie=M.THE_COMPETITION_HAS_ENDED_IN_A_TIE_THEREFORE_NOBODY_HAS_BEEN_AWARDED_THE_SEAL,claimed=M.ALTHOUGH_THE_SEAL_WAS_NOT_OWNED_35_OR_MORE_PEOPLE_HAVE_PARTICIPATED,
            unclaimed=M.SINCE_THE_SEAL_WAS_NOT_OWNED_DURING_THE_PREVIOUS_PERIOD_AND_SINCE_LESS_THAN_35_PERCENT_OF_PEOPLE_HAVE_VOTED,
            kept=M.SINCE_THE_SEAL_WAS_OWNED_DURING_THE_PREVIOUS_PERIOD_AND_10_OR_MORE_PEOPLE_HAVE_PARTICIPATED,lost=M.ALTHOUGH_THE_SEAL_WAS_OWNED_DURING_THE_PREVIOUS_PERIOD_LESS_THAN_10_OF_PEOPLE_HAVE_VOTED;
        if(owner==0)return ahead==0?(0,tie):share(ahead)>=CLAIM?(ahead,claimed):(0,unclaimed);
        if(ahead!=0&&ahead!=owner&&share(ahead)>=CLAIM)return (ahead,claimed);
        return share(owner)>=RETAIN?(owner,kept):(0,ahead==0?tie:lost);
    }
}
