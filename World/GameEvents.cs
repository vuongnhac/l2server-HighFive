using System.Globalization;
using System.Xml.Linq;
using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>Minutes, hours, days, months and weekdays as cron writes them: numbers, "1-5", "*", "*/10", lists, and several patterns with "|" between them.</summary>
internal sealed class SchedulingPattern
{
    static readonly (int Low,int High)[] limits=[(0,59),(0,23),(1,31),(1,12),(0,7)];
    readonly bool[][][] any;
    internal SchedulingPattern(string text)
    {
        any=[..text.Split('|').Select(part=>
        {
            var fields=part.Split([' ','\t'],StringSplitOptions.RemoveEmptyEntries);if(fields.Length!=limits.Length)throw new FormatException("Invalid pattern: "+text);
            return fields.Select((f,i)=>Field(f,limits[i].Low,limits[i].High)).ToArray();
        })];
        // Both 0 and 7 are Sunday.
        foreach(var p in any)p[4][0]=p[4][7]|=p[4][0];
    }
    static bool[] Field(string text,int low,int high)
    {
        var on=new bool[high+1];
        foreach(string item in text.Split(','))
        {
            var step=item.Split('/');int by=step.Length>1?int.Parse(step[1],CultureInfo.InvariantCulture):1;
            var span=step[0].Split('-');int from=step[0]=="*"?low:int.Parse(span[0],CultureInfo.InvariantCulture),to=step[0]=="*"||step.Length>1&&span.Length==1?high:int.Parse(span[^1],CultureInfo.InvariantCulture);
            if(by<1||from<low||to>high||from>to)throw new FormatException("Invalid value: "+item);
            for(int n=from;n<=to;n+=by)on[n]=true;
        }
        return on;
    }
    internal bool Match(DateTime at)=>any.Any(p=>p[0][at.Minute]&&p[1][at.Hour]&&p[2][at.Day]&&p[3][at.Month]&&p[4][(int)at.DayOfWeek]);
    /// <summary>The first full minute after a time that fits, or null when none does within four years.</summary>
    internal DateTime? Next(DateTime after)
    {
        var at=new DateTime(after.Year,after.Month,after.Day,after.Hour,after.Minute,0,after.Kind).AddMinutes(1);var end=at.AddYears(4);
        while(at<end)
        {
            if(!any.Any(p=>p[2][at.Day]&&p[3][at.Month]&&p[4][(int)at.DayOfWeek]))at=at.Date.AddDays(1);
            else if(Match(at))return at;
            else at=at.AddMinutes(1);
        }
        return null;
    }
}
/// <summary>An event the staff or a schedule in its config.xml starts (Event).</summary>
internal abstract class GameEvent:WorldScript
{
    const string SCHEDULE="Schedule";
    /// <summary>So that a schedule does not strike twice in its minute.</summary>
    const int LATER=5000;
    readonly List<SchedulingPattern> schedules=[];
    internal abstract bool eventStart(Player? eventMaker);
    internal abstract bool eventStop();
    internal virtual bool eventBypass(Player player,string bypass)=>false;
    protected GameEvent()
    {
        string file=Path.Combine(AppContext.BaseDirectory,"Data","world","scripts",getPath().Replace('/',Path.DirectorySeparatorChar),"config.xml");
        if(!File.Exists(file))return;
        foreach(var row in XElement.Load(file).Elements("schedule"))schedules.Add(new((string)row.Attribute("pattern")!));
        for(int i=0;i<schedules.Count;i++)Await(i);
    }
    void Await(int i)
    {
        var now=DateTimeOffset.FromUnixTimeMilliseconds(GameWorld.Millis).LocalDateTime;if(schedules[i].Next(now) is not {} at)return;
        startScriptTimer(SCHEDULE+i,(long)(at-now).TotalMilliseconds+LATER);
        LOGGER.info($"Event {getName()} scheduled at {at.ToString("dd/MM/yyyy HH:mm",CultureInfo.InvariantCulture)}");
    }
    public override void onTimerEvent(string @event,StatSet? @params,Npc? npc,Player? player)
    {
        if(@event.StartsWith(SCHEDULE,StringComparison.Ordinal)){eventStart(null);Await(int.Parse(@event[SCHEDULE.Length..],CultureInfo.InvariantCulture));}
        else base.onTimerEvent(@event,@params,npc,player);
    }
    protected static void Tell(string text)=>World.broadcastToAllOnlinePlayers(text);
    public override void unload(bool removeFromList){eventStop();base.unload(removeFromList);}
}
internal static partial class Admin
{
    /// <summary>Events started by hand (AdminEvents).</summary>
    static void Shows(Register On)
    {
        bool Menu(Call c)=>c.Show("gm_events.htm",("LIST",string.Concat(GameWorld.Current.Scripts.Values.OfType<GameEvent>().OrderBy(e=>e.getName(),StringComparer.Ordinal).Select(e=>
            $"<tr><td><font color=\"LEVEL\">{e.getName()}:</font></td><td>{Button("Start","event_start_menu "+e.getName(),80)}</td><td>{Button("Stop","event_stop_menu "+e.getName(),80)}</td></tr>"))));
        bool With(Call c,Action<GameEvent> run)
        {
            if(c.Name.EndsWith("_menu",StringComparison.OrdinalIgnoreCase))Menu(c);
            if(c.Arg(1) is not {} name)return false;
            if(GameWorld.Current.Scripts.GetValueOrDefault(name) is not GameEvent e)return c.Say($"There is no event {name}.");
            run(e);return true;
        }
        On("event_menu",null,Menu);
        On("event_start event_start_menu","Usage: //event_start <eventname>",c=>With(c,e=>c.Say(e.eventStart(c.GM)?$"Event {e.getName()} started.":$"There is problem starting {e.getName()} event.")));
        On("event_stop event_stop_menu","Usage: //event_stop <eventname>",c=>With(c,e=>c.Say(e.eventStop()?$"Event {e.getName()} stopped.":$"There is problem with stoping {e.getName()} event.")));
        On("event_bypass","Usage: //event_bypass <eventname> <bypass>",c=>With(c,e=>e.eventBypass(c.GM,c.Arg(2)??"")));
    }
}
