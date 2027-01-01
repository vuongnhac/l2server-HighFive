using System.Globalization;
using HighFiveQuests;
namespace HighFiveWorld;

// Saved state
internal sealed class FunctionRecord
{
    public int Level {get;set;}
    public int Lease {get;set;}
    public long Rate {get;set;}
    public long Ends {get;set;}
}
internal sealed class CastleRecord
{
    public int Tax {get;set;}
    public int NextTax {get;set;}
    public long NextTaxAt {get;set;}
    public long Treasury {get;set;}
    public int Tickets {get;set;}
    public Dictionary<int,FunctionRecord> Functions {get;set;}=[];
    public Dictionary<int,int> Doors {get;set;}=[];
    public Dictionary<int,int> Traps {get;set;}=[];
    /// <summary>Unix seconds of the next siege and who takes part in it.</summary>
    public int SiegeAt {get;set;}
    public bool RegistrationOver {get;set;}
    /// <summary>Until this moment the lord may choose the hour.</summary>
    public long ChooseUntil {get;set;}
    public List<int> Attackers {get;set;}=[];
    public List<int> Defenders {get;set;}=[];
    public List<int> Volunteers {get;set;}=[];
    /// <summary>Guards the staff added to those of the castle.</summary>
    public List<PlacedNpc> Guards {get;set;}=[];
    /// <summary>Guards the lord has hired for the next siege.</summary>
    public List<HiredGuard> Hired {get;set;}=[];
}
internal sealed class FortRecord
{
    public int State {get;set;}
    public int Contract {get;set;}
    public int Owner {get;set;}
    public long OwnedAt {get;set;}
    /// <summary>How rich the next box of supplies is, 0 for none.</summary>
    public int Supply {get;set;}
    public List<int> Attackers {get;set;}=[];
    public long SiegeAt {get;set;}
    /// <summary>When the merchant who registers attackers returns after a battle.</summary>
    public long MerchantAt {get;set;}
    public Dictionary<int,FunctionRecord> Functions {get;set;}=[];
}
internal static class ResidenceData
{
    internal static IEnumerable<string[]> Rows(string file)=>File.ReadLines(Path.Combine(AppContext.BaseDirectory,"Data",file)).Select(l=>l.Split('\t'));
    internal static int I(string s)=>int.Parse(s,CultureInfo.InvariantCulture);
    internal static readonly ILookup<int,string[]> Guards=Rows("siege_guards.tsv").ToLookup(r=>I(r[0]));
    internal static readonly ILookup<int,string[]> Towers=Rows("siege_towers.tsv").ToLookup(r=>I(r[0]));
    internal static readonly ILookup<int,string[]> FortSpawns=Rows("fort_spawns.tsv").ToLookup(r=>I(r[0]));
    internal static readonly ILookup<int,string[]> FortSiege=Rows("fort_siege.tsv").ToLookup(r=>I(r[0]));
    internal static SpawnPoint Point(string npc,string x,string y,string z,string heading,int respawn)
    {
        var s=new SpawnPoint(I(npc));
        s.setXYZ(I(x),I(y),I(z));s.setHeading(I(heading));s.setAmount(1);s.setRespawnDelay(respawn);return s;
    }
    internal static void Remove(List<SpawnPoint> points)
    {
        foreach(var s in points){s.stopRespawn();foreach(var n in s.getSpawnedNpcs())n.deleteMe();}
        points.Clear();
    }
}
internal sealed class CastleFunction(int type,FunctionRecord data)
{
    internal FunctionRecord Data=>data;
    public int getType()=>type;
    public int getLvl()=>data.Level;
    public int getLease()=>data.Lease;
    public long getRate()=>data.Rate;
    public long getEndTime()=>data.Ends;
}
/// <summary>The castle as the shared scripts see it. Ownership comes from the clan registry.</summary>
internal sealed class Castle
{
    public const int FUNC_TELEPORT=1,FUNC_RESTORE_HP=2,FUNC_RESTORE_MP=3,FUNC_RESTORE_EXP=4,FUNC_SUPPORT=5;
    internal readonly HighFiveQuests.Castle Inner;
    internal readonly CastleRecord Data;
    readonly int id;
    readonly Siege siege;
    internal readonly Rentals Rent;
    internal readonly ResidenceZone Zone,Hall;
    internal Castle(int id)
    {
        this.id=id;Inner=GameWorld.Current.Clans.getCastleById(id)!;
        if(!GameWorld.Current.Save.Castles.TryGetValue(id,out Data!))GameWorld.Current.Save.Castles[id]=Data=new();
        Zone=ZoneManager.getInstance().Residence("SiegeZone",id);Hall=ZoneManager.getInstance().Residence("CastleZone",id);
        siege=new(this);Rent=new(Data.Functions,getOwner);Rent.Resume();
        if(Data.NextTaxAt>0)ThreadPool.schedule(ApplyTax,Data.NextTaxAt-GameWorld.Millis);
    }
    static void Changed()=>GameWorld.Current.SaveRequested=true;
    public int getResidenceId()=>id;
    public string getName()=>Inner.getName();
    public Clan? getOwner()=>Inner.getOwner();
    public int getOwnerId()=>Inner.getOwnerId();
    public Siege getSiege()=>siege;
    public ResidenceZone getZone()=>Zone;
    public ResidenceZone getResidenceZone()=>Hall;
    public Calendar getSiegeDate(){var c=Calendar.getInstance();c.setTimeInMillis(Inner.getSiege().NextUnix*1000L);return c;}

