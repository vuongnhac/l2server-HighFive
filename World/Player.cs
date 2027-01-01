using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>What the shared world needs from the connected session that owns a character.</summary>
internal interface IWorldSession
{
    /// <summary>Hands over the shared character before anything can happen to it.</summary>
    void Attach(Player p);
    /// <summary>Tells the character's quests what happens to its pet or servitor: "spawn", "grown", "hurt", "killed" or "gone".</summary>
    void Companion(Summon s,string what,Creature? by);
    /// <summary>The field monster only this character sees and has picked as its target.</summary>
    Creature? Prey();
    /// <summary>Field monsters of this character near a point.</summary>
    IEnumerable<Creature> Field(WorldObject around,int range);
    /// <summary>The character has finished casting a skill.</summary>
    void Used(Skill skill,Creature on);
    int Hp {get;set;}
    int Mp {get;set;}
    /// <summary>Whether the character is on its way somewhere.</summary>
    bool Moving {get;}
    int MaxHp {get;}
    /// <summary>Whether the character keeps striking its target.</summary>
    bool Fighting=>false;
    /// <summary>The points on the way the character is walking, empty when it stands.</summary>
    HighFiveQuests.Location[] Route=>[];
    /// <summary>The farthest single step the client may take.</summary>
    int Reach {get;}
    int MaxMp {get;}
    double BaseStat(string stat);
    bool Revive();
    void Teleport(HighFiveQuests.Location to);
    /// <summary>Shows the field monsters of this character again, once the client has loaded a new place.</summary>
    void Reappear();
    /// <summary>Moves the character without a loading screen, as a knock-back or a flight in panic does.</summary>
    void Shift(HighFiveQuests.Location to);
    /// <summary>Ends an attack in progress.</summary>
    void Halt();
    /// <summary>Opens a dialog and allows the links in it.</summary>
    void Dialog(NpcHtmlMessage page);
    /// <summary>What others see of the character, or of a likeness of it that stands elsewhere.</summary>
    byte[]? Portrait(Npc? image=null);
    /// <summary>The saved character behind the session.</summary>
    Hero Self {get;}
    /// <summary>A packet about this character as it leaves for the others.</summary>
    byte[] Abroad(byte[] packet)=>packet;
    void Defeated(Creature? by);
    /// <summary>A stat, item, quest or class change that the client must be told about.</summary>
    void Changed();
    /// <summary>Runs the character's own quest scripts for a unit that lives in the shared world.</summary>
    void QuestKill(Npc npc,bool summon);
    void QuestAttack(Npc npc,int damage,bool summon,Skill? skill);
    void QuestSkill(Npc npc,Skill skill,bool aimed);
}
internal sealed class SubClassHolder(SubClassProgress data)
{
    internal readonly SubClassProgress Data=data;
    public int getId()=>Data.ClassId;
    public PlayerClass getPlayerClass()=>(PlayerClass)Data.ClassId;
    public void setPlayerClass(int id)=>Data.ClassId=id;
    public int getClassIndex()=>Data.Index;
    public int getLevel()=>Realm.Data.LevelForExp(Data.Xp);
    public long getExp()=>Data.Xp;
    public int getSp()=>Data.Sp;
}
internal sealed class Item(ItemStack stack)
{
    /// <summary>A stand-in for an item nobody carries, such as the bare starting weapon of a test character.</summary>
    internal Item(int id,long count):this(new ItemStack{Id=id,Count=count}){}
    internal ItemStack Stack=>stack;
    public int getObjectId()=>stack.Oid;
    public int getId()=>stack.Id;
    public long getCount()=>stack.Count;
    public int getEnchantLevel()=>stack.Enchant;
    public bool isEquipped()=>stack.Worn;
    public string getName()=>ItemData.NameOf(stack.Id);
    public bool isStackable()=>ItemStack.Stackable(stack.Id);
    public EtcItem getEtcItem()=>new(stack.Id);
    public EtcItem getTemplate()=>new(stack.Id);
    public string getItemType()=>new HighFiveQuests.Item(stack.Id).getItemType().ToString();
}
internal sealed partial class Player:Creature
{
    internal readonly HighFiveQuests.Player Q;
    internal IWorldSession Session;
    internal Progress P=>Q.P;
    readonly PlayerVariables variables;
    readonly PlayerInventory inventory;
    internal readonly Dictionary<WorldObject,byte> Visible=[];
    internal readonly Dictionary<Type,object> Requests=[];
    internal readonly Dictionary<string,Action<object>> Listeners=[];
    internal (int X,int Y,int Z) Checked=(int.MinValue,0,0);
    /// <summary>The part of the world whose surroundings the client was last shown.</summary>
    internal (int X,int Y) Looked=(int.MinValue,0);
    /// <summary>The client was sent elsewhere and has not yet said that it is there.</summary>
    internal bool Arriving;
    /// <summary>On the way to another place, from the order to leave until the client has loaded it. Nothing is shown to it meanwhile.</summary>
    internal bool Travels=>Arriving||Q.Destination!=null;
    internal bool Leaving;
    /// <summary>When the bonus for recommendations runs out.</summary>
    internal long EsteemEnds;
    /// <summary>What is left of the hourglass while a skill holds it, -1 while it runs.</summary>
    internal long EsteemHeld=-1;
    /// <summary>The half minute of the hunt that is running, and until when Nevit's blessing lasts.</summary>
    internal ScheduledFuture? Hunt;
    internal long BlessedUntil;
    /// <summary>The film the client is showing.</summary>
    internal int Film {get=>Q.Film;set=>Q.Film=value;}
    /// <summary>The place a skill is thrown at.</summary>
    internal Location? Spot;
    /// <summary>What the client says about itself.</summary>
    internal bool Guarded;
    internal Machine? Machine;
    internal readonly List<TamedBeast> TrainedBeasts=[];
    internal long DiedAt;
    /// <summary>The profession shared scripts were last told about.</summary>
    internal int KnownClass;
    /// <summary>Steps into a dungeon only the session knows, or back out of it.</summary>
    internal void EnterPrivate(int id){GameWorld.Current.Relocated(this);InstanceId=id;}
    public Player(HighFiveQuests.Player inner,IWorldSession session)
    {
        Q=inner;Session=session;ObjectId=inner.getObjectId();
        InstanceId=0;variables=new(inner);inventory=new(this);
        X=inner.Position.X;Y=inner.Position.Y;Z=inner.Position.Z;Running=true;
        LoadSkills();
    }
    internal void LoadSkills()
    {
        Skills.Clear();geared.Clear();
        foreach(var (id,level) in Realm.Jobs[Q.InitialJob].Skills.Concat(P.PowerStrike?[(3,1)]:[]).Concat(P.Learned.Select(l=>(l.Key,l.Value))))
            if(SkillData.getInstance().getSkill(id,level) is {} s)Skills[id]=s;
        foreach(var s in Doorway.Mounts())Skills[s.getId()]=s;
        foreach(var s in Rebirth.Gifts(this))if(getSkillLevel(s.getId())<s.getLevel())Skills[s.getId()]=s;
        WearSkills();
    }
    readonly Dictionary<int,Skill> geared=[];
    /// <summary>Brings skills that come with worn items up to date. True when anything changed.</summary>
    internal bool WearSkills()
    {
        var now=GearSheet.Skills(P).GroupBy(s=>s.Id).ToDictionary(g=>g.Key,g=>g.Max(s=>s.Level));
        if(now.Count==geared.Count&&now.All(s=>geared.GetValueOrDefault(s.Key)?.getLevel()==s.Value)){Effects.Passives=null;return false;}
        foreach(var (id,s) in geared.ToArray())
            if(!now.ContainsKey(id)||now[id]!=s.getLevel()){if(Skills.GetValueOrDefault(id)==s){Skills.Remove(id);Effects.stopSkillEffects(id);}geared.Remove(id);}
        foreach(var (id,level) in now)
            // What a character has learned counts for more than the same skill on an item.
            if(!Skills.ContainsKey(id)&&SkillData.getInstance().getSkill(id,level) is {} s)Skills[id]=geared[id]=s;
        Effects.Passives=null;return true;
    }
    /// <summary>The store or workshop this character keeps open.</summary>
    internal Stall? Stall;
    /// <summary>What the character prepared for its store. Kept while the store is closed.</summary>
    internal readonly Shelf Shelf=new();
    internal readonly Desk Desk=new();
    /// <summary>The NPC last spoken to.</summary>
    internal Npc? Folk;
    internal bool Sitting {get;private set;}
    /// <summary>The throne this character sits on, 0 for the ground.</summary>
    internal int Throne {get;private set;}
    internal bool Walking {get;private set;}
    /// <param name="bySkill">The skill that makes one sit is still being cast at that moment.</param>
    internal void SitDown(bool bySkill=false)
    {
        if(Sitting||isDead()||!bySkill&&isCastingNow())return;
        Sitting=true;Throne=0;Session.Halt();Target=null;Pose(0);
    }
    internal void SitOn(StaticObject throne)
    {
        var chair=new RawPacket(Packet((int)ServerPackets.CHAIR_SIT,ObjectId,throne.getId()));
        sendPacket(chair);SitDown();if(!Sitting)return;
        Throne=throne.getId();broadcastPacket(chair);
    }
    internal void StandUp(){if(!Sitting)return;Sitting=false;Pose(1);Effects.OnStood();}
    void Pose(int type)=>broadcastPacket(new RawPacket(Packet((int)ServerPackets.CHANGE_WAIT_TYPE,ObjectId,type,X,Y,Z)));
    internal void Pace(bool walk){if(Walking==walk)return;Walking=walk;Running=!walk;broadcastPacket(new RawPacket(Packet((int)ServerPackets.CHANGE_MOVE_TYPE,ObjectId,walk?0:1,0)));Changed();}
    public int getMaxLoad()=>Math.Max(1,(int)Stat("weightLimit"));
    /// <summary>Quest records name the session's character; scripts want the same person in the shared world.</summary>
    [return:System.Diagnostics.CodeAnalysis.NotNullIfNotNull(nameof(p))]
    public static implicit operator Player?(HighFiveQuests.Player? p)=>p==null?null:GameWorld.Current.Of(p);
    // Events
    Team team;
    bool registeredOnEvent,onEvent,canRevive=true;
    int blockCheckerArena=-1;
    public Team getTeam()=>team;
    public void setTeam(Team v){if(team==v)return;team=v;Changed();}
    /// <summary>1 in a closed room of the Underground Coliseum, 2 once its doors are open, 0 elsewhere.</summary>
    internal int PitState,PitKills,PitDeaths;
    internal Location? PitReturn;
    /// <summary>The event this character signed up for or fights in.</summary>
    internal Skirmish? Skirmish;
    /// <summary>While set, nothing in the bag can be used, taken off or given away (PlayerInventory.blockAllItems).</summary>
    internal bool Locked;
    bool soloEvent;
    public bool isOnSoloEvent()=>soloEvent;
    public void setOnSoloEvent(bool v)=>soloEvent=v;
    public void setRegisteredOnEvent(bool v)=>registeredOnEvent=v;
    public void setOnEvent(bool v)=>onEvent=v;
    public bool isRegisteredOnEvent()=>registeredOnEvent||onEvent;
    public bool isOnEvent()=>onEvent||Q.isOnEvent();
    public void setCanRevive(bool v)=>canRevive=v;
    public bool canStandUp()=>canRevive;
    public int getBlockCheckerArena()=>blockCheckerArena;
    public void setBlockCheckerArena(int v)=>blockCheckerArena=v;
    /// <summary>The underground coliseum does not exist on this server, so nobody is ever inside it.</summary>
    public int getUCState()=>0;
    public Player getAppearance()=>this;
    internal MultisellData.Shown? Shop;
    internal (Npc? Npc,int List)? Counter;
    public void addListener(AbstractEventListener l)=>GameWorld.Current.Creatures.Add(l,this);
    public void removeListener(AbstractEventListener l)=>GameWorld.Current.Creatures.removeListener(l);
    public void removeListenerIf(EventType type,Func<AbstractEventListener,bool> test)=>GameWorld.Current.Creatures.removeListenerIf(type,test,this);
    /// <summary>Asks for the character to be written with the next save.</summary>
    public void store(bool items=true)=>GameWorld.Current.SaveRequested=true;

