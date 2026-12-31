using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>Slash commands that only tell the player something (ClanWarsList, SiegeStatus, ClanPenalty, InstanceZone, MyBirthday).</summary>
internal static class SlashReports
{
    /// <summary>88 lists wars only this clan declared, 89 those only declared on it, 90 the mutual ones.</summary>
    internal static bool Wars(Player p,int id)
    {
        if(p.getClan() is not {} clan||p.Q.Clans is not {} all){p.sendPacket(M.NOT_JOINED_IN_ANY_CLAN);return false;}
        p.sendPacket(id switch{88=>M.CLANS_YOU_VE_DECLARED_WAR_ON,89=>M.CLANS_THAT_HAVE_DECLARED_WAR_ON_YOU,_=>M.WAR_LIST});
        foreach(var foe in all.All.Where(c=>c!=clan))
        {
            bool ours=clan.Wars.Contains(foe.Id),theirs=foe.Wars.Contains(clan.Id);
            if(id switch{88=>ours&&!theirs,89=>theirs&&!ours,_=>ours&&theirs})
                p.sendPacket(foe.AllyId>0?new SystemMessage(M.S1_S2_ALLIANCE).addString(foe.Name).addString(foe.AllianceName??""):new SystemMessage(M.S1_NO_ALLIANCE_EXISTS).addString(foe.Name));
        }
        p.sendPacket(M.EMPTY_3);return true;
    }
    internal static bool Sieges(Player p)
    {
        if(p.isNoble()&&p.isClanLeader()&&p.getClan() is {} clan)
            foreach(var castle in CastleManager.getInstance().getCastles())
            {
                var siege=castle.getSiege();
                if(!siege.isInProgress()||!siege.checkIsAttacker(clan)&&!siege.checkIsDefender(clan))continue;
                var page=new NpcHtmlMessage();page.setFile(p,"data/html/siege/siege_status.htm");
                page.replace("%kill_count%",clan.SiegeKills);page.replace("%death_count%",clan.SiegeDeaths);
                page.replace("%member_list%",string.Concat(World.getPlayers().Where(m=>m.getClan()==clan).Select(m=>
                    $"<tr><td width=170>{m.getName()}</td><td width=100>{(castle.Zone.isInsideZone(m)?"Castle Siege in Progress":"No Castle Siege Area")}</td></tr>")));
                p.sendPacket(page);return true;
            }
        p.sendPacket(M.ONLY_A_CLAN_LEADER_THAT_IS_A_NOBLESSE_CAN_VIEW_THE_SIEGE_WAR_STATUS_WINDOW_DURING_A_SIEGE_WAR);return false;
    }
    internal static bool Penalties(Player p)
    {
        var rows=new System.Text.StringBuilder();
        void Row(string what,long until)
        {
            if(until>GameWorld.Millis)rows.Append($"<tr><td width=170>{what}</td><td width=100 align=center>{DateTimeOffset.FromUnixTimeMilliseconds(until).LocalDateTime:yyyy-MM-dd}</td></tr>");
        }
        var clan=p.getClan();
        Row("Unable to join a clan.",p.P.NoClanUntil*1000);
        if(clan!=null)Row("Unable to invite a clan member.",clan.NoMembersUntil*1000);
        Row("Unable to create a clan.",p.P.NoNewClanUntil*1000);
        if(clan!=null)
        {
            if(clan.AllianceBan!=AllyBan.None)Row(clan.AllianceBan switch
            {
                AllyBan.Dismissed_Someone=>"Unable to invite a new alliance member.",
                AllyBan.Dissolved=>"Unable to create an alliance.",_=>"Unable to join an alliance."
            },clan.AllianceCooldown*1000);
            Row("The request to dissolve the clan is currently being processed. (Restrictions are now going to be imposed on the use of clan functions)",clan.DissolveAt);
        }
        if(rows.Length==0)rows.Append("<tr><td width=170>No penalty is imposed.</td><td width=100 align=center></td></tr>");
        p.sendPacket(new NpcHtmlMessage(0,"<html><body><center><table width=270 border=0 bgcolor=111111><tr><td width=170>Penalty</td><td width=100 align=center>Expiration Date</td></tr></table><table width=270 border=0>"
            +rows+"</table><img src=\"L2UI.SquareWhite\" width=270 height=1></center></body></html>"));
        return true;
    }
    internal static bool Zones(Player p)
    {
        if(p.getWorldInstance() is {} here&&here.getTemplateId()>=0)p.sendPacket(new SystemMessage(M.INSTANT_ZONE_CURRENTLY_IN_USE_S1).addInstanceName(here.getTemplateId()));
        // Older instances keep their times with the character, the shared ones with the manager.
        var times=new SortedDictionary<int,long>(p.P.InstanceLocks);
        foreach(var t in InstanceManager.getInstance().getAllInstanceTimes(p))times[t.Key]=Math.Max(t.Value,times.GetValueOrDefault(t.Key));
        bool first=true;
        foreach(var (id,until) in times)
        {
            long left=(until-GameWorld.Millis)/1000;
            if(left<=60)continue;
            if(first)p.sendPacket(M.INSTANCE_ZONE_TIME_LIMIT);
            first=false;
            p.sendPacket(new SystemMessage(M.S1_WILL_BE_AVAILABLE_FOR_RE_USE_AFTER_S2_HOUR_S_S3_MINUTE_S).addInstanceName(id).addInt((int)(left/3600)).addInt((int)(left%3600/60)));
        }
        if(first)p.sendPacket(M.THERE_IS_NO_INSTANCE_ZONE_UNDER_A_TIME_LIMIT);
        return true;
    }
    internal static bool Birthday(Player p)
    {
        var born=DateTimeOffset.FromUnixTimeMilliseconds(p.P.BornAt).LocalDateTime;
        p.sendPacket(new SystemMessage(M.C1_S_BIRTHDAY_IS_S3_S4_S2).addPcName(p).addString(born.Year.ToString()).addString(born.Month.ToString()).addString(born.Day.ToString()));
        return true;
    }
}
