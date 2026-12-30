using System.Xml.Linq;
namespace HighFiveQuests;
internal record ExShowScreenMessage(NpcStringId Msg,int Pos,int Time);
internal sealed partial class Instance
{
    public int getId()=>Id;
    public int getStatus()=>status;
    public void setStatus(int value)=>status=value;
    public void incStatus()=>status++;
    public void setParameter(string key,bool value)=>Tags[key]=value?1:0;
    public Player getFirstPlayer()=>owner;
    public List<Npc> getNpcs()=>scene.Units.Values.Where(n=>n.InstanceId==Id&&!n.Removed).ToList();
    public void removeNpcs(){foreach(var view in sessions)foreach(var n in view.Units.Values.Where(n=>n.InstanceId==Id))n.deleteMe();}
    public void addAllowed(Player p)
    {
        if(p.World==this)return;
        Join(p,p.Session??throw new InvalidOperationException("Missing party session"));
    }
    public void ejectPlayer(Player p)
    {
        if(p.World!=this)return;
        if(p==owner){LeaveAll();return;}
        int index=party.IndexOf(p);
        var view=sessions[index];
        view.ForgetDoors(Id);view.InstanceId=0;view.World=null;
        sessions.RemoveAt(index);party.RemoveAt(index);
        p.P.InstanceId=0;p.World=null;p.P.ReturnPoint=null;p.teleToLocation(exit);p.Dirty=true;
    }
    public void spawnGroup(string name)
    {
        var data=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","Dungeon"+template+".xml"));
        var group=data.Descendants("group").Single(g=>(string?)g.Attribute("name")==name);
        foreach(var row in group.Elements("npc")){
            int Get(string key)=>(int?)row.Attribute(key)??0;
            SpawnTroop(Get("id"),new(Get("x"),Get("y"),Get("z"),Get("heading")));
        }
    }
}