    // Money
    public int getTaxPercent()=>Data.Tax;
    public double getTaxRate()=>Data.Tax/100.0;
    public int getNextTaxPercent()=>Data.NextTaxAt>0?Data.NextTax:Data.Tax;
    /// <summary>The rate a lord sets takes effect at the next midnight.</summary>
    public void setNextTaxPercent(int percent)
    {
        bool waiting=Data.NextTaxAt>0;
        Data.NextTax=percent;
        if(!waiting)
        {
            var midnight=DateTimeOffset.FromUnixTimeMilliseconds(GameWorld.Millis).LocalDateTime.Date.AddDays(1);
            Data.NextTaxAt=new DateTimeOffset(midnight).ToUnixTimeMilliseconds();
            ThreadPool.schedule(ApplyTax,Data.NextTaxAt-GameWorld.Millis);
        }
        Changed();
    }
    /// <summary>No lord may ask for more than the holders of the Seal of Strife allow.</summary>
    internal void CapTax(int most)
    {
        if(Data.Tax<=most&&Data.NextTax<=most)return;
        Data.Tax=Math.Min(Data.Tax,most);Data.NextTax=Math.Min(Data.NextTax,most);Changed();
    }
    void ApplyTax()
    {
        if(Data.NextTaxAt==0)return;
        Data.Tax=Data.NextTax;Data.NextTaxAt=0;Changed();
    }
    public long getTreasury()=>Data.Treasury;
    /// <summary>Shop tax: Aden and Rune take their share of the income of their vassal castles.</summary>
    public void addToTreasury(long amount)
    {
        if(getOwnerId()<=0)return;
        int over=id switch{7 or 9=>8,1 or 2 or 3 or 4 or 6=>5,_=>0};
        if(over>0)
        {
            var lord=CastleManager.getInstance().getCastleById(over)!;
            long share=(long)(amount*lord.getTaxRate());
            if(lord.getOwnerId()>0)lord.addToTreasury(share);
            amount-=share;
        }
        addToTreasuryNoTax(amount);
    }
    public bool addToTreasuryNoTax(long amount)
    {
        if(getOwnerId()<=0||amount<0&&Data.Treasury<-amount)return false;
        Data.Treasury=Math.Min(Inventory.MAX_ADENA,Data.Treasury+amount);Changed();return true;
    }
    public int getTicketBuyCount()=>Data.Tickets;
    public void setTicketBuyCount(int v){Data.Tickets=v;Changed();}

    // Functions rented by the lord
    public CastleFunction? getFunction(int type)=>Rent.Get(type) is {} f?new(type,f):null;
    public bool updateFunctions(Player? player,int type,int level,int lease,long rate,bool addNew)=>Rent.Set(player,type,level,lease,rate,addNew);
    public void removeFunction(int type)=>Rent.Remove(type);
    /// <summary>The castle changed hands: everything the previous lord paid for is gone.</summary>
    internal void OwnerChanged()
    {
        Rent.Clear();
        foreach(int door in Data.Doors.Keys)DoorData.getInstance().getDoor(door)?.getStat().setUpgradeHpRatio(1);
        Data.Doors.Clear();Data.Traps.Clear();
        if(getOwnerId()==0)CastleManorManager.getInstance().resetManorData(id);
        Changed();
    }

