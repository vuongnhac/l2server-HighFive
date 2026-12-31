using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

internal sealed class HallRecord
{
    public long PaidUntil {get;set;}
    public bool Paid {get;set;}
    public Dictionary<int,FunctionRecord> Functions {get;set;}=[];
    /// <summary>The next battle for a hall that is won by force.</summary>
    public HallWarRecord War {get;set;}=new();
}
internal sealed class HallBid
{
    public int Clan {get;set;}
    public string Name {get;set;}="";
    public string ClanName {get;set;}="";
    public long Amount {get;set;}
    public long At {get;set;}
}
internal sealed class HallAuction
{
    /// <summary>The hall on offer. There is never more than one auction for a hall.</summary>
    public int Hall {get;set;}
    public long Ends {get;set;}
    /// <summary>The clan that sells its hall, 0 for a free one.</summary>
    public int Seller {get;set;}
    public string SellerName {get;set;}="NPC";
    public string SellerClan {get;set;}="NPC Clan";
    public long Floor {get;set;}
    public string Description {get;set;}="";
    public List<HallBid> Bids {get;set;}=[];
    /// <summary>The highest bid, the earliest of equal ones.</summary>
    internal HallBid? Best=>Bids.OrderByDescending(b=>b.Amount).ThenBy(b=>b.At).FirstOrDefault();
    internal HallBid? Of(Clan? clan)=>clan==null?null:Bids.Find(b=>b.Clan==clan.Id);
}
/// <summary>What the owner of a castle, fortress or clan hall rents: paid from the purse at first, from the clan warehouse afterwards.</summary>
internal sealed class Rentals(Dictionary<int,FunctionRecord> book,Func<Clan?> owner)
{
    readonly Dictionary<int,ScheduledFuture> renewals=[];
    static void Changed()=>GameWorld.Current.SaveRequested=true;
    internal FunctionRecord? Get(int type)=>book.GetValueOrDefault(type);
    internal int Level(int type)=>Get(type)?.Level??0;
    /// <summary>Takes up the periods that were running when the server went down.</summary>
    internal void Resume(){foreach(int type in book.Keys.ToArray())Renew(type);}
    internal bool Set(Player? p,int type,int level,int lease,long rate,bool fresh)
    {
        if(p==null||lease>0&&!p.destroyItemByItemId(ItemProcessType.FEE,Inventory.ADENA_ID,lease,null,true))return false;
        if(level==0&&lease==0)Remove(type);
        else if(!fresh&&Get(type) is {} f&&lease<=f.Lease){f.Level=level;f.Lease=lease;}
        else if(fresh||Get(type)!=null){book[type]=new(){Level=level,Lease=lease,Rate=rate,Ends=GameWorld.Millis+rate};Renew(type);}
        Changed();return true;
    }
    internal void Remove(int type)
    {
        book.Remove(type);
        if(renewals.Remove(type,out var task))task.cancel(false);
        Changed();
    }
    internal void Clear(){foreach(int type in book.Keys.ToArray())Remove(type);}
    /// <summary>Each further period is paid from the clan warehouse, or the function ends.</summary>
    void Renew(int type)
    {
        if(renewals.Remove(type,out var old))old.cancel(false);
        var f=book[type];
        renewals[type]=ThreadPool.schedule(()=>
        {
            if(Get(type)!=f)return;
            if(owner() is not {} clan||!clan.getWarehouse().Take(Inventory.ADENA_ID,f.Lease)){Remove(type);return;}
            f.Ends=GameWorld.Millis+f.Rate;Changed();Renew(type);
        },f.Ends-GameWorld.Millis);
    }
}
internal sealed class ClanHall
{
    public const int FUNC_TELEPORT=1,FUNC_ITEM_CREATE=2,FUNC_RESTORE_HP=3,FUNC_RESTORE_MP=4,FUNC_RESTORE_EXP=5,FUNC_SUPPORT=6,FUNC_DECO_FRONTPLATEFORM=7,FUNC_DECO_CURTAINS=8;
    const long DAY=86400000,WEEK=7*DAY;
    static readonly Dictionary<int,string[]> rows=ResidenceData.Rows("halls.tsv").ToDictionary(r=>ResidenceData.I(r[0]));
    readonly int id;
    readonly ZoneType zone;
    readonly HallRecord data;
    readonly bool known;
    ScheduledFuture? fee;
    internal readonly Rentals Rent;
    internal ClanHall(int id,ZoneType zone)
    {
        this.id=id;this.zone=zone;
        var save=GameWorld.Current.Save.Halls;known=save.TryGetValue(id,out data!);
        if(!known)save[id]=data=new();
        Rent=new(data.Functions,getOwner);
    }
    static void Changed()=>GameWorld.Current.SaveRequested=true;
    string Row(int i)=>rows.TryGetValue(id,out var r)&&r.Length>i?r[i]:"";
    static int Number(string s)=>int.TryParse(s,out int v)?v:0;
    public int getId()=>id;
    public int getResidenceId()=>id;
    public string getName()=>Row(1);
    public int getGrade()=>Number(Row(2));
    public string getLocation()=>Row(3);
    public int getLease()=>Number(Row(4));
    public string getDesc()=>Row(5);
    public int getDeposit()=>getGrade()*500000;
    /// <summary>Halls won in battle have neither rent nor auction.</summary>
    internal bool Contested=>ClanHallTable.Battle.Contains(id);
    public ZoneType getZone()=>zone;
    internal HallWarRecord War=>data.War;
    public Clan? getOwner()=>GameWorld.Current.Clans.HallOwner(id);
    public int getOwnerId()=>getOwner()?.Id??0;
    public bool isInSiege()=>GameWorld.Now<GameWorld.Current.Clans.Hall(id).getSiege().EndsAt;
    public bool getPaid()=>data.Paid;
    public long getPaidUntil()=>data.PaidUntil;
    internal IEnumerable<Door> Doors=>DoorData.getInstance().Of(id);
    public void openCloseDoors(bool open){foreach(var d in Doors.ToArray())if(open)d.openMe();else d.closeMe();}
    public void banishForeigners()=>(zone as ResidenceZone)?.banishForeigners(getOwnerId());

