using System.Xml.Linq;
using HighFiveQuests;
namespace HighFiveWorld;

internal sealed class ManorLine
{
    public int Id {get;set;}
    public long Amount {get;set;}
    public long Start {get;set;}
    public long Price {get;set;}
    public int Reward {get;set;}
}
internal sealed class ManorRecord
{
    public Dictionary<int,List<ManorLine>> Production {get;set;}=[];
    public Dictionary<int,List<ManorLine>> ProductionNext {get;set;}=[];
    public Dictionary<int,List<ManorLine>> Procure {get;set;}=[];
    public Dictionary<int,List<ManorLine>> ProcureNext {get;set;}=[];
}
/// <summary>A crop a castle's lands can grow, with its seed and what traders pay for it.</summary>
internal sealed class Seed(XElement e,int castle)
{
    int I(string key)=>(int)e.Attribute(key)!;
    static int PriceOf(int item)=>ItemData.getInstance().getTemplate(item) is {} t?(int)t.getReferencePrice():1;
    public int getCastleId()=>castle;
    public int getSeedId()=>I("seedId");
    public int getCropId()=>I("id");
    public int getMatureId()=>I("mature_Id");
    public int getReward(int type)=>type==1?I("reward1"):I("reward2");
    public int getLevel()=>I("level");
    public bool isAlternative()=>(bool)e.Attribute("alternative")!;
    public int getSeedLimit()=>I("limit_seed")*RatesConfig.RATE_DROP_MANOR;
    public int getCropLimit()=>I("limit_crops")*RatesConfig.RATE_DROP_MANOR;
    public int getSeedReferencePrice()=>PriceOf(getSeedId());
    public int getSeedMaxPrice()=>getSeedReferencePrice()*10;
    public int getSeedMinPrice()=>(int)(getSeedReferencePrice()*.6);
    public int getCropReferencePrice()=>PriceOf(getCropId());
    public int getCropMaxPrice()=>getCropReferencePrice()*10;
    public int getCropMinPrice()=>(int)(getCropReferencePrice()*.6);
}
internal class SeedProduction(ManorLine line)
{
    internal readonly ManorLine Line=line;
    public SeedProduction(int id,long amount,long price,long start):this(new ManorLine{Id=id,Amount=amount,Price=price,Start=start}){}
    public int getId()=>Line.Id;
    public long getAmount()=>Line.Amount;
    public long getPrice()=>Line.Price;
    public long getStartAmount()=>Line.Start;
    public void setAmount(long v)=>Line.Amount=v;
    public bool decreaseAmount(long v){if(v<0||Line.Amount<v)return false;Line.Amount-=v;return true;}
}
internal sealed class CropProcure(ManorLine line):SeedProduction(line)
{
    public CropProcure(int id,long amount,int type,long start,long price):this(new ManorLine{Id=id,Amount=amount,Price=price,Start=start,Reward=type}){}
    public int getReward()=>Line.Reward;
}
internal enum ManorMode {DISABLED,MODIFIABLE,MAINTENANCE,APPROVED}
/// <summary>What each castle sells as seed and buys as crop, and the daily cycle that settles it.</summary>
internal sealed class CastleManorManager
{
    public static CastleManorManager getInstance()=>GameWorld.Current.Service<CastleManorManager>();
    static readonly Lazy<Seed[]> seeds=new(()=>XElement.Load(DataFile.At("Seeds.xml")).Elements("castle").SelectMany(c=>c.Elements("crop").Select(e=>new Seed(e,(int)c.Attribute("id")!)))
        .GroupBy(s=>s.getSeedId()).Select(g=>g.Last()).ToArray());
    ManorRecord Data=>GameWorld.Current.Save.Manor??=new();
    ManorMode mode;
    internal ManorMode Mode=>mode;
    /// <summary>When the mode changes next.</summary>
    internal long? NextChange;
    Calendar? next;
    public CastleManorManager()
    {
        if(!GeneralConfig.ALLOW_MANOR){mode=ManorMode.DISABLED;return;}
        var now=Calendar.getInstance();
        int hour=now.get(Calendar.HOUR_OF_DAY),min=now.get(Calendar.MINUTE),ready=GeneralConfig.ALT_MANOR_REFRESH_MIN+GeneralConfig.ALT_MANOR_MAINTENANCE_MIN;
        if(hour>=GeneralConfig.ALT_MANOR_REFRESH_TIME&&min>=ready||hour<GeneralConfig.ALT_MANOR_APPROVE_TIME||hour==GeneralConfig.ALT_MANOR_APPROVE_TIME&&min<=GeneralConfig.ALT_MANOR_APPROVE_MIN)mode=ManorMode.MODIFIABLE;
        else if(hour==GeneralConfig.ALT_MANOR_REFRESH_TIME&&min>=GeneralConfig.ALT_MANOR_REFRESH_MIN&&min<ready)mode=ManorMode.MAINTENANCE;
        else mode=ManorMode.APPROVED;
        scheduleModeChange();
        if(!GeneralConfig.ALT_MANOR_SAVE_ALL_ACTIONS&&GeneralConfig.ALT_MANOR_SAVE_PERIOD_RATE*3600000L is >0 and var often)ThreadPool.scheduleAtFixedRate(()=>GameWorld.Current.SaveRequested=true,often,often);
    }
    void scheduleModeChange()
    {
        if(mode==ManorMode.DISABLED)return;
        next=Calendar.getInstance();next.set(Calendar.SECOND,0);
        var (h,m)=mode switch
        {
            ManorMode.MODIFIABLE=>(GeneralConfig.ALT_MANOR_APPROVE_TIME,GeneralConfig.ALT_MANOR_APPROVE_MIN),
            ManorMode.MAINTENANCE=>(GeneralConfig.ALT_MANOR_REFRESH_TIME,GeneralConfig.ALT_MANOR_REFRESH_MIN+GeneralConfig.ALT_MANOR_MAINTENANCE_MIN),
            _=>(GeneralConfig.ALT_MANOR_REFRESH_TIME,GeneralConfig.ALT_MANOR_REFRESH_MIN)
        };
        next.set(Calendar.HOUR_OF_DAY,h);next.set(Calendar.MINUTE,m);
        if(next.before(Calendar.getInstance()))next.add(Calendar.DATE,1);
        NextChange=next.getTimeInMillis();ThreadPool.schedule(changeMode,Math.Max(1000,next.getTimeInMillis()-GameWorld.Millis));
    }
    static List<ManorLine> Row(Dictionary<int,List<ManorLine>> map,int castle)
    {
        if(!map.TryGetValue(castle,out var list))map[castle]=list=[];
        return list;
    }
    static List<ManorLine> Copy(IEnumerable<ManorLine> from)=>from.Select(l=>new ManorLine{Id=l.Id,Amount=l.Start,Start=l.Start,Price=l.Price,Reward=l.Reward}).ToList();
    static void Tell(Clan owner,SystemMessageId message)
    {
        if(owner.getLeader().getPlayer() is {} p)GameWorld.Current.Of(p)?.sendPacket(message);
    }
    public void changeMode()
    {
        switch(mode)
        {
            case ManorMode.APPROVED:
                mode=ManorMode.MAINTENANCE;
                foreach(var castle in CastleManager.getInstance().getCastles())if(castle.getOwner() is {} owner)Settle(castle,owner);
                break;
            case ManorMode.MAINTENANCE:
                foreach(var castle in CastleManager.getInstance().getCastles())if(castle.getOwner() is {} owner)Tell(owner,SystemMessageId.THE_MANOR_INFORMATION_HAS_BEEN_UPDATED);
                mode=ManorMode.MODIFIABLE;
                break;
            case ManorMode.MODIFIABLE:
                mode=ManorMode.APPROVED;
                foreach(var castle in CastleManager.getInstance().getCastles())
                {
                    if(castle.getOwner() is not {} owner)continue;
                    int id=castle.getResidenceId();
                    int slots=Row(Data.ProcureNext,id).Count(c=>c.Start>0&&!owner.getWarehouse().Has(getSeedByCrop(c.Id)!.getMatureId()));
                    long cost=getManorCost(id,true);
                    if(!owner.getWarehouse().validateCapacity(slots)||castle.getTreasury()<cost)
                    {
                        Row(Data.ProductionNext,id).Clear();Row(Data.ProcureNext,id).Clear();
                        Tell(owner,SystemMessageId.YOU_DO_NOT_HAVE_ENOUGH_FUNDS_IN_THE_CLAN_WAREHOUSE_FOR_THE_MANOR_TO_OPERATE);
                    }
                    else castle.addToTreasuryNoTax(-cost);
                }
                break;
            default:return;
        }
        GameWorld.Current.SaveRequested=true;scheduleModeChange();
    }
    /// <summary>End of a period: crops bought go to the clan, unspent money returns, and tomorrow's plan takes over.</summary>
    void Settle(Castle castle,Clan owner)
    {
        int id=castle.getResidenceId();
        foreach(var crop in Row(Data.Procure,id))
        {
            if(crop.Start<=0)continue;
            if(crop.Start!=crop.Amount)
            {
                long harvested=(long)((crop.Start-crop.Amount)*.9);
                if(harvested<1&&Rnd.get(99)<90)harvested=1;
                owner.getWarehouse().Put(getSeedByCrop(crop.Id)!.getMatureId(),harvested);
            }
            if(crop.Amount>0)castle.addToTreasuryNoTax(crop.Amount*crop.Price);
        }
        Data.Production[id]=Row(Data.ProductionNext,id);Data.Procure[id]=Row(Data.ProcureNext,id);
        if(castle.getTreasury()<getManorCost(id,false)){Data.ProductionNext[id]=[];Data.ProcureNext[id]=[];}
        else {Data.ProductionNext[id]=Copy(Data.Production[id]);Data.ProcureNext[id]=Copy(Data.Procure[id]);}
    }
    public void setNextSeedProduction(List<SeedProduction> list,int castle){Data.ProductionNext[castle]=list.Select(s=>s.Line).ToList();GameWorld.Current.SaveRequested=true;}
    public void setNextCropProcure(List<CropProcure> list,int castle){Data.ProcureNext[castle]=list.Select(s=>s.Line).ToList();GameWorld.Current.SaveRequested=true;}
    public List<SeedProduction> getSeedProduction(int castle,bool nextPeriod)=>Row(nextPeriod?Data.ProductionNext:Data.Production,castle).Select(l=>new SeedProduction(l)).ToList();
    public SeedProduction? getSeedProduct(int castle,int seed,bool nextPeriod)=>getSeedProduction(castle,nextPeriod).Find(s=>s.getId()==seed);
    public List<CropProcure> getCropProcure(int castle,bool nextPeriod)=>Row(nextPeriod?Data.ProcureNext:Data.Procure,castle).Select(l=>new CropProcure(l)).ToList();
    public CropProcure? getCropProcure(int castle,int crop,bool nextPeriod)=>getCropProcure(castle,nextPeriod).Find(c=>c.getId()==crop);
    public long getManorCost(int castle,bool nextPeriod)
        =>getSeedProduction(castle,nextPeriod).Sum(s=>getSeed(s.getId()) is {} seed?seed.getSeedReferencePrice()*s.getStartAmount():1)+getCropProcure(castle,nextPeriod).Sum(c=>c.getPrice()*c.getStartAmount());
    public void resetManorData(int castle)
    {
        if(mode==ManorMode.DISABLED)return;
        foreach(var map in new[]{Data.Production,Data.ProductionNext,Data.Procure,Data.ProcureNext})map[castle]=[];
        GameWorld.Current.SaveRequested=true;
    }
    public bool isUnderMaintenance()=>mode==ManorMode.MAINTENANCE;
    public bool isManorApproved()=>mode==ManorMode.APPROVED;
    public bool isModifiablePeriod()=>mode==ManorMode.MODIFIABLE;
    public string getCurrentModeName()=>mode.ToString();
    public Seed? getSeed(int seed)=>Array.Find(seeds.Value,s=>s.getSeedId()==seed);
    public Seed? getSeedByCrop(int crop)=>Array.Find(seeds.Value,s=>s.getCropId()==crop);
    public Seed? getSeedByCrop(int crop,int castle)=>Array.Find(seeds.Value,s=>s.getCropId()==crop&&s.getCastleId()==castle);
    public List<Seed> getSeedsForCastle(int castle)=>seeds.Value.Where(s=>s.getCastleId()==castle).ToList();
    public Set<int> getCropIds()=>new(seeds.Value.Select(s=>s.getCropId()));
    public List<Seed> getCrops()=>seeds.Value.DistinctBy(s=>s.getCropId()).ToList();
}
internal static class ManorRows
{
    internal static byte B(bool v)=>(byte)(v?1:0);
    internal static object[] Seed(Seed? s)=>s==null?[0,(byte)1,0,(byte)1,0]:[s.getLevel(),(byte)1,s.getReward(1),(byte)1,s.getReward(2)];
    internal static byte[] Ex(ServerPackets op,IEnumerable<object> fields)=>WorldPackets.Extended(op,fields.ToArray());
}
internal sealed class ExShowSeedInfo(int manor,bool nextPeriod,bool hide):RawPacket(Build(manor,nextPeriod,hide))
{
    static byte[] Build(int manor,bool nextPeriod,bool hide)
    {
        var m=CastleManorManager.getInstance();
        var rows=nextPeriod&&!m.isManorApproved()?[]:m.getSeedProduction(manor,nextPeriod);
        return ManorRows.Ex(ServerPackets.EX_SHOW_SEED_INFO,[ManorRows.B(hide),manor,0,rows.Count,..rows.SelectMany(s=>new object[]{s.getId(),s.getAmount(),s.getStartAmount(),s.getPrice()}.Concat(ManorRows.Seed(m.getSeed(s.getId()))))]);
    }
}
internal sealed class ExShowCropInfo(int manor,bool nextPeriod,bool hide):RawPacket(Build(manor,nextPeriod,hide))
{
    static byte[] Build(int manor,bool nextPeriod,bool hide)
    {
        var m=CastleManorManager.getInstance();
        var rows=nextPeriod&&!m.isManorApproved()?[]:m.getCropProcure(manor,nextPeriod);
        return ManorRows.Ex(ServerPackets.EX_SHOW_CROP_INFO,[ManorRows.B(hide),manor,0,rows.Count,..rows.SelectMany(c=>new object[]{c.getId(),c.getAmount(),c.getStartAmount(),c.getPrice(),(byte)c.getReward()}.Concat(ManorRows.Seed(m.getSeedByCrop(c.getId()))))]);
    }
}
internal sealed class ExShowManorDefaultInfo(bool hide):RawPacket(Build(hide))
{
    static byte[] Build(bool hide)
    {
        var rows=CastleManorManager.getInstance().getCrops();
        return ManorRows.Ex(ServerPackets.EX_SHOW_MANOR_DEFAULT_INFO,[ManorRows.B(hide),rows.Count,..rows.SelectMany(s=>new object[]{s.getCropId(),s.getLevel(),s.getSeedReferencePrice(),s.getCropReferencePrice(),(byte)1,s.getReward(1),(byte)1,s.getReward(2)})]);
    }
}
internal sealed class ExShowSeedSetting(int manor):RawPacket(Build(manor))
{
    static byte[] Build(int manor)
    {
        var m=CastleManorManager.getInstance();var rows=m.getSeedsForCastle(manor);
        object[] Plan(int id,bool next)=>m.getSeedProduct(manor,id,next) is {} s?[s.getStartAmount(),s.getPrice()]:[0L,0L];
        return ManorRows.Ex(ServerPackets.EX_SHOW_SEED_SETTING,[manor,rows.Count,..rows.SelectMany(s=>new object[]{s.getSeedId()}.Concat(ManorRows.Seed(s))
            .Concat([s.getSeedLimit(),s.getSeedReferencePrice(),s.getSeedMinPrice(),s.getSeedMaxPrice()]).Concat(Plan(s.getSeedId(),false)).Concat(Plan(s.getSeedId(),true)))]);
    }
}
internal sealed class ExShowCropSetting(int manor):RawPacket(Build(manor))
{
    static byte[] Build(int manor)
    {
        var m=CastleManorManager.getInstance();var rows=m.getSeedsForCastle(manor);
        object[] Plan(int id,bool next)=>m.getCropProcure(manor,id,next) is {} c?[c.getStartAmount(),c.getPrice(),(byte)c.getReward()]:[0L,0L,(byte)0];
        return ManorRows.Ex(ServerPackets.EX_SHOW_CROP_SETTING,[manor,rows.Count,..rows.SelectMany(s=>new object[]{s.getCropId()}.Concat(ManorRows.Seed(s))
            .Concat([s.getCropLimit(),0,s.getCropMinPrice(),s.getCropMaxPrice()]).Concat(Plan(s.getCropId(),false)).Concat(Plan(s.getCropId(),true)))]);
    }
}
internal sealed class BuyListSeed(long money,int castle):RawPacket(Build(money,castle))
{
    static byte[] Build(long money,int castle)
    {
        var rows=CastleManorManager.getInstance().getSeedProduction(castle,false).Where(s=>s.getAmount()>0&&s.getPrice()>0).ToList();
        const short none=0;
        return Wired.Plain(ServerPackets.BUY_LIST_SEED,[money,castle,(short)rows.Count,..rows.SelectMany(s=>new object[]{s.getId(),s.getId(),0,s.getAmount(),(short)5,none,none,0,none,none,0,-1,-9999,none,none,
            none,none,none,none,none,none,none,none,none,s.getPrice()})]);
    }
}
internal sealed class ExShowSellCropList(PlayerInventory bag,int manor):RawPacket(Build(bag,manor))
{
    static byte[] Build(PlayerInventory bag,int manor)
    {
        var m=CastleManorManager.getInstance();
        var rows=m.getCropIds().Select(bag.getItemByItemId).OfType<Item>().ToList();
        return ManorRows.Ex(ServerPackets.EX_SHOW_SELL_CROP_LIST,[manor,rows.Count,..rows.SelectMany(i=>new object[]{i.getObjectId(),i.getId()}.Concat(ManorRows.Seed(m.getSeedByCrop(i.getId())))
            .Concat(m.getCropProcure(manor,i.getId(),false) is {} c&&c.getAmount()>0?[manor,c.getAmount(),c.getPrice(),(byte)c.getReward()]:[-1,0L,0L,(byte)0]).Append(i.getCount()))]);
    }
}
internal sealed class ExShowProcureCropDetail(int crop):RawPacket(Build(crop))
{
    static byte[] Build(int crop)
    {
        var rows=CastleManager.getInstance().getCastles().Select(c=>(Id:c.getResidenceId(),Plan:CastleManorManager.getInstance().getCropProcure(c.getResidenceId(),crop,false))).Where(r=>r.Plan?.getAmount()>0).ToList();
        return ManorRows.Ex(ServerPackets.EX_SHOW_PROCURE_CROP_DETAIL,[crop,rows.Count,..rows.SelectMany(r=>new object[]{r.Id,r.Plan!.getAmount(),r.Plan.getPrice(),(byte)r.Plan.getReward()})]);
    }
}
/// <summary>What clients ask of a manor: buying seed, selling crops and planning the next period.</summary>
internal static class ManorRequests
{
    const long MAX_ADENA=99900000000;
    static CastleManorManager Manor=>CastleManorManager.getInstance();
    static bool ServedBy(Npc? n,Player p,int manor)=>n!=null&&n.T.Kind is "Merchant" or "ManorManager"&&n!.canInteract(p)&&n.getParameters().getInt("manor_id",-1)==manor;
    internal static void BuySeed(Player p,Npc? trader,int manor,(int Id,long Count)[] wanted)
    {
        void Refuse()=>p.sendPacket(ActionFailed.STATIC_PACKET);
        if(wanted.Length==0||Manor.isUnderMaintenance()||CastleManager.getInstance().getCastleById(manor) is not {} castle||castle.getSiege().isInProgress()||!ServedBy(trader,p,manor)){Refuse();return;}
        long total=0;
        foreach(var row in wanted.GroupBy(w=>w.Id))
        {
            long count=0;
            foreach(var w in row){if(w.Count<1||w.Count>MAX_ADENA){Refuse();return;}count+=w.Count;}
            if(Manor.getSeedProduct(manor,row.Key,false) is not {} plan||plan.getPrice()<=0||plan.getAmount()<count||MAX_ADENA/count<plan.getPrice()){Refuse();return;}
            total+=plan.getPrice()*count;
            if(total>MAX_ADENA){Refuse();return;}
        }
        if(!p.getInventory().validateCapacity(wanted.Select(w=>w.Id).Distinct().Count(id=>p.getInventory().getItemByItemId(id)==null))){p.sendPacket(SystemMessageId.YOUR_INVENTORY_IS_FULL);return;}
        if(!p.reduceAdena(ItemProcessType.BUY,total,p,true))return;
        foreach(var (id,count) in wanted)
        {
            Manor.getSeedProduct(manor,id,false)!.decreaseAmount(count);
            p.addItem(ItemProcessType.BUY,id,count,trader,true);
        }
        castle.addToTreasuryNoTax(total);GameWorld.Current.SaveRequested=true;
        p.sendPacket(new SystemMessage(SystemMessageId.S1_ADENA_DISAPPEARED).addLong(total));
    }
    static bool Lord(Player p,Npc? n,int manor)
    {
        if(Manor.isModifiablePeriod()&&p.getClan()?.getCastleId()==manor&&manor>0&&p.hasAccess(ClanAccess.CASTLE_MANOR)&&n?.canInteract(p)==true)return true;
        p.sendPacket(ActionFailed.STATIC_PACKET);return false;
    }
    internal static void SetSeed(Player p,Npc? n,int manor,(int Id,long Sales,long Price)[] rows)
    {
        if(rows.Length==0||rows.Any(r=>r.Id<1||r.Sales<0||r.Price<0)||!Lord(p,n,manor))return;
        var list=rows.Where(r=>r.Sales>0&&Manor.getSeed(r.Id) is {} s&&s.getCastleId()==manor&&r.Sales<=s.getSeedLimit()&&r.Price>=s.getSeedMinPrice()&&r.Price<=s.getSeedMaxPrice())
            .DistinctBy(r=>r.Id).Select(r=>new SeedProduction(r.Id,r.Sales,r.Price,r.Sales)).ToList();
        Manor.setNextSeedProduction(list,manor);
    }
    internal static void SetCrop(Player p,Npc? n,int manor,(int Id,long Sales,long Price,int Reward)[] rows)
    {
        if(rows.Length==0||rows.Any(r=>r.Id<1||r.Sales<0||r.Price<0)||!Lord(p,n,manor))return;
        var list=rows.Where(r=>r.Sales>0&&Manor.getSeedByCrop(r.Id,manor) is {} s&&r.Sales<=s.getCropLimit()&&r.Price>=s.getCropMinPrice()&&r.Price<=s.getCropMaxPrice())
            .DistinctBy(r=>r.Id).Select(r=>new CropProcure(r.Id,r.Sales,r.Reward,r.Sales,r.Price)).ToList();
        Manor.setNextCropProcure(list,manor);
    }
    internal static void SellCrops(Player p,Npc? trader,(int ObjectId,int Id,int Manor,long Count)[] rows)
    {
        void Refuse()=>p.sendPacket(ActionFailed.STATIC_PACKET);
        if(rows.Length==0||Manor.isUnderMaintenance()||trader==null){Refuse();return;}
        int here=trader.getCastle().getResidenceId();
        if(!ServedBy(trader,p,here)){Refuse();return;}
        foreach(var r in rows)
            if(r.Count<1||p.getInventory().getItemByObjectId(r.ObjectId) is not {} held||held.getId()!=r.Id||held.getCount()<r.Count||Manor.getCropProcure(r.Manor,r.Id,false) is not {} plan||plan.getAmount()<r.Count){Refuse();return;}
        var rewards=rows.Select(r=>Manor.getSeedByCrop(r.Id)!.getReward(Manor.getCropProcure(r.Manor,r.Id,false)!.getReward())).ToArray();
        if(!p.getInventory().validateCapacity(rewards.Distinct().Count(id=>p.getInventory().getItemByItemId(id)==null))){p.sendPacket(SystemMessageId.YOUR_INVENTORY_IS_FULL);return;}
        for(int i=0;i<rows.Length;i++)
        {
            var (_,id,manor,count)=rows[i];
            var plan=Manor.getCropProcure(manor,id,false)!;
            long each=ItemData.getInstance().getTemplate(rewards[i])!.getReferencePrice();
            if(each==0||count>MAX_ADENA/Math.Max(1,plan.getPrice()))continue;
            long price=count*plan.getPrice(),amount=price/each,fee=here==manor?0:(long)(price*.05);
            if(amount<1||fee>0&&p.getAdena()<fee)
            {
                p.sendPacket(new SystemMessage(SystemMessageId.FAILED_IN_TRADING_S2_OF_S1_CROPS).addItemName(id).addLong(count));
                if(amount>=1)p.sendPacket(SystemMessageId.YOU_DO_NOT_HAVE_ENOUGH_ADENA);
                continue;
            }
            if(p.P.Bag.GetValueOrDefault(id)<count||!plan.decreaseAmount(count))continue;
            if(fee>0)p.reduceAdena(ItemProcessType.FEE,fee,trader,true);
            p.destroyItemByItemId(ItemProcessType.FEE,id,count,trader,true);
            p.addItem(ItemProcessType.REWARD,rewards[i],amount,trader,true);
        }
        GameWorld.Current.SaveRequested=true;
    }
    /// <summary>The client's fixed manor menu: manor_menu_select?ask=1&amp;state=2&amp;time=0.</summary>
    internal static bool Menu(Player p,Npc? n,string command)
    {
        if(n==null||!n.canInteract(p))return false;
        var parts=command[(command.IndexOf('?')+1)..].Split('&').Select(x=>x.Split('=')).Where(x=>x.Length==2).Select(x=>x[1]).ToArray();
        if(parts.Length!=3||!int.TryParse(parts[0],out int ask)||!int.TryParse(parts[1],out int state))return false;
        return GameWorld.Current.Creatures.Raise(EventType.ON_NPC_MANOR_BYPASS,n,new OnNpcManorBypass(p,n,ask,state,parts[2]=="1"));
    }
}