    // Sieges: 1 attacks, 2 defends. The side is the residence or the territory fought for.
    (int State,int Side) SiegeRole()
    {
        if(getClan() is {} clan)
        {
            foreach(var c in CastleManager.getInstance().getCastles())
                if(c.getSiege().isInProgress())
                {
                    if(c.getSiege().checkIsAttacker(clan))return (1,c.getResidenceId());
                    if(c.getSiege().checkIsDefender(clan))return (2,c.getResidenceId());
                }
            foreach(var f in FortManager.getInstance().getForts())
                if(f.getSiege().isInProgress())
                {
                    if(f.getSiege().checkIsAttacker(clan))return (1,f.getResidenceId());
                    if(f.getSiege().checkIsDefender(clan))return (2,f.getResidenceId());
                }
        }
        if(HallWar.FoughtBy(this) is >0 and var hall)return (1,hall);
        var war=TerritoryWarManager.getInstance();
        return war.isTWInProgress()&&war.SideOf(this) is >0 and var side?(1,side):(0,0);
    }
    public int getSiegeState()=>SiegeRole().State;
    public bool isRegisteredOnThisSiegeField(int residence)=>SiegeRole().Side is var side&&(side==residence||side is >=81 and <=89);
    public bool isInSiege()=>getSiegeState()!=0&&isInsideZone(ZoneId.SIEGE);
    static readonly int[] seats=[0x10,0x8,0x7,0x6,0x5,0x4,0x3,0x2,0x1];
    /// <summary>The icons another player sees over this one.</summary>
    public int getRelation(Player target)
    {
        int result=0;var clan=getClan();var party=Q.Group;
        if(clan!=null)
        {
            result|=RelationChanged.RELATION_CLAN_MEMBER;
            if(clan==target.getClan())result|=RelationChanged.RELATION_CLAN_MATE;
            if(clan.AllianceName!=null)result|=RelationChanged.RELATION_ALLY_MEMBER;
        }
        if(isClanLeader())result|=RelationChanged.RELATION_LEADER;
        if(clan!=null&&target.getClan() is {} foe&&!P.AcademyMember&&!target.P.AcademyMember&&foe.Wars.Contains(clan.Id))
            result|=clan.Wars.Contains(foe.Id)?RelationChanged.RELATION_1SIDED_WAR|RelationChanged.RELATION_MUTUAL_WAR:RelationChanged.RELATION_1SIDED_WAR;
        if(party!=null&&party==target.Q.Group)result|=RelationChanged.RELATION_HAS_PARTY|seats.ElementAtOrDefault(party.Members.IndexOf(Q));
        if(getSiegeState() is >0 and var state)
        {
            if(TerritoryWarManager.getInstance().isTWInProgress())result|=RelationChanged.RELATION_TERRITORY_WAR;
            else
            {
                result|=RelationChanged.RELATION_INSIEGE;
                result|=state!=target.getSiegeState()||target.isCursedWeaponEquipped()?RelationChanged.RELATION_ENEMY:RelationChanged.RELATION_ALLY;
                if(state==1)result|=RelationChanged.RELATION_ATTACKER;
            }
        }
        if(blockCheckerArena!=-1)
        {
            result|=RelationChanged.RELATION_INSIEGE|RelationChanged.RELATION_ATTACKER;
            result|=HandysBlockCheckerManager.getInstance().getHolder(blockCheckerArena).getPlayerTeam(this)==0?RelationChanged.RELATION_ENEMY:RelationChanged.RELATION_ALLY;
        }
        return result;
    }
    public bool isAutoAttackable(Creature? by)
    {
        if(by==null||by==this||by.asPlayer()==this)return false;
        if(by.isMonster())return true;
        if(DuelId!=0&&DuelState==DuelState.FIGHTING&&by.asPlayer()?.DuelId==DuelId)return true;
        if(by.asPlayer() is {} rival&&(InOlympiad||rival.InOlympiad||Watching!=null||rival.Watching!=null))return Watching==null&&rival.Watching==null&&OlympiadOn&&OlympiadManager.Rivals(this,rival)&&OlympiadSide!=rival.OlympiadSide;
        if(by.asPlayer() is not {} other)return by is Npc{T.Kind:"Guard"} guard&&(getKarma()>0||Factions.Hunts(guard,this));
        if(other.Q.Group!=null&&other.Q.Group==Q.Group)return false;
        if(isOnEvent())return soloEvent||team!=other.team;
        if(Outlaws.Peaceful(this,by))return false;
        if(Summon.Allied(this,other)&&!TerritoryWarManager.getInstance().isTWInProgress())return false;
        if(getSiegeState() is >0 and var state&&isInSiege()&&other.isInSiege()&&(state!=other.getSiegeState()||state==1&&TerritoryWarManager.getInstance().isTWInProgress()))return true;
        if(Outlaws.Arena(this,by))return true;
        if(getClan() is {} clan&&other.getClan() is {} theirs)
        {
            if(AtWar(this,other)&&clan!=theirs)return true;
            if(clan==theirs||clan.AllyId!=0&&clan.AllyId==theirs.AllyId)return false;
        }
        if(Factions.Opposed(this,other))return true;
        return isInsideZone(ZoneId.PVP)&&other.isInsideZone(ZoneId.PVP)||getKarma()>0||Flagged;
    }
    public override string getName()=>Q.Name;
    public override int getId()=>0;
    public override int getLevel()=>Q.getLevel();
    public override double BaseStat(string stat)=>stat switch{"maxHp"=>Session.MaxHp,"maxMp"=>Session.MaxMp,_=>Session.BaseStat(stat)};
    /// <summary>The session's own limits have the effects in them already.</summary>
    public override double Stat(string stat)=>stat is "maxHp" or "maxMp"?BaseStat(stat):base.Stat(stat);
    public override bool isPlayer()=>true;
    public override bool isPlayable()=>true;
    public override double getCurrentHp()=>Session.Hp;
    public override double getCurrentMp()=>Session.Mp;
    public override void setCurrentHp(double v){Session.Hp=(int)Math.Clamp(v,0,Session.MaxHp);if(DuelId!=0)Duels.Show(this);}
    public override void setCurrentMp(double v){Session.Mp=(int)Math.Clamp(v,0,Session.MaxMp);if(DuelId!=0)Duels.Show(this);}
    public override bool isDead()=>Session.Hp<=0;
    public bool isAlikeDead()=>isDead()||Feigning;
    internal override string Gait=>Sitting?"SITTING":!Session.Moving?"STANDING":Walking?"WALKING":"RUNNING";
    public override bool isInCombat()=>Q.Fighting||GameWorld.Now<FightUntil;
    internal long FightUntil;
    /// <summary>The line in the water, null while not fishing.</summary>
    internal Angling? Angler;
    public bool isFishing()=>Angler!=null;
    public override void setInstanceId(int id)
    {
        if(InstanceId==id)return;
        var from=getWorldInstance();var at=getLocation();
        GameWorld.Current.Relocated(this);
        InstanceId=id;P.InstanceId=id;
        getWorldInstance()?.Enter(this,at);
        from?.Exit(this);
    }
    public override void setXYZ(int x,int y,int z)=>Place(x,y,z);
    internal void Place(int x,int y,int z){X=x;Y=y;Z=z;Q.Position=new(x,y,z,Heading);}
    public bool isOnline()=>Present&&!Leaving;
    public bool isFemale()=>P.Female;
    public Race getRace()=>Q.getRace();
    public int getClassId()=>Q.getClassId();
    public PlayerClass getPlayerClass()=>(PlayerClass)getClassId();
    public int getActiveClass()=>getClassId();
    public PlayerTemplate getTemplate()=>new(this);
    public string getClassName()=>ClassListData.getInstance().getClass(getClassId()).getClassName();
    public bool isMageClass()=>PlayerClasses.IsMage(getClassId());
    public override bool isInCategory(CategoryType type)=>HighFiveQuests.Player.InCategory(type.ToString(),getClassId());
    public bool isHero()=>Q.isHero();
    public bool isNoble()=>Q.isNoble();
    public void setNoble(bool v){Q.setNoble(v);Changed();}
    public void setHero(bool v){P.HeroStatus=v;Changed();}
    public int getPkKills()=>Q.getPkKills();
    public int getFame()=>Q.getFame();
    public void setFame(int v){Q.setFame(Math.Clamp(v,0,PlayerConfig.MAX_PERSONAL_FAME_POINTS));Changed();}
    public void broadcastUserInfo()=>Changed();
    public void updateUserInfo()=>Changed();
    public void broadcastInfo()=>Changed();
    internal void Changed()=>Session.Changed();
    public PlayerVariables getVariables()=>variables;
    public PlayerInventory getInventory()=>inventory;
    public PlayerWarehouse getWarehouse()=>new(this);
    bool Dwarf=>getRace()==Race.DWARF;
    public int getInventoryLimit()=>(isGM()?PlayerConfig.INVENTORY_MAXIMUM_GM:Dwarf?PlayerConfig.INVENTORY_MAXIMUM_DWARF:PlayerConfig.INVENTORY_MAXIMUM_NO_DWARF)+(int)Stat("inventoryLimit");
    public int getWareHouseLimit()=>(Dwarf?PlayerConfig.WAREHOUSE_SLOTS_DWARF:PlayerConfig.WAREHOUSE_SLOTS_NO_DWARF)+(int)Stat("whLimit");
    public int getFreightLimit()=>PlayerConfig.ALT_FREIGHT_SLOTS+(int)Stat("freightLimit");
    public int getPrivateSellStoreLimit()=>(Dwarf?PlayerConfig.MAX_PVTSTORESELL_SLOTS_DWARF:PlayerConfig.MAX_PVTSTORESELL_SLOTS_OTHER)+(int)Stat("privateSellLimit");
    public int getPrivateBuyStoreLimit()=>(Dwarf?PlayerConfig.MAX_PVTSTOREBUY_SLOTS_DWARF:PlayerConfig.MAX_PVTSTOREBUY_SLOTS_OTHER)+(int)Stat("privateBuyLimit");
    public int getRecipeLimit(bool dwarven)=>(dwarven?PlayerConfig.DWARF_RECIPE_LIMIT:PlayerConfig.COMMON_RECIPE_LIMIT)+(int)Stat(dwarven?"dwarfRecipeLimit":"commonRecipeLimit");
    /// <summary>Until when monsters leave a character alone that has just come into the world.</summary>
    long guardedUntil;
    public bool isSpawnProtected()=>guardedUntil>GameWorld.Now;
    public void setSpawnProtection(bool on)=>guardedUntil=on?GameWorld.Now+PlayerConfig.PLAYER_SPAWN_PROTECTION*1000L:0;
    /// <summary>The first thing a character does of its own accord ends that protection.</summary>
    public void onActionRequest()
    {
        arrivedUntil=0;
        if(!isSpawnProtected())return;
        setSpawnProtection(false);
        if(!isInsideZone(ZoneId.PEACE))sendPacket(SystemMessageId.YOU_ARE_NO_LONGER_PROTECTED_FROM_AGGRESSIVE_MONSTERS);
    }
    public int getWeightPenalty()=>GearSheet.Burden(P);
    public bool isInventoryUnder90(bool quest)=>isUnder(.9);
    public bool isInventoryUnder80(bool quest)=>isUnder(.8);
    bool isUnder(double share)=>P.Bag.Used()<=getInventoryLimit()*share;
    public long getAdena()=>P.Bag.GetValueOrDefault(57);
    public int getSp()=>P.Sp;
    public void setSp(int v){P.Sp=v;Changed();}
    public long getExp()=>P.Xp;
    public bool reduceAdena(ItemProcessType process,long amount,WorldObject? source,bool message)
    {
        if(amount<0||getAdena()<amount){if(message)sendPacket(SystemMessageId.YOU_DO_NOT_HAVE_ENOUGH_ADENA);return false;}
        if(amount>0){P.Grant(57,-amount);Changed();}
        return true;
    }
    public void addAdena(ItemProcessType process,long amount,WorldObject? source,bool message){if(amount>0){P.Grant(57,amount);Changed();}}
    public Item? addItem(ItemProcessType process,int id,long count,WorldObject? source,bool message)
    {
        if(count<=0)return null;
        var got=P.Bag.Add(id,count);Changed();
        if(message)
        {
            var sm=count>1?new SystemMessage(SystemMessageId.YOU_HAVE_EARNED_S2_S1_S).addItemName(id).addLong(count):new SystemMessage(SystemMessageId.YOU_HAVE_EARNED_S1).addItemName(id);
            sendPacket(sm);
        }
        if(Curses.Is(id))Curses.Taken(this,got);
        return new(got);
    }
    public bool destroyItemByItemId(ItemProcessType process,int id,long count,WorldObject? source,bool message)
    {
        if(count<=0||P.Bag.GetValueOrDefault(id)<count){if(message)sendPacket(SystemMessageId.INCORRECT_ITEM_COUNT);return false;}
        P.Grant(id,-count);Changed();return true;
    }
    public bool destroyItem(ItemProcessType process,int objectId,long count,WorldObject? source,bool message)=>inventory.getItemByObjectId(objectId) is {} item&&destroyItem(process,item,count,source,message);
    public bool destroyItem(ItemProcessType process,Item item,long count,WorldObject? source,bool message)
    {
        if(P.Bag.Take(item.Stack,count)==null){if(message)sendPacket(SystemMessageId.INCORRECT_ITEM_COUNT);return false;}
        Changed();return true;
    }
    public bool destroyItem(ItemProcessType process,Item item,WorldObject? source,bool message)=>destroyItem(process,item,item.getCount(),source,message);
    public void addExpAndSp(double xp,double sp){Learn((long)xp,(long)sp);Savour(xp,(Aim() as Npc)?.ObjectId??0);Changed();}
    public Item? getActiveWeaponInstance()=>P.Bag.Worn(Doll.RHAND) is {} held?new(held):Q.getActiveWeaponInstance() is {} w?new(w.Id,1L):null;
    public bool isInParty()=>Q.Group!=null;
    public Party? getParty()=>Q.Group is {} g?new(g):null;
    public bool isInCommandChannel()=>Q.Group?.Channel!=null;
    public Clan? getClan()=>Q.Guild;
    public override int getClanId()=>Q.getClanId();
    public bool isClanLeader()=>Q.isClanLeader();
    public bool hasAccess(ClanAccess access)=>Q.hasAccess(access);
    public ClientHandle getClient()=>new(this);
    internal long NextSubclassChange;
    public QuestState? getQuestState(string name)
    {
        if(GameWorld.Current.Scripts.GetValueOrDefault(name) is {} world)return world.getQuestState(this,false);
        return Q.getQuestState(name);
    }
    // Servitors belong to the session scene; the world only needs to see and act on them.
    Npc? servitor;HighFiveQuests.Npc? servitorSource;
    public Npc? getSummon()
    {
        if(Beast!=null)return Beast;
        if(!Q.hasSummon()){servitor=null;servitorSource=null;return null;}
        if(servitorSource!=Q.Summon){servitorSource=Q.Summon;servitor=new SceneServitor(servitorSource!,this);}
        servitor!.X=servitorSource!.getX();servitor.Y=servitorSource.getY();servitor.Z=servitorSource.getZ();servitor.InstanceId=InstanceId;
        return servitor;
    }
    /// <summary>The pet or servitor at the character's side.</summary>
    internal Summon? Beast;
    /// <summary>What the character aims at, in the shared world or in its own field.</summary>
    internal Creature? Aim()=>Target as Creature??Session.Prey();
    public bool hasSummon()=>Beast!=null||Q.hasSummon();
    public bool hasPet()=>Beast!=null?Beast.isPet():Q.hasSummon();
    public bool hasServitor()=>Beast is Servitor;
    internal PetRides.Saddle? Seat;
    public bool isInAirShip()=>Vessel is AirShip;
    // Questions the client answers with yes or no
    readonly Dictionary<int,(int Requester,Action<bool> Reply)> questions=[];
    /// <summary>Set while someone offers to raise the character (false) or its pet (true).</summary>
    internal bool? Offered;
    internal void Ask(SystemMessage question,int time,int requester,Action<bool> reply){questions[(int)question.getId()]=(requester,reply);Post(question.Question(time,requester));}
    internal bool Reply(int message,int answer,int requester)
    {
        if(!questions.Remove(message,out var q)||q.Requester!=requester)return false;
        q.Reply(answer==1);return true;
    }
    internal void Unask(M message)=>questions.Remove((int)message);
    internal bool Asked(M message)=>questions.ContainsKey((int)message);
    public bool isCursedWeaponEquipped()=>Q.isCursedWeaponEquipped();
    public bool isInOlympiadMode()=>InOlympiad;
    public override bool isGM()=>Q.isGM();
    /// <summary>Members of the staff: on the public list, hidden from everyone, refusing trades.</summary>
    internal bool Listed,Hiding,NoTrade;
    /// <summary>The connection ends as soon as this character's packets are out.</summary>
    internal bool Kicked;
    /// <summary>The player leaves; the character may stay as a store or a hunter.</summary>
    internal bool Quits;
    /// <summary>No client belongs to this character any more, and whether it hunts on alone.</summary>
    internal bool Detached,Hunts;
    /// <summary>Since when its store is open without it, in unix milliseconds.</summary>
    internal long StoreSince;
    /// <summary>The colour others see its name in for now, whatever its own is.</summary>
    internal int? Shade;
    internal readonly Hunting Hunting=new();
    internal readonly Wardrobe Wardrobe=new();
    internal readonly Betrothal Betrothal=new();
    /// <summary>The next points of the PC cafe, and the next look at the potions.</summary>
    internal ScheduledFuture? CafeClock,Sips;
    internal long PasswordAgain;
    /// <summary>Who reads along with the chat of this character.</summary>
    internal readonly HashSet<Player> Snoopers=[];
    /// <summary>The member of the staff whose help may still be rated.</summary>
    internal string? PetitionStaff;
    /// <summary>When a prisoner was found outside the jail.</summary>
    internal long EscapedAt;
    /// <summary>The next click on the ground takes a member of the staff there: 1 once, 2 until told otherwise.</summary>
    internal int Leaps;
    /// <summary>What the staff has had drawn for this character's client.</summary>
    internal readonly Easel Easel=new();
    /// <summary>The stadium this character is called to or fights in, -1 for none.</summary>
    internal int OlympiadGame=-1;
    /// <summary>Inside the stadium, and from the signal on fighting.</summary>
    internal bool InOlympiad {get=>P.InStadium;set=>P.InStadium=value;}
    internal bool OlympiadOn;
    /// <summary>Those this character wrote to in silence. They may answer.</summary>
    internal readonly HashSet<int> Listens=[];
    /// <summary>When the air under water is used up, 0 on land.</summary>
    internal long AirUntil;
    /// <summary>The experience this character entered the game with.</summary>
    internal long StartXp;
    /// <summary>Set while the effects of the last visit are put back.</summary>
    internal bool Waking;
    /// <summary>Busy listening to somebody until then (NpcTalkBlockingTime).</summary>
    internal long StillUntil;
    /// <summary>The profession whose lessons were asked for last (AltGameSkillLearn).</summary>
    internal HighFiveQuests.PlayerClass? Lessons;
    /// <summary>Ends the ride on a rented animal.</summary>
    internal ScheduledFuture? Hire;
    internal int OlympiadSide,OlympiadBuffs;
    /// <summary>Set while the character only looks on, from the stands or through a tower.</summary>
    internal Spectacle? Watching;
    /// <summary>The duel being fought, 0 for none.</summary>
    internal int DuelId;
    internal DuelState DuelState;
    /// <summary>Set from the moment a duel is agreed until it begins.</summary>
    internal bool DuelPending;
    public bool isInDuel()=>DuelId!=0;
    public bool isFlying()=>getMountType()==MountType.WYVERN||Q.isFlying();
    public List<TamedBeast> getTrainedBeasts()=>GameWorld.Current.Objects.Values.OfType<TamedBeast>().Where(b=>b.getOwner()==this).ToList();
    public bool isFlyingMounted()=>Q.isFlying();
    internal bool Flies=>isFlying();
    internal int MountId;
    public MountType getMountType()=>PetRides.TypeOf(MountId);
    public int getMountNpcId()=>MountId;
    public int getMountLevel()=>MountId==0?0:Seat is {Level:>0} s?s.Level:Zone.Types.GetValueOrDefault(MountId)?.Level??1;
    public bool isMounted()=>MountId!=0;
    public bool mount(int npcId,int controlItem,bool useFood)
    {
        if(isTransformed())return false;
        MountId=npcId;PetRides.Up(this,controlItem,useFood);broadcastPacket(new Ride(this));Changed();return true;
    }
    public bool dismount()
    {
        if(MountId==0)return true;
        if(Z>10000&&!isInsideZone(ZoneId.WATER)){sendPacket(SystemMessageId.YOU_ARE_NOT_ALLOWED_TO_DISMOUNT_IN_THIS_LOCATION);return false;}
        Hire?.cancel(false);Hire=null;
        PetRides.Down(this);MountId=0;broadcastPacket(new Ride(this));Changed();return true;
    }
    public KrateiArena? getKrateiArena()=>Q.Arena;
    long arrivedUntil;
    /// <summary>Whether it has only just arrived, and monsters leave it alone.</summary>
    public bool isTeleportProtected()=>arrivedUntil>GameWorld.Now;
    public void setTarget(int none)=>Target=null;
    public void setInsideZone(ZoneId zone,bool inside)=>ZoneManager.getInstance().Mark(this,zone,inside);
    internal bool IsBesieger(Npc guard)
    {
        var siege=guard.getCastle().getResidenceId()>0?guard.getCastle().getSiege():null;
        if(siege?.isInProgress()==true)return getClan()==null||!siege.checkIsDefender(getClan());
        if(FortManager.getInstance().Near(guard.X,guard.Y,guard.Z)?.getSiege() is {} fort&&fort.isInProgress())return getClan()==null||!fort.checkIsDefender(getClan());
        return HallWar.Near(guard)?.Battling==true;
    }
    public override void sendPacket(ServerPacket packet)
    {
        if(Leaving)return;
        if(packet is NpcHtmlMessage page)Session.Dialog(page);else Q.Outbox.Enqueue(packet.Encode());
    }
    internal void Post(byte[] packet){if(!Leaving)Q.Outbox.Enqueue(packet);}
    public override void sendPacket(SystemMessageId id)=>sendPacket(new SystemMessage(id));
    public override void sendMessage(string text)=>sendPacket(new SystemMessage(SystemMessageId.S1_2).addString(text));
    public void sendSkillList()=>Changed();
    public override void broadcastPacket(ServerPacket packet){sendPacket(packet);base.broadcastPacket(packet);}
    public override void broadcastStatusUpdate(){}
    public void playMovie(Movie movie){Film=(int)movie;sendPacket(new ExStartScenePlayer(movie));}
    public void addSkill(Skill s,bool store){base.addSkill(s);if(store){P.Learned[s.getId()]=s.Rank;if(s.getId()==3)P.PowerStrike=true;}Changed();}
    public override void addSkill(Skill s)=>addSkill(s,false);
    public override Skill? removeSkill(int id)
    {
        Skills.Remove(id,out var old);P.Learned.Remove(id);Effects.Passives=null;Effects.stopSkillEffects(id);Changed();return old;
    }
    public Skill? removeSkill(Skill s)=>removeSkill(s.getId());
    /// <summary>The boat or airship the character stands on, and where on its deck.</summary>
    internal Vessel? Vessel;
    internal Location? Deck;
    public bool isInVehicle()=>Vessel!=null;
    public bool isTransformationAllowed()=>true;
    /// <summary>Teaches everything the class may know by now and returns how many skills are new.</summary>
    public int giveAvailableSkills(bool forgotten,bool auto,bool items)
    {
        int fresh=0;
        foreach(var s in SkillTreeData.getInstance().getAllAvailableSkills(this,forgotten,auto,items))
        {
            if(getSkillLevel(s.getId())==0)fresh++;
            if(s.isToggle()&&isAffectedBySkill(s.getId()))stopSkillEffects(SkillFinishType.REMOVED,s.getId());
            addSkill(s,true);
        }
        return fresh;
    }
    internal TrapNpc? Trap;
    internal DecoyNpc? Decoy;
    public DecoyNpc? getDecoy()=>Decoy;
    public TrapNpc? getTrap()=>Trap;
    CubicList? cubics;
    public CubicList getCubicList()=>cubics??=new(this);
    public void stopAllEffectsNotStayOnSubclassChange()=>stopAllEffects();