    // Owner and rent
    internal void Open()
    {
        if(getOwner()==null){Rent.Clear();return;}
        Rent.Resume();
        if(Contested)return;
        // A hall taken over from an older save has just begun to cost something.
        if(!known)data.PaidUntil=GameWorld.Millis;
        long left=data.PaidUntil-GameWorld.Millis;
        Collect(left>0?left:data.Paid||!known?0:Math.Clamp(left+WEEK,0,DAY));
    }
    internal void Free()
    {
        fee?.cancel(false);Rent.Clear();data.PaidUntil=0;data.Paid=false;
        if(getOwner() is {} clan){clan.Hideout=0;clan.broadcastClanStatus();}
        Changed();
    }
    internal void Give(Clan clan)
    {
        ClanHallTable.getInstance().Of(clan)?.Free();Free();
        clan.Hideout=id;clan.broadcastClanStatus();Changed();
        if(Contested)return;
        data.PaidUntil=GameWorld.Millis;Collect(0);
    }
    void Collect(long delay){fee?.cancel(false);fee=ThreadPool.schedule(Collect,delay);}
    void Collect()
    {
        if(getOwner() is not {} clan)return;
        long now=GameWorld.Millis;
        if(data.PaidUntil>now){Collect(data.PaidUntil-now);return;}
        if(clan.getWarehouse().Take(Inventory.ADENA_ID,getLease()))
        {
            data.PaidUntil+=((now-data.PaidUntil)/WEEK+1)*WEEK;data.Paid=true;Changed();Collect(data.PaidUntil-now);return;
        }
        data.Paid=false;Changed();
        if(now>=data.PaidUntil+WEEK)
        {
            Free();HallAuctions.Own.Offer(this);
            ClanHallTable.Tell(clan,new(M.THE_CLAN_HALL_FEE_IS_ONE_WEEK_OVERDUE_THEREFORE_THE_CLAN_HALL_OWNERSHIP_HAS_BEEN_REVOKED));return;
        }
        ClanHallTable.Tell(clan,Reminder);
        Collect(Math.Min(DAY,data.PaidUntil+WEEK-now));
    }
    internal SystemMessage Reminder=>new SystemMessage(M.PAYMENT_FOR_YOUR_CLAN_HALL_HAS_NOT_BEEN_MADE_PLEASE_MAKE_PAYMENT_TO_YOUR_CLAN_WAREHOUSE_BY_S1_TOMORROW).addInt(getLease());

