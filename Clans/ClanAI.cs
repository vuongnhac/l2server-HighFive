using static Wire;

internal sealed partial class Adventure
{
    static bool Family(Mob a,Mob b)=>a.Id==b.Home.Leader||b.Id==a.Home.Leader||
        (a.Home.Leader!=0&&a.Home.Leader==b.Home.Leader);
    static bool Clan(Mob a,Mob b)=>a.T.Clans.Intersect(b.T.Clans).Any();
    static double Separation(Mob a,Mob b)=>double.Hypot(double.Hypot(a.X-b.X,a.Y-b.Y),a.Z-b.Z);

    async Task Alert(Mob attacked,long now)
    {
        foreach(var ally in nearby.Values)
        {
            if(ally==attacked||ally.Aggro||ally.Hp<=0||!ally.T.Hostile)continue;
            if(!Family(ally,attacked)&&(!Clan(attacked,ally)||attacked.T.Help<=0))continue;
            if(Separation(ally,attacked)>Math.Max(attacked.T.Help,Family(ally,attacked)?350:0))continue;
            ally.Aggro=true;ally.Next=now+850;
            await send(Packet(37,ally.Id));
        }
    }
    internal static int MorphId(int id,int percent,int roll)
    {
        if(!AiRules.Morph.TryGetValue(id,out var rule)||percent<=rule.Low||percent>=rule.High||roll>=rule.Chance)return 0;
        return rule.To;
    }
}