    // Classes
    public int getBaseClass()=>P.MainClass?.ClassId??getClassId();
    public int getClassIndex()=>P.ClassIndex;
    public bool isSubClassActive()=>P.ClassIndex>0;
    public int getTotalSubClasses()=>P.SubClasses.Count;
    public Map<int,SubClassHolder> getSubClasses()=>new(P.SubClasses.ToDictionary(s=>s.Index,s=>new SubClassHolder(s.Index==P.ClassIndex?new(){Index=s.Index,ClassId=getClassId(),Xp=P.Xp,Sp=P.Sp}:s)));
    public bool addSubClass(int classId,int index)
    {
        if(P.SubClasses.Count>=PlayerConfig.MAX_SUBCLASS||index is <1 or >3||P.SubClasses.Any(s=>s.Index==index))return false;
        P.SubClasses.Add(new(){Index=index,ClassId=classId,Xp=Realm.Data.ExpForLevel(PlayerConfig.BASE_SUBCLASS_LEVEL)});return true;
    }
    public bool modifySubClass(int index,int classId)
    {
        P.SubClasses.RemoveAll(s=>s.Index==index);
        foreach(string key in P.Vars.Keys.Where(k=>k.StartsWith("class"+index+"/")).ToArray())P.Vars.Remove(key);
        return addSubClass(classId,index);
    }
    public bool setActiveClass(int index)
    {
        if(index!=0&&P.SubClasses.All(s=>s.Index!=index))return false;
        if(index==P.ClassIndex)return true;
        Keepsakes.Switch(this,()=>TakeClass(index));return true;
    }
    void TakeClass(int index)
    {
        var current=P.ClassIndex==0?P.MainClass??=new(){Index=0}:P.SubClasses.First(s=>s.Index==P.ClassIndex);
        current.ClassId=getClassId();current.Xp=P.Xp;current.Sp=P.Sp;current.Skills=new(P.Learned);
        var next=index==0?P.MainClass!:P.SubClasses.First(s=>s.Index==index);
        P.ClassIndex=index;P.Profession=KnownClass=next.ClassId;P.Xp=next.Xp;P.Sp=next.Sp;
        P.Learned.Clear();foreach(var (id,level) in next.Skills)P.Learned[id]=level;
        LoadSkills();Changed();
    }
    public void setPlayerClass(int id)
    {
        int before=getClassId();
        P.Profession=KnownClass=id;Changed();
        if(before!=id)GameWorld.Current.Players.Raise(EventType.ON_PLAYER_PROFESSION_CHANGE,this,new OnPlayerProfessionChange(this,(PlayerClass)id,P.ClassIndex>0));
    }
    public void setBaseClass(int id){if(P.MainClass!=null)P.MainClass.ClassId=id;}
    public void setBaseClass(PlayerClass id)=>setBaseClass((int)id);

