using HighFiveQuests;
using static Wire;
namespace HighFiveQuests
{
    internal sealed partial class Progress
    {
        /// <summary>The side this character chose: 0 none yet, 1 good, 2 evil (FactionSystem.ini).</summary>
        public int Faction {get;set;}
    }
}
namespace HighFiveWorld
{
    /// <summary>Two sides at war with each other, chosen once at the faction manager. Off unless FactionSystem.ini allows it.</summary>
    internal static class Factions
    {
        internal const int GOOD=1,EVIL=2;
        internal static bool On=>FactionSystemConfig.FACTION_SYSTEM_ENABLED;
        static bool Chat=>On&&FactionSystemConfig.FACTION_SPECIFIC_CHAT;
        internal static int Other(int side)=>GOOD+EVIL-side;
        internal static string Name(int side)=>side==GOOD?FactionSystemConfig.FACTION_GOOD_TEAM_NAME:FactionSystemConfig.FACTION_EVIL_TEAM_NAME;
        internal static int Colour(int side)=>side==GOOD?FactionSystemConfig.FACTION_GOOD_NAME_COLOR:FactionSystemConfig.FACTION_EVIL_NAME_COLOR;
        internal static Location Home(int side)=>side==GOOD?FactionSystemConfig.FACTION_GOOD_BASE_LOCATION:FactionSystemConfig.FACTION_EVIL_BASE_LOCATION;
        internal static bool Opposed(Player a,Player b)=>On&&a.P.Faction!=0&&b.P.Faction!=0&&a.P.Faction!=b.P.Faction;
        static bool Together(Player a,Player b)=>a.P.Faction!=0&&a.P.Faction==b.P.Faction;
        /// <summary>Whether killing this player is murder: where sides fight, only within one's own.</summary>
        internal static bool Murder(Player by,Player dead)=>!On||Together(by,dead);
        /// <summary>A guard whose clan is called like the other side.</summary>
        internal static bool Hunts(Npc guard,Player p)=>On&&FactionSystemConfig.FACTION_GUARDS_ENABLED&&p.P.Faction!=0&&guard.T.Kind=="Guard"&&guard.T.Clans.Contains(Name(Other(p.P.Faction)),StringComparer.OrdinalIgnoreCase);
        internal static IEnumerable<Player> Online(int side)=>GameWorld.Current.Everyone.Where(p=>p.P.Faction==side);
        /// <summary>Whether a side has too many players already.</summary>
        internal static bool Crowded(int side)=>On&&side!=0&&FactionSystemConfig.FACTION_BALANCE_ONLINE_PLAYERS&&Online(side).Count()>=Online(Other(side)).Count()+FactionSystemConfig.FACTION_BALANCE_PLAYER_EXCEED_LIMIT;
        /// <summary>The page shown instead of the world to somebody whose side is crowded.</summary>
        internal static byte[] Refusal(int side)
        {
            string html=HtmCache.getInstance().getHtm(null,"data/html/mods/Faction/ExceededOnlineLimit.htm")??"";
            return Packet((int)ServerPackets.NPC_HTML_MESSAGE,0,html.Replace("%more%",Name(side)).Replace("%less%",Name(Other(side))),0);
        }
        internal static Location? Refuge(Player p)=>On&&FactionSystemConfig.FACTION_RESPAWN_AT_BASE&&p.P.Faction!=0?Home(p.P.Faction).clone():null;
        static void Paint(Player p){p.P.NameColor=p.P.TitleColor=Colour(p.P.Faction);}
        internal static void Join(Player p,int side)
        {
            if(FactionSystemConfig.FACTION_AUTO_NOBLESS)p.setNoble(true);
            p.P.Faction=side;Paint(p);p.P.Title=Name(side);p.Changed();
            p.sendMessage($"You are now fighting for the {Name(side)} faction.");
            p.teleToLocation(Home(side).clone());p.Relate();
            foreach(var mate in Online(side))if(mate!=p)mate.sendMessage($"{Name(side)} faction grows stronger with the arrival of {p.getName()}.");
        }
        internal static void Entered(Player p)
        {
            if(!On||p.P.Faction==0)return;
            Paint(p);string welcome=$"Welcome {p.getName()}, you are fighting for the {Name(p.P.Faction)} faction.";
            p.sendMessage(welcome);p.sendPacket(new ExShowScreenMessage(welcome,10000));p.Changed();
        }

        // Talk
        /// <summary>Public channels carry only to one's own side.</summary>
        internal static bool Hears(Player from,Player to)=>!Chat||from==to||Together(from,to);
        internal static bool Cut(Player from,Player to)=>Chat&&Opposed(from,to);
        /// <summary>What the other side makes of words spoken near it.</summary>
        internal static string Gibberish(string text)=>string.Concat(text.Select(c=>c switch
        {
            >='a' and <='z'=>(char)Rnd.get('a','z'),>='A' and <='Z'=>(char)Rnd.get('A','Z'),' ' or ',' or '.'=>c,_=>(char)Rnd.get('0','9')
        }));
    }
}
