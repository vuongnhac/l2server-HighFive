using System.Xml.Linq;
using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>When each castle is fought over, as the shipped schedule says.</summary>
internal static class SiegeCalendar
{
    const int CYCLE=14;
    static readonly Lazy<Dictionary<int,(DayOfWeek Day,int Hour,int Most)>> rows=new(()=>XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","SiegeSchedule.xml")).Elements("schedule")
        .Where(e=>(bool?)e.Attribute("siegeEnabled")==true)
        .ToDictionary(e=>(int)e.Attribute("castleId")!,e=>(Enum.Parse<DayOfWeek>((string?)e.Attribute("day")??"SUNDAY",true),(int?)e.Attribute("hour")??16,(int?)e.Attribute("maxConcurrent")??5)));
    internal static bool Holds(int castle)=>rows.Value.ContainsKey(castle);
    internal static int Most(int castle)=>rows.Value[castle].Most;
    /// <summary>The next date after a moment. Castles are only fought over while the seals are valid.</summary>
    internal static long Next(int castle,long millis)
    {
        var (day,hour,_)=rows.Value[castle];var now=DateTimeOffset.FromUnixTimeMilliseconds(millis).LocalDateTime;
        var at=now.Date.AddDays((int)day-(int)now.DayOfWeek).AddHours(hour);
        while(at<=now)at=at.AddDays(CYCLE);
        if(!HighFiveQuests.SevenSigns.ValidAt(at))at=at.AddDays(7);
        return new DateTimeOffset(at).ToUnixTimeSeconds();
    }
}
/// <summary>The course of a castle siege: registration, towers, headquarters, engraving, a new lord and the end.</summary>
internal sealed partial class Siege
{
    const int LENGTH=120*60000,DAY=86400000,MOST_FLAGS=1,CAMP_GAP=400;
    const int TAKEN=1500,DEFENDED=750,LOST=3000,HEADQUARTERS=35062,WRECK=13003,FLAME_WRECK=13005;
    /// <summary>The headquarters of an attacking clan, one of the few things siege weapons may fire at.</summary>
    internal static bool IsCamp(Creature c)=>c.getId()==HEADQUARTERS;
    const int ENGRAVE=246,CAMP=247,STRONG_CAMP=326;
    static readonly int[] hours=[16,20];
    static readonly int[] marks=[3600,600,300,10];
    bool planned,battle;
    int first,next;
    bool shifted;
    /// <summary>Whether the castle has changed hands since this siege began.</summary>
    internal bool isFirstMidVictory()=>battle&&(shifted|=castle.getOwnerId()!=first);
    readonly List<Npc> towers=[],flames=[],wrecks=[];
    readonly Dictionary<Npc,List<SpawnPoint>> garrisons=[];
    readonly Dictionary<int,List<Npc>> camps=[];
    readonly Dictionary<int,int> engraved=[];
    readonly Dictionary<Player,long> fighters=[];
    static long Millis=>GameWorld.Millis;
    static void Everyone(SystemMessage sm){foreach(var p in GameWorld.Current.Everyone)p.sendPacket(sm);}
    static Clan? Of(int id)=>GameWorld.Current.Clans.Get(id);
    IEnumerable<Player> Members(IEnumerable<int> clans){var set=clans.ToHashSet();return GameWorld.Current.Everyone.Where(p=>p.getClan() is {} c&&set.Contains(c.Id)).ToArray();}
    IEnumerable<int> DefendingClans=>castle.getOwnerId()>0?Inner.Defenders.Append(castle.getOwnerId()):Inner.Defenders;
    /// <summary>Members of both sides, wherever they are.</summary>
    void Tell(SystemMessage sm,bool both)
    {
        foreach(var p in Members(both?DefendingClans.Concat(Inner.Attackers):DefendingClans))p.sendPacket(sm);
    }
    internal bool RegistrationOver=>castle.Data.RegistrationOver;