    public override void reduceCurrentHp(double amount,Creature? attacker,Skill? skill)=>ReduceHp(amount,attacker,skill,false);
    internal override void ReduceHp(double amount,Creature? attacker,Skill? skill,bool overTime)
    {
        if(isDead()||isInvul()||amount<=0||OfflineTrade.Untouched(this)||DuelId!=0&&!Duels.Struck(this,attacker)||!OlympiadRules.Struck(this,attacker,amount,overTime))return;
        FightUntil=GameWorld.Now+15000;
        if(!overTime)Effects.OnDamaged(attacker,amount);
        amount=Spread(amount,attacker,overTime);
        double left=getCurrentHp()-amount;
        if(overTime&&left<1)left=1;
        if(DuelId!=0&&left<.5){Session.Hp=1;Duels.Beaten(this,attacker);Duels.Show(this);return;}
        // Nobody dies in the stadium: who has no strength left has simply lost.
        if(InOlympiad&&left<.5){Session.Hp=0;Session.Halt();abortCast();abortAttack();return;}
        Session.Hp=(int)Math.Max(0,left);
        if(DuelId!=0)Duels.Show(this);
        if(Feigning&&PlayerConfig.FAKE_DEATH_DAMAGE_STAND)Arise();
        if(Sitting&&Stall==null)StandUp();
        foreach(var beast in TrainedBeasts.ToArray())beast.onOwnerGotAttacked(attacker);
        if(Session.Hp<=0)Fall(attacker);
    }
    public override bool doDie(Creature? killer)
    {
        if(isDead())return false;
        Session.Hp=0;Fall(killer);return true;
    }
    /// <summary>Death by any cause, including units only this session knows.</summary>
    internal void Fall(Creature? killer)
    {
        Barter.Cancel(this);Stores.Close(this);Sitting=false;Desk.EndEnchant();Angler?.End(false);
        DiedAt=GameWorld.Now;Feigning=false;Effects.OnDeath();Target=null;setCurrentCp(0);
        Session.Defeated(killer);
        GameWorld.Current.Creatures.Raise(EventType.ON_CREATURE_DEATH,this,new OnCreatureDeath(killer,this));
        killer?.asPlayer()?.onKillUpdatePvPKarma(this);
        PvpHonours.Fallen(this,killer);PayForDeath(killer);Mourn();Arenas.Fell(this,killer);Skirmish?.Fell(this,killer);Agathion=0;Rift.Journey(this)?.Died(this);AutoPlay.Died(this);
        getWorldInstance()?.onDeath(this);AntiFeed.Died(this);
    }
    /// <summary>Whoever falls in the battle he fights in is weakened, more each time.</summary>
    void Mourn()
    {
        const int SYNDROME=5660,WORST=5;
        if(!isInsideZone(ZoneId.SIEGE)||!ZoneManager.getInstance().Around(this).OfType<ResidenceZone>().Any(z=>z.Kind==ZoneId.SIEGE&&z.isActive()&&isRegisteredOnThisSiegeField(z.Residence)))return;
        int level=Math.Min(WORST,1+(Effects.getBuffInfoBySkillId(SYNDROME)?.getSkill().getLevel()??0));
        SkillData.getInstance().getSkill(SYNDROME,level)?.applyEffects(this,this);
    }
    /// <summary>Raised by a spell or a scroll, which returns part of the experience the death took.</summary>
    public void doRevive(double power){if(isDead())restoreExp(power);doRevive();}
    public override void doRevive()
    {
        if(!isDead()||!Session.Revive())return;
        if(PlayerConfig.RESPAWN_RESTORE_CP>0&&getCurrentCp()<getMaxCp()*PlayerConfig.RESPAWN_RESTORE_CP)setCurrentCp(getMaxCp()*PlayerConfig.RESPAWN_RESTORE_CP);
        Rift.Journey(this)?.Rose(this);getWorldInstance()?.doRevive(this);
    }
    public override void teleToLocation(int x,int y,int z,int heading,int offset)
    {
        (x,y,z)=Landing(x,y,z,offset);
        if(Vessel is {Jumping:false} left)left.Drop(this);
        Target=null;Heading=heading;Barter.Cancel(this);Stores.Close(this);Sitting=false;
        GameWorld.Current.HideFrom(this);
        Place(x,y,z);
        Session.Teleport(new(x,y,z,heading));
        GameWorld.Current.Moved(this);
        // Some clients never say that they have arrived.
        if(PlayerConfig.TELEPORT_WATCHDOG_TIMEOUT>0)ThreadPool.schedule(()=>{if(Arriving&&Present)GameWorld.Current.Arrived(this);},PlayerConfig.TELEPORT_WATCHDOG_TIMEOUT*1000L);
        if(PlayerConfig.PLAYER_TELEPORT_PROTECTION>0&&!InOlympiad)arrivedUntil=GameWorld.Now+PlayerConfig.PLAYER_TELEPORT_PROTECTION*1000L;
    }
    public void teleToLocation(IPositionable at,int offset,WorldInstance? instance)
    {
        setInstanceId(instance?.getId()??0);teleToLocation(at,offset);
    }
    public void teleToLocation(IPositionable at,WorldInstance? instance)=>teleToLocation(at,0,instance);
    public void teleToLocation(TeleportWhereType where,WorldInstance? instance)
    {
        var to=MapRegionData.getInstance().getTeleToLocation(this,where);
        setInstanceId(instance?.getId()??0);teleToLocation(to,0);
    }
    public override void setImmobilized(bool v){base.setImmobilized(v);}
    public T? getRequest<T>() where T:class=>Requests.GetValueOrDefault(typeof(T)) as T;
    public void addRequest(object request)=>Requests[request.GetType()]=request;
    public void removeRequest<T>()=>Requests.Remove(typeof(T));
    public T addScript<T>(T script) where T:class{Requests[typeof(T)]=script;return script;}
    public T? getScript<T>() where T:class=>Requests.GetValueOrDefault(typeof(T)) as T;
    internal override IEnumerable<byte[]> Appearance(Player viewer)
    {
        if(Session.Portrait() is not {} look)yield break;
        yield return look;
        if(Stall is {Type:HighFiveWorld.Stall.SELL or HighFiveWorld.Stall.BUY or HighFiveWorld.Stall.CRAFT or HighFiveWorld.Stall.PACKAGE})yield return Stores.Title(this);
        if(Sitting&&Throne>0)yield return Packet((int)ServerPackets.CHAIR_SIT,ObjectId,Throne);
        yield return new RelationChanged(this,getRelation(viewer),isAutoAttackable(viewer)).Encode();
    }
}
/// <summary>A companion that lives in the session scene of a quest.</summary>
internal sealed class SceneServitor(HighFiveQuests.Npc source,Player owner):Npc(source.Body!.T)
{
    public override bool isSummon()=>true;
    public override bool isPlayable()=>true;
    public override bool isPet()=>true;
    public override bool isMonster()=>false;
    public override bool isAttackable()=>false;
    public override Player? asPlayer()=>owner;
    public override Player getOwner()=>owner;
    public override void unSummon(Player? by)=>source.deleteMe();
    public override bool isDead()=>source.isDead();
    public override double getCurrentHp()=>source.getCurrentHp();
    internal override void ReduceHp(double amount,Creature? attacker,Skill? skill,bool overTime)
    {
        if(!isDead())source.setCurrentHpMp((int)Math.Max(1,source.getCurrentHp()-amount),source.getCurrentMp());
    }
    public override bool doDie(Creature? killer){source.deleteMe();return true;}
    public override void teleToLocation(int x,int y,int z,int heading,int offset)=>source.teleToLocation(new HighFiveQuests.Location(x,y,z,heading));
    public override bool deleteMe(){source.deleteMe();return true;}
}
internal enum MountType {NONE,STRIDER,WYVERN,WOLF}
internal sealed class PlayerTemplate(Player p)
{
    public double getCollisionRadius()=>p.getCollisionRadius();
    public Race getRace()=>p.getRace();
}
internal sealed class ClientHandle(Player p)
{
    public bool isDetached()=>!p.isOnline();
    public Player getPlayer()=>p;
    public ClientHandle getFloodProtectors()=>this;
    public bool canChangeSubclass()
    {
        if(GameWorld.Now<p.NextSubclassChange)return false;
        p.NextSubclassChange=GameWorld.Now+2000;return true;
    }
}
internal sealed class PlayerVariables(HighFiveQuests.Player owner)
{
    static string Key(string key)=>"var/"+key;
    public bool hasVariable(string key)=>owner.P.Vars.ContainsKey(Key(key));
    public void set(string key,object value){owner.P.Vars[Key(key)]=JString.valueOf(value);owner.Dirty=true;}
    public void remove(string key){owner.P.Vars.Remove(Key(key));owner.Dirty=true;}
    public int getInt(string key,int fallback=0)=>int.TryParse(owner.P.Vars.GetValueOrDefault(Key(key)),out int v)?v:fallback;
    public long getLong(string key,long fallback=0)=>long.TryParse(owner.P.Vars.GetValueOrDefault(Key(key)),out long v)?v:fallback;
    public bool getBoolean(string key,bool fallback=false)=>bool.TryParse(owner.P.Vars.GetValueOrDefault(Key(key)),out bool v)?v:fallback;
    public string? getString(string key,string? fallback="")=>owner.P.Vars.GetValueOrDefault(Key(key))??fallback;
}
/// <summary>The carried items as shared scripts see them.</summary>
internal sealed class PlayerInventory(Player p)
{
    Bag Bag=>p.P.Bag;
    static Item? Of(ItemStack? i)=>i==null?null:new(i);
    public long getInventoryItemCount(int id,int enchant)=>enchant<0?Bag.GetValueOrDefault(id):Bag.Items.Where(i=>i.Id==id&&i.Enchant==enchant).Sum(i=>i.Count);
    public long getInventoryItemCount(int id,int enchant,bool includeEquipped)=>Bag.Items.Where(i=>i.Id==id&&(enchant<0||i.Enchant==enchant)&&(includeEquipped||!i.Worn)).Sum(i=>i.Count);
    public Item? getItemByItemId(int id)=>Of(Bag.Any(id));
    public Item? getItemByObjectId(int objectId)=>Of(Bag.Find(objectId));
    public List<Item> getItems()=>Bag.Items.Select(i=>new Item(i)).ToList();
    public long getAdena()=>p.getAdena();
    public int getSize()=>Bag.Count;
    public bool validateCapacity(long slots)=>slots==0&&!PlayerConfig.AUTO_LOOT_SLOT_LIMIT||Bag.Used()+slots<=p.getInventoryLimit();
    public bool validateWeight(long weight)=>Bag.Weight+weight<=p.getMaxLoad();
    public Item? addItem(ItemProcessType process,int id,long count,Player to,WorldObject? source)=>p.addItem(process,id,count,source,false);
    public Item? destroyItem(ItemProcessType process,Item item,Player owner,WorldObject? source)=>p.destroyItem(process,item,source,false)?item:null;
    public Item? destroyItem(ItemProcessType process,Item item,long count,Player owner,WorldObject? source)=>p.destroyItem(process,item,count,source,false)?item:null;
    public Item? destroyItemByItemId(ItemProcessType process,int id,long count,Player owner,WorldObject? source)
    {
        var item=getItemByItemId(id);
        return p.destroyItemByItemId(process,id,count,source,false)?item:null;
    }
}
/// <summary>The private warehouse.</summary>
internal sealed class PlayerWarehouse(Player p)
{
    Bag Bag=>p.P.Warehouse;
    public Item? destroyItemByItemId(ItemProcessType process,int id,long count,Player owner,WorldObject? source)=>getItemByItemId(id) is {} item&&Bag.Take(id,count)?item:null;
    public int getSize()=>Bag.Count;
    public Player getOwner()=>p;
    public Item? getItemByItemId(int id)=>Bag.Any(id) is {} i?new(i):null;
    public Item? getItemByObjectId(int id)=>Bag.Find(id) is {} i?new(i):null;
    public Item? destroyItem(ItemProcessType process,Item? item,long count,Player owner,object? source)=>item!=null&&Bag.Take(item.Stack,count)!=null?item:null;
}
internal sealed record Party(HighFiveQuests.Party Inner)
{
    public List<Player> getMembers()=>Inner.Members.Select(GameWorld.Current.Of).OfType<Player>().ToList();
    public int getMemberCount()=>Inner.Members.Count;
    public Player? getLeader()=>GameWorld.Current.Of(Inner.getLeader());
    public int getLeaderObjectId()=>Inner.getLeaderObjectId();
    public bool isLeader(Player p)=>Inner.isLeader(p.Q);
    public bool containsPlayer(Player p)=>Inner.Members.Contains(p.Q);
    public bool isInCommandChannel()=>Inner.Channel!=null;
    public CommandChannel? getCommandChannel()=>Inner.Channel is {} c?new(c):null;
    public int getLevel()=>Inner.Members.Max(m=>m.getLevel());
    public void broadcastPacket(ServerPacket packet){foreach(var m in getMembers())m.sendPacket(packet);}
}
internal sealed record CommandChannel(HighFiveQuests.CommandChannel Inner)
{
    public List<Party> getParties()=>Inner.Teams.Select(t=>new Party(t)).ToList();
    public List<Player> getMembers()=>getParties().SelectMany(p=>p.getMembers()).ToList();
    public int getMemberCount()=>Inner.getMemberCount();
    public Player? getLeader()=>getParties()[0].getLeader();
    public int getLeaderObjectId()=>Inner.Teams[0].getLeaderObjectId();
    public bool isLeader(Player p)=>Inner.Teams[0].isLeader(p.Q);
    public int getLevel()=>getMembers().Max(m=>m.getLevel());
    public void broadcastPacket(ServerPacket packet){foreach(var m in getMembers())m.sendPacket(packet);}
}