    /// <summary>How the rented equipment looks inside the hall: nothing, the simple or the best model (AgitDecoInfo).</summary>
    internal byte[] Furniture()
    {
        int grade=Math.Clamp(getGrade(),0,3);
        byte Look(int type,params int[] best){int level=Rent.Level(type);return (byte)(level==0?0:level<best[grade%best.Length]?1:2);}
        byte hp=Look(FUNC_RESTORE_HP,220,160,260,300),mp=Look(FUNC_RESTORE_MP,25,25,30,40),exp=Look(FUNC_RESTORE_EXP,25,30,40,50),mirror=Look(FUNC_TELEPORT,2),
            curtain=Look(FUNC_DECO_CURTAINS,2),item=Look(FUNC_ITEM_CREATE,3),flag=Look(FUNC_SUPPORT,2,4,5,8),front=Look(FUNC_DECO_FRONTPLATEFORM,2);
        return Wired.Plain(ServerPackets.AGIT_DECO_INFO,id,hp,mp,mp,exp,mirror,(byte)0,curtain,item,flag,flag,front,item);
    }
}
internal sealed class ClanHallTable
{
    public static ClanHallTable getInstance()=>GameWorld.Current.Service<ClanHallTable>();
    // Halls won in battle belong to the siege manager, not to the auction list.
    internal static readonly HashSet<int> Battle=[21,34,35,62,63,64];
    readonly List<ClanHall> halls=ZoneManager.getInstance().All.OfType<ResidenceZone>().Where(z=>z.Kind==ZoneId.CLAN_HALL&&z.Residence>0).DistinctBy(z=>z.Residence).OrderBy(z=>z.Residence).Select(z=>new ClanHall(z.Residence,z)).ToList();
    internal void Open(){foreach(var h in halls)h.Open();}
    internal ClanHall? Get(int id)=>halls.Find(h=>h.getId()==id);
    internal ClanHall? Of(Clan? clan)=>clan is {Hideout:>0}?Get(clan.Hideout):null;
    public ClanHall? getNearbyClanHall(int x,int y,int range)
        =>halls.Where(h=>!h.Contested&&h.getZone().Shape.Distance(x,y)<range).OrderByDescending(h=>h.getOwnerId()>0).FirstOrDefault();
    /// <summary>The hall an attendant belongs to.</summary>
    internal ClanHall? Beside(WorldObject o)=>getNearbyClanHall(o.X,o.Y,500)??Contested(o.X,o.Y,500);
    internal IEnumerable<ClanHall> getAuctionable()=>halls.Where(h=>!h.Contested);
    internal IEnumerable<ClanHall> Everything=>halls;
    internal bool IsContested(ClanHall h)=>h.Contested;
    internal ClanHall? Contested(int x,int y,int range)=>halls.Where(h=>h.Contested&&h.getZone().Shape.Distance(x,y)<range).MinBy(h=>h.getZone().Shape.Distance(x,y));
    internal static void Tell(Clan clan,SystemMessage sm){foreach(var p in GameWorld.Current.Everyone.Where(p=>p.getClan()==clan).ToArray())p.sendPacket(sm);}
    internal static void Entered(Player p){if(getInstance().Of(p.getClan()) is {Contested:false} hall&&!hall.getPaid())p.sendPacket(hall.Reminder);}
}
/// <summary>Free halls and those their owners sell go to the clan that bids most (ClanHallAuction and its manager).</summary>
internal sealed class HallAuctions
{
    const long HOUR=3600000,WEEK=168*HOUR;
    const double KEPT=.9;
    internal static HallAuctions Own=>GameWorld.Current.Service<HallAuctions>();
    static List<HallAuction> Book=>GameWorld.Current.Save.HallAuctions;
    static void Changed()=>GameWorld.Current.SaveRequested=true;
    readonly Dictionary<int,ScheduledFuture> clocks=[];
    static long StartingBid(int hall)=>hall switch{<=30=>20000000,<=33=>8000000,<=57=>50000000,_=>20000000};
    internal IReadOnlyList<HallAuction> All=>Book;
    internal HallAuction? Get(int hall)=>Book.Find(a=>a.Hall==hall);
    /// <summary>The auction in which a clan holds a bid.</summary>
    internal HallAuction? With(Clan? clan)=>clan==null?null:Book.Find(a=>a.Of(clan)!=null);
    internal void Open()
    {
        var halls=ClanHallTable.getInstance();
        foreach(var h in halls.getAuctionable())if(h.getOwner()==null&&Get(h.getId())==null)Offer(h);
        foreach(var a in Book.ToArray())Watch(a);
    }
    void Watch(HallAuction a)
    {
        if(clocks.Remove(a.Hall,out var old))old.cancel(false);
        clocks[a.Hall]=ThreadPool.schedule(()=>End(a),a.Ends-GameWorld.Millis);
    }
    internal void Offer(ClanHall h){if(!h.Contested&&Get(h.getId())==null)Add(new(){Hall=h.getId(),Floor=StartingBid(h.getId()),Ends=GameWorld.Millis+WEEK});}
    void Add(HallAuction a){Book.Add(a);Watch(a);Changed();}
    /// <summary>A sale lasts some days and ends on a full hour.</summary>
    internal static HallAuction Draft(ClanHall h,Clan seller,int days,long floor,string text)
        =>new(){Hall=h.getId(),Seller=seller.Id,SellerName=seller.getLeaderName(),SellerClan=seller.Name,Floor=floor,Description=text.Length>255?text[..255]:text,Ends=((GameWorld.Millis+days*24*HOUR)/HOUR+1)*HOUR};
    internal bool Confirm(HallAuction a,Player seller)
    {
        if(Get(a.Hall)!=null||!Pay(seller,ClanHallTable.getInstance().Get(a.Hall)!.getDeposit()))return false;
        Add(a);return true;
    }
    static bool Pay(Player p,long amount)
    {
        if(p.getClan()!.getWarehouse().Take(Inventory.ADENA_ID,amount)){Changed();return true;}
        p.sendPacket(M.THERE_IS_NOT_ENOUGH_ADENA_IN_THE_CLAN_HALL_WAREHOUSE);return false;
    }
    static void GiveBack(int clan,long amount)
    {
        if(GameWorld.Current.Clans.Get(clan)?.getWarehouse() is {} box)box.Put(Inventory.ADENA_ID,Math.Min(amount,Inventory.MAX_ADENA-box.getAdena()));
        Changed();
    }
    internal void Bid(HallAuction a,Player p,long amount)
    {
        var clan=p.getClan()!;var mine=a.Of(clan);
        if(amount<a.Floor||mine!=null&&amount<=mine.Amount){p.sendPacket(M.YOUR_BID_PRICE_MUST_BE_HIGHER_THAN_THE_MINIMUM_PRICE_CURRENTLY_BEING_BID);return;}
        if(!Pay(p,amount-(mine?.Amount??0)))return;
        if(mine==null)a.Bids.Add(mine=new(){Clan=clan.Id,Name=clan.getLeaderName(),ClanName=clan.Name});
        mine.Amount=amount;mine.At=GameWorld.Millis;Changed();p.sendPacket(M.YOUR_BID_HAS_BEEN_SUCCESSFULLY_PLACED);
    }
    /// <summary>Whoever steps back or is outbid loses a tenth.</summary>
    internal void Withdraw(HallAuction a,HallBid bid){a.Bids.Remove(bid);GiveBack(bid.Clan,(long)(bid.Amount*KEPT));}
    internal void Cancel(HallAuction a)
    {
        Book.Remove(a);if(clocks.Remove(a.Hall,out var clock))clock.cancel(false);
        foreach(var b in a.Bids.ToArray())Withdraw(a,b);
        Changed();
    }
    /// <summary>A clan that is gone takes its bid along.</summary>
    internal static void Forget(int clan){if(GameWorld.Current==null)return;foreach(var a in Book)a.Bids.RemoveAll(b=>b.Clan==clan);}
    void End(HallAuction a)
    {
        if(!Book.Contains(a))return;
        var winner=a.Best;
        if(winner==null)
        {
            if(a.Seller==0){a.Ends=GameWorld.Millis+WEEK;Changed();Watch(a);}else Cancel(a);
            return;
        }
        var hall=ClanHallTable.getInstance().Get(a.Hall)!;var clan=GameWorld.Current.Clans.Get(winner.Clan)!;
        if(a.Seller>0){GiveBack(a.Seller,(long)(winner.Amount*KEPT));GiveBack(a.Seller,hall.getDeposit());}
        a.Bids.Remove(winner);Cancel(a);
        hall.Give(clan);
        ClanHallTable.Tell(clan,new SystemMessage(M.THE_CLAN_HALL_WHICH_WAS_PUT_UP_FOR_AUCTION_HAS_BEEN_AWARDED_TO_S1_CLAN).addString(clan.Name));
        hall.banishForeigners();
    }
}
