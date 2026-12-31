using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>One piece of equipment a manager rents out.</summary>
/// <param name="Word">Its name in the links of the manager.</param>
/// <param name="Slot">Its name on the overview page.</param>
/// <param name="Levels">What may be chosen, by the grade of the residence.</param>
internal sealed record Device(string Page,string Word,string Slot,int Type,string Name,string Use,bool Percent,int[][] Levels,Func<int,int> Fee,long Rate)
{
    internal int[] For(int grade)=>Levels[Math.Clamp(grade,0,Levels.Length-1)];
    internal string Show(int level)=>Percent?level+"%":"Stage "+level;
    internal long Days=>Rate/86400000;
}
/// <summary>The people of a residence who serve its owner: hall managers, fortress foremen and doormen.</summary>
internal static class Stewards
{
    const string DATE="dd/MM/yyyy HH:mm";
    static string Day(long millis)=>DateTimeOffset.FromUnixTimeMilliseconds(millis).LocalDateTime.ToString(DATE,System.Globalization.CultureInfo.InvariantCulture);
    static int[][] By(params int[][] grades)=>grades;
    static readonly int[] two=[1,2],three=[1,2,3];
    static readonly Device[] hall=
    [
        new("recovery","hp","hp",ClanHall.FUNC_RESTORE_HP,"Fireplace (HP Recovery Device)","Provides additional HP recovery for clan members in the clan hall.<font color=\"00FFFF\">{0}%</font>",true,
            By([20,40,220],[40,100,160],[80,140,200,260],[80,120,180,240,300]),level=>level switch
            {
                20=>FeatureConfig.CH_HPREG1_FEE,40=>FeatureConfig.CH_HPREG2_FEE,80=>FeatureConfig.CH_HPREG3_FEE,100=>FeatureConfig.CH_HPREG4_FEE,120=>FeatureConfig.CH_HPREG5_FEE,140=>FeatureConfig.CH_HPREG6_FEE,
                160=>FeatureConfig.CH_HPREG7_FEE,180=>FeatureConfig.CH_HPREG8_FEE,200=>FeatureConfig.CH_HPREG9_FEE,220=>FeatureConfig.CH_HPREG10_FEE,240=>FeatureConfig.CH_HPREG11_FEE,260=>FeatureConfig.CH_HPREG12_FEE,_=>FeatureConfig.CH_HPREG13_FEE
            },FeatureConfig.CH_HPREG_FEE_RATIO),
        new("recovery","mp","mp",ClanHall.FUNC_RESTORE_MP,"Carpet (MP Recovery)","Provides additional MP recovery for clan members in the clan hall.<font color=\"00FFFF\">{0}%</font>",true,
            By([5,10,25],[5,15,25],[5,15,30],[5,15,30,40]),level=>level switch{5=>FeatureConfig.CH_MPREG1_FEE,10=>FeatureConfig.CH_MPREG2_FEE,15=>FeatureConfig.CH_MPREG3_FEE,30=>FeatureConfig.CH_MPREG4_FEE,_=>FeatureConfig.CH_MPREG5_FEE},FeatureConfig.CH_MPREG_FEE_RATIO),
        new("recovery","exp","exp",ClanHall.FUNC_RESTORE_EXP,"Chandelier (EXP Recovery Device)","Restores the Exp of any clan member who is resurrected in the clan hall.<font color=\"00FFFF\">{0}%</font>",true,
            By([5,10,25],[5,15,30],[5,15,25,40],[15,25,35,50]),level=>level switch
            {
                5=>FeatureConfig.CH_EXPREG1_FEE,10=>FeatureConfig.CH_EXPREG2_FEE,15=>FeatureConfig.CH_EXPREG3_FEE,25=>FeatureConfig.CH_EXPREG4_FEE,35=>FeatureConfig.CH_EXPREG5_FEE,40=>FeatureConfig.CH_EXPREG6_FEE,_=>FeatureConfig.CH_EXPREG7_FEE
            },FeatureConfig.CH_EXPREG_FEE_RATIO),
        new("other","tele","tele",ClanHall.FUNC_TELEPORT,"Mirror (Teleportation Device)","Teleports clan members in a clan hall to the target <font color=\"00FFFF\">Stage {0}</font> staging area",false,
            By(two),level=>level==1?FeatureConfig.CH_TELE1_FEE:FeatureConfig.CH_TELE2_FEE,FeatureConfig.CH_TELE_FEE_RATIO),
        new("other","support","support",ClanHall.FUNC_SUPPORT,"Insignia (Supplementary Magic)","Enables the use of supplementary magic.",false,
            By(two,[1,2,4],[3,4,5],[3,5,7,8]),level=>level switch
            {
                1=>FeatureConfig.CH_SUPPORT1_FEE,2=>FeatureConfig.CH_SUPPORT2_FEE,3=>FeatureConfig.CH_SUPPORT3_FEE,4=>FeatureConfig.CH_SUPPORT4_FEE,5=>FeatureConfig.CH_SUPPORT5_FEE,6=>FeatureConfig.CH_SUPPORT6_FEE,7=>FeatureConfig.CH_SUPPORT7_FEE,_=>FeatureConfig.CH_SUPPORT8_FEE
            },FeatureConfig.CH_SUPPORT_FEE_RATIO),
        new("other","item","item",ClanHall.FUNC_ITEM_CREATE,"Magic Equipment (Item Production Facilities)","Allow the purchase of special items at fixed intervals.",false,
            By(three),level=>level switch{1=>FeatureConfig.CH_ITEM1_FEE,2=>FeatureConfig.CH_ITEM2_FEE,_=>FeatureConfig.CH_ITEM3_FEE},FeatureConfig.CH_ITEM_FEE_RATIO),
        new("deco","curtains","curtain",ClanHall.FUNC_DECO_CURTAINS,"Curtains (Decoration)","These curtains can be used to decorate the clan hall.",false,
            By(two),level=>level==1?FeatureConfig.CH_CURTAIN1_FEE:FeatureConfig.CH_CURTAIN2_FEE,FeatureConfig.CH_CURTAIN_FEE_RATIO),
        new("deco","fixtures","fixture",ClanHall.FUNC_DECO_FRONTPLATEFORM,"Front Platform (Decoration)","Used to decorate the clan hall.",false,
            By(two),level=>level==1?FeatureConfig.CH_FRONT1_FEE:FeatureConfig.CH_FRONT2_FEE,FeatureConfig.CH_FRONT_FEE_RATIO),
    ],fort=
    [
        new("recovery","hp","hp",Fort.FUNC_RESTORE_HP,"(HP Recovery Device)","Provides additional HP recovery for clan members in the fortress.<font color=\"00FFFF\">{0}%</font>",true,
            By([300,400]),level=>level==300?FeatureConfig.FS_HPREG1_FEE:FeatureConfig.FS_HPREG2_FEE,FeatureConfig.FS_HPREG_FEE_RATIO),
        new("recovery","mp","mp",Fort.FUNC_RESTORE_MP,"(MP Recovery)","Provides additional MP recovery for clan members in the fortress.<font color=\"00FFFF\">{0}%</font>",true,
            By([40,50]),level=>level==40?FeatureConfig.FS_MPREG1_FEE:FeatureConfig.FS_MPREG2_FEE,FeatureConfig.FS_MPREG_FEE_RATIO),
        new("recovery","exp","exp",Fort.FUNC_RESTORE_EXP,"(EXP Recovery Device)","Restores the Exp of any clan member who is resurrected in the fortress.<font color=\"00FFFF\">{0}%</font>",true,
            By([45,50]),level=>level==45?FeatureConfig.FS_EXPREG1_FEE:FeatureConfig.FS_EXPREG2_FEE,FeatureConfig.FS_EXPREG_FEE_RATIO),
        new("other","tele","tele",Fort.FUNC_TELEPORT,"Mirror (Teleportation Device)","Teleports clan members in a fort to the target <font color=\"00FFFF\">Stage {0}</font> staging area",false,
            By(two),level=>level==1?FeatureConfig.FS_TELE1_FEE:FeatureConfig.FS_TELE2_FEE,FeatureConfig.FS_TELE_FEE_RATIO),
        new("other","support","support",Fort.FUNC_SUPPORT,"Insignia (Supplementary Magic)","Enables the use of supplementary magic.",false,
            By(two),level=>level==1?FeatureConfig.FS_SUPPORT1_FEE:FeatureConfig.FS_SUPPORT2_FEE,FeatureConfig.FS_SUPPORT_FEE_RATIO),
    ];
    internal static readonly string[] Kinds=["ClanHallManager","ClanHallDoorman","FortManager","FortLogistics","Doorman","CastleDoorman","FortDoorman","Auctioneer"];

