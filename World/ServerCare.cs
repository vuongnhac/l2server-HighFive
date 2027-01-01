using System.Runtime.InteropServices;
using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>Blessings taken away by a cancel come back after a while (CancelReturn.ini).</summary>
internal static class CancelReturn
{
    internal static void Plan(Creature from,Creature to,IEnumerable<BuffInfo> gone)
    {
        if(!CancelReturnConfig.CANCEL_RETURN_ON||to is not Player p||from==to)return;
        if(p.InOlympiad&&!CancelReturnConfig.CANCEL_RETURN_PLAYER_OLYS)return;
        if(!(from.asPlayer()!=null?CancelReturnConfig.CANCEL_RETURN_PLAYER:from is Npc&&CancelReturnConfig.CANCEL_RETURN_MOB))return;
        var lost=gone.Where(b=>!b.getSkill().isDebuff()).ToArray();
        if(lost.Length==0)return;
        ThreadPool.schedule(()=>
        {
            if(!p.Present||p.isDead())return;
            foreach(var b in lost)
                if(b.Until>GameWorld.Now&&p.Effects.getBuffInfoBySkillId(b.getSkill().getId())==null)p.Effects.Add(new(b.getEffector(),p,b.getSkill(),b.Until){Effects=b.Effects});
        },CancelReturnConfig.TIME_TO_RETURN);
    }
}
/// <summary>Nobody breathes under water for ever (Player.checkWaterState).</summary>
internal static class Lungs
{
    const int GAUGE=2,BREATH=60000;
    internal static void Tick(Player p)
    {
        bool under=GeneralConfig.ALLOW_WATER&&!p.isDead()&&p.isInsideZone(ZoneId.WATER);
        if(!under)
        {
            if(p.AirUntil!=0){p.AirUntil=0;p.Post(Packets.SetupGauge(p.ObjectId,GAUGE,0,0));}
            return;
        }
        if(p.AirUntil==0)
        {
            int air=(int)p.Effects.Modify("breath",BREATH);
            p.AirUntil=GameWorld.Now+air;p.Post(Packets.SetupGauge(p.ObjectId,GAUGE,air,air));return;
        }
        if(GameWorld.Now<p.AirUntil)return;
        p.AirUntil=GameWorld.Now+1000;
        int hurt=Math.Max(1,(int)(p.getMaxHp()/100));
        p.reduceCurrentHp(hurt,null,null);
        p.sendPacket(new SystemMessage(M.YOU_HAVE_TAKEN_S1_DAMAGE_BECAUSE_YOU_WERE_UNABLE_TO_BREATHE).addInt(hurt));
    }
}
/// <summary>What the settings have to say to, or ask of, somebody who enters or wants to.</summary>
internal static class Doorway
{
    const int BATTLEFIELD=20,TWILIGHT=49991,WIND=49992;
    const long GONE=3600_000;
    static readonly HashSet<string> walker=["USESKILL","USEITEM","BUYITEM","SELLITEM","SAVEITEM","LOADITEM","MSG","DELAY","LABEL","JMP","CALL","RETURN","MOVETO","NPCSEL","NPCDLG","DLGSEL","CHARSTATUS","POSOUTRANGE","POSINRANGE","GOHOME","SAY","EXIT",
        "PAUSE","STRINDLG","STRNOTINDLG","CHANGEWAITTYPE","FORCEATTACK","ISMEMBER","REQUESTJOINPARTY","REQUESTOUTPARTY","QUITPARTY","MEMBERSTATUS","CHARBUFFS","ITEMCOUNT","FOLLOWTELEPORT"];
    /// <summary>A whisper that is a command for a well known bot program.</summary>
    internal static bool Bot(Player p,string text)
    {
        if(!WalkerBotProtectionConfig.L2WALKER_PROTECTION||!walker.Any(c=>text.StartsWith(c,StringComparison.Ordinal)))return false;
        Penalties.Illegal(p,$"Client Emulator Detect: {p.getName()} using L2Walker.");return true;
    }
    internal static void Entered(Player p)
    {
        p.StartXp=p.getExp();
        if(ServerConfig.SERVER_RESTART_SCHEDULE_ENABLED&&ServerConfig.SERVER_RESTART_SCHEDULE_MESSAGE&&GameWorld.Current.Service<Restarts>().Next is {} next)
            p.Post(Wire.Packet((int)ServerPackets.SAY2,0,BATTLEFIELD,"[SERVER]",-1,$"Next restart is scheduled at {next}."));
        if(ScreenWelcomeMessageConfig.WELCOME_MESSAGE_ENABLED)p.sendPacket(new ExShowScreenMessage(ScreenWelcomeMessageConfig.WELCOME_MESSAGE_TEXT,ScreenWelcomeMessageConfig.WELCOME_MESSAGE_TIME));
        Inspect(p);
        if(GeneralConfig.SERVER_NEWS&&!Boards.HasNotice(p)&&HtmCache.getInstance().getHtm(p,"data/html/servnews.htm") is {} news)p.sendPacket(new NpcHtmlMessage(1,news));
    }
    /// <summary>Gear improved beyond what any scroll allows is taken away.</summary>
    internal static bool Inspect(Player p,ItemStack? only=null)
    {
        if(!PlayerConfig.OVER_ENCHANT_PROTECTION||p.isGM())return false;
        var found=p.P.Bag.Items.Where(i=>(only==null||i==only)&&i.T is {Equipable:true} t&&i.Enchant>Admin.Ceiling(t).Most).ToArray();
        if(found.Length==0)return false;
        foreach(var i in found){Java.LOGGER.info($"Over-enchanted (+{i.Enchant}) {i.Id} has been removed from {p.getName()}");p.P.Bag.Take(i,i.Count);}
        p.Changed();
        string how=Settings.Text("Player.ini","OverEnchantPunishment","JAIL").Trim().ToUpperInvariant();
        if(how!="NONE")
        {
            p.sendMessage("[Server]: You have over-enchanted items!");p.sendMessage("[Server]: Respect our server rules.");
            p.sendPacket(new ExShowScreenMessage("You have over-enchanted items!",6000));Penalties.Illegal(p,p.getName()+" has over-enchanted items.",how);
        }
        return true;
    }
    /// <summary>Mounts everybody may call, when the settings give them away.</summary>
    internal static IEnumerable<Skill> Mounts()
    {
        if(FreeMountsConfig.ENABLE_FREE_STRIDER&&SkillData.getInstance().getSkill(TWILIGHT,1) is {} strider)yield return strider;
        if(FreeMountsConfig.ENABLE_FREE_WYVERN&&SkillData.getInstance().getSkill(WIND,1) is {} wyvern)yield return wyvern;
    }
    /// <summary>The page for somebody whose address already has as many characters here as it may.</summary>
    internal static byte[]? Crowded(string address)
    {
        if(DualboxCheckConfig.Most(DualboxCheckConfig.DUALBOX_CHECK_MAX_PLAYERS_PER_IP,address) is not {} most)return null;
        if(GameWorld.Current.Everyone.Count(p=>p.Address==address&&!p.Hunts&&(!p.Detached||DualboxCheckConfig.DUALBOX_COUNT_OFFLINE_TRADERS))<most)return null;
        var page=new NpcHtmlMessage();page.setFile(null,"data/html/mods/IPRestriction.htm");page.replace("%max%",most);return page.Encode();
    }
    /// <summary>An hour after a death that nobody undid the character leaves.</summary>
    internal static void Watch()
    {
        if(!PlayerConfig.DISCONNECT_AFTER_DEATH)return;
        foreach(var p in GameWorld.Current.Everyone.Where(p=>!p.Kicked&&p.isDead()&&p.DiedAt>0&&GameWorld.Now-p.DiedAt>=GONE).ToArray())
        {
            p.sendMessage("60 min. have passed after the death of your character, so you were disconnected from the game.");Access.Kick(p);
        }
    }
}
/// <summary>Restarts by the clock, and before the machine is overwhelmed (ServerRestartManager, PrecautionaryRestartManager).</summary>
internal sealed class Restarts
{
    const int WARNING=600;
    internal string? Next {get;private set;}
    internal void Open()
    {
        if(ServerConfig.SERVER_RESTART_SCHEDULE_ENABLED)Plan();
        if(ServerConfig.PRECAUTIONARY_RESTART_ENABLED)
        {
            int every=Math.Max(1000,ServerConfig.PRECAUTIONARY_RESTART_DELAY);
            ThreadPool.scheduleAtFixedRate(Look,every,every);
        }
    }
    void Plan()
    {
        var now=DateTimeOffset.FromUnixTimeMilliseconds(GameWorld.Millis).LocalDateTime;
        if(ServerConfig.Soonest(now) is not {} at){Java.LOGGER.info("The scheduled server restart config is not set properly, please correct it!");return;}
        Next=ServerConfig.Days.Count is 0 or 7?at.ToString("HH:mm"):at.ToString("MMMM d",System.Globalization.CultureInfo.InvariantCulture)+(at.Day switch{1 or 21 or 31=>"st",2 or 22=>"nd",3 or 23=>"rd",_=>"th"})+at.ToString(" HH:mm");
        int warn=Math.Max(0,ServerConfig.SERVER_RESTART_SCHEDULE_COUNTDOWN);
        ThreadPool.schedule(()=>Closing.Start(warn,true),Math.Max(0,(long)(at-now).TotalMilliseconds-warn*1000L));
    }
    /// <summary>Nobody is thrown out of a siege, a match, an event or a fight with a boss.</summary>
    internal static bool Busy()=>CastleManager.getInstance().getCastles().Any(c=>c.getSiege().isInProgress())||FortManager.getInstance().getForts().Any(f=>f.getSiege().isInProgress())
        ||GameWorld.Current.Everyone.Any(p=>!p.Detached&&(p.InOlympiad||p.isOnEvent()||p.InstanceId!=0||p.getTarget() is Npc{T.Kind:"RaidBoss" or "GrandBoss"}));
    void Look()
    {
        if(Closing.Left!=null)return;
        string? why=ServerConfig.PRECAUTIONARY_RESTART_CPU&&Load.Processor() is var cpu&&cpu>ServerConfig.PRECAUTIONARY_RESTART_PERCENTAGE?"CPU":ServerConfig.PRECAUTIONARY_RESTART_MEMORY&&Load.Memory()>ServerConfig.PRECAUTIONARY_RESTART_PERCENTAGE?"Memory":null;
        if(why==null||Busy())return;
        Java.LOGGER.info($"PrecautionaryRestartManager: {why} usage over {ServerConfig.PRECAUTIONARY_RESTART_PERCENTAGE}%.");
        World.broadcastToAllOnlinePlayers("Server will restart in 10 minutes.");Closing.Start(WARNING,true);
    }
}
/// <summary>How hard the machine works, in percent.</summary>
internal static class Load
{
    static (ulong Idle,ulong All) last;
    [DllImport("kernel32.dll",SetLastError=true)] [return:MarshalAs(UnmanagedType.Bool)]
    static extern bool GetSystemTimes(out ulong idle,out ulong kernel,out ulong user);
    /// <summary>The share of the processor used since the last look. The first look knows nothing yet.</summary>
    internal static double Processor()
    {
        (ulong Idle,ulong All) now=default;
        try
        {
            // The time in the kernel counts the idle time too.
            if(OperatingSystem.IsWindows()){if(!GetSystemTimes(out ulong idle,out ulong kernel,out ulong user))return 0;now=(idle,kernel+user);}
            else if(File.Exists("/proc/stat")){var f=File.ReadLines("/proc/stat").First().Split(' ',StringSplitOptions.RemoveEmptyEntries).Skip(1).Take(8).Select(ulong.Parse).ToArray();now=(f[3]+f[4],f.Aggregate((a,b)=>a+b));}
            else return 0;
        }
        catch(Exception e) when(e is IOException or FormatException or IndexOutOfRangeException or UnauthorizedAccessException){return 0;}
        var before=last;last=now;
        return before.All==0||now.All<=before.All||now.Idle<before.Idle?0:100-100.0*(now.Idle-before.Idle)/(now.All-before.All);
    }
    /// <summary>What this server holds of the memory it may have.</summary>
    internal static double Memory()=>GC.GetGCMemoryInfo().TotalAvailableMemoryBytes is >0 and var all?100.0*Environment.WorkingSet/all:0;
}
/// <summary>Players report others as bots, and whoever is reported often enough is hindered (BotReportTable).</summary>
internal sealed class BotReports
{
    const int POINTS=7;
    internal sealed class Reporter{public int Left=POINTS;public long Last=long.MinValue/2;}
    static BotReports Own=>GameWorld.Current.Service<BotReports>();
    static Dictionary<int,Dictionary<int,long>> All=>GameWorld.Current.Save.BotReports;
    readonly Dictionary<int,Reporter> reporters=[];
    readonly Dictionary<string,long> addresses=[];
    long day;
    static readonly Table<(int Count,int Skill,int Level,int Message)[]> penalties=new(()=>
        [..System.Xml.Linq.XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","world","config","BotReportPunishments.xml")).Elements("punishment")
            .Select(e=>((int)e.Attribute("neededReportCount")!,(int)e.Attribute("skillId")!,(int?)e.Attribute("skillLevel")??1,(int?)e.Attribute("sysMessageId")??-1))]);
    /// <summary>The start of the day the points belong to. They come back at the hour the settings name.</summary>
    static long DayOf(long at)
    {
        var (hour,minute)=GeneralConfig.ReportReset;var when=DateTimeOffset.FromUnixTimeMilliseconds(at).LocalDateTime;var start=when.Date.AddHours(hour).AddMinutes(minute);
        return new DateTimeOffset(start>when?start.AddDays(-1):start).ToUnixTimeMilliseconds();
    }
    Reporter Of(int id)
    {
        long today=DayOf(GameWorld.Millis);
        if(today!=day)
        {
            // After a restart the day's reports still count.
            bool fresh=day==0;day=today;foreach(var r in reporters.Values)r.Left=POINTS;
            if(fresh)foreach(var (who,at) in All.Values.SelectMany(r=>r))if(at>today){if(!reporters.TryGetValue(who,out var r))reporters[who]=r=new();r.Left=Math.Max(0,r.Left-1);}
        }
        if(!reporters.TryGetValue(id,out var one))reporters[id]=one=new();return one;
    }
    internal static bool Report(Player p)
    {
        if(!GeneralConfig.BOTREPORT_ENABLE){p.sendMessage("This feature is disabled.");return false;}
        bool No(M why){p.sendPacket(why);return false;}
        if(p.getTarget() is not Creature c||c==p||c is not Player&&c is not Npc{T.Look:not null})return false;
        var bot=c as Player;
        if(c.isInsideZone(ZoneId.PEACE)||c.isInsideZone(ZoneId.PVP))return No(M.YOU_CANNOT_REPORT_A_CHARACTER_WHO_IS_IN_A_PEACE_ZONE_OR_A_BATTLEFIELD);
        if(bot?.InOlympiad==true)return No(M.THIS_CHARACTER_CANNOT_MAKE_A_REPORT_YOU_CANNOT_MAKE_A_REPORT_WHILE_LOCATED_INSIDE_A_PEACE_ZONE_OR_A_BATTLEFIELD_WHILE_YOU_ARE_AN_OPPOSING_CLAN_MEMBER_DURING_A_CLAN_WAR_OR_WHILE_PARTICIPATING_IN_THE_OLYMPIAD);
        if(bot?.getClan() is {} theirs&&p.getClan() is {} ours&&theirs.Wars.Contains(ours.Id))return No(M.YOU_CANNOT_REPORT_WHEN_A_CLAN_WAR_HAS_BEEN_DECLARED);
        if(bot!=null&&bot.getExp()==bot.StartXp)return No(M.YOU_CANNOT_REPORT_A_CHARACTER_WHO_HAS_NOT_ACQUIRED_ANY_EXP_AFTER_CONNECTING);
        if(All.ContainsKey(p.ObjectId))return No(M.YOU_HAVE_BEEN_REPORTED_AS_AN_ILLEGAL_PROGRAM_USER_AND_CANNOT_REPORT_OTHER_USERS);
        long now=GameWorld.Millis,rest=GeneralConfig.BOTREPORT_REPORT_DELAY;
        const M TWICE=M.THIS_CHARACTER_CANNOT_MAKE_A_REPORT_THE_TARGET_HAS_ALREADY_BEEN_REPORTED_BY_EITHER_YOUR_CLAN_OR_ALLIANCE_OR_HAS_ALREADY_BEEN_REPORTED_FROM_YOUR_CURRENT_IP;
        if(p.Address.Length>0&&Own.addresses.TryGetValue(p.Address,out long at)&&now-at<=rest)return No(TWICE);
        int key=bot?.ObjectId??-c.getId();var known=All.GetValueOrDefault(key);
        if(known?.ContainsKey(p.ObjectId)==true)return No(M.YOU_CANNOT_REPORT_THIS_PERSON_AGAIN_AT_THIS_TIME);
        if(known!=null&&!GeneralConfig.BOTREPORT_ALLOW_REPORTS_FROM_SAME_CLAN_MEMBERS&&p.getClan() is {} clan&&GameWorld.Current.Clans.Members(clan).Any(m=>known.ContainsKey(m.Id)))return No(TWICE);
        var me=Own.Of(p.ObjectId);
        if(me.Left<=0)return No(M.YOU_HAVE_USED_ALL_AVAILABLE_POINTS_POINTS_ARE_RESET_EVERYDAY_AT_NOON);
        if(now-me.Last<rest)
        {
            p.sendPacket(new SystemMessage(M.YOU_CAN_MAKE_ANOTHER_REPORT_IN_S1_MINUTE_S_YOU_HAVE_S2_POINTS_REMAINING_ON_THIS_ACCOUNT).addInt((int)((rest-(now-me.Last)+59999)/60000)).addInt(me.Left));return false;
        }
        if(known==null)All[key]=known=[];
        known[p.ObjectId]=now;me.Left--;me.Last=now;if(p.Address.Length>0)Own.addresses[p.Address]=now;
        GameWorld.Current.SaveRequested=true;
        p.sendPacket(new SystemMessage(M.C1_WAS_REPORTED_AS_A_BOT).addString(c.getName()));
        p.sendPacket(new SystemMessage(M.YOU_HAVE_USED_A_REPORT_POINT_ON_C1_YOU_HAVE_S2_POINTS_REMAINING_ON_THIS_ACCOUNT).addString(c.getName()).addInt(me.Left));
        if(bot!=null)foreach(var x in penalties.Value.Where(x=>x.Count==known.Count||x.Count<0&&-x.Count<=known.Count).OrderBy(x=>x.Count<0))
        {
            SkillData.getInstance().getSkill(x.Skill,x.Level)?.applyEffects(bot,bot);
            if(x.Message>0&&Enum.IsDefined((M)x.Message))bot.sendPacket((M)x.Message);
        }
        return true;
    }
}
