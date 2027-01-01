namespace HighFiveWorld;
using HighFiveQuests;
/// <summary>What the list of servers says about this one, and whom it lets in (LoginServerThread).</summary>
internal sealed class Reception
{
    /// <summary>As many connections as this server serves at least, whatever the staff wants.</summary>
    internal const int USUAL=32;
    const int DOWN=0,UP=1;
    static readonly string[] kinds=["Normal","Relax","Test","NoLabel","Restricted","Event","Free"];
    internal bool StaffOnly=GeneralConfig.SERVER_GMONLY;
    internal int MaxPlayers=ServerConfig.MAXIMUM_ONLINE_USERS,Age=ServerConfig.SERVER_LIST_AGE,Kind=KindOf(Settings.Text("Server.ini","ServerListType","Free").Split(',',StringSplitOptions.TrimEntries));
    internal static int KindOf(IEnumerable<string> words)=>words.Select(w=>Array.FindIndex(kinds,k=>k.Equals(w,StringComparison.OrdinalIgnoreCase))).Where(i=>i>=0).Aggregate(0,(all,i)=>all|1<<i);
    internal static string NameOf(int kind)=>string.Join('+',kinds.Where((_,i)=>(kind>>i&1)!=0));
    internal bool Admits(int access,int playing)=>access>0||!StaffOnly&&playing<MaxPlayers;
    internal int Status(int access)=>StaffOnly&&access<=0?DOWN:UP;
    internal string State=>StaffOnly?"Gm Only":"Auto";
}
internal static partial class Admin
{
    /// <summary>The entry in the server list (AdminLogin).</summary>
    static void Doorstep(Register On)
    {
        bool Page(Call c)
        {
            var r=GameWorld.Current.Reception;
            return c.Show("login.htm",("server_name","High Five"),("status",r.State),("clock",Reception.NameOf(r.Kind)),("brackets",ServerConfig.SERVER_LIST_BRACKET?"true":"false"),("max_players",r.MaxPlayers));
        }
        On("server_login",null,Page);
        On("server_gm_only",null,c=>{GameWorld.Current.Reception.StaffOnly=true;c.Say("Server is now GM only");return Page(c);});
        On("server_all",null,c=>{GameWorld.Current.Reception.StaffOnly=false;c.Say("Server is not GM only anymore");return Page(c);});
        On("server_max_player","Format is server_max_player <max>",c=>
        {
            if(c.Count==0)return false;
            if(c.Int(1) is not (>=0 and var most))return c.Say("Max players must be a number.");
            GameWorld.Current.Reception.MaxPlayers=most;c.Say("maxPlayer set to "+most);return Page(c);
        });
        On("server_list_type","Format is server_list_type <normal/relax/test/nolabel/restricted/event/free>",c=>
        {
            if(c.Count==0)return false;
            var r=GameWorld.Current.Reception;int kind=c.Int(1)??Reception.KindOf(c.Words.Skip(1));bool same=r.Kind==kind;r.Kind=kind;
            c.Say($"Server Type {(same?"is already":"changed to")} {Reception.NameOf(kind)}");return Page(c);
        });
        On("server_list_age","Format is server_list_age <number>",c=>
        {
            if(c.Count==0)return false;
            // The list has one byte for it. Java stores the age as the type of the server by mistake.
            if(c.Int(1) is not (>=0 and <=255 and var age))return c.Say("Age must be a number");
            var r=GameWorld.Current.Reception;bool same=r.Age==age;r.Age=age;
            c.Say($"Server Age {(same?"is already":"changed to")} {age}");return Page(c);
        });
    }
}