    // Pages
    internal static void Page(Player p,Npc n,string path,params (string Key,object Value)[] fill)
    {
        var html=new NpcHtmlMessage(n.ObjectId);html.setFile(p,"data/html/"+path+".htm");
        foreach(var (key,value) in fill)html.replace(key.Contains('%')?key:"%"+key+"%",value);
        html.replace("%objectId%",n.ObjectId);html.replace("%npcId%",n.getId());html.replace("%npcname%",n.getName());p.sendPacket(html);
    }
    /// <summary>What the attendant says first. False when it is none of these people.</summary>
    internal static bool Greet(Player p,Npc n)
    {
        switch(n.T.Kind)
        {
            case "Auctioneer":Page(p,n,HallDesk.Busy(n)?"auction/auction-busy":"auction/auction");return true;
            case "ClanHallManager":
                if(ClanHallTable.getInstance().Beside(n) is not {} hall||!p.isGM()&&p.getClan()==null)Page(p,n,"clanHallManager/chamberlain-no");
                else if(p.isGM()||Serves(hall,p))Welcome(p,n);else Page(p,n,"clanHallManager/chamberlain-of");
                return true;
            case "FortManager":Page(p,n,"fortress/foreman"+(!Serves(n.getFort(),p)?n.getFort().getZone().isActive()&&p.getClan()!=null?"-busy":"-no":n.getFort().getZone().isActive()?"-busy":""));return true;
            case "FortLogistics":Page(p,n,"fortress/logistics",("clanname",n.getFort().getOwnerClan()?.Name??"NPC"));return true;
            case "ClanHallDoorman":
                if(ClanHallTable.getInstance().getNearbyClanHall(n.X,n.Y,500) is not {} home)return true;
                if(Serves(home,p))Page(p,n,"clanHallDoorman/"+(Breeds(home)?"doorman2":"doorman1"),("clanname",p.getClan()!.Name));
                else if(home.getOwner() is {} owner)Page(p,n,"clanHallDoorman/doorman-no",("leadername",owner.getLeaderName()),("clanname",owner.Name));
                else Page(p,n,"clanHallDoorman/emptyowner",("hallname",home.getName()));
                return true;
            case "Doorman" or "CastleDoorman" or "FortDoorman":
                Page(p,n,$"doorman/{n.getId()}"+(!Opens(p,n)?"-no":n.T.Kind=="FortDoorman"&&Besieged(n)?"-busy":""));return true;
        }
        return false;
    }
    static void Welcome(Player p,Npc n)
    {
        string own=$"clanHallManager/chamberlain-{n.getId()}";
        Page(p,n,HtmCache.getInstance().contains("data/html/"+own+".htm")?own:"clanHallManager/chamberlain");
    }
    static bool Serves(ClanHall h,Player p)=>p.getClan() is {} clan&&clan.Hideout==h.getId();
    static bool Serves(Fort f,Player p)=>p.getClan() is {} clan&&f.getOwnerClan()==clan;

