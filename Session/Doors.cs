using System.Xml.Linq;
using static Wire;
namespace HighFiveQuests;

internal sealed class Door(ScriptScene scene,int id,int hp,bool initial,int seconds)
{
    readonly int oid=0x50000000+id;
    long closeAt;
    bool announced;
    public bool Open {get;private set;}=initial;
    public bool isOpen()=>Open;
    public void openMe()=>Set(true);
    public void closeMe()=>Set(false);
    void Set(bool open)
    {
        closeAt=open&&seconds>0?scene.Now+seconds*1000L:0;
        if(announced&&Open==open)return;
        if(!announced){scene.Out.Add(Packet(76,oid,id));announced=true;}
        Open=open;
        // The door of the shared world stands in the way of everybody, so it moves along.
        if(scene.InstanceId==0&&HighFiveWorld.GameWorld.Current!=null&&HighFiveWorld.DoorData.getInstance().getDoor(id) is {} real&&real.isOpen()!=open){if(open)real.openMe();else real.closeMe();}
        scene.Out.Add(Packet(77,oid,open?0:1,0,0,id,hp,hp));
    }
    internal void IslandState(bool open,bool visible)
    {
        if(!visible){Open=open;announced=false;closeAt=0;return;}
        if(!announced||Open!=open)Set(open);
        closeAt=0;
    }
    internal void Tick(long now){if(closeAt!=0&&now>=closeAt)closeMe();}
}
internal sealed partial class ScriptScene
{
    static readonly Dictionary<int,XElement> templates=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","DoorData.xml"))
        .Elements("door").GroupBy(x=>(int)x.Attribute("id")!).ToDictionary(x=>x.Key,x=>x.First());
    readonly Dictionary<(int Instance,int Id),Door> doors=[];
    public Door? getDoor(int id)
    {
        if(!templates.TryGetValue(id,out var x))return null;
        var key=(InstanceId,id);
        if(!doors.TryGetValue(key,out var door))
        {
            int hp=(int)((double?)x.Element("stats")?.Attribute("baseHpMax")??1);
            var status=x.Element("openStatus");
            doors[key]=door=new Door(this,id,hp,(string?)status?.Attribute("default")=="open",(int?)status?.Attribute("closeTime")??0);
        }
        return door;
    }
    public void ForgetDoors(int instance)
    {
        foreach(var key in doors.Keys.Where(k=>k.Instance==instance).ToArray())doors.Remove(key);
    }
    internal void TickDoors(long now)
    {
        foreach(var pair in doors)if(pair.Key.Instance==InstanceId)pair.Value.Tick(now);
    }
}
