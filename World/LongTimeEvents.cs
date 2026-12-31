using System.Globalization;
using System.Xml.Linq;
using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>Something monsters leave only while an event lasts.</summary>
internal sealed record EventDrop(int Item,int Min,int Max,double Chance,int MinLevel,int MaxLevel,int[] Monsters);
/// <summary>Events that are on now: what they add to the loot, what they tell those who come in (EventDropManager, EventAnnouncement).</summary>
internal sealed class RunningEvents
{
    readonly List<LongTimeEvent> all=[];
    internal static RunningEvents Own=>GameWorld.Current.Service<RunningEvents>();
    internal static void Known(LongTimeEvent e)=>Own.all.Add(e);
    internal static void Entered(Player p){foreach(var e in Own.all)if(e.isEventPeriod()&&e.Greeting.Length>0)p.Post(Bulletins.Line(e.Greeting,to:p.getName()));}
    internal static IEnumerable<(int Id,long Count)> Drops(Species of,Player killer)
    {
        if(killer.getLevel()-of.Level>RatesConfig.EVENT_ITEM_MAX_LEVEL_DIFFERENCE)yield break;
        foreach(var e in Own.all)
            foreach(var d in e.Loot)
                if((d.Monsters.Length==0||d.Monsters.Contains(of.Id))&&of.Level>=d.MinLevel&&of.Level<=d.MaxLevel&&Rnd.nextDouble()*100<d.Chance)yield return (d.Item,Rnd.get(d.Min,d.Max));
    }
}
/// <summary>An event with a beginning and an end in its config.xml: spawns, extra loot, messages, and what must not outlive it.</summary>
internal abstract class LongTimeEvent:WorldScript
{
    sealed record Post(int Npc,Location At,int Respawn);
    readonly List<Post> posts=[];
    readonly List<EventDrop> loot=[];
    readonly List<int> perish=[];
    readonly HashSet<string> forget=[];
    readonly string title;
    readonly DateTime? from,to;
    readonly DateTime? lootFrom,lootTo;
    readonly string farewell="";
    bool active,loose;
    internal readonly string Greeting="";
    protected bool _initialized;
    internal IReadOnlyList<EventDrop> Loot=>loose?loot:[];
    /// <summary>Lets a test choose the days instead of the file.</summary>
    [ThreadStatic] internal static string? Period;
    static DateTime Clock=>DateTimeOffset.FromUnixTimeMilliseconds(GameWorld.Millis).LocalDateTime;
    static long Until(DateTime at)=>new DateTimeOffset(at).ToUnixTimeMilliseconds()-GameWorld.Millis;
    protected LongTimeEvent()
    {
        string file=Path.Combine(AppContext.BaseDirectory,"Data","world","scripts",getPath().Replace('/',Path.DirectorySeparatorChar),"config.xml");
        var x=XElement.Load(file);title=(string?)x.Attribute("name")??getName();
        string active=Period??(string?)x.Attribute("active")??"";string drops=Period??(string?)x.Attribute("dropPeriod")??"";if(drops.Length==0)drops=active;
        (from,to)=Range(active);(lootFrom,lootTo)=Range(drops);
        foreach(var i in x.Element("destroyItemsOnEnd")?.Elements("item")??[])if(Known((int)i.Attribute("id")!))perish.Add((int)i.Attribute("id")!);
        RunningEvents.Known(this);
        if(from is not {} a||to is not {} b||a>=b){LOGGER.warning($"{getName()} event: illegal event period");return;}
        if(lootFrom<a||lootTo>b){LOGGER.warning($"{getName()} event: drop period must be within the active period");return;}
        foreach(var m in x.Element("messages")?.Elements("add")??[])
            if((string?)m.Attribute("type")=="onEnter")Greeting=(string?)m.Attribute("text")??"";else if((string?)m.Attribute("type")=="onEnd")farewell=(string?)m.Attribute("text")??"";
        foreach(var d in x.Element("droplist")?.Elements("add")??[])
        {
            int I(string name,int fallback)=>(int?)d.Attribute(name)??fallback;string chance=(string)d.Attribute("chance")!;
            var drop=new EventDrop(I("item",0),I("min",1),I("max",1),chance.EndsWith('%')?double.Parse(chance[..^1],CultureInfo.InvariantCulture):0,I("minLevel",1),I("maxLevel",int.MaxValue),
                [..((string?)d.Attribute("monsterIds")??"").Split(',',StringSplitOptions.RemoveEmptyEntries).Select(int.Parse)]);
            if(!Known(drop.Item)||drop.Min>drop.Max||drop.Chance is <0 or >100)LOGGER.warning($"{getName()} event: item {drop.Item} was not added in droplist");else loot.Add(drop);
        }
        foreach(var s in x.Element("spawnlist")?.Elements("add")??[])
        {
            int I(string name)=>(int?)s.Attribute(name)??0;
            if(NpcData.getInstance().getTemplate(I("npc"))==null)LOGGER.warning($"{getName()} event: {I("npc")} is wrong NPC id, NPC was not added in spawnlist");
            else posts.Add(new(I("npc"),new(I("x"),I("y"),I("z"),I("heading")),I("respawnTime")));
        }
    }
    static bool Known(int item)=>ItemData.getInstance().getTemplate(item)!=null;
    /// <summary>"dd MM yyyy-dd MM yyyy", or "dd MM-dd MM" for every year.</summary>
    static (DateTime?,DateTime?) Range(string text)
    {
        var ends=text.Split('-');if(ends.Length!=2)return default;
        DateTime? Day(string t)=>DateTime.TryParseExact(text.Length==11?$"{t.Trim()} {Clock.Year}":t.Trim(),"dd MM yyyy",CultureInfo.InvariantCulture,DateTimeStyles.None,out var d)?d:null;
        return (Day(ends[0]),Day(ends[1]));
    }
    /// <summary>Begins, waits or cleans up. The world calls it once all scripts are listening.</summary>
    internal void Open()
    {
        _initialized=true;
        if(from is not {} a||to is not {} b||a>=b)return;
        if(Clock>b)Clean();
        else if(Clock>=a)startEvent();
        else ThreadPool.schedule(startEvent,Math.Max(1,Until(a)));
    }
    protected void addVariableToClear(params string[] names)=>forget.UnionWith(names);
    protected virtual void startEvent()
    {
        active=true;loose=lootFrom<=Clock&&Clock<=lootTo;
        long left=Math.Max(1,Until(to!.Value));
        foreach(var p in posts)
        {
            var npc=addSpawn(p.Npc,p.At.getX(),p.At.getY(),p.At.getZ(),p.At.getHeading(),false,left);
            if(p.Respawn<=0||npc?.getSpawn() is not {} s)continue;
            s.setRespawnDelay(p.Respawn);s.startRespawn();ThreadPool.schedule(s.stopRespawn,Math.Max(1,left-p.Respawn*1000L));
        }
        if(Greeting.Length>0)World.broadcastToAllOnlinePlayers(Greeting);
        ThreadPool.schedule(()=>{if(active)stopEvent();},left);
        LOGGER.info($"Event {title} active till {to}");
    }
    protected virtual void stopEvent()
    {
        active=loose=false;Clean();
        if(farewell.Length>0)World.broadcastToAllOnlinePlayers(farewell);
    }
    void Clean()
    {
        if(perish.Count+forget.Count==0)return;
        foreach(var p in World.getPlayers())
        {
            foreach(int item in perish)if(p.P.Bag.GetValueOrDefault(item) is >0 and var n)p.destroyItemByItemId(ItemProcessType.DESTROY,item,n,p,true);
            Strip(p.P);p.Changed();p.store();
        }
        foreach(var h in GameWorld.Current.Realm?.Everyone.ToArray()??[])if(People.Playing(h.Id)==null)Strip(h.Progress);
        foreach(var l in GameWorld.Current.Save.Mail)foreach(int item in perish)l.Goods.Remove(item);
        GameWorld.Current.SaveRequested=true;
    }
    void Strip(Progress p)
    {
        foreach(int item in perish){p.Bag.Remove(item);p.Warehouse.Remove(item);p.Freight.Remove(item);}
        foreach(string name in forget)p.Vars.Remove("var/"+name);
    }
    public DateTime? getStartDate()=>from;
    public DateTime? getEndDate()=>to;
    public bool isEventPeriod()=>active;
}