    /// <summary>A link of one of these people. False when others know it better.</summary>
    internal static bool Run(Player p,Npc n,string command)
    {
        var w=command.Split(' ',StringSplitOptions.RemoveEmptyEntries);
        if(w.Length==0)return false;
        string verb=w[0].ToLowerInvariant();
        return n.T.Kind switch
        {
            "Auctioneer"=>HallDesk.Run(p,n,verb,w,command),"ClanHallManager"=>Manager(p,n,verb,w),"FortManager"=>Foreman(p,n,verb,w),"FortLogistics"=>Officer(p,n,verb),
            "ClanHallDoorman" or "Doorman" or "CastleDoorman" or "FortDoorman"=>Doorman(p,n,verb,w),_=>false
        };
    }

    // Doormen
    static bool Breeds(ClanHall h)=>h.getId() is >=36 and <=41 or >=51 and <=57;
    static bool Besieged(Npc n)=>n.T.Kind switch{"CastleDoorman"=>n.getConquerableHall()?.isInSiege()??n.getCastle().getZone().isActive(),"FortDoorman"=>n.getFort().getZone().isActive(),_=>false};
    static bool Opens(Player p,Npc n)=>n.T.Kind switch
    {
        "CastleDoorman"=>p.getClan() is {} clan&&p.hasAccess(ClanAccess.CASTLE_OPEN_DOOR)&&clan.Id==(n.getConquerableHall()?.getOwnerId()??n.getCastle().getOwnerId()),
        "FortDoorman"=>Serves(n.getFort(),p),_=>true
    };
    static readonly (int From,int To,int Level)[] breeds=[(9882,10307,55),(4422,10308,55),(4423,10309,55),(4424,10310,55),(10426,10611,70)];
    static bool Doorman(Player p,Npc n,string verb,string[] w)
    {
        bool open=verb=="open_doors";
        if(n.T.Kind=="ClanHallDoorman")
        {
            if(ClanHallTable.getInstance().getNearbyClanHall(n.X,n.Y,500) is not {} home)return false;
            if(open||verb=="close_doors")
            {
                if(!p.hasAccess(ClanAccess.HALL_OPEN_DOOR)){p.sendPacket(M.YOU_ARE_NOT_AUTHORIZED_TO_DO_THAT);return true;}
                if(Serves(home,p)){home.openCloseDoors(open);Page(p,n,"clanHallDoorman/doorman-"+(open?"opened":"closed"));}
                return true;
            }
            if(verb=="evolve"&&Breeds(home)&&Serves(home,p)&&w.Length>1)
            {
                bool done=int.TryParse(w[1],out int row)&&row>0&&row<=breeds.Length&&PetManager.Evolve(p,n,breeds[row-1]);
                Page(p,n,"clanHallDoorman/evolve-"+(done?"ok":"no"));return true;
            }
        }
        else if(open||verb=="close_doors")
        {
            if(!Opens(p,n))return true;
            if(Besieged(n)){Page(p,n,$"doorman/{n.getId()}-busy");return true;}
            foreach(int id in w.Skip(1).SelectMany(s=>s.Split(',',StringSplitOptions.RemoveEmptyEntries)).Select(int.Parse))
                if(n.T.Kind=="FortDoorman")n.getFort().openCloseDoor(p,id,open);
                else if(n.T.Kind=="CastleDoorman"&&n.getConquerableHall()==null)n.getCastle().openCloseDoor(p,id,open);
                else if(DoorData.getInstance().getDoor(id) is {} door){if(open)door.openMe();else door.closeMe();}
            return true;
        }
        else if(verb=="tele"){if(Opens(p,n)&&w.Length>1&&int.TryParse(w[1],out int to))TeleporterData.getInstance().getHolder(n.getId(),"OTHER")?.doTeleport(p,n,to);return true;}
        if(verb=="chat"){Greet(p,n);return true;}
        return false;
    }

