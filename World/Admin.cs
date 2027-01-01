namespace HighFiveWorld;
using System.Globalization;
using M=SystemMessageId;
/// <summary>One staff command: its words without the leading "admin_".</summary>
internal sealed class Call(Player gm,string line)
{
    internal readonly Player GM=gm;
    internal readonly string Line=line;
    internal readonly string[] Words=line.Split(' ',StringSplitOptions.RemoveEmptyEntries);
    internal string Name=>Words[0];
    internal int Count=>Words.Length-1;
    internal string Rest=>Line.Length>Name.Length?Line[(Name.Length+1)..].Trim():"";
    /// <summary>The n-th argument, from 1.</summary>
    internal string? Arg(int n)=>n<Words.Length?Words[n]:null;
    internal int? Int(int n)=>int.TryParse(Arg(n),NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out int v)?v:null;
    internal long? Long(int n)=>long.TryParse(Arg(n),NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out long v)?v:null;
    /// <summary>The words after the n-th argument, from the n-th on.</summary>
    internal string From(int n)=>string.Join(' ',Words.Skip(n));
    /// <summary>A named argument: "page=3".</summary>
    internal string? Named(string key)=>Words.Skip(1).FirstOrDefault(w=>w.StartsWith(key+"=",StringComparison.Ordinal))?[(key.Length+1)..];
    internal int Named(string key,int fallback)=>int.TryParse(Named(key),out int v)?v:fallback;
    internal int Page=>Math.Max(0,Named("page",0));
    internal WorldObject? Aim=>GM.Aim()??GM.getTarget();
    internal Player? Target=>GM.getTarget() as Player;
    internal bool Say(string text){Access.Note(GM,text);return true;}
    internal bool Tell(M id){GM.sendPacket(id);return true;}
    internal bool Show(string file,params (string Key,object Value)[] values)=>Admin.Show(GM,file,values);
}
/// <summary>The staff commands, typed as //command or pressed in the staff pages.</summary>
internal static partial class Admin
{
    const string PREFIX="admin_";
    // Built on first use: the groups lie in several files and use tables whose order of creation is not fixed.
    static readonly Lazy<Dictionary<string,(Func<Call,bool> Do,string? Usage)>> table=new(Build);
    static Dictionary<string,(Func<Call,bool> Do,string? Usage)> all=>table.Value;
    static Dictionary<string,(Func<Call,bool>,string?)> Build()
    {
        var made=new Dictionary<string,(Func<Call,bool>,string?)>(StringComparer.OrdinalIgnoreCase);
        // A handler answers false when the words make no sense. The staff member then sees how to write the command.
        void On(string names,string? usage,Func<Call,bool> run){foreach(string n in names.Split(' '))made.Add(n,(run,usage));}
        Menus(On);Places(On);Holds(On);Goods(On);People(On);Skilled(On);Sights(On);Order(On);Events(On);Ground(On);Cursed(On);Means(On);Actors(On);Faces(On);Drawn(On);Fenced(On);Doorstep(On);Afresh(On);Census(On);Benches(On);Shows(On);
        return made;
    }
    delegate void Register(string names,string? usage,Func<Call,bool> run);
    internal static IReadOnlyCollection<string> Names=>all.Keys;
    /// <summary>Runs a command for a staff member. Anyone else is ignored.</summary>
    internal static bool Run(Player p,string command)
    {
        if(!p.isGM()||!command.StartsWith(PREFIX,StringComparison.Ordinal))return false;
        string line=command[PREFIX.Length..].Trim();if(line.Length==0)return false;
        string name=line.Split(' ')[0];
        if(!all.ContainsKey(name)){Access.Note(p,$"The command '{name}' does not exist!");return false;}
        if(!Access.May(p,name)){Access.Note(p,"You don't have the access rights to use this command!");return false;}
        if(!Access.Confirms(name)){Do(p,line);return true;}
        p.Ask(new SystemMessage(M.S1_3).addString($"Are you sure you want execute command '{name}' ?"),0,0,yes=>{if(yes&&Access.May(p,name))Do(p,line);});
        return true;
    }
    /// <summary>Runs a command another command leads to. The right to it is still needed.</summary>
    static bool Also(Player p,string line){if(!Access.May(p,line.Split(' ')[0]))return Said(p,"You don't have the access rights to use this command!");Do(p,line);return true;}
    static bool Said(Player p,string text){Access.Note(p,text);return true;}
    static void Do(Player p,string line)
    {
        var call=new Call(p,line);var (run,usage)=all[call.Name];
        Java.LOGGER.info($"GM {p.getName()} [{p.ObjectId}] uses //{line} on {p.getTarget()?.getName()??"no target"}");
        if(!run(call)&&usage!=null)Access.Note(p,usage);
    }
    internal static bool Show(Player p,string file,params (string Key,object Value)[] values)
    {
        var html=new NpcHtmlMessage();
        if(HtmCache.getInstance().getHtm(p,"data/html/admin/"+file) is not {} text)html.setHtml("<html><body>My text is missing:<br>data/html/admin/"+file+"</body></html>");
        else{html.setHtml(text);foreach(var (key,value) in values)html.replace("%"+key+"%",value);}
        p.sendPacket(html);return true;
    }
    static bool Html(Player p,string text){var html=new NpcHtmlMessage();html.setHtml(text);p.sendPacket(html);return true;}
    /// <summary>One page of rows and the bar that leads to the others.</summary>
    internal static (T[] Rows,string Pager) Page<T>(IReadOnlyList<T> all,int per,int page,string link)
    {
        int pages=Math.Max(1,(all.Count+per-1)/per);page=Math.Clamp(page,0,pages-1);
        var rows=all.Skip(page*per).Take(per).ToArray();
        if(pages==1)return (rows,"");
        string Go(string text,int to,bool on)=>$"<td align=center width=90>{(on?$"<a action=\"{link} page={to}\">{text}</a>":text)}</td>";
        return (rows,$"<center><table width=270 cellspacing=0><tr>{Go("Prev",page-1,page>0)}<td align=center width=90>Page {page+1} / {pages}</td>{Go("Next",page+1,page<pages-1)}</tr></table></center>");
    }
    static string Button(string text,string command,int width=75,int height=21)
        =>$"<button value=\"{text}\" action=\"bypass -h admin_{command}\" width={width} height={height} back=\"L2UI_CT1.Button_DF_Down\" fore=\"L2UI_CT1.Button_DF\">";
    /// <summary>The player a command is about: the first word after it, or the target.</summary>
    static Player? Whom(Call c,int word=1)
    {
        if(c.Arg(word) is {} name)
        {
            if((c.Int(word) is {} id?World.getPlayer(id):World.getPlayer(name)) is {} named)return named;
            c.Tell(M.INCORRECT_NAME_PLEASE_TRY_AGAIN);return null;
        }
        if(c.Target is {} p)return p;
        c.Tell(M.INVALID_TARGET);return null;
    }
    static Player TargetOrSelf(Call c)=>c.Target??c.GM;
    static readonly DateTime epoch=DateTime.UnixEpoch;
    static string When(long millis)=>epoch.AddMilliseconds(millis).ToLocalTime().ToString("dd/MM/yyyy HH:mm",CultureInfo.InvariantCulture);

    /// <summary>Staff pages, server and staff status.</summary>
    static void Menus(Register On)
    {
        On("admin admin1",null,c=>c.Show("main_menu.htm"));
        On("admin2",null,c=>c.Show("game_menu.htm"));
        On("admin3",null,c=>c.Show("effects_menu.htm"));
        On("admin4",null,c=>c.Show("server_menu.htm"));
        On("admin5",null,c=>c.Show("mods_menu.htm"));
        On("admin6",null,c=>c.Show("char_menu.htm"));
        On("admin7",null,c=>c.Show("gm_menu.htm"));
        On("config_server",null,c=>c.Show("server_menu.htm"));
        On("help",null,c=>c.Show("help.htm"));
        On("gmliston",null,c=>{c.GM.Listed=true;c.Say("Registered into GM list.");return c.Show("gm_menu.htm");});
        On("gmlistoff",null,c=>{c.GM.Listed=false;c.Say("Removed from GM list.");return c.Show("gm_menu.htm");});
        On("silence",null,c=>
        {
            bool on=c.GM.P.BlockAll=!c.GM.P.BlockAll;c.Tell(on?M.MESSAGE_REFUSAL_MODE:M.MESSAGE_ACCEPTANCE_MODE);
            return c.Show("gm_menu.htm");
        });
        On("diet",null,c=>Switch(c,()=>c.GM.P.Diet,v=>{c.GM.P.Diet=v;c.GM.Changed();},"Diet mode"));
        On("tradeoff",null,c=>Switch(c,()=>c.GM.NoTrade,v=>c.GM.NoTrade=v,"Trade refusal"));
        On("saveolymp",null,c=>{GameWorld.Current.SaveRequested=true;return c.Say("Olympiad system saved.");});
        On("endolympiad",null,c=>{Olympiad.Current.EndRound();return c.Say("Heroes formed.");});
        On("sethero",null,c=>
        {
            var p=TargetOrSelf(c);p.setHero(!p.isHero());p.broadcastUserInfo();
            return c.Say(p.getName()+(p.isHero()?" is a hero now.":" is no hero any more."));
        });
        On("rec","Usage: //rec number",c=>
        {
            if(!int.TryParse(c.Arg(1),out int points))return false;
            var p=TargetOrSelf(c);Esteem.Set(p,points);p.sendMessage("A GM changed your Recommend points to "+p.P.Esteem);return true;
        });
        On("givehero",null,c=>
        {
            var p=TargetOrSelf(c);
            if(!Heroes.IsNamed(p.ObjectId))return c.Say("This player cannot claim the hero status.");
            Heroes.Claim(p);return true;
        });
        On("html","Usage: //html path",c=>c.Arg(1) is {} path&&(Path.IsPathRooted(path)?c.Say("Incorrect path."):c.Show(path)));
        On("loadhtml","Usage: //loadhtml path",c=>
        {
            if(c.Arg(1) is not {} path)return false;
            if(Path.IsPathRooted(path))return c.Say("Incorrect path.");
            return Html(c.GM,HtmCache.getInstance().getHtm(c.GM,path)??"<html><body>My text is missing:<br>"+path+"</body></html>");
        });
        On("commands",null,c=>
        {
            var (rows,pager)=Page(Names.Where(n=>Access.May(c.GM,n)).Order().ToArray(),20,c.Page,"bypass -h admin_commands");
            return c.Show("help/commands.htm",("pages",pager),("list",string.Concat(rows.Select(n=>$"<tr><td width=130><font color=\"LEVEL\">{n}</font></td><td width=140>{all[n].Usage?.Replace("<","&lt;").Replace(">","&gt;")}</td></tr>"))));
        });
        On("gm",null,c=>
        {
            var p=c.GM;p.P.AccessLevel=0;p.Listed=false;p.Hiding=false;p.setInvul(false);p.setInvisible(false);
            c.GM.sendMessage("You no longer have GM status.");p.Changed();GameWorld.Current.Refresh(p);return true;
        });
        On("gmchat gmchat_menu",null,c=>
        {
            if(c.Rest.Length>0)foreach(var p in Access.OnDuty(true).ToArray())p.Post(Wired.Plain(ServerPackets.SAY2,0,9,c.GM.getName(),-1,c.Rest));
            return c.Name.EndsWith("_menu",StringComparison.Ordinal)?c.Show("gm_menu.htm"):true;
        });
        On("snoop",null,c=>
        {
            var on=c.Arg(1) is {} name?World.getPlayer(name):null;on??=c.Target;
            if(on==null)return c.Tell(c.GM.getTarget()==null?M.SELECT_TARGET:M.INVALID_TARGET);
            Access.Snoop(c.GM,on);return true;
        });
        On("online",null,c=>
        {
            var on=World.getPlayers();int calm=on.Count(p=>p.isInsideZone(ZoneId.PEACE));
            foreach(string line in new[]{"Online Player Report","Total count: "+on.Count,"Total online: "+on.Count(p=>p.isOnline()),"In peace zone: "+calm,"Not in peace zone: "+(on.Count-calm),
                "In instances: "+on.Count(p=>p.getInstanceId()>0),"In combat: "+on.Count(p=>p.isInCombat()||p.isInsideZone(ZoneId.PVP)||p.isInsideZone(ZoneId.SIEGE))})c.Say(line);
            return true;
        });
        On("serverinfo",null,Info);
        On("server_shutdown","Usage: //server_shutdown <seconds>",c=>Close(c,false));
        On("server_restart","Usage: //server_restart <seconds>",c=>Close(c,true));
        On("server_abort",null,c=>c.Say(Closing.Abort()?"The shutdown was aborted.":"No shutdown is under way."));
        On("announce announce_crit announce_screen",null,c=>
        {
            if(c.Rest.Length==0)c.Say("Syntax: //announce <text to announce here>");
            else if(c.Name=="announce_screen")foreach(var p in World.getPlayers())p.sendPacket(new ExShowScreenMessage(c.Rest,10000));
            else{var line=Bulletins.Line(c.Rest+(GeneralConfig.GM_ANNOUNCER_NAME?$" [{c.GM.getName()}]":""),c.Name=="announce_crit");foreach(var p in World.getPlayers())p.Post(line);}
            return c.Show("gm_menu.htm");
        });
        On("announces",null,c=>{Bulletins.Manage(c.GM,c.Words[1..]);return true;});
        On("msg","Command format: //msg <SYSTEM_MSG_ID>",c=>
        {
            if(c.Int(1) is not {} id||!Enum.IsDefined((M)id))return false;
            return c.Tell((M)id);
        });
        On("msgx","Command format: //msgx <SYSTEM_MSG_ID> [item:Id] [skill:Id] [npc:Id] [zone:x,y,x] [castle:Id] [str:'text']",c=>
        {
            if(c.Count<2||c.Int(1) is not {} id||!Enum.IsDefined((M)id))return false;
            var m=new SystemMessage((M)id);
            foreach(System.Text.RegularExpressions.Match w in System.Text.RegularExpressions.Regex.Matches(c.From(2),@"(\w+):(?:'([^']*)'|(\S+))"))
            {
                string kind=w.Groups[1].Value,text=w.Groups[2].Success?w.Groups[2].Value:w.Groups[3].Value;
                if(kind=="str"){m.addString(text);continue;}
                var n=text.Split(',').Select(t=>int.TryParse(t,out int v)?v:(int?)null).ToArray();
                if(n.Any(v=>v==null))return false;
                switch(kind)
                {
                    case "item":m.addItemName(n[0]!.Value);break;
                    case "skill":m.addSkillName(n[0]!.Value);break;
                    case "npc":m.addNpcName(n[0]!.Value);break;
                    case "castle":m.addCastleId(n[0]!.Value);break;
                    case "zone" when n.Length==3:m.addZoneName(n[0]!.Value,n[1]!.Value,n[2]!.Value);break;
                    default:return false;
                }
            }
            c.GM.sendPacket(m);return true;
        });
    }
    static bool Switch(Call c,Func<bool> now,Action<bool> set,string what)
    {
        bool to=c.Arg(1)?.ToLowerInvariant() switch{"on"=>true,"off"=>false,_=>!now()};
        set(to);c.Say(what+(to?" on.":" off."));return c.Show("gm_menu.htm");
    }
    static bool Info(Call c)
    {
        var m=GC.GetGCMemoryInfo();long used=GC.GetTotalMemory(false),most=m.TotalAvailableMemoryBytes;
        using var process=System.Diagnostics.Process.GetCurrentProcess();
        var on=World.getPlayers();var up=TimeSpan.FromMilliseconds(GameWorld.Now-GameWorld.Current.Started);
        int clock=GameTimeTaskManager.getInstance().getGameTime(),live=process.Threads.Count,pool=System.Threading.ThreadPool.ThreadCount;
        return c.Show("serverinfo.htm",("os_name",Environment.OSVersion.Platform),("os_ver",Environment.OSVersion.Version),("slots",on.Count),
            ("gameTime",$"{clock/60}:{clock%60:00}"),("dayNight",GameTimeTaskManager.getInstance().isNight()?"Night":"Day"),("geodata",GeoEngine.getInstance().Files>0?"Enabled":"Disabled"),
            ("serverTime",DateTime.Now.ToString("hh:mm tt",CultureInfo.InvariantCulture)),("serverUpTime",$"{up.Days} Days, {up.Hours} Hours, {up.Minutes} Minutes"),
            ("onlineAll",on.Count),("offlineTrade",0),("onlineGM",Access.OnDuty(true).Count()),("onlineReal",on.Count),
            ("usedMem",(used>>20)+" Mb"),("freeMem",((most-used)>>20)+" Mb"),("totalMem",(most>>20)+" Mb"),
            ("live",live),("nondaemon",live-pool),("daemon",pool),("peak",live),("totalstarted",System.Threading.ThreadPool.CompletedWorkItemCount),
            ("gcol",System.Runtime.GCSettings.LatencyMode),("colcount",GC.CollectionCount(0)),("coltime",(long)GC.GetTotalPauseDuration().TotalMilliseconds));
    }
    static bool Close(Call c,bool restart)
    {
        if(c.Int(1) is >0 and var seconds){Closing.Start(seconds,restart);return true;}
        int clock=GameTimeTaskManager.getInstance().getGameTime();var on=World.getPlayers();
        c.Show("shutdown.htm",("count",on.Count),("used",(GC.GetTotalMemory(false)>>20)+" Mb"),("time",$"{clock/60}:{clock%60:00}"));
        return c.Count==0;
    }
}
