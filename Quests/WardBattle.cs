namespace HighFiveQuests;
internal sealed partial class ClanRegistry
{
    internal WardBattle Battle {get;}=new();
    internal IEnumerable<Player> Combatants()=>online.Values.Where(p=>p.P.War.Side is >=81 and <=89);
    internal void ScheduleBattle(ScriptGlobals globals,DateTime now)
    {
        if(globals.getLong("TerritoryWarStart")>new DateTimeOffset(now).ToUnixTimeMilliseconds())return;
        var owned=clans.Values.Any(c=>c.Castle is >=1 and <=9);
        var date=now.Date.AddDays(-(int)now.DayOfWeek+(owned?6:0)).AddHours(owned?20:22);
        if(date<now)date=date.AddDays(14);
        globals.set("TerritoryWarStart",new DateTimeOffset(date).ToUnixTimeMilliseconds());
    }
}
internal sealed class WardBattle
{
    internal static readonly Dictionary<(int Side,int Ward),Location> Positions=File.ReadLines(Path.Combine(AppContext.BaseDirectory,"Data","wards.tsv"))
        .Select(line=>line.Split('\t').Select(int.Parse).ToArray()).ToDictionary(row=>(80+row[0],row[1]),row=>new Location(row[2],row[3],row[4],row[5]));
    readonly Dictionary<int,(int Side,Npc Unit)> headquarters=[];
    readonly Dictionary<int,int> owners=[];
    readonly Dictionary<Player,int> carried=[];
    internal int Owner(int id)=>owners.GetValueOrDefault(id,id-36572+81);
    internal IEnumerable<Spawn> Near(Player p)
    {
        if(p.P.War.Side is <81 or >89)yield break;
        for(int id=36572;id<=36580;id++){
            if(carried.ContainsValue(id))continue;
            int side=Owner(id);
            var loc=Positions[(side,id)];
            if(LocationUtil.Distance(p.Position,loc,true)<1800&&Zone.Types.TryGetValue(id,out var type))
                yield return new Spawn(0x2D000000+(side-81)*10+id-36572,type,loc.X,loc.Y,loc.Z,loc.Heading,0);
        }
    }
    internal Player? Carrier(int ward)=>carried.FirstOrDefault(c=>c.Value==ward).Key;
    internal bool HasFlag(Player p)=>carried.ContainsKey(p);
    internal bool Build(Player p,Npc unit)
    {
        if(p.P.War.Side is <81 or >89||p.Guild==null||unit.Id!=36590||unit.Removed)return false;
        if(headquarters.TryGetValue(p.Guild.Id,out var old)&&!old.Unit.Removed)return false;
        headquarters[p.Guild.Id]=(p.P.War.Side,unit);return true;
    }
    internal bool Take(Player p,Npc ward)
    {
        if(p.P.War.Side is <81 or >89||ward.Id is <36572 or >36580||ward.Removed||carried.ContainsKey(p)||carried.ContainsValue(ward.Id))return false;
        if(!Positions.TryGetValue((Owner(ward.Id),ward.Id),out var loc)||LocationUtil.Distance(loc,ward.getLocation(),true)>150)return false;
        carried[p]=ward.Id;ward.deleteMe();return true;
    }
    internal void Release(Player p)=>carried.Remove(p);
    internal void Resolve(Npc unit,Player p,int skill)
    {
        if(unit.Removed||unit.Id!=36590||p.P.War.Side is <81 or >89)return;
        if(skill==845&&p.Guild!=null&&headquarters.TryGetValue(p.Guild.Id,out var own)&&own.Unit==unit){
            headquarters.Remove(p.Guild.Id);unit.deleteMe();return;
        }
        if(skill!=847||!headquarters.Values.Any(h=>h.Unit==unit&&h.Side==p.P.War.Side)||!carried.TryGetValue(p,out var id))return;
        if(unit.Context==null||!Positions.TryGetValue((p.P.War.Side,id),out var loc))return;
        if(Owner(id)!=p.P.War.Side)p.P.War.Wards++;
        owners[id]=p.P.War.Side;
        carried.Remove(p);
    }
}