    // The calendar
    /// <summary>Puts this castle on the calendar. A date that passed while the server was down is replaced by the next one.</summary>
    internal void Plan()
    {
        if(!SiegeCalendar.Holds(castle.getResidenceId()))return;
        planned=true;var d=castle.Data;Inner.Hours=()=>Millis<d.ChooseUntil&&!isInProgress()?Choices():[];
        Inner.NextUnix=d.SiegeAt;Inner.Attackers.UnionWith(d.Attackers);Inner.Defenders.UnionWith(d.Defenders);Inner.Volunteers.UnionWith(d.Volunteers);
        if(d.SiegeAt*1000L<=Millis)Schedule(false);
    }
    void Schedule(bool announce)
    {
        var id=castle.getResidenceId();
        Inner.NextUnix=(int)SiegeCalendar.Next(id,Millis);
        castle.Data.RegistrationOver=CastleManager.getInstance().getCastles().Count(c=>c!=castle&&c.Inner.getSiege().NextUnix==Inner.NextUnix)>=SiegeCalendar.Most(id);
        castle.Data.ChooseUntil=announce?Millis+DAY:0;
        if(announce)Everyone(new SystemMessage(M.S1_HAS_ANNOUNCED_THE_NEXT_CASTLE_SIEGE_TIME).addCastleId(id));
        Keep();
    }
    /// <summary>The hours of the appointed day the lord may choose from, in Unix seconds.</summary>
    int[] Choices()
    {
        var day=DateTimeOffset.FromUnixTimeSeconds(Inner.NextUnix).LocalDateTime.Date;
        return hours.Select(h=>(int)new DateTimeOffset(day.AddHours(h)).ToUnixTimeSeconds()).ToArray();
    }
    /// <summary>For a day after a siege the lord may settle the hour of the next one, once.</summary>
    internal bool Choose(Player p,int time)
    {
        if(castle.getOwnerId()==0||p.getClanId()!=castle.getOwnerId()||!p.isClanLeader()||Inner.Hours?.Invoke() is not {} open||!open.Contains(time))return false;
        Inner.NextUnix=time;castle.Data.ChooseUntil=0;Keep();
        Everyone(new SystemMessage(M.S1_HAS_ANNOUNCED_THE_NEXT_CASTLE_SIEGE_TIME).addCastleId(castle.getResidenceId()));
        castle.Inner.showSiegeInfo(p.Q);return true;
    }
    /// <summary>Saves the date and who has registered.</summary>
    internal void Keep()
    {
        var d=castle.Data;d.SiegeAt=Inner.NextUnix;d.Attackers=[..Inner.Attackers];d.Defenders=[..Inner.Defenders];d.Volunteers=[..Inner.Volunteers];
        GameWorld.Current.SaveRequested=true;
    }
    void WatchCalendar()
    {
        if(!planned||isInProgress()||running)return;
        long left=Inner.NextUnix*1000L-Millis;
        if(left<=0)Open();
        else if(left<=DAY&&!castle.Data.RegistrationOver)
        {
            castle.Data.RegistrationOver=true;Inner.Volunteers.Clear();Keep();
            Everyone(new SystemMessage(M.THE_REGISTRATION_TERM_FOR_S1_HAS_ENDED).addCastleId(castle.getResidenceId()));
        }
    }
    /// <summary>The hour has come: the siege starts, or is called off when nobody attacks.</summary>
    internal void Open()
    {
        if(isInProgress())return;
        if(Inner.Attackers.Count==0)
        {
            if(castle.getOwner() is {} lord)lord.BloodAlliances++;
            Everyone(new SystemMessage(castle.getOwner()==null?M.THE_SIEGE_OF_S1_HAS_BEEN_CANCELED_DUE_TO_LACK_OF_INTEREST:M.S1_S_SIEGE_WAS_CANCELED_BECAUSE_THERE_WERE_NO_CLANS_THAT_PARTICIPATED).addCastleId(castle.getResidenceId()));
            Clear();return;
        }
        battle=true;shifted=false;next=0;first=castle.getOwnerId();engraved.Clear();fighters.Clear();Inner.EndsAt=GameWorld.Now+LENGTH;
        Watch();
    }
    void Clear()
    {
        Inner.Attackers.Clear();Inner.Defenders.Clear();Inner.Volunteers.Clear();
        if(castle.getOwnerId() is >0 and var lord)
            foreach(var c in CastleManager.getInstance().getCastles())if(c!=castle&&!c.getSiege().isInProgress()){c.Inner.getSiege().Drop(lord);c.getSiege().Keep();}
        if(planned)Schedule(true);else Keep();
    }