    // Managers
    static bool Manager(Player p,Npc n,string verb,string[] w)
    {
        const string AT="clanHallManager/",NO=AT+"not_authorized";
        if(ClanHallTable.getInstance().Beside(n) is not {} home||home.Contested&&home.isInSiege()||!p.isGM()&&!Serves(home,p))return true;
        string a=w.Length>1?w[1].ToLowerInvariant():"";
        int Level(int type)=>home.Rent.Level(type);
        if(verb is "functions" or "support" or "goto"&&!p.hasAccess(ClanAccess.HALL_FUNCTIONS)){Page(p,n,NO);return true;}
        switch(verb)
        {
            case "banish_foreigner":
                if(!p.hasAccess(ClanAccess.HALL_BANISH))Page(p,n,NO);
                else if(a=="list")Page(p,n,AT+"banish-list");
                else if(a=="banish"){home.banishForeigners();Page(p,n,AT+"banish");}
                return true;
            case "manage_vault":
                if(!p.hasAccess(ClanAccess.ACCESS_WAREHOUSE))Page(p,n,NO);
                else if(home.getLease()<=0)Page(p,n,AT+"vault-chs");
                else Page(p,n,AT+"vault",("rent",home.getLease()),("date",Day(home.getPaidUntil())));
                return true;
            case "door":
                if(!p.hasAccess(ClanAccess.HALL_OPEN_DOOR)){Page(p,n,NO);return true;}
                if(a is "open" or "close")home.openCloseDoors(a=="open");
                Page(p,n,AT+(a is "open" or "close"?"door-"+a:"door"));return true;
            case "functions":
                switch(a)
                {
                    case "tele":Page(p,n,AT+(Level(ClanHall.FUNC_TELEPORT) is >0 and var t?"tele"+home.getLocation()+t:"chamberlain-nac"));return true;
                    case "item_creation":
                        if(Level(ClanHall.FUNC_ITEM_CREATE) is not (>0 and var make))Page(p,n,AT+"chamberlain-nac");
                        else if(w.Length>2&&int.TryParse(w[2],out int goods))n.showBuyWindow(p,goods+make*100000);
                        return true;
                    case "support":Magic(p,n,AT,Level(ClanHall.FUNC_SUPPORT));return true;
                    case "back":Greet(p,n);return true;
                }
                Page(p,n,AT+"functions",("xp_regen",Level(ClanHall.FUNC_RESTORE_EXP)),("hp_regen",Level(ClanHall.FUNC_RESTORE_HP)),("mp_regen",Level(ClanHall.FUNC_RESTORE_MP)));return true;
            case "manage":
                if(!p.hasAccess(ClanAccess.HALL_MANAGE_FUNCTIONS)){Page(p,n,NO);return true;}
                if(a=="back"){Greet(p,n);return true;}
                var offered=hall.Where(d=>d.Page==a&&(d.Page!="deco"||!home.Contested)).ToArray();
                if(offered.Length==0)Page(p,n,AT+(home.Contested?"manage_siegable":"manage"));
                else Manage(p,n,AT,home.Rent,offered,home.getOwnerId()>0?null:"This clan hall has no owner, you cannot change the configuration.",home.getGrade(),
                    d=>d.Word!="item"||home.Contested||home.getGrade()>=2,()=>{if(!home.Contested&&Serves(home,p))p.Post(home.Furniture());},w);
                return true;
            case "support":Cast(p,n,AT,Level(ClanHall.FUNC_SUPPORT),w,FeatureConfig.CH_BUFF_FREE);return true;
            case "support_back":Magic(p,n,AT,Level(ClanHall.FUNC_SUPPORT));return true;
            case "list_back":Welcome(p,n);return true;
            case "goto":
                if(Level(ClanHall.FUNC_TELEPORT) is >0 and var reach&&int.TryParse(a,out int to))TeleporterData.getInstance().getHolder(n.getId(),"tel"+reach)?.doTeleport(p,n,to);
                return true;
        }
        return false;
    }
    static readonly int[] boxes=[35665,35697,35734,35766,35803,35834,35866,35903,35935,35973,36010,36042,36080,36117,36148,36180,36218,36256,36293,36325,36363];
    /// <summary>The supply officer of a fortress: Blood Oaths and boxes of supplies for the lord (FortLogistics).</summary>
    static bool Officer(Player p,Npc n,string verb)
    {
        const string AT="fortress/logistics",NO=AT+"-noprivs";const int BLOOD_OATH=9910;
        var home=n.getFort();bool lord=p.isClanLeader()&&Serves(home,p);
        switch(verb)
        {
            case "rewards":if(lord)Page(p,n,AT+"-rewards",("bloodoath",p.getClan()!.BloodOaths));else Page(p,n,NO);return true;
            case "blood":
                if(!lord){Page(p,n,NO);return true;}
                var clan=p.getClan()!;if(clan.BloodOaths<=0){Page(p,n,AT+"-noblood");return true;}
                p.addItem(ItemProcessType.QUEST,BLOOD_OATH,clan.BloodOaths,n,true);clan.BloodOaths=0;Page(p,n,AT+"-blood");return true;
            case "supplylvl":
                if(home.getFortState()!=2)Page(p,n,AT+"-1");else if(p.isClanLeader())Page(p,n,AT+"-supplylvl",("supplylvl",home.getSupplyLevel()));else Page(p,n,NO);
                return true;
            case "supply":
                if(!lord)Page(p,n,NO);
                else if(home.getSiege().isInProgress())Page(p,n,AT+"-siege");
                else if(home.getSupplyLevel() is not (>0 and var level)||NpcData.getInstance().getTemplate(boxes[level-1]) is not {} species)Page(p,n,AT+"-nosupply");
                else
                {
                    // The data calls the box a citizen, but it is there to be broken open.
                    var box=new Npc(species.As("Monster")){InstanceId=n.InstanceId};box.spawnMe(n.X-23,n.Y+41,n.Z);
                    home.setSupplyLevel(0);Page(p,n,AT+"-supply");
                }
                return true;
        }
        return false;
    }
    static bool Foreman(Player p,Npc n,string verb,string[] w)
    {
        const string AT="fortress/",NO=AT+"foreman-noprivs";
        var home=n.getFort();
        if(!Serves(home,p)||home.getZone().isActive())return true;
        string a=w.Length>1?w[1].ToLowerInvariant():"";
        int Level(int type)=>home.Rent.Level(type);
        switch(verb)
        {
            case "expel":Page(p,n,p.hasAccess(ClanAccess.CASTLE_BANISH)?AT+"foreman-expel":NO);return true;
            case "banish_foreigner":
                if(!p.hasAccess(ClanAccess.CASTLE_BANISH)){Page(p,n,NO);return true;}
                home.getResidenceZone().banishForeigners(home.getOwnerId());Page(p,n,AT+"foreman-expeled");return true;
            case "receive_report":
                int left=FeatureConfig.FS_MAX_OWN_TIME>0?home.getTimeTillRebelArmy():home.getOwnedTime();
                if(home.getFortState()<2)Page(p,n,AT+"foreman-report",("hr",left/3600),("min",left%3600/60));
                else Page(p,n,AT+"foreman-castlereport",("hr",left/3600),("min",left%3600/60),("castle",CastleManager.getInstance().getCastleById(home.getContractedCastleId())?.getName()??""),("hr2",home.NextUpdate/3600),("min2",home.NextUpdate%3600/60));
                return true;
            case "operate_door":
                if(!p.hasAccess(ClanAccess.CASTLE_OPEN_DOOR)){Page(p,n,NO);return true;}
                if(a==""){Page(p,n,AT+n.getId()+"-d");return true;}
                foreach(string id in w.Skip(2))if(int.TryParse(id,out int door))home.openCloseDoor(p,door,a=="1");
                Page(p,n,AT+(a=="1"?"foreman-opened":"foreman-closed"));return true;
            case "manage_vault":
                if(!p.hasAccess(ClanAccess.ACCESS_WAREHOUSE))Page(p,n,NO);
                else if(a is "deposit" or "withdraw")Depot.Link(p,n,a+"c");
                else Page(p,n,AT+"foreman-vault");
                return true;
            case "functions":
                switch(a)
                {
                    case "tele":
                        if(Level(Fort.FUNC_TELEPORT) is >0 and var t)TeleporterData.getInstance().getHolder(n.getId(),"tel"+t)?.showTeleportList(p,n,$"npc_{n.ObjectId}_goto");else Page(p,n,AT+"foreman-nac");
                        return true;
                    case "support":Magic(p,n,AT,Level(Fort.FUNC_SUPPORT));return true;
                    case "back":Greet(p,n);return true;
                }
                Page(p,n,AT+"foreman-functions",("xp_regen",Level(Fort.FUNC_RESTORE_EXP)),("hp_regen",Level(Fort.FUNC_RESTORE_HP)),("mp_regen",Level(Fort.FUNC_RESTORE_MP)));return true;
            case "manage":
                if(!p.hasAccess(ClanAccess.CASTLE_MANAGE_FUNCTIONS)){Page(p,n,NO);return true;}
                if(a=="back"){Greet(p,n);return true;}
                var offered=fort.Where(d=>d.Page==a).ToArray();
                if(offered.Length==0)Page(p,n,AT+"manage");else Manage(p,n,AT,home.Rent,offered,null,0,_=>true,()=>{},w);
                return true;
            case "support":Cast(p,n,AT,Level(Fort.FUNC_SUPPORT),w,false);return true;
            case "support_back":Magic(p,n,AT,Level(Fort.FUNC_SUPPORT));return true;
            case "goto":
                if(Level(Fort.FUNC_TELEPORT) is >0 and var reach&&a=="tel"+reach&&w.Length>2&&int.TryParse(w[2],out int to))TeleporterData.getInstance().getHolder(n.getId(),a)?.doTeleport(p,n,to);
                return true;
        }
        return false;
    }
    /// <summary>"manage recovery edit_hp 20", "manage recovery hp 20", "manage recovery hp_cancel", or the overview.</summary>
    static void Manage(Player p,Npc n,string at,Rentals rent,Device[] offered,string? closed,int grade,Func<Device,bool> allowed,Action changed,string[] w)
    {
        if(w.Length<3)
        {
            var fill=new List<(string,object)>();
            foreach(var d in offered)
            {
                string key=d.Slot+(d.Page=="recovery"?"_recovery":""),links=string.Concat(d.For(grade).Select(v=>$"[<a action=\"bypass -h npc_{n.ObjectId}_manage {d.Page} edit_{d.Word} {v}\">{(d.Percent?v+"%":"Level "+v)}</a>]"));
                var now=rent.Get(d.Type);if(!allowed(d))links="none";
                fill.Add((key,now==null?"none":$"{d.Show(now.Level)}</font> (<font color=\"FFAABB\">{now.Lease}</font>Adena /{d.Days} Day)"));
                fill.Add((d.Slot+"_period",now==null?"none":"Withdraw the fee for the next time at "+Day(now.Ends)));
                fill.Add(("change_"+d.Slot,now==null?links:$"[<a action=\"bypass -h npc_{n.ObjectId}_manage {d.Page} {d.Word}_cancel\">Deactivate</a>]"+links));
            }
            Page(p,n,at+(offered[0].Page=="deco"?"deco":"edit_"+offered[0].Page),[..fill]);return;
        }
        if(closed!=null){p.sendMessage(closed);return;}
        string word=w[2].ToLowerInvariant();
        if(offered.FirstOrDefault(d=>word==d.Word||word=="edit_"+d.Word||word==d.Word+"_cancel") is not {} device||!allowed(device))return;
        string apply=$"{device.Page} {device.Word} ";
        if(word.EndsWith("_cancel")){Page(p,n,at+"functions-cancel",("apply",apply+0));return;}
        // Only what the pages offer can be rented.
        if(w.Length<4||!int.TryParse(w[3],out int level)||level!=0&&!device.For(grade).Contains(level))return;
        if(word.StartsWith("edit_"))
        {
            if(level==0)return;
            Page(p,n,at+"functions-apply",("name",device.Name),("cost",$"{device.Fee(level)}</font>Adena /{device.Days} Day</font>)"),("use",string.Format(device.Use,level)),("apply",apply+level));return;
        }
        var had=rent.Get(device.Type);
        if(had?.Level==level){Page(p,n,at+"functions-used",("val",device.Show(level)));return;}
        if(!rent.Set(p,device.Type,level,level==0?0:device.Fee(level),device.Rate,had==null)){Page(p,n,at+"low_adena");return;}
        changed();Page(p,n,at+(level==0?"functions-cancel_confirmed":"functions-apply_confirmed"));
    }
    static void Magic(Player p,Npc n,string at,int level)=>Page(p,n,at+(level>0?"support"+level:at.StartsWith("fort")?"foreman-nac":"chamberlain-nac"),("mp",(int)n.getCurrentMp()));
    /// <summary>The manager casts what its page offers, as long as its mana lasts.</summary>
    static void Cast(Player p,Npc n,string at,int level,string[] w,bool free)
    {
        if(p.isCursedWeaponEquipped()){p.sendMessage("The wielder of a cursed weapon cannot receive outside heals or buffs");return;}
        if(level==0||w.Length<2)return;
        string page=HtmCache.getInstance().getHtm(p,"data/html/"+at+"support"+level+".htm")??"",link="_support "+string.Join(' ',w.Skip(1))+"\"";
        if(!page.Contains(link)||SkillData.getInstance().getSkill(int.Parse(w[1]),w.Length>2?int.Parse(w[2]):0) is not {} skill){p.sendMessage("Invalid skill level, contact your admin!");return;}
        n.setTarget(p);
        if(skill.hasEffectType(EffectType.SUMMON)){p.doCast(skill);Page(p,n,at+"support-done",("mp",(int)n.getCurrentMp()));return;}
        if(n.getCurrentMp()<skill.getMpConsume()&&!free){Page(p,n,at+"support-no_mana",("mp",(int)n.getCurrentMp()));return;}
        n.doCast(skill);Page(p,n,at+"support-done",("mp",(int)n.getCurrentMp()));
    }