    // Gates and traps
    public Door? getDoor(int doorId)
    {
        if(DoorData.getInstance().getDoor(doorId) is not {} door||CastleManager.getInstance().getCastle(door)!=this)return null;
        if(Data.Doors.TryGetValue(doorId,out int ratio))door.getStat().setUpgradeHpRatio(ratio);
        return door;
    }
    public void openCloseDoor(Player player,int doorId,bool open)
    {
        if(getOwnerId()==0||player.getClanId()!=getOwnerId()||getDoor(doorId) is not {} door)return;
        if(open)door.openMe();else door.closeMe();
    }
    public void setDoorUpgrade(int doorId,int ratio,bool save)
    {
        if(getDoor(doorId) is not {} door)return;
        door.getStat().setUpgradeHpRatio(ratio);door.setCurrentHp(door.getMaxHp());
        if(save){Data.Doors[doorId]=ratio;Changed();}
    }
    public int getTrapUpgradeLevel(int tower)=>Data.Traps.GetValueOrDefault(tower);
    public void setTrapUpgrade(int tower,int level,bool save){Data.Traps[tower]=level;if(save)Changed();}
    public void banishForeigners()=>Hall.banishForeigners(getOwnerId());
}
internal sealed partial class Siege:IBattlefield
{
    readonly Castle castle;
    readonly List<SpawnPoint> guards=[];
    readonly HashSet<ZoneType> traps=[];
    bool running;
    internal Siege(Castle castle){this.castle=castle;}
    HighFiveQuests.Siege Inner=>castle.Inner.getSiege();
    public Castle getCastle()=>castle;
    public bool isInProgress()=>GameWorld.Now<Inner.EndsAt;
    public int getControlTowerCount()=>Inner.Towers;
    public bool checkIsDefender(Clan? clan)=>clan!=null&&(clan==castle.getOwner()||Inner.Defenders.Contains(clan.Id));
    public bool checkIsAttacker(Clan? clan)=>clan!=null&&Inner.Attackers.Contains(clan.Id);
    public List<int> getAttackerClans()=>[..Inner.Attackers];
    public void listRegisterClan(Player p)=>castle.Inner.showSiegeInfo(p.Q);
    /// <summary>The service of hired guards ends with the siege, or with the lord who hired them.</summary>
    void Discharge(){if(castle.getOwnerId()==0||castle.Data.Hired.Count==0)return;castle.Data.Hired.Clear();GameWorld.Current.SaveRequested=true;}
    /// <summary>Notices the start and the end of a siege, whoever scheduled it.</summary>
    internal void Watch()
    {
        WatchCalendar();
        bool now=isInProgress();
        if(now&&running&&battle)March();
        if(now==running)return;
        running=now;
        castle.Zone.setActive(now);
        if(now)
        {
            // A lord fights with those he hired. The garrison of the kingdom only holds castles without one.
            if(castle.getOwnerId()>0)
                foreach(var g in castle.Data.Hired.Take(Mercenaries.Most(castle.getResidenceId())))
                {
                    var s=new SpawnPoint(g.Npc);s.setXYZ(g.X,g.Y,g.Z);s.setHeading(g.Heading);s.setAmount(1);guards.Add(s);s.init();s.stopRespawn();
                }
            else
            {
                foreach(var r in ResidenceData.Guards[castle.getResidenceId()])
                {
                    var s=ResidenceData.Point(r[1],r[2],r[3],r[4],r[5],ResidenceData.I(r[6]));
                    guards.Add(s);s.init();
                }
                foreach(var g in castle.Data.Guards)if(Placing.Raise(g) is {} s)guards.Add(s);
            }
            Mercenaries.Own.Clear(castle.getResidenceId());
            int tower=0;
            foreach(var r in ResidenceData.Towers[castle.getResidenceId()].Where(r=>r[1]=="Flame"))
            {
                // Level 1 lights the first zone of the tower, level 2 its stronger one.
                int level=castle.getTrapUpgradeLevel(tower++);
                for(int i=0;i<level&&6+i<r.Length;i++)
                    if(ZoneManager.getInstance().getZoneById(ResidenceData.I(r[6+i])) is {} zone){zone.setEnabled(true);traps.Add(zone);}
            }
            if(battle)Begin();
            GameWorld.Current.Global.Raise(EventType.ON_CASTLE_SIEGE_START,null,new OnCastleSiegeStart(this));
        }
        else
        {
            foreach(var zone in traps)zone.setEnabled(false);
            traps.Clear();ResidenceData.Remove(guards);Discharge();
            if(battle)Finish();
            GameWorld.Current.Global.Raise(EventType.ON_CASTLE_SIEGE_FINISH,null,new OnCastleSiegeFinish(this));
        }
    }
}
internal sealed class CastleManager
{
    public static CastleManager getInstance()=>GameWorld.Current.Service<CastleManager>();
    readonly List<Castle> castles=[];
    readonly Dictionary<Castle,int> owners=[];
    public CastleManager()
    {
        for(int id=1;id<=9;id++)castles.Add(new(id));
        foreach(var c in castles)owners[c]=c.getOwnerId();
        ThreadPool.scheduleAtFixedRate(Watch,1000,1000);
    }
    internal void Watch()
    {
        foreach(var c in castles)
        {
            c.getSiege().Watch();
            if(owners[c]!=c.getOwnerId()){owners[c]=c.getOwnerId();c.OwnerChanged();}
        }
    }
    public List<Castle> getCastles()=>castles;
    public Castle? getCastleById(int id)=>castles.Find(c=>c.getResidenceId()==id);
    public Castle? getCastle(string name)=>castles.Find(c=>c.getName().equalsIgnoreCase(name.Trim()));
    public Castle? getCastle(IPositionable o)=>castles.Find(c=>c.Zone.isInsideZone(o));
    internal Castle? Near(int x,int y,int z)=>castles.Find(c=>c.Zone.isInsideZone(x,y,z));
    /// <summary>The castle that taxes the NPC's town, else the nearest one.</summary>
    internal Castle Of(WorldObject o)
    {
        if(ZoneManager.getInstance().getZones(o).OfType<TownZone>().FirstOrDefault(z=>z.TaxedBy>0) is {} town&&getCastleById(town.TaxedBy) is {} lord)return lord;
        return castles.MinBy(c=>c.Zone.Shape.Distance(o.X,o.Y))!;
    }
}
internal sealed class Fort
{
    readonly int id,type;
    readonly string name;
    internal readonly FortRecord Data;
    internal readonly ResidenceZone Zone,Hall;
    readonly FortSiege siege;
    readonly Dictionary<int,int> envoys=[];
    readonly List<SpawnPoint> standing=[],commanders=[],merchants=[],envoyPoints=[];
    public const int FUNC_TELEPORT=1,FUNC_RESTORE_HP=2,FUNC_RESTORE_MP=3,FUNC_RESTORE_EXP=4,FUNC_SUPPORT=5;
    internal readonly Rentals Rent;
    internal Fort(int id,string name,int type)
    {
        this.id=id;this.name=name;this.type=type;
        if(!GameWorld.Current.Save.Forts.TryGetValue(id,out Data!))GameWorld.Current.Save.Forts[id]=Data=new();
        Zone=ZoneManager.getInstance().Residence("SiegeZone",id);Hall=ZoneManager.getInstance().Residence("FortZone",id);
        siege=new(this);Rent=new(Data.Functions,getOwnerClan);Rent.Resume();
        foreach(var r in ResidenceData.FortSpawns[id])
        {
            if(!Zones(r[1]))continue;
            var point=ResidenceData.Point(r[1],r[2],r[3],r[4],r[5],60);
            switch(r[6])
            {
                case "0":standing.Add(point);break;
                case "1":commanders.Add(point);break;
                case "2":merchants.Add(point);break;
                case "3":envoys[ResidenceData.I(r[1])]=ResidenceData.I(r[7]);envoyPoints.Add(point);break;
            }
        }
        if(Data.Owner!=(getOwnerClan()?.Id??0))OwnerChanged();
    }
    static bool Zones(string npc)=>global::Zone.Types.ContainsKey(ResidenceData.I(npc));
    static void Changed()=>GameWorld.Current.SaveRequested=true;
    /// <summary>Brings the fortress staff into the world.</summary>
    internal void Populate()
    {
        foreach(var s in standing)s.init();
        ShowFlag(getOwnerClan()!=null);
        SpawnCommanders();
        if(getOwnerClan()!=null&&Data.State==0)SpawnEnvoys();
        siege.Resume();
    }
    internal IEnumerable<int> Staff=>standing.Concat(commanders).Concat(merchants).Concat(envoyPoints).Select(s=>s.getId());
    static void Bring(List<SpawnPoint> points){foreach(var s in points){s.startRespawn();if(s.getSpawnedNpcs().Count==0)s.doSpawn(false);}}
    static void Dismiss(List<SpawnPoint> points){foreach(var s in points){s.stopRespawn();foreach(var n in s.getSpawnedNpcs())n.deleteMe();}}
    internal void SpawnCommanders()=>Bring(commanders);
    internal void DismissCommanders()=>Dismiss(commanders);
    /// <summary>The merchant takes registrations; he leaves ten minutes before a battle and stays away for three hours after it.</summary>
    internal void SpawnMerchant()=>Bring(merchants);
    internal void DismissMerchant()=>Dismiss(merchants);
    void SpawnEnvoys()
    {
        Bring(envoyPoints);
        // The envoys wait one hour for an answer; without one the fortress stays independent.
        ThreadPool.schedule(()=>
        {
            if(getOwnerClan()!=null&&getFortState()==0)setFortState(1,0);
            Dismiss(envoyPoints);
        },3600000);
    }
    public int getResidenceId()=>id;
    public string getName()=>name;
    public int getFortType()=>type;
    /// <summary>Barracks a fort of this size has, as the map counts them.</summary>
    internal int Size=>type==0?3:5;
    public Clan? getOwnerClan()=>GameWorld.Current.Clans.Owner(id,true);
    public FortSiege getSiege()=>siege;
    public ResidenceZone getZone()=>Zone;
    public ResidenceZone getResidenceZone()=>Hall;
    public int getFortState()=>Data.State;
    public int getContractedCastleId()=>Data.Contract;
    public void setFortState(int state,int castleId)
    {
        Data.State=state;Data.Contract=castleId;
        if(getOwnerClan() is {} clan)clan.ContractedCastle=state==2?castleId:0;
        Changed();
    }
    public int getCastleIdByAmbassador(int npcId)=>envoys.GetValueOrDefault(npcId,-1);
    public Castle? getCastleByAmbassador(int npcId)=>CastleManager.getInstance().getCastleById(getCastleIdByAmbassador(npcId));
    public bool isBorderFortress()=>envoys.Values.Distinct().Count()>1;
    public int getOwnedTime()=>Data.OwnedAt==0?0:(int)((GameWorld.Millis-Data.OwnedAt)/1000);
    public int getTimeTillRebelArmy()=>Data.OwnedAt==0?0:(int)((Data.OwnedAt+FeatureConfig.FS_MAX_OWN_TIME*3600000L-GameWorld.Millis)/1000);
    /// <summary>Seconds until the fortress next settles with its castle.</summary>
    internal int NextUpdate=>FeatureConfig.FS_UPDATE_FRQ*60-getOwnedTime()%(FeatureConfig.FS_UPDATE_FRQ*60);
    /// <summary>Terms already settled, -1 until known. What fell due while the server was down is not made up for.</summary>
    int settled=-1;
    public int getSupplyLevel()=>Data.Supply;
    internal void setSupplyLevel(int level){Data.Supply=Math.Clamp(level,0,FeatureConfig.FS_MAX_SUPPLY_LEVEL);Changed();}
    /// <summary>The end of a term: an oath for the clan and, under a contract, the castle's share and more supplies. Who cannot pay is on its own again.</summary>
    void Settle(Clan clan)
    {
        int terms=getOwnedTime()/(FeatureConfig.FS_UPDATE_FRQ*60),before=settled;settled=terms;
        if(before<0||terms<=before)return;
        clan.BloodOaths+=FeatureConfig.FS_BLOOD_OATH_COUNT;Changed();
        if(getFortState()!=2)return;
        if(clan.getWarehouse().Take(57,FeatureConfig.FS_FEE_FOR_CASTLE))
        {
            CastleManager.getInstance().getCastleById(getContractedCastleId())?.addToTreasuryNoTax(FeatureConfig.FS_FEE_FOR_CASTLE);
            setSupplyLevel(Data.Supply+1);
        }
        else setFortState(1,0);
    }
    internal void OwnerChanged()
    {
        settled=-1;Data.Supply=0;
        var clan=getOwnerClan();Rent.Clear();
        Data.Owner=clan?.Id??0;Data.OwnedAt=clan==null?0:GameWorld.Millis;
        // A clan loaded with an existing castle contract keeps it.
        ShowFlag(clan!=null);
        Data.Contract=clan?.ContractedCastle??0;Data.State=Data.Contract>0?2:0;
        Changed();
    }
    /// <summary>The pole in the courtyard. It flies the colours of the owner except in battle.</summary>
    internal StaticObject? Pole=>StaticObjectData.getInstance().Pole(name);
    internal void ShowFlag(bool up)=>Pole?.setMeshIndex(up?1:0);
    internal void Watch()
    {
        if(Data.Owner!=(getOwnerClan()?.Id??0))
        {
            OwnerChanged();
            if(getOwnerClan() is {} clan)
            {
                GameWorld.Current.AllPlayers.ToList().ForEach(p=>p.sendPacket(new SystemMessage(SystemMessageId.S1_IS_VICTORIOUS_IN_THE_FORTRESS_BATTLE_OF_S2).addString(clan.Name).addCastleId(id)));
                if(Data.State==0)SpawnEnvoys();
            }
            if(siege.isInProgress())siege.endSiege();
        }
        // The rebel army takes a fortress back once its term is over.
        if(getOwnerClan() is {} holder&&FeatureConfig.FS_MAX_OWN_TIME>0&&getOwnedTime()>FeatureConfig.FS_MAX_OWN_TIME*3600)
        {
            holder.Fort=0;holder.ContractedCastle=0;OwnerChanged();
        }
        else if(getOwnerClan() is {} tenant&&FeatureConfig.FS_UPDATE_FRQ>0)Settle(tenant);
    }
    /// <summary>A clan has raised its flag. A clan with a castle gives the fortress back to the rebels.</summary>
    internal void Take(Clan clan)
    {
        if(!siege.isInProgress())return;
        siege.Announce(new SystemMessage(SystemMessageId.THE_FORTRESS_BATTLE_OF_S1_HAS_FINISHED).addCastleId(id));
        if(getOwnerClan() is {} old&&old!=clan){old.Fort=0;old.ContractedCastle=0;if(FeatureConfig.LOOSE_FORT_POINTS!=0)old.addReputationScore(-FeatureConfig.LOOSE_FORT_POINTS);}
        if(clan.Castle>0)
        {
            siege.Announce(new SystemMessage(SystemMessageId.THE_REBEL_ARMY_RECAPTURED_THE_FORTRESS));
            Watch();siege.endSiege();return;
        }
        if(clan.Fort!=id&&FeatureConfig.TAKE_FORT_POINTS!=0){clan.addReputationScore(FeatureConfig.TAKE_FORT_POINTS);clan.broadcastClanStatus();}
        clan.Fort=id;Watch();
    }
    public int getOwnerId()=>getOwnerClan()?.Id??0;
    public void openCloseDoor(Player player,int doorId,bool open)
    {
        if(getOwnerId()==0||player.getClanId()!=getOwnerId()||DoorData.getInstance().getDoor(doorId) is not {} door||!Owns(door))return;
        if(open)door.openMe();else door.closeMe();
    }
    internal bool Owns(Door d)=>Zone.isInsideZone(d);
    internal IEnumerable<Door> Doors()=>DoorData.getInstance().Inside(Zone);
}
internal sealed class FortSiege:IBattlefield
{
    const int Length=60,CountDown=10,FirstFee=250000,MerchantReturns=180;
    static readonly int[] CountdownSeconds=[600,300,60,30,10,5,1];
    readonly Fort fort;
    readonly List<SpawnPoint> guards=[],commanders=[];
    readonly Dictionary<SpawnPoint,int> speech=[];
    ScheduledFuture? start,end,restore;
    bool running;
    internal readonly FortFlags Flags;
    public Camps Camps {get;}=new();
    internal FortSiege(Fort fort){this.fort=fort;Flags=new(fort);}
    public Fort getFort()=>fort;
    public bool isInProgress()=>running;
    public bool checkIsAttacker(Clan? clan)=>clan!=null&&fort.Data.Attackers.Contains(clan.Id);
    public bool checkIsDefender(Clan? clan)=>clan!=null&&clan==fort.getOwnerClan();
    public List<Clan> getAttackerClans()=>fort.Data.Attackers.Select(id=>ClanTable.getInstance().getClan(id)).OfType<Clan>().ToList();
    bool Waiting=>start!=null;
    internal void Resume()
    {
        long left=fort.Data.SiegeAt-GameWorld.Millis;
        if(fort.Data.Attackers.Count>0&&fort.Data.SiegeAt>0)
        {
            if(left>600000)fort.SpawnMerchant();
            Schedule(Math.Max(0,left));
        }
        else AwaitMerchant();
    }
    void AwaitMerchant()
    {
        long left=fort.Data.MerchantAt-GameWorld.Millis;
        if(left<=0)fort.SpawnMerchant();
        else ThreadPool.schedule(()=>{if(!running&&start==null)fort.SpawnMerchant();},left);
    }
    /// <returns>0 no clan, 1 not enough adena, 2 territory war is close, 3 already registered elsewhere, 4 registered.</returns>
    public int addAttacker(Player player,bool checkConditions)
    {
        if(player.getClan() is not {} clan)return 0;
        if(checkConditions)
        {
            if(fort.Data.Attackers.Count==0&&player.getAdena()<FirstFee)return 1;
            var war=TerritoryWarManager.getInstance();
            if(GameWorld.Millis<war.getTWStartTimeInMillis()&&war.isRegistrationOver()||war.isTWInProgress())return 2;
            foreach(var f in FortManager.getInstance().getForts())
                if(f.getSiege().checkIsAttacker(clan)||f.getOwnerClan()==clan&&(f.getSiege().isInProgress()||f.getSiege().Waiting))return 3;
        }
        fort.Data.Attackers.Add(clan.Id);
        if(fort.Data.Attackers.Count==1)
        {
            if(checkConditions)player.reduceAdena(ItemProcessType.FEE,FirstFee,null,true);
            fort.Data.SiegeAt=GameWorld.Millis+3600000;
            foreach(var p in (fort.getOwnerClan()?.Online.Values??Enumerable.Empty<HighFiveQuests.Player>()).ToArray())
                GameWorld.Current.Of(p)?.sendPacket(SystemMessageId.A_FORTRESS_IS_UNDER_ATTACK);
            Schedule(3600000);
        }
        GameWorld.Current.SaveRequested=true;
        return 4;
    }
    public void removeAttacker(Clan? clan)
    {
        if(clan==null||clan.Fort==fort.getResidenceId()||!fort.Data.Attackers.Remove(clan.Id))return;
        if(fort.Data.Attackers.Count==0)
        {
            if(running)endSiege();
            bool called=start!=null;
            start?.cancel(true);start=null;fort.Data.SiegeAt=0;
            if(called)fort.SpawnMerchant();
        }
        GameWorld.Current.SaveRequested=true;
    }
    void Schedule(long delay)
    {
        if(start!=null)return;
        var mine=start=ThreadPool.schedule(startSiege,delay);
        foreach(int left in CountdownSeconds)
        {
            if(delay<left*1000L)continue;
            ThreadPool.schedule(()=>
            {
                if(start!=mine||running)return;
                if(left==600)fort.DismissMerchant();
                Announce(new SystemMessage(left>=60?SystemMessageId.S1_MINUTE_S_UNTIL_THE_FORTRESS_BATTLE_STARTS:SystemMessageId.S1_SECOND_S_UNTIL_THE_FORTRESS_BATTLE_STARTS).addInt(left>=60?left/60:left));
            },delay-left*1000L);
        }
    }
    public void startSiege()
    {
        if(running)return;
        start?.cancel(true);start=null;
        if(fort.Data.Attackers.Count==0)return;
        running=true;fort.ShowFlag(false);fort.DismissCommanders();fort.DismissMerchant();
        foreach(var p in fort.Zone.getPlayersInside())if(checkIsAttacker(p.getClan()))p.teleToLocation(TeleportWhereType.TOWN);
        fort.Zone.setActive(true);
        SpawnCommanders();
        foreach(var r in ResidenceData.Guards[fort.getResidenceId()])
        {
            var s=ResidenceData.Point(r[1],r[2],r[3],r[4],r[5],ResidenceData.I(r[6]));guards.Add(s);s.init();
        }
        foreach(var d in fort.Doors())d.doRevive();
        end=ThreadPool.schedule(endSiege,Length*60000L);
        Announce(new SystemMessage(SystemMessageId.THE_FORTRESS_BATTLE_S1_HAS_BEGUN).addCastleId(fort.getResidenceId()));
    }
    /// <summary>The posts of the commanders and how many of them still stand.</summary>
    internal int[] Barracks=>ResidenceData.FortSiege[fort.getResidenceId()].Where(r=>r[1]=="Commander").Select(r=>ResidenceData.I(r[6])).ToArray();
    internal int Standing=>commanders.Count;
    internal bool Stands(int npc)=>commanders.Any(c=>c.getId()==npc);
    void SpawnCommanders()
    {
        int order=1;
        foreach(var r in ResidenceData.FortSiege[fort.getResidenceId()].Where(r=>r[1]=="Commander"))
        {
            var s=ResidenceData.Point(r[6],r[2],r[3],r[4],r[5],0);
            s.stopRespawn();commanders.Add(s);speech[s]=order++;s.doSpawn(false);
        }
    }
    /// <summary>A barracks fell. When the last one does, the inner gates open.</summary>
    internal void CommanderKilled(Npc commander)
    {
        if(!running||commander.getSpawn() is not {} point||!commanders.Remove(point))return;
        var words=speech.GetValueOrDefault(point) switch
        {
            1=>NpcStringId.YOU_MAY_HAVE_BROKEN_OUR_ARROWS_BUT_YOU_WILL_NEVER_BREAK_OUR_WILL_ARCHERS_RETREAT,
            2=>NpcStringId.AIIEEEE_COMMAND_CENTER_THIS_IS_GUARD_UNIT_WE_NEED_BACKUP_RIGHT_AWAY,
            3=>NpcStringId.AT_LAST_THE_MAGIC_FIELD_THAT_PROTECTS_THE_FORTRESS_HAS_WEAKENED_VOLUNTEERS_STAND_BACK,
            _=>NpcStringId.I_FEEL_SO_MUCH_GRIEF_THAT_I_CAN_T_EVEN_TAKE_CARE_OF_MYSELF_THERE_ISN_T_ANY_REASON_FOR_ME_TO_STAY_HERE_ANY_LONGER
        };
        commander.broadcastPacket(new NpcSay(commander.getObjectId(),ChatType.NPC_SHOUT,commander.getId(),words));
        if(commanders.Count==0)
        {
            restore?.cancel(true);restore=null;
            foreach(var d in fort.Doors())if(!d.isShowHp())d.openMe();
            Flags.Raise();
            Announce(new SystemMessage(SystemMessageId.ALL_BARRACKS_ARE_OCCUPIED));
        }
        else
        {
            Announce(new SystemMessage(SystemMessageId.THE_BARRACKS_HAVE_BEEN_SEIZED));
            restore??=ThreadPool.schedule(()=>
            {
                restore=null;if(!running)return;
                ResidenceData.Remove(commanders);speech.Clear();SpawnCommanders();
                foreach(var d in fort.Doors())d.doRevive();
                Announce(new SystemMessage(SystemMessageId.THE_BARRACKS_FUNCTION_HAS_BEEN_RESTORED));
            },CountDown*60000L);
        }
    }
    readonly Dictionary<Player,long> fighters=[];
    /// <summary>Whoever holds out in the battle gains fame from time to time.</summary>
    internal void March()
    {
        if(running)BattleFame.Beat(fighters,fort.Zone.getPlayersInside().Where(p=>checkIsAttacker(p.getClan())||checkIsDefender(p.getClan())).ToHashSet(),PlayerConfig.FORTRESS_ZONE_FAME_TASK_FREQUENCY,PlayerConfig.FORTRESS_ZONE_FAME_AQUIRE_POINTS);
        else if(fighters.Count>0)fighters.Clear();
    }
    public void endSiege()
    {
        if(!running)return;
        running=false;Flags.Clear();Camps.StrikeAll();fort.ShowFlag(fort.getOwnerClan()!=null);
        fort.Zone.banishForeigners(fort.getOwnerClan()?.Id??-1);fort.Zone.setActive(false);
        fort.Data.Attackers.Clear();fort.Data.SiegeAt=0;fort.Data.MerchantAt=GameWorld.Millis+MerchantReturns*60000L;AwaitMerchant();
        ResidenceData.Remove(commanders);speech.Clear();ResidenceData.Remove(guards);
        fort.SpawnCommanders();
        foreach(var d in fort.Doors()){d.doRevive();d.closeMe();}
        end?.cancel(true);end=null;restore?.cancel(true);restore=null;
        GameWorld.Current.SaveRequested=true;
        GameWorld.Current.Global.Raise(EventType.ON_FORT_SIEGE_FINISH,null,new OnFortSiegeFinish(this));
    }
    internal void Announce(SystemMessage message)
    {
        foreach(var p in GameWorld.Current.AllPlayers.ToArray())if(checkIsAttacker(p.getClan())||checkIsDefender(p.getClan()))p.sendPacket(message);
    }
}
internal sealed class FortManager
{
    public static FortManager getInstance()=>GameWorld.Current.Service<FortManager>();
    readonly List<Fort> forts=ResidenceData.Rows("forts.tsv").Select(r=>new Fort(ResidenceData.I(r[0]),r[1],ResidenceData.I(r[2]))).ToList();
    public FortManager()=>ThreadPool.scheduleAtFixedRate(()=>{foreach(var f in forts){f.Watch();f.getSiege().March();}},1000,1000);
    public List<Fort> getForts()=>forts;
    public Fort? getFortById(int id)=>forts.Find(f=>f.getResidenceId()==id);
    internal Fort? Near(int x,int y,int z)=>forts.Find(f=>f.Zone.isInsideZone(x,y,z));
    internal Fort Of(WorldObject o)=>Near(o.X,o.Y,o.Z)??forts.MinBy(f=>f.Zone.Shape.Distance(o.X,o.Y))!;
}
internal sealed class FortSiegeManager
{
    public static FortSiegeManager getInstance()=>GameWorld.Current.Service<FortSiegeManager>();
    public int getSiegeClanMinLevel()=>4;
    public bool canRegisterJustTerritory()=>true;
    public bool checkIsRegistered(Clan? clan,int fortId)=>clan!=null&&FortManager.getInstance().getFortById(fortId)?.getSiege().checkIsAttacker(clan)==true;
}
internal sealed class ClanTable
{
    public static ClanTable getInstance()=>GameWorld.Current.Service<ClanTable>();
    public Clan? getClan(int id)=>GameWorld.Current.Clans.Get(id);
}
internal sealed class Territory(int castle)
{
    public int getTerritoryId()=>80+castle;
    public int getCastleId()=>castle;
    public Clan? getOwnerClan()=>CastleManager.getInstance().getCastleById(castle)?.getOwner();
    public List<int> getOwnedWardIds()=>Enumerable.Range(0,9).Where(i=>GameWorld.Current.Clans.Battle.Owner(36572+i)==80+castle).Select(i=>81+i).ToList();
    /// <summary>Captains and managers who serve in town while a clan rules the territory.</summary>
    readonly List<TerritoryNPCSpawn> spawns=ResidenceData.Rows("territory.tsv").Where(r=>r[0]==castle.ToString()).Select(r=>new TerritoryNPCSpawn(castle,ResidenceData.I(r[1]),new(ResidenceData.I(r[2]),ResidenceData.I(r[3]),ResidenceData.I(r[4]),ResidenceData.I(r[5])))).ToList();
    public List<TerritoryNPCSpawn> getSpawnList()=>spawns;
    internal void Watch()
    {
        bool ruled=getOwnerClan()!=null;
        foreach(var s in spawns)s.Set(ruled);
    }
    public int[] getQuestDone()=>[GameWorld.Current.Save.TerritoryPoints.GetValueOrDefault($"quests/{castle}"),GameWorld.Current.Save.TerritoryPoints.GetValueOrDefault($"wards/{castle}")];
}
internal sealed class TerritoryNPCSpawn(int castle,int npcId,Location at)
{
    Npc? npc;
    public int getCastleId()=>castle;
    public int getId()=>npcId;
    public Location getLocation()=>at;
    public Npc? getNpc()=>npc;
    internal void Set(bool present)
    {
        if(present&&npc==null)npc=WorldScript.addSpawn(npcId,at);
        else if(!present&&npc!=null){npc.deleteMe();npc=null;}
    }
}
/// <summary>
/// The clock, the registration and the reward of the territory war. What happens in battle (wards, outposts,
/// kills) is counted by the territory quests of each character.
/// </summary>
internal sealed class TerritoryWarManager
{
    public const int MINTWBADGEFORNOBLESS=100,MINTWBADGEFORSTRIDERS=50,MINTWBADGEFORBIGSTRIDER=80;
    internal const long WARLENGTH=120*60000L;
    const int PLAYERMINLEVEL=40;
    public static readonly Map<int,int> TERRITORY_ITEM_IDS=Build();
    static Map<int,int> Build(){var m=new Map<int,int>();for(int i=0;i<9;i++)m[81+i]=13757+i;return m;}
    public static TerritoryWarManager getInstance()=>GameWorld.Current.Service<TerritoryWarManager>();
    readonly List<Territory> all=Enumerable.Range(1,9).Select(i=>new Territory(i)).ToList();
    static Dictionary<string,int> Data=>GameWorld.Current.Save.TerritoryPoints;
    static HighFiveQuests.ClanRegistry Clans=>GameWorld.Current.Clans;
    static readonly Lazy<TerritoryWarSuperClassLoader> quests=new(()=>new(Quest.All));
    bool running;
    int minute;
    public TerritoryWarManager(){foreach(var t in all)t.Watch();ThreadPool.scheduleAtFixedRate(Watch,1000,1000);}
    public List<Territory> getAllTerritories()=>all;
    public Territory? getTerritory(int castle)=>all.Find(t=>t.getCastleId()==castle);
    public long getTWStartTimeInMillis()=>GameWorld.Current.Globals.getLong("TerritoryWarStart");
    public bool isTWInProgress()=>GameWorld.Now<Clans.TerritoryWar.EndsAt;
    /// <summary>Registration closes two hours before the war.</summary>
    public bool isRegistrationOver()=>getTWStartTimeInMillis()-GameWorld.Millis<=7200000;
    static List<int> Ids(string prefix)=>Data.Keys.Where(k=>k.StartsWith(prefix,StringComparison.Ordinal)).Select(k=>int.Parse(k[prefix.Length..],CultureInfo.InvariantCulture)).ToList();
    public List<int> getRegisteredClans(int castle)=>Ids($"clan/{castle}/");
    public List<int> getRegisteredMercenaries(int castle)=>Ids($"merc/{castle}/");
    static void Set(string key,bool on){if(on)Data[key]=1;else Data.Remove(key);GameWorld.Current.SaveRequested=true;}
    public void registerClan(int castle,Clan clan)=>Set($"clan/{castle}/{clan.Id}",true);
    public void removeClan(int castle,Clan clan)=>Set($"clan/{castle}/{clan.Id}",false);
    public void registerMerc(int castle,Player p){if(p.getLevel()>=PLAYERMINLEVEL)Set($"merc/{castle}/{p.ObjectId}",true);}
    public void removeMerc(int castle,Player p)=>Set($"merc/{castle}/{p.ObjectId}",false);
    public bool checkIsRegistered(int castle,Clan? clan)
    {
        if(clan==null)return false;
        if(clan.Castle>0)return castle==-1||clan.Castle==castle;
        return all.Any(t=>(castle==-1||t.getCastleId()==castle)&&Data.ContainsKey($"clan/{t.getCastleId()}/{clan.Id}"));
    }
    public bool checkIsRegistered(int castle,int player)=>all.Any(t=>(castle==-1||t.getCastleId()==castle)&&Data.ContainsKey($"merc/{t.getCastleId()}/{player}"));
    /// <summary>Fighters whose names the other territories do not get to see.</summary>
    readonly HashSet<int> disguised=[];
    internal void Disguise(Player p){disguised.Add(p.ObjectId);if(isTWInProgress())Uniform(p,SideOf(p));}
    void Uniform(Player p,int side)=>p.broadcastPacket(new RawPacket(WorldPackets.Extended(ServerPackets.EX_DOMINION_WAR_START,p.ObjectId,1,side,disguised.Contains(p.ObjectId)?1:0,disguised.Contains(p.ObjectId)?side:0)));
    internal int SideOf(Player p)
    {
        if(p.getClan() is {} own&&own.Castle is >=1 and <=9)return 80+own.Castle;
        foreach(var t in all)
            if(Data.ContainsKey($"merc/{t.getCastleId()}/{p.ObjectId}")||p.getClan() is {} c&&Data.ContainsKey($"clan/{t.getCastleId()}/{c.Id}"))return t.getTerritoryId();
        return 0;
    }
    internal void Watch()
    {
        foreach(var t in all)t.Watch();
        long start=getTWStartTimeInMillis(),now=GameWorld.Millis;
        if(start>0&&now>=start&&now<start+WARLENGTH&&Clans.TerritoryWar.EndsAt==0)Clans.TerritoryWar.EndsAt=GameWorld.Now+start+WARLENGTH-now;
        bool active=isTWInProgress();
        if(active&&!running)
        {
            foreach(string key in Data.Keys.Where(k=>k.StartsWith("side/")||k.StartsWith("minutes/")||k.StartsWith("quests/")||k.StartsWith("wards/")).ToArray())Data.Remove(key);
            World.broadcastToAllOnlinePlayers(new SystemMessage(SystemMessageId.TERRITORY_WAR_HAS_BEGUN));
        }
        if(active&&(!running||++minute>=60))
        {
            minute=0;
            foreach(var p in World.getPlayers())
            {
                int side=SideOf(p);
                if(side==0||p.getLevel()<PLAYERMINLEVEL)continue;
                if(p.P.War.Side!=side){p.P.War=new();quests.Value.Enter(p.Q,side);Uniform(p,side);}
                Data[$"side/{p.ObjectId}"]=side;
                if(running)Data[$"minutes/{p.ObjectId}"]=Data.GetValueOrDefault($"minutes/{p.ObjectId}")+1;
            }
            GameWorld.Current.SaveRequested=true;
        }
        if(!active&&running)
        {
            World.broadcastToAllOnlinePlayers(new SystemMessage(SystemMessageId.TERRITORY_WAR_HAS_ENDED));
            foreach(var p in World.getPlayers())if(p.P.War.Side!=0)quests.Value.Leave(p.Q);
            disguised.Clear();
            foreach(string key in Data.Keys.Where(k=>k.StartsWith("clan/")||k.StartsWith("merc/")).ToArray())Data.Remove(key);
            Clans.TerritoryWar.EndsAt=0;Clans.ScheduleBattle(GameWorld.Current.Globals,DateTimeOffset.FromUnixTimeMilliseconds(now).LocalDateTime);
            GameWorld.Current.SaveRequested=true;
        }
        running=active;
    }
    /// <returns>The territory the player fought for and the badges earned.</returns>
    public int[] calcReward(Player p)
    {
        int side=Data.GetValueOrDefault($"side/{p.ObjectId}");
        if(side==0)return [0,0];
        int minutes=Data.GetValueOrDefault($"minutes/{p.ObjectId}");
        if(minutes<10)return [side,0];
        var war=p.P.War;var territory=getTerritory(side-80)!;
        int badges=minutes>70?7:(int)(minutes*.1);
        badges+=war.QuestPoints*7;
        badges+=war.Points<50?(int)(war.Points*.1):war.Points<120?5+(war.Points-50)/14:10;
        badges+=war.Wards>0?5:0;
        badges+=Math.Min(territory.getQuestDone()[0],10)+territory.getQuestDone()[1]+territory.getOwnedWardIds().Count;
        return [side,badges];
    }
    public void resetReward(Player p){Data[$"minutes/{p.ObjectId}"]=0;GameWorld.Current.SaveRequested=true;}
    /// <summary>The two windows of the territory map: who rules what, and where the wards are during the war.</summary>
    internal IEnumerable<byte[]> Overview()
    {
        int start=(int)(getTWStartTimeInMillis()/1000);
        yield return WorldPackets.Extended(ServerPackets.EX_REPLY_DOMINION_INFO,[all.Count,..all.SelectMany(t=>new object[]
        {
            t.getTerritoryId(),CastleManager.getInstance().getCastleById(t.getCastleId())!.getName().ToLowerInvariant()+"_dominion",t.getOwnerClan()?.getName()??"",
            t.getOwnedWardIds().Count,t.getOwnedWardIds().ToArray(),start
        })]);
        var wards=isTWInProgress()?Enumerable.Range(36572,9).ToArray():[];
        yield return WorldPackets.Extended(ServerPackets.EX_SHOW_OWNTHING_POS,[wards.Length,..wards.SelectMany(w=>
        {
            var at=Clans.Battle.Carrier(w)?.Position??HighFiveQuests.WardBattle.Positions[(Clans.Battle.Owner(w),w)];
            return new object[]{w-36572+81,at.X,at.Y,at.Z};
        })]);
    }
    /// <summary>The client's request to fight for a territory, alone or with the clan.</summary>
    internal void Join(Player p,int territoryId,bool forClan,bool joining)
    {
        int castle=territoryId-80;
        if(getTerritory(castle) is not {} territory)return;
        if(isRegistrationOver()){p.sendPacket(SystemMessageId.IT_IS_NOT_A_TERRITORY_WAR_REGISTRATION_PERIOD_SO_A_REQUEST_CANNOT_BE_MADE_AT_THIS_TIME);return;}
        var clan=p.getClan();
        if(clan!=null&&territory.getOwnerClan()==clan){p.sendPacket(SystemMessageId.THE_CLAN_WHO_OWNS_THE_TERRITORY_CANNOT_PARTICIPATE_IN_THE_TERRITORY_WAR_AS_MERCENARIES);return;}
        if(forClan)
        {
            if(!p.hasAccess(ClanAccess.CASTLE_SIEGE)){p.sendPacket(SystemMessageId.YOU_ARE_NOT_AUTHORIZED_TO_DO_THAT);return;}
            if(clan==null)return;
            if(joining&&checkIsRegistered(-1,clan)){p.sendPacket(SystemMessageId.YOU_VE_ALREADY_REQUESTED_A_TERRITORY_WAR_IN_ANOTHER_TERRITORY_ELSEWHERE);return;}
            if(joining)registerClan(castle,clan);else removeClan(castle,clan);
        }
        else
        {
            if(p.getLevel()<40||p.getPlayerClass().level()<2)return;
            if(joining&&(checkIsRegistered(-1,p.ObjectId)||checkIsRegistered(-1,clan))){p.sendPacket(SystemMessageId.YOU_VE_ALREADY_REQUESTED_A_TERRITORY_WAR_IN_ANOTHER_TERRITORY_ELSEWHERE);return;}
            if(joining)registerMerc(castle,p);else removeMerc(castle,p);
        }
        p.sendPacket(new ExShowDominionRegistry(castle,p));
    }
}
