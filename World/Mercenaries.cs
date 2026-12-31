using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>A guard the lord of a castle has posted for the next siege, and the ticket that marks the place.</summary>
internal sealed class HiredGuard
{
    public int Ticket {get;set;}
    public int Npc {get;set;}
    public int X {get;set;}
    public int Y {get;set;}
    public int Z {get;set;}
    public int Heading {get;set;}
}
/// <summary>Posting tickets of the castles (MercTicketManager, SiegeGuardManager and handlers/items/MercTicket).</summary>
internal sealed class Mercenaries
{
    const int SHOWN=3000,APART=25;
    internal sealed record Kind(int Castle,int Npc,int Most);
    static readonly Lazy<Dictionary<int,Kind>> kinds=new(()=>ResidenceData.Rows("mercenaries.tsv").Select(r=>r.Select(ResidenceData.I).ToArray()).ToDictionary(r=>r[1],r=>new Kind(r[0],r[2],r[3])));
    internal static Mercenaries Own=>GameWorld.Current.Service<Mercenaries>();
    internal static Kind? Of(int ticket)=>kinds.Value.GetValueOrDefault(ticket);
    /// <summary>The castle a ticket is good for, 0 for any other item.</summary>
    internal static int CastleOf(int item)=>Of(item)?.Castle??0;
    internal static int Most(int castle)=>new[]{SiegeConfig.GLUDIO,SiegeConfig.DION,SiegeConfig.GIRAN,SiegeConfig.OREN,SiegeConfig.ADEN,SiegeConfig.INNADRIL,SiegeConfig.GODDARD,SiegeConfig.RUNE,SiegeConfig.SCHUTTGART}[castle-1];
    readonly Dictionary<DroppedItem,HiredGuard> lying=[];
    static Castle Hold(int id)=>CastleManager.getInstance().getCastleById(id)!;
    static bool Lord(Player p,int castle)=>p.isClanLeader()&&p.getClan()?.Castle==castle;
    static void Keep()=>GameWorld.Current.SaveRequested=true;

    /// <summary>Lays out the tickets of the guards hired before the server went down.</summary>
    internal void Open()
    {
        foreach(var c in CastleManager.getInstance().getCastles())
            if(!c.getSiege().isInProgress())foreach(var g in c.Data.Hired.Take(Most(c.getResidenceId())))Lay(g);
    }
    void Lay(HiredGuard g)=>lying[new DroppedItem(new Location(g.X,g.Y,g.Z),g.Ticket)]=g;
    /// <summary>Tickets are gone from the ground once the battle begins.</summary>
    internal void Clear(int castle){foreach(var i in lying.Keys.Where(i=>CastleOf(i.getId())==castle).ToArray()){lying.Remove(i);i.decayMe();}}
    /// <summary>Whoever takes the ticket back dismisses the guard.</summary>
    internal void Taken(DroppedItem item){if(lying.Remove(item,out var g)&&Hold(CastleOf(g.Ticket)).Data.Hired.Remove(g))Keep();}
    /// <summary>Only the lord takes tickets, and only while in no party that would share them.</summary>
    internal static bool Refuses(Player p,int item)
    {
        int castle=CastleOf(item);if(castle==0||Lord(p,castle)&&!p.isInParty())return false;
        p.sendMessage(p.isInParty()?"You cannot pickup mercenaries while in a party.":"Only the castle lord can pickup mercenaries.");return true;
    }
    // Which side may post which guards, as the ranges stand in SevenSigns.
    static bool Between(int id,params (int From,int To)[] ranges)=>ranges.Any(r=>id>=r.From&&id<=r.To);
    internal static bool Dawn(int id)=>Between(id,(6115,6174),(6802,6811),(7998,8007),(7941,7950),(6295,6306),(6832,6833),(8028,8029),(7971,7972));
    internal static bool Rookie(int id)=>Between(id,(6175,6294),(6812,6831),(7951,7970),(8008,8027));
    static bool Sealed(int id)
    {
        var signs=GameWorld.Current.Signs;if(!signs.isSealValidationPeriod())return true;
        return signs.getSealOwner(3) switch{0=>Dawn(id),1=>!Rookie(id),_=>false};
    }
    internal static bool Post(Player p,ItemStack item)
    {
        bool No(M why){p.sendPacket(why);return false;}
        var here=CastleManager.getInstance().getCastle(p);
        if(Of(item.Id) is not {} kind||here==null||here.getResidenceId()!=kind.Castle)return No(M.MERCENARIES_CANNOT_BE_POSITIONED_HERE);
        if(!Lord(p,kind.Castle))return No(M.YOU_DO_NOT_HAVE_THE_AUTHORITY_TO_POSITION_MERCENARIES);
        if(here.getSiege().isInProgress()||Sealed(item.Id))return No(M.THIS_MERCENARY_CANNOT_BE_POSITIONED_ANYMORE);
        var own=Own;int id=item.Id;
        if(own.lying.Keys.Count(i=>CastleOf(i.getId())==kind.Castle)>=Most(kind.Castle)||own.lying.Keys.Count(i=>i.getId()==id)>=kind.Most)return No(M.THIS_MERCENARY_CANNOT_BE_POSITIONED_ANYMORE);
        if(own.lying.Keys.Any(i=>i.calculateDistance3D(p)<APART))return No(M.POSITIONING_CANNOT_BE_DONE_HERE_BECAUSE_THE_DISTANCE_BETWEEN_MERCENARIES_IS_TOO_SHORT);
        if(p.P.Bag.Take(item,1)==null)return false;
        var g=new HiredGuard{Ticket=id,Npc=kind.Npc,X=p.X,Y=p.Y,Z=p.Z,Heading=p.Heading};
        WorldScript.addSpawn(g.Npc,new Location(g.X,g.Y,g.Z+20,g.Heading),false,SHOWN);
        here.Data.Hired.Add(g);own.Lay(g);Keep();p.Changed();
        p.sendPacket(new SystemMessage(M.PLACE_S1_IN_THE_CURRENT_LOCATION_AND_DIRECTION_DO_YOU_WISH_TO_CONTINUE).addItemName(id));return true;
    }
}
