using HighFiveWorld;
namespace HighFiveQuests;

internal sealed class ClanWarehouse(Clan clan)
{
    public long getAdena()=>clan.Vault.GetValueOrDefault(57);
    internal bool Take(int item,long count)
    {
        if(count<=0)return true;
        if(clan.Vault.GetValueOrDefault(item)<count)return false;
        if((clan.Vault[item]-=count)==0)clan.Vault.Remove(item);
        return true;
    }
    internal void Put(int item,long count){if(count>0)clan.Vault[item]=clan.Vault.GetValueOrDefault(item)+count;}
    internal bool Has(int item)=>clan.Vault.ContainsKey(item);
    public bool validateCapacity(int slots)=>clan.Vault.Count+slots<=PlayerConfig.WAREHOUSE_SLOTS_CLAN;
}
internal sealed partial class Clan
{
    /// <summary>Goods held by the clan: what members store, crops bought by its manor and the money for castle upkeep.</summary>
    public Bag Vault {get;set;}=new();
    public string LeaderName {get;set;}="";
    public ClanWarehouse getWarehouse()=>new(this);
    public string getLeaderName()=>Online.GetValueOrDefault(Founder)?.Name??LeaderName;
    public void changeLevel(int level){Level=level;broadcastClanStatus();}
    public void broadcastClanStatus()=>broadcastToOnlineMembers(new(this));
}
internal sealed partial class ClanRegistry
{
    internal Clan? Get(int id)=>clans.GetValueOrDefault(id);
}