    // Doors of a hall
    internal const int REACH=250;
    /// <summary>Whether a door opens to this visitor on request: the gates of the own hall, and those doors of the own fortress that a skill could open.</summary>
    internal static bool Keeps(Player p,Door door)
    {
        if(p.getClan() is not {} clan)return false;
        if(door.Hall>0&&clan.Hideout==door.Hall)return ClanHallTable.getInstance().Get(door.Hall) is not {Contested:true} fought||!fought.isInSiege();
        return clan.Fort>0&&door.BySkill&&FortManager.getInstance().Near(door.X,door.Y,door.Z) is {} fort&&Serves(fort,p)&&!fort.getSiege().isInProgress();
    }
    internal static void Knock(Player p,Door door)
    {
        bool open=door.isOpen();
        p.Ask(new SystemMessage(open?M.WOULD_YOU_LIKE_TO_CLOSE_THE_GATE:M.WOULD_YOU_LIKE_TO_OPEN_THE_GATE),0,0,yes=>{if(!yes||p.Target!=door)return;if(open)door.closeMe();else door.openMe();});
    }
    /// <summary>How much faster the members of a clan recover at home: what the residence rents, by the function of each kind.</summary>
    internal static double Comfort(Player p,int hallType,int heldType)
    {
        if(p.getClan() is not {} clan||clan.Hideout+clan.Castle+clan.Fort==0)return 1;
        double more=1;
        foreach(var z in ZoneManager.getInstance().getZones(p).OfType<ResidenceZone>())
        {
            int level=z.Kind switch
            {
                ZoneId.CLAN_HALL when clan.Hideout==z.Residence=>ClanHallTable.getInstance().Get(z.Residence)?.Rent.Level(hallType)??0,
                ZoneId.CASTLE when clan.Castle==z.Residence=>CastleManager.getInstance().getCastleById(z.Residence)?.Rent.Level(heldType)??0,
                ZoneId.FORT when clan.Fort==z.Residence=>FortManager.getInstance().getFortById(z.Residence)?.Rent.Level(heldType)??0,_=>0
            };
            more*=1+level/100.0;
        }
        return more;
    }
}
/// <summary>The auctioneers of clan halls.</summary>
internal static class HallDesk
{
    const string DATE="dd/MM/yyyy HH:mm",SHORT="yy/MM/dd",CANCELLED="AuctionCancel_";
    const long BLOCK=604800000;
    const int PER_PAGE=15;
    /// <summary>What a clan has filled in and not confirmed yet, by hall.</summary>
    sealed class Drafts{internal readonly Dictionary<int,HallAuction> Own=[];}
    static Dictionary<int,HallAuction> Pending=>GameWorld.Current.Service<Drafts>().Own;
    static string At(long millis,string how=DATE)=>DateTimeOffset.FromUnixTimeMilliseconds(millis).LocalDateTime.ToString(how,System.Globalization.CultureInfo.InvariantCulture);
    internal static bool Busy(Npc n)=>n.getCastle().getSiege().isInProgress();
    static void Page(Player p,Npc n,string name,params (string,object)[] fill)=>Stewards.Page(p,n,"auction/"+name,fill);
    static string Back(Npc n,string to)=>$"bypass -h npc_{n.ObjectId}_{to}";
    static ClanHall Of(HallAuction a)=>ClanHallTable.getInstance().Get(a.Hall)!;
    static bool CancelledLately(Player p)
    {
        if(GlobalVariablesManager.getInstance().getLong(CANCELLED+p.getClanId(),0)+BLOCK<=GameWorld.Millis)return false;
        p.sendPacket(M.IT_HAS_NOT_YET_BEEN_SEVEN_DAYS_SINCE_CANCELING_AN_AUCTION);return true;
    }
    /// <summary>Whether this character may bid in an auction at all; the reason why not is told.</summary>
    static bool MayBid(Player p,HallAuction? wanted)
    {
        if(p.getClan() is not {Level:>=2} clan||!p.isClanLeader()){p.sendPacket(M.ONLY_A_CLAN_LEADER_WHOSE_CLAN_IS_OF_LEVEL_2_OR_HIGHER_IS_ALLOWED_TO_PARTICIPATE_IN_A_CLAN_HALL_AUCTION);return false;}
        if(clan.DissolveAt>GameWorld.Millis){p.sendPacket(M.YOU_DO_NOT_MEET_THE_REQUIREMENTS_TO_PARTICIPATE_IN_AN_AUCTION);return false;}
        if(wanted==null){p.sendMessage("Invalid auction!");return false;}
        if(clan.Hideout>0||HallAuctions.Own.With(clan) is {} other&&other!=wanted){p.sendPacket(M.SINCE_YOU_HAVE_ALREADY_SUBMITTED_A_BID_YOU_ARE_NOT_ALLOWED_TO_PARTICIPATE_IN_ANOTHER_AUCTION_AT_THIS_TIME);return false;}
        return true;
    }
    static (string,object)[] Facts(HallAuction a)
    {
        var h=Of(a);long left=a.Ends-GameWorld.Millis;
        return [("AGIT_NAME",h.getName()),("OWNER_PLEDGE_NAME",a.SellerClan),("AGIT_OWNER_PLEDGE_NAME",a.SellerClan),("OWNER_PLEDGE_MASTER",a.SellerName),("AGIT_SIZE",h.getGrade()*10),("AGIT_LEASE",h.getLease()),("AGIT_LOCATION",h.getLocation()),
            ("AGIT_AUCTION_END",At(a.Ends)),("AGIT_AUCTION_REMAIN",left/3600000+" hours "+left/60000%60+" minutes"),("AGIT_AUCTION_MINBID",a.Floor),("AGIT_AUCTION_COUNT",a.Bids.Count),("AGIT_AUCTION_BIDCOUNT",a.Bids.Count),
            ("AGIT_AUCTION_DESC",a.Description.Length==0?h.getDesc():a.Description)];
    }
    internal static bool Run(Player p,Npc n,string verb,string[] w,string command)
    {
        if(Busy(n)){Page(p,n,"auction-busy");return true;}
        var auctions=HallAuctions.Own;var clan=p.getClan();
        var own=ClanHallTable.getInstance().Of(clan) is {Contested:false} h?h:null;
        string val=w.Length>1?w[1]:"";
        HallAuction? named=int.TryParse(val,out int number)?auctions.Get(number):null;
        bool may=p.hasAccess(ClanAccess.HALL_AUCTION);
        switch(verb)
        {
            case "start":Stewards.Greet(p,n);return true;
            case "list":List(p,n,Math.Max(1,number));return true;
            case "location":
                var region=MapRegionData.getInstance().getMapRegion(p.X,p.Y);
                Page(p,n,"location",("location",region?.Town??"Aden Castle Town"),("LOCATION",region?.LocId switch{911=>"GLUDIN",912=>"GLUDIO",916=>"DION",918=>"GIRAN",1537=>"RUNE",1538=>"GODARD",1714=>"SCHUTTGART",_=>"ADEN"}),("AGIT_LINK_BACK",Back(n,"start")));return true;
            case "bidding":
                if(named==null)p.sendMessage("Invalid auction!");
                else Page(p,n,"AgitAuctionInfo",[..Facts(named),("AGIT_LINK_BACK",Back(n,"list")),("AGIT_LINK_BIDLIST",Back(n,"bidlist "+named.Hall)),("AGIT_LINK_RE",Back(n,"bid1 "+named.Hall))]);
                return true;
            case "bidlist":
                if((val==""?auctions.With(clan):named) is not {} shown)return true;
                Page(p,n,"AgitBidderList",("AGIT_LIST",string.Concat(shown.Bids.Select(b=>$"<tr><td>{b.ClanName}</td><td>{b.Name}</td><td>{At(b.At,"yyyy'/'M'/'d")}</td></tr>"))),("AGIT_LINK_BACK",Back(n,"selectedItems")),("x",val));return true;
            case "bid1":
                if(!MayBid(p,named))return true;
                Page(p,n,"AgitBid1",("AGIT_LINK_BACK",Back(n,"bidding "+val)),("PLEDGE_ADENA",clan!.getWarehouse().getAdena()),("AGIT_AUCTION_MINBID",named!.Of(clan)?.Amount??named.Floor),("npc_%objectId%_bid",$"npc_{n.ObjectId}_bid {val}"));return true;
            case "bid":
                if(!MayBid(p,named))return true;
                if(w.Length<3||!long.TryParse(w[2],out long amount)||amount<=0){p.sendMessage("Invalid bid!");return true;}
                auctions.Bid(named!,p,Math.Min(amount,Inventory.MAX_ADENA));return true;
            case "selecteditems":
                if(clan==null)p.sendPacket(M.YOU_DO_NOT_MEET_THE_REQUIREMENTS_TO_PARTICIPATE_IN_AN_AUCTION);
                else if(clan.Hideout==0&&auctions.With(clan) is {} mine)Page(p,n,"AgitBidInfo",[..Facts(mine),("AGIT_AUCTION_MYBID",mine.Of(clan)!.Amount),("AGIT_LINK_BACK",Back(n,"start"))]);
                else if(auctions.Get(clan.Hideout) is {} selling)Page(p,n,"AgitSaleInfo",[..Facts(selling),("AGIT_LINK_BACK",Back(n,"start")),("id",selling.Hall)]);
                else if(own!=null)Page(p,n,"AgitInfo",("AGIT_NAME",own.getName()),("AGIT_OWNER_PLEDGE_NAME",clan.Name),("OWNER_PLEDGE_MASTER",clan.getLeaderName()),("AGIT_SIZE",own.getGrade()*10),("AGIT_LEASE",own.getLease()),("AGIT_LOCATION",own.getLocation()),("AGIT_LINK_BACK",Back(n,"start")));
                else p.sendPacket(M.THERE_ARE_NO_OFFERINGS_I_OWN_OR_I_MADE_A_BID_FOR);
                return true;
            case "cancelbid":
                if(auctions.With(clan) is {} left){long put=left.Of(clan)!.Amount;Page(p,n,"AgitBidCancel",("AGIT_BID",put),("AGIT_BID_REMAIN",(long)(put*.9)),("AGIT_LINK_BACK",Back(n,"selectedItems")));}
                return true;
            // Like bidding, stepping back is for the leader: everybody else would cost the clan a tenth.
            case "docancelbid":
                if(p.isClanLeader()&&auctions.With(clan) is {} given){auctions.Withdraw(given,given.Of(clan)!);p.sendPacket(M.YOU_HAVE_CANCELED_YOUR_BID);}
                return true;
            case "rebid":
                if(!may)Page(p,n,"not_authorized");
                else if(auctions.With(clan) is {} again)Page(p,n,"AgitBid2",("AGIT_AUCTION_BID",again.Of(clan)!.Amount),("AGIT_AUCTION_MINBID",again.Floor),("AGIT_AUCTION_END",At(again.Ends)),("AGIT_LINK_BACK",Back(n,"selectedItems")),("npc_%objectId%_bid1",$"npc_{n.ObjectId}_bid1 {again.Hall}"));
                return true;
            case "sale":
                if(!may)Page(p,n,"not_authorized");
                else if(!CancelledLately(p)&&own!=null)Page(p,n,"AgitSale1",("AGIT_DEPOSIT",own.getDeposit()),("AGIT_PLEDGE_ADENA",clan!.getWarehouse().getAdena()),("AGIT_LINK_BACK",Back(n,"selectedItems")));
                return true;
            case "sale2":if(own!=null)Page(p,n,"AgitSale2",("AGIT_LAST_PRICE",own.getLease()),("AGIT_LINK_BACK",Back(n,"sale")));return true;
            case "auction":
                if(!may||val==""||own==null)return true;
                if(number is not (1 or 3 or 7)){p.sendMessage("Invalid auction duration!");return true;}
                if(w.Length<3||!long.TryParse(w[2],out long floor)||floor<=0){p.sendMessage("Invalid bid!");return true;}
                var parts=command.Split(' ',4);
                var draft=Pending[own.getId()]=HallAuctions.Draft(own,clan!,number,Math.Min(floor,Inventory.MAX_ADENA),parts.Length<4?"":parts[3].Replace("<","").Replace(">","").Trim());
                Page(p,n,"AgitSale3",("x",val),("AGIT_AUCTION_END",At(draft.Ends)),("AGIT_AUCTION_MINBID",draft.Floor),("AGIT_AUCTION_MIN",draft.Floor),("AGIT_AUCTION_DESC",draft.Description.Length==0?own.getDesc():draft.Description),("AGIT_LINK_BACK",Back(n,"sale2")));return true;
            case "confirmauction":
                if(!may||own==null||CancelledLately(p))return true;
                if(!Pending.TryGetValue(own.getId(),out var ready)||ready.Seller!=clan!.Id)p.sendMessage("Invalid auction");
                else if(auctions.Confirm(ready,p))Pending.Remove(own.getId());
                return true;
            case "cancelauction":
                if(!may)Page(p,n,"not_authorized");else if(own!=null)Page(p,n,"AgitSaleCancel",("AGIT_DEPOSIT",own.getDeposit()),("AGIT_LINK_BACK",Back(n,"selectedItems")));
                return true;
            case "docancelauction":
                if(may&&own!=null&&auctions.Get(own.getId()) is {} stopped)
                {
                    auctions.Cancel(stopped);GlobalVariablesManager.getInstance().set(CANCELLED+p.getClanId(),GameWorld.Millis);p.sendMessage("Your auction has been canceled");
                }
                return true;
        }
        return false;
    }
    static void List(Player p,Npc n,int page)
    {
        var all=HallAuctions.Own.All;
        var links=string.Concat(Enumerable.Range(1,(all.Count+PER_PAGE-1)/PER_PAGE).Select(i=>$"<td><center><a action=\"bypass -h npc_{n.ObjectId}_list {i}\"> Page {i} </a></center></td>"));
        var rows=string.Concat(all.Skip((page-1)*PER_PAGE).Take(PER_PAGE).Select(a=>$"<tr><td>{Of(a).getLocation()}</td><td><a action=\"bypass -h npc_{n.ObjectId}_bidding {a.Hall}\">{Of(a).getName()}</a></td><td>{At(a.Ends,SHORT)}</td><td>{a.Floor}</td></tr>"));
        Page(p,n,"AgitAuctionList",("AGIT_LINK_BACK",Back(n,"start")),("itemsField",$"<table width=280 border=0><tr>{links}</tr></table><table width=280 border=0>{rows}</table>"));
    }
}
