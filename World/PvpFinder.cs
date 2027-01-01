namespace HighFiveWorld;

/// <summary>Keeps friends and second accounts from dying again and again for somebody's record (AntiFeedManager).</summary>
internal static class AntiFeed
{
    /// <summary>Remembers the moment of a death.</summary>
    internal static void Died(Player p)=>p.LastFell=GameWorld.Now;
    /// <summary>Whether the death of a player counts for whoever caused it.</summary>
    internal static bool Counts(Creature? killer,Creature? dead)
    {
        if(!PvpConfig.ANTIFEED_ENABLE)return true;
        if(dead?.asPlayer() is not {Detached:false} victim)return false;
        if(PvpConfig.ANTIFEED_INTERVAL>0&&victim.LastFell is {} last&&GameWorld.Now-last<PvpConfig.ANTIFEED_INTERVAL)return false;
        if(!PvpConfig.ANTIFEED_DUALBOX||killer==null)return true;
        if(killer.asPlayer() is not {} winner)return false;
        // Without an address on both sides nobody can tell whether they sit at the same computer.
        if(winner.Detached||winner.Address.Length==0||victim.Address.Length==0)return !PvpConfig.ANTIFEED_DISCONNECTED_AS_DUALBOX;
        return winner.Address!=victim.Address;
    }
}
internal sealed partial class Player{internal long? LastFell;}

/// <summary>The link "FindPvP" of an NPC: takes a player to where most others fight.</summary>
internal static class PvpFinder
{
    const int WHISPER=2,CROWD=2,SIGHT=4000;
    static int Side(Player p)=>p.getClan() is not {} clan?0:clan.AllyId>0?clan.AllyId:clan.Id;
    internal static bool Run(Player p,Npc npc)
    {
        if(!FindPvpConfig.ENABLE_FIND_PVP)return false;
        bool Tell(string text){p.Post(Wire.Packet((int)ServerPackets.SAY2,0,WHISPER,npc.getName(),-1,text));return true;}
        var fighter=World.getPlayers().Where(o=>o.Flagged&&o.InstanceId==0&&!o.isGM()&&!o.isInsideZone(ZoneId.PEACE)&&!o.isInsideZone(ZoneId.SIEGE)&&!o.isInsideZone(ZoneId.NO_SUMMON_FRIEND))
            .MaxBy(o=>World.getVisibleObjectsInRange<Player>(o,SIGHT).Count(x=>x.Flagged&&!x.isInsideZone(ZoneId.PEACE)));
        if(fighter==null)return Tell("Sorry, I can't find anyone in flag status right now.");
        if(Side(p) is >0 and var own)
        {
            // Whose people are the largest crowd there already gets no more help.
            var crowd=World.getVisibleObjectsInRange<Player>(fighter,SIGHT).Select(Side).Where(s=>s>0).Append(own).GroupBy(s=>s).Where(g=>g.Count()>CROWD).MaxBy(g=>g.Count());
            if(crowd?.Key==own)return Tell("Sorry, your clan/ally is outnumbering the place already so you can't move there.");
        }
        p.teleToLocation(fighter.X+Rnd.get(300)-150,fighter.Y+Rnd.get(300)-150,fighter.Z);
        p.setSpawnProtection(true);
        if(!p.isGM())p.updatePvPStatus();
        return true;
    }
}