    // The battle
    void Begin()
    {
        foreach(var p in castle.Zone.getPlayersInside())if(p.getClan()==null||p.getClanId()!=castle.getOwnerId())p.teleToLocation(TeleportWhereType.TOWN);
        foreach(var c in DefendingClans.Concat(Inner.Attackers).Select(ClanTable.getInstance().getClan))if(c!=null)c.SiegeKills=c.SiegeDeaths=0;
        RaiseTowers();RestoreDoors(false);
        foreach(var guard in guards)
            if(towers.MinBy(t=>t.calculateDistance3D(new Location(guard.getX(),guard.getY(),guard.getZ()))) is {} near)
            {
                if(!garrisons.TryGetValue(near,out var list))garrisons[near]=list=[];
                list.Add(guard);
            }
        Everyone(new SystemMessage(M.THE_S1_SIEGE_HAS_STARTED).addCastleId(castle.getResidenceId()));Marks();
    }
    /// <summary>Shows everyone who now fights whom.</summary>
    void Marks(){foreach(var p in Members(DefendingClans.Concat(Inner.Attackers))){p.Changed();GameWorld.Current.Reshow(p);}}
    void March()
    {
        int left=(int)((Inner.EndsAt-GameWorld.Now)/1000);
        if(next==0){Tell(new SystemMessage(M.S1_HOUR_S_UNTIL_CASTLE_SIEGE_CONCLUSION).addInt(2),true);next=1;}
        if(next<=marks.Length&&left<=marks[next-1])
        {
            int at=marks[next-1];next++;
            Tell(at>=60?new SystemMessage(M.S1_MINUTE_S_UNTIL_CASTLE_SIEGE_CONCLUSION).addInt(at/60):new SystemMessage(M.THIS_CASTLE_SIEGE_WILL_END_IN_S1_SECOND_S).addInt(at),true);
        }
        var inside=castle.Zone.getPlayersInside().Where(p=>checkIsAttacker(p.getClan())||checkIsDefender(p.getClan())).ToHashSet();
        foreach(var p in fighters.Keys.Where(p=>!inside.Contains(p)).ToArray())fighters.Remove(p);
        foreach(var p in inside)
        {
            if(!fighters.TryGetValue(p,out long since)){fighters[p]=GameWorld.Now;continue;}
            if(GameWorld.Now-since<PlayerConfig.CASTLE_ZONE_FAME_TASK_FREQUENCY*1000L)continue;
            fighters[p]=GameWorld.Now;p.setFame(p.getFame()+PlayerConfig.CASTLE_ZONE_FAME_AQUIRE_POINTS);p.sendPacket(new SystemMessage(M.YOU_HAVE_ACQUIRED_S1_REPUTATION).addInt(PlayerConfig.CASTLE_ZONE_FAME_AQUIRE_POINTS));
        }
    }
    Npc? Raise(int id,int x,int y,int z,int heading=0)
    {
        var s=new SpawnPoint(id);s.setXYZ(x,y,z);s.setHeading(heading);s.setAmount(1);s.stopRespawn();return s.doSpawn(false);
    }
    void RaiseTowers()
    {
        foreach(var r in ResidenceData.Towers[castle.getResidenceId()])
        {
            if(Raise(ResidenceData.I(r[5]),ResidenceData.I(r[2]),ResidenceData.I(r[3]),ResidenceData.I(r[4])) is not {} tower)continue;
            bool flame=r[1]=="Flame";(flame?flames:towers).Add(tower);
            tower.Prey=p=>isInProgress()&&checkIsAttacker(p.getClan());
            var zones=r.Skip(6).Select(ResidenceData.I).ToArray();
            tower.Fallen=()=>
            {
                if(!isInProgress())return;
                if(Raise(flame?FLAME_WRECK:WRECK,tower.X,tower.Y,tower.Z,tower.Heading) is {} wreck)wrecks.Add(wreck);
                if(flame){foreach(int z in zones)if(ZoneManager.getInstance().getZoneById(z) is {} zone){zone.setEnabled(false);traps.Remove(zone);}return;}
                towers.Remove(tower);Inner.Towers=towers.Count;
                if(garrisons.Remove(tower,out var left))foreach(var guard in left)guard.stopRespawn();
            };
        }
        Inner.Towers=towers.Count;
    }
    void RazeTowers()
    {
        foreach(var n in towers.Concat(flames).Concat(wrecks).ToArray()){n.Fallen=null;n.deleteMe();}
        towers.Clear();flames.Clear();wrecks.Clear();garrisons.Clear();
    }
    internal void RestoreDoors(bool weak)
    {
        foreach(var d in DoorData.getInstance().Inside(castle.Zone))
        {
            if(d.isDead())d.doRevive();
            d.setCurrentHp(weak?d.getMaxHp()/2:d.getMaxHp());
            if(d.isOpen())d.closeMe();
        }
    }
    void Finish()
    {
        battle=false;int id=castle.getResidenceId();var owner=castle.getOwner();
        Everyone(new SystemMessage(M.THE_S1_SIEGE_HAS_FINISHED).addCastleId(id));
        if(owner!=null)
        {
            Everyone(new SystemMessage(M.CLAN_S1_IS_VICTORIOUS_OVER_S2_S_CASTLE_SIEGE).addString(owner.Name).addString(castle.getName()));
            foreach(var p in GameWorld.Current.Everyone)if(p.getClanId()==owner.Id)Heroes.Note(p,3,id);
            if(owner.Id==first)owner.BloodAlliances++;else castle.setTicketBuyCount(0);
        }
        else Everyone(new SystemMessage(M.THE_SIEGE_OF_S1_HAS_ENDED_IN_A_DRAW).addCastleId(id));
        Honour(owner);
        foreach(int c in camps.Keys.ToArray())Strike(c);
        foreach(var p in castle.Zone.getPlayersInside())if(p.getClanId()==0||p.getClanId()!=castle.getOwnerId())p.teleToLocation(TeleportWhereType.TOWN);
        var both=Members(DefendingClans.Concat(Inner.Attackers));
        RazeTowers();RestoreDoors(false);fighters.Clear();Inner.Towers=1;
        foreach(var d in DoorData.getInstance().Inside(castle.Zone))if(d.OpensByDefault&&!d.isOpen())d.openMe();
        Clear();
        foreach(var p in both){p.Changed();GameWorld.Current.Reshow(p);}
    }
    void Honour(Clan? owner)
    {
        void Gain(Clan c,int points){c.addReputationScore(points);foreach(var p in Members([c.Id]))p.sendPacket(new SystemMessage(M.SINCE_YOUR_CLAN_EMERGED_VICTORIOUS_FROM_THE_SIEGE_S1_POINTS_HAVE_BEEN_ADDED_TO_YOUR_CLAN_S_REPUTATION_SCORE).addInt(points));c.broadcastClanStatus();}
        if(Of(first) is not {} former){if(owner!=null)Gain(owner,TAKEN);return;}
        if(former==owner){Gain(former,DEFENDED);return;}
        int most=Math.Max(0,former.Reputation);former.addReputationScore(-LOST);
        if(owner!=null)Gain(owner,Math.Min(TAKEN,most));
        foreach(var p in Members([former.Id]))p.sendPacket(new SystemMessage(M.SINCE_YOUR_CLAN_WAS_DEFEATED_IN_A_SIEGE_S1_POINTS_HAVE_BEEN_DEDUCTED_FROM_YOUR_CLAN_S_REPUTATION_SCORE_AND_GIVEN_TO_THE_OPPOSING_CLAN).addInt(LOST));
        former.broadcastClanStatus();
    }

