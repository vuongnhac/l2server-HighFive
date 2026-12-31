namespace HighFiveQuests;
internal sealed partial class Clan
{
    public int AllyId {get;set;}
    public string? AllianceName {get;set;}
    public long AllianceCooldown {get;set;}
    public void createAlly(Player player,string name)
    {
        if(player.Guild!=this||!player.isClanLeader()||player.Clans==null||Level<5||AllyId!=0||
            AllianceBan is AllyBan.None or AllyBan.Dissolved&&AllianceCooldown>DateTimeOffset.UtcNow.ToUnixTimeSeconds()||player.Clans.Fighting(this)||
            !System.Text.RegularExpressions.Regex.IsMatch(name,@"\A[a-zA-Z0-9]{2,16}\z")||player.Clans.AllianceTaken(name))return;
        AllyId=Id;
        AllianceName=name;
        AllianceCooldown=0;AllianceBan=AllyBan.None;
        broadcastToOnlineMembers(new(this));
    }
    public void dissolveAlly(Player player)
    {
        if(player.Guild!=this||!player.isClanLeader()||player.Clans==null||AllyId!=Id||
            player.Clans.Fighting(this)||player.Clans.getCastleById(ZoneMap.CastleAt(player.Position))?.getSiege().isInProgress()==true)return;
        player.Clans.DisbandAlliance(Id);
        AllianceCooldown=DateTimeOffset.UtcNow.AddDays(HighFiveWorld.PlayerConfig.ALT_CREATE_ALLY_DAYS_WHEN_DISSOLVED).ToUnixTimeSeconds();AllianceBan=AllyBan.Dissolved;
    }
}
internal sealed partial class ClanRegistry
{
    internal bool AllianceTaken(string name)=>clans.Values.Any(c=>string.Equals(c.AllianceName,name,StringComparison.OrdinalIgnoreCase));
    internal bool Fighting(Clan c)=>getCastleById(c.Castle)?.getSiege().isInProgress()==true;
    internal void DisbandAlliance(int id)
    {
        foreach(var c in clans.Values.Where(c=>c.AllyId==id))
        {
            c.AllyId=0;
            c.AllianceName=null;c.Crests.Remove(c.AllyCrestId);c.AllyCrestId=0;
            c.broadcastToOnlineMembers(new(c));
        }
    }
}
