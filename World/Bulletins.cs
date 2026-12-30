using System.Globalization;
using HighFiveQuests;
using static Wire;
namespace HighFiveWorld;

internal enum NoticeKind {NORMAL,CRITICAL,EVENT,AUTO_NORMAL,AUTO_CRITICAL}
/// <summary>An announcement. Times are in milliseconds, a repeat of -1 never ends.</summary>
internal sealed class NoticeLine
{
    public int Id {get;set;}
    public NoticeKind Kind {get;set;}
    public string Author {get;set;}="";
    public string Text {get;set;}="";
    public int First {get;set;}
    public int Every {get;set;}
    public int Repeat {get;set;}
    internal bool Auto=>Kind is NoticeKind.AUTO_NORMAL or NoticeKind.AUTO_CRITICAL;
}
/// <summary>What the server tells everybody: at login, on the hour of the staff or again and again (AnnouncementsTable).</summary>
internal sealed class Bulletins
{
    const int ANNOUNCEMENT=10,CRITICAL=18,PER_PAGE=8,SHORTEST=10;
    const string DIR="data/html/admin/announces-";
    readonly Dictionary<int,ScheduledFuture> clocks=[];
    static Bulletins Own=>GameWorld.Current.Service<Bulletins>();
    static List<NoticeLine> All=>GameWorld.Current.Save.Announcements;
    internal static byte[] Line(string text,bool critical=false,string to="")=>Packet((int)ServerPackets.SAY2,0,critical?CRITICAL:ANNOUNCEMENT,to,-1,text);
    internal static void Entered(Player p){foreach(var n in All.Where(n=>!n.Auto))p.Post(Line(n.Text,n.Kind==NoticeKind.CRITICAL,p.getName()));}
    internal static void Start(){foreach(var n in All.Where(n=>n.Auto))Restart(n);}
    static void Restart(NoticeLine n)
    {
        Stop(n);int left=n.Repeat;
        void Run()
        {
            if(left==0)return;
            foreach(string line in n.Text.Split('\n'))World.broadcastToAllOnlinePlayers(line.TrimEnd('\r'),n.Kind==NoticeKind.AUTO_CRITICAL);
            if(left>0)left--;
            Own.clocks[n.Id]=ThreadPool.schedule(Run,n.Every);
        }
        Own.clocks[n.Id]=ThreadPool.schedule(Run,n.First);
    }
    static void Stop(NoticeLine n){if(Own.clocks.Remove(n.Id,out var clock))clock.cancel(false);}
    static void Changed()=>GameWorld.Current.SaveRequested=true;
    static bool Page(Player p,string file,params (string Key,string Value)[] fields)
    {
        string html=HtmCache.getInstance().getHtm(p,DIR+file+".htm")??"";
        foreach(var (key,value) in fields)html=html.Replace($"%{key}%",value);
        return Boards.Send(p,html);
    }
    static bool Card(Player p,string file,NoticeLine n)=>Page(p,file,("id",n.Id.ToString()),("type",n.Kind.ToString()),("initial",(n.Auto?n.First/1000:0).ToString()),("delay",(n.Auto?n.Every/1000:0).ToString()),
        ("repeat",(n.Auto?n.Repeat:0).ToString()),("author",n.Author),("content",n.Text));
    static int? Whole(string word)=>int.TryParse(word,NumberStyles.None,CultureInfo.InvariantCulture,out int n)&&n<=int.MaxValue/1000?n:null;
    /// <summary>//announces list|add|edit|remove|restart|show</summary>
    internal static bool Manage(Player p,string[] words)
    {
        bool Say(string text){Access.Note(p,text);return false;}
        NoticeLine? At(int i)=>words.Length>i&&Whole(words[i]) is {} id?All.Find(n=>n.Id==id):null;
        bool List(int page)
        {
            const string button="width=\"60\" height=\"21\" back=\"L2UI_CT1.Button_DF_Down\" fore=\"L2UI_CT1.Button_DF\"";
            string Do(NoticeLine n,string what)=>$"<td width=60><button action=\"bypass -h admin_announces {what.ToLowerInvariant()} {n.Id}\" value=\"{what}\" {button}></td>";
            var (rows,pager)=Admin.Page(All.OrderBy(n=>n.Id).ToArray(),PER_PAGE,page,"bypass admin_announces list");
            return Page(p,"list",("pages",pager),("announcements",string.Concat(rows.Select(n=>$"<tr><td width=5></td><td width=80>{n.Id}</td><td width=100>{n.Kind}</td><td width=100>{n.Author}</td>"
                +(n.Auto?Do(n,"Restart"):"<td width=60></td>")+Do(n,"Show")+(n.Kind==NoticeKind.EVENT?"<td width=60></td>":Do(n,"Edit"))+Do(n,"Remove")+"<td width=5></td></tr>"))));
        }
        /// Reads type, first delay, delay, repeat and text from a position on.
        NoticeLine? Read(int from,out string? trouble)
        {
            trouble="Syntax: //announces add <type> <delay> <repeat> <text>";
            if(words.Length<=from||!Enum.TryParse(words[from],true,out NoticeKind kind)||!Enum.IsDefined(kind))return null;
            if(words.Length<=from+3||Whole(words[from+1]) is not {} first||Whole(words[from+2]) is not {} every||Whole(words[from+3]) is not {} repeat)return null;
            var made=new NoticeLine{Kind=kind,First=first*1000,Every=every*1000,Repeat=repeat==0?-1:repeat,Text=string.Join(' ',words.Skip(from+4)),Author=p.getName()};
            trouble=made.Auto&&every<SHORTEST?"Delay cannot be less then 10 seconds!":null;return trouble==null?made:null;
        }
        switch(words.Length>0?words[0]:"")
        {
            case "add":
                if(words.Length==1)return Page(p,"add");
                if(Read(1,out string? wrong) is not {} made)return Say(wrong!);
                if(made.Text.Length==0)return Say("Syntax: //announces add <type> <delay> <repeat> <text>");
                made.Id=All.Count==0?1:All.Max(n=>n.Id)+1;All.Add(made);if(made.Auto)Restart(made);Changed();
                Say("Announcement has been successfully added!");return List(0);
            case "edit":
                if(words.Length==1)return Say("Syntax: //announces edit <id>");
                if(At(1) is not {} old)return Say("Announcement does not exist!");
                if(words.Length==2)return Card(p,"edit",old);
                if(Read(2,out wrong) is not {} next)return Say(wrong!);
                if(next.Auto!=old.Auto)return Say(old.Auto?"Announce type can be changed only to AUTO_NORMAL or AUTO_CRITICAL!":"Announce type can be changed only to NORMAL or CRITICAL!");
                old.Kind=next.Kind;old.First=next.First;old.Every=next.Every;old.Repeat=next.Repeat;old.Author=next.Author;if(next.Text.Length>0)old.Text=next.Text;
                if(old.Auto)Restart(old);Changed();Say("Announcement has been successfully edited!");return List(0);
            case "remove":
                if(words.Length==1)return Say("Syntax: //announces remove <announcement id>");
                if(At(1) is {} gone){Stop(gone);All.Remove(gone);Changed();Say("Announcement has been successfully removed!");}else Say("Announcement does not exist!");
                return List(0);
            case "restart":
                if(words.Length==1){foreach(var n in All.Where(n=>n.Auto))Restart(n);Say("Auto announcements has been successfully restarted");return true;}
                if(At(1) is not {} again)return Say("Announcement does not exist!");
                if(!again.Auto)return Say("This option has effect only on auto announcements!");
                Restart(again);Say("Auto announcement has been successfully restarted");return true;
            case "show":
                if(words.Length==1)return Say("Syntax: //announces show <announcement id>");
                if(At(1) is {} one)return Card(p,"show",one);
                Say("Announcement does not exist!");return List(0);
            case "list":return List(words.Length>1?Whole(words[1].Replace("page=",""))??0:0);
            default:return false;
        }
    }
}
/// <summary>An NPC the staff placed with //spawn. It stands there again after a restart.</summary>
internal sealed class PlacedNpc
{
    public int Npc {get;set;}
    public int X {get;set;}
    public int Y {get;set;}
    public int Z {get;set;}
    public int Heading {get;set;}
    public int Amount {get;set;}=1;
    /// <summary>Seconds, 0 when it does not come back once it is dead.</summary>
    public int Respawn {get;set;}
}
internal static class Placing
{
    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<SpawnPoint,PlacedNpc> origins=[];
    internal static SpawnPoint? Raise(PlacedNpc o,int instance=0)
    {
        if(!Zone.Types.ContainsKey(o.Npc))return null;
        var spawn=new SpawnPoint(o.Npc);spawn.setXYZ(o.X,o.Y,o.Z);spawn.setAmount(o.Amount);spawn.setHeading(o.Heading);spawn.setRespawnDelay(o.Respawn);spawn.setInstanceId(instance);
        SpawnTable.getInstance().addSpawn(spawn);spawn.init();if(o.Respawn<=0)spawn.stopRespawn();
        origins.AddOrUpdate(spawn,o);return spawn;
    }
    /// <summary>Takes a place out of the world, and out of the save when the staff had made it.</summary>
    internal static bool Raze(Npc n)
    {
        if(n.getSpawn() is not {} spawn)return false;
        n.deleteMe();spawn.stopRespawn();SpawnTable.getInstance().removeSpawn(spawn);
        if(origins.TryGetValue(spawn,out var origin)&&GameWorld.Current.Save.Placed.Remove(origin))GameWorld.Current.SaveRequested=true;
        return true;
    }
}