    // Engraving
    IEnumerable<Npc> Artefacts=>GameWorld.Current.Objects.Values.OfType<Npc>().Where(n=>n.Present&&n.T.Kind=="Artefact"&&CastleManager.getInstance().getCastle(n)==castle);
    internal void Engrave(Clan clan,Creature on)
    {
        var all=Artefacts.ToArray();
        if(!isInProgress()||!checkIsAttacker(clan)||!all.Contains(on))return;
        engraved[on.ObjectId]=clan.Id;
        var news=new SystemMessage(M.CLAN_S1_HAS_SUCCESSFULLY_ENGRAVED_THE_HOLY_ARTIFACT).addString(clan.Name);
        // Rune and Schuttgart have two artefacts. One clan has to hold both.
        if(all.Any(a=>engraved.GetValueOrDefault(a.ObjectId)!=clan.Id)){Tell(news,true);return;}
        engraved.Clear();Crown(clan);Everyone(news);
    }
    /// <summary>A new lord. Those who defended until now become attackers, or the siege ends when nobody is left to fight.</summary>
    internal void Crown(Clan clan)
    {
        var before=DefendingClans.ToHashSet();
        if(castle.getOwner() is {} old){old.Castle=0;old.broadcastClanStatus();}
        if(clan.Fort>0){clan.Fort=0;clan.ContractedCastle=0;}
        clan.Castle=castle.getResidenceId();clan.broadcastClanStatus();CastleManager.getInstance().Watch();
        Inner.Attackers.Remove(clan.Id);
        if(before.Count==0&&(Inner.Attackers.Count==0||clan.AllyId!=0&&Inner.Attackers.All(c=>Of(c)?.AllyId==clan.AllyId))){Inner.EndsAt=0;Watch();return;}
        Inner.Attackers.UnionWith(before);Inner.Defenders.Clear();
        foreach(int ally in Inner.Attackers.Where(c=>clan.AllyId!=0&&Of(c)?.AllyId==clan.AllyId).ToArray()){Inner.Attackers.Remove(ally);Inner.Defenders.Add(ally);}
        foreach(int c in DefendingClans)Strike(c);
        foreach(var p in castle.Zone.getPlayersInside())
            if(checkIsAttacker(p.getClan()))p.teleToLocation(TeleportWhereType.SIEGEFLAG);
            else if(!checkIsDefender(p.getClan()))p.teleToLocation(TeleportWhereType.TOWN);
            else if(p.getClan()!=clan)p.teleToLocation(TeleportWhereType.CASTLE);
        RestoreDoors(true);RazeTowers();RaiseTowers();Marks();Keep();
    }

    // Headquarters
    internal Location? CampOf(Clan? clan)=>clan!=null&&camps.GetValueOrDefault(clan.Id)?.FirstOrDefault(n=>!n.isDead()) is {} n?new(n.X,n.Y,n.Z):null;
    void Strike(int clan){if(camps.Remove(clan,out var all))foreach(var n in all){n.Fallen=null;n.deleteMe();}}
    internal void Pitch(Player p,bool strong)
    {
        if(p.getClan() is not {} clan||!p.isClanLeader()||!isInProgress()||!checkIsAttacker(clan)||Raise(HEADQUARTERS,p.X,p.Y,p.Z+50,p.Heading) is not {} flag)return;
        flag.setTitle(clan.Name);flag.Prey=_=>true;flag.Toughness=strong?2:1;
        if(!camps.TryGetValue(clan.Id,out var mine))camps[clan.Id]=mine=[];
        mine.Add(flag);flag.Fallen=()=>{mine.Remove(flag);if(mine.Count==0)camps.Remove(clan.Id);};
        long quiet=0;
        flag.Wounded=()=>{if(GameWorld.Now<quiet)return;quiet=GameWorld.Now+20000;foreach(var m in Members([clan.Id]))m.sendPacket(M.YOUR_BASE_IS_BEING_ATTACKED);};
    }
    /// <summary>Whether a leader may start one of the siege skills here. Says why not.</summary>
    internal static bool Allows(Player p,Skill skill,Creature target)
    {
        int id=skill.getId();if(id is not (ENGRAVE or CAMP or STRONG_CAMP))return true;
        bool No(M why){p.sendPacket(why);return false;}
        bool Unsuitable(){p.sendPacket(new SystemMessage(M.S1_CANNOT_BE_USED_DUE_TO_UNSUITABLE_TERMS).addSkillName(skill));return false;}
        var clan=p.getClan();var hold=CastleManager.getInstance().getCastle(p);
        if(clan==null||!p.isClanLeader()||p.isAlikeDead()||hold==null||!hold.getSiege().isInProgress()||!hold.getSiege().checkIsAttacker(clan))return Unsuitable();
        var s=hold.getSiege();
        if(id==ENGRAVE)
        {
            if(clan.AllyId!=0&&s.DefendingClans.Any(c=>Of(c)?.AllyId==clan.AllyId))return Unsuitable();
            if(!s.Artefacts.Contains(target))return No(M.INVALID_TARGET);
            if(!LocationUtil.checkIfInRange(skill.getCastRange(),p,target,true)||Math.Abs(p.Z-target.Z)>45)return No(M.THE_DISTANCE_IS_TOO_FAR_AND_SO_THE_CASTING_HAS_BEEN_STOPPED);
            s.Tell(new SystemMessage(M.THE_OPPOSING_CLAN_HAS_STARTED_TO_ENGRAVE_THE_HOLY_ARTIFACT),false);return true;
        }
        if(s.camps.GetValueOrDefault(clan.Id)?.Count>=MOST_FLAGS)return Unsuitable();
        if(!p.isInsideZone(ZoneId.HQ))return No(M.YOU_CANNOT_SET_UP_A_BASE_HERE);
        return !World.getVisibleObjectsInRange<Npc>(p,CAMP_GAP).Any(n=>n.getId()==HEADQUARTERS)||No(M.YOU_MAY_NOT_BUILD_YOUR_HEADQUARTERS_IN_CLOSE_PROXIMITY_TO_ANOTHER_HEADQUARTERS);
    }
    internal static Siege? At(Creature c)=>CastleManager.getInstance().getCastle(c)?.getSiege() is {} s&&s.isInProgress()?s:null;
    /// <summary>Why the fallen may not be raised on this battlefield, or null.</summary>
    internal static M? NoReturn(Player p)
    {
        if(At(p) is not {} s||!p.isInsideZone(ZoneId.SIEGE))return null;
        if(s.checkIsDefender(p.getClan()))return s.getControlTowerCount()==0?M.THE_GUARDIAN_TOWER_HAS_BEEN_DESTROYED_AND_RESURRECTION_IS_NOT_POSSIBLE:null;
        if(s.checkIsAttacker(p.getClan()))return s.CampOf(p.getClan())==null?M.IF_A_BASE_CAMP_DOES_NOT_EXIST_RESURRECTION_IS_NOT_POSSIBLE:null;
        return M.IT_IS_NOT_POSSIBLE_TO_RESURRECT_IN_BATTLEFIELDS_WHERE_A_SIEGE_WAR_IS_TAKING_PLACE;
    }
    /// <summary>Where the death window offers to return to: clan hall, castle, headquarters, spoil, on the spot, fortress.</summary>
    internal static int[] Choices(Player p)
    {
        if(p.getClan() is not {} c)return new int[6];
        var s=At(p);bool hold=s?.checkIsDefender(c)==true;
        return [c.Hideout>0?1:0,c.Castle>0||hold?1:0,s!=null&&!hold&&s.CampOf(c)!=null?1:0,0,0,c.Fort>0?1:0];
    }
    /// <summary>Skills that come with an office: the siege skills of a leader and what a castle or fortress gives its clan.</summary>
    internal static SkillHolder[] Offices(HighFiveQuests.Player q)
    {
        if(q.Guild is not {} c)return [];
        var list=new List<SkillHolder>(PledgeSkills.Of(q));
        if(c.Castle>0)list.AddRange(residence.Value[c.Castle]);
        if(c.Fort>0)list.AddRange(residence.Value[c.Fort]);
        if(q.isClanLeader()&&c.Level>=5)
        {
            list.Add(new(ENGRAVE));list.Add(new(CAMP));
            if(q.P.Noble)list.Add(new(STRONG_CAMP));
            if(c.Castle>0){list.Add(new(844));list.Add(new(845));}
        }
        return [..list];
    }
    static readonly Lazy<ILookup<int,SkillHolder>> residence=new(()=>XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","skillTrees","pledgeSkillTree.xml")).Descendants("skill")
        .Where(s=>(bool?)s.Attribute("residenceSkill")==true).SelectMany(s=>s.Elements("residenceId").Select(r=>((int)r,new SkillHolder((int)s.Attribute("skillId")!,(int)s.Attribute("skillLevel")!)))).ToLookup(x=>x.Item1,x=>x.Item2));
}
