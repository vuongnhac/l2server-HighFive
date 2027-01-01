namespace HighFiveWorld;
using HighFiveQuests;
using System.Globalization;
using M=SystemMessageId;
/// <summary>Doors, castles, fortresses, clan halls, wards and the great raids.</summary>
internal static partial class Admin
{
    static IEnumerable<Door> Doors=>GameWorld.Current.Objects.Values.OfType<Door>().Where(d=>d.InstanceId==0).ToArray();
    static string Cells<T>(IEnumerable<T> all,int across,Func<T,string> cell)=>string.Join("</tr><tr>",all.Chunk(across).Select(row=>string.Concat(row.Select(cell))));
    static string Day(long millis)=>DateTimeOffset.FromUnixTimeMilliseconds(millis).LocalDateTime.ToString("ddd MMM dd HH:mm:ss yyyy",CultureInfo.InvariantCulture);
    /// <summary>Moves a date by the words "month|day|hour|min value". Null when that cannot be, which the staff member is told.</summary>
    static long? Shift(Call c,int word,long from)
    {
        if(c.Int(word+1) is not {} by)return null;
        var d=DateTimeOffset.FromUnixTimeMilliseconds(from).LocalDateTime;
        DateTime? Within(string unit,int value,int least,int most,Func<DateTime> made)
        {
            if(value>=least&&value<=most)return made();
            c.Say($"Unable to change Siege Date - Incorrect {unit} value only {least}-{most} is accepted!");return null;
        }
        DateTime? to=c.Arg(word) switch
        {
            "month"=>Within("month",d.Month-1+by,0,11,()=>d.AddMonths(by)),
            "day"=>Within("day",by,1,DateTime.DaysInMonth(d.Year,d.Month),()=>d.AddDays(by-d.Day)),
            "hour"=>Within("hour",by,0,23,()=>d.AddHours(by-d.Hour)),
            "min"=>Within("minute",by,0,59,()=>d.AddMinutes(by-d.Minute)),
            _=>null
        };
        if(to is not {} date)return null;
        long at=new DateTimeOffset(date).ToUnixTimeMilliseconds();
        if(at>=GameWorld.Millis)return at;
        c.Say("Unable to change Siege Date");return null;
    }
    static void Holds(Register On)
    {
        On("open close",null,c=>
        {
            Door? door=c.Int(1) is {} id?DoorData.getInstance().getDoor(id)??CastleManager.getInstance().getCastles().Select(k=>k.getDoor(id)).FirstOrDefault(d=>d!=null):c.Aim as Door;
            if(door==null)return c.Say("Incorrect target.");
            if(c.Name=="open")door.openMe();else door.closeMe();
            return true;
        });
        On("openall",null,c=>{foreach(var d in Doors)d.openMe();return true;});
        On("closeall",null,c=>{foreach(var d in Doors)d.closeMe();return true;});
        On("siege",null,c=>Hold(c) is {} hold?SiegePage(c,hold):true);
        On("add_attacker add_defender",null,c=>
        {
            if(Hold(c) is not {} hold)return true;
            if(c.Target?.getClan() is not {} clan)return c.Tell(M.INVALID_TARGET);
            if(hold.getOwnerId()==clan.Id)return c.Say("This clan holds the castle.");
            var siege=hold.Inner.getSiege();siege.Drop(clan.Id);(c.Name=="add_attacker"?siege.Attackers:siege.Defenders).Add(clan.Id);hold.getSiege().Keep();
            return SiegePage(c,hold);
        });
        On("add_guard","Usage: //add_guard castle npcId",c=>
        {
            if(Hold(c) is not {} hold)return true;
            if(c.Int(2) is not {} id||!Zone.Types.ContainsKey(id))return false;
            hold.Data.Guards.Add(new(){Npc=id,X=c.GM.X,Y=c.GM.Y,Z=c.GM.Z,Heading=c.GM.Heading,Amount=1,Respawn=600});GameWorld.Current.SaveRequested=true;
            return c.Say($"{Zone.Types[id].Name} will guard {hold.getName()} in every siege.");
        });
        On("list_siege_clans",null,c=>{Hold(c)?.getSiege().listRegisterClan(c.GM);return true;});
        On("clear_siege_list",null,c=>
        {
            if(Hold(c) is not {} hold)return true;
            var siege=hold.Inner.getSiege();siege.Attackers.Clear();siege.Defenders.Clear();siege.Volunteers.Clear();hold.getSiege().Keep();return SiegePage(c,hold);
        });
        On("restore_doors",null,c=>{if(Hold(c) is not {} hold)return true;hold.getSiege().RestoreDoors(false);return SiegePage(c,hold);});
        On("startsiege",null,c=>{if(Hold(c) is not {} hold)return true;hold.getSiege().Open();return SiegePage(c,hold);});
        On("endsiege",null,c=>
        {
            if(Hold(c) is not {} hold)return true;
            if(hold.getSiege().isInProgress()){hold.Inner.getSiege().EndsAt=0;hold.getSiege().Watch();}
            return SiegePage(c,hold);
        });
        On("setcastle",null,c=>
        {
            if(Hold(c) is not {} hold)return true;
            if(c.Target?.getClan() is not {} clan)return c.Tell(M.INVALID_TARGET);
            if(hold.getOwner()!=clan)Give(hold,clan);
            return SiegePage(c,hold);
        });
        On("removecastle",null,c=>
        {
            if(Hold(c) is not {} hold)return true;
            if(hold.getOwner() is not {} lord)return c.Say("Unable to remove castle.");
            Circlets.Take(lord,lord.Castle);lord.Castle=0;lord.broadcastClanStatus();CastleManager.getInstance().Watch();GameWorld.Current.SaveRequested=true;return SiegePage(c,hold);
        });
        On("setsiegetime","Usage: //setsiegetime castle <month|day|hour|min> value",c=>
        {
            if(Hold(c) is not {} hold)return true;
            var siege=hold.Inner.getSiege();
            if(c.Count>1)
            {
                if(c.Arg(2) is not ("month" or "day" or "hour" or "min")||c.Int(3)==null)return false;
                if(hold.getSiege().isInProgress())return c.Say("Unable to change Siege Date");
                if(Shift(c,2,siege.NextUnix*1000L) is {} at&&at/1000!=siege.NextUnix)
                {
                    siege.NextUnix=(int)(at/1000);hold.Data.RegistrationOver=at-GameWorld.Millis<=86400000;hold.getSiege().Keep();c.Say("Castle siege time for castle "+hold.getName()+" has been changed.");
                }
            }
            return c.Show("castlesiegetime.htm",("castleName",hold.getName()),("time",Day(siege.NextUnix*1000L)));
        });
        On("clanhall","Usage: //clanhall <clanHallId>",c=>Hall(c) is {} hall?HallPage(c,hall):c.Count>0);
        On("clanhallset","Usage: //clanhall <clanHallId>",c=>
        {
            if(Hall(c) is not {} hall)return c.Count>0;
            if(c.Target?.getClan() is not {} clan)return c.Tell(M.INVALID_TARGET);
            if(hall.getOwnerId()>0)return c.Say("This Clan Hall is not free!");
            if(clan.Hideout>0)return c.Say("You have already a Clan Hall!");
            if(HallAuctions.Own.Get(hall.getId()) is {} sale)HallAuctions.Own.Cancel(sale);
            hall.Give(clan);return HallPage(c,hall);
        });
        On("clanhalldel","Usage: //clanhall <clanHallId>",c=>
        {
            if(Hall(c) is not {} hall)return c.Count>0;
            if(hall.getOwner()==null)return c.Say("This Clan Hall is already free!");
            if(HallAuctions.Own.Get(hall.getId()) is {} sale)HallAuctions.Own.Cancel(sale);
            hall.Free();HallAuctions.Own.Offer(hall);return HallPage(c,hall);
        });
        On("clanhallopendoors clanhallclosedoors","Usage: //clanhall <clanHallId>",c=>
        {
            if(Hall(c) is not {} hall)return c.Count>0;
            hall.openCloseDoors(c.Name=="clanhallopendoors");
            return HallPage(c,hall);
        });
        On("clanhallteleportself","Usage: //clanhall <clanHallId>",c=>
        {
            if(Hall(c) is not {} hall)return c.Count>0;
            if((hall.getZone() as ResidenceZone)?.getSpawnLoc() is {} at)c.GM.teleToLocation(at,true);
            return HallPage(c,hall);
        });
        On("chsiege_siegablehall",null,c=>Arena(c) is {} hall?HallPage(c,hall):true);
        On("chsiege_setSiegeDate",null,c=>
        {
            if(Arena(c) is not {} hall)return true;
            if(c.Arg(2) is not {} text)return c.Say("The date format is incorrect. Try again.");
            if(!DateTime.TryParseExact(text,["d-M-yyyy;H:mm","dd-MM-yyyy;HH:mm"],CultureInfo.InvariantCulture,DateTimeStyles.AssumeLocal,out var at))return c.Say("You have to specify this format DD-MM-YYYY;HH:MM");
            long when=new DateTimeOffset(at).ToUnixTimeSeconds();
            if(HallWar.Of(hall.getId()) is not {} war)return c.Say(NO_WAR);
            if(war.Stage!=HallWar.Phase.REGISTERING)return c.Say("Cannot change siege date while hall is in siege");
            if(when*1000<=GameWorld.Millis)return c.Say("The given time is in the past!");
            war.Appoint(when*1000);
            c.GM.sendMessage(hall.getName()+" siege: "+Day(when*1000));return HallPage(c,hall);
        });
        On("chsiege_addAttacker chsiege_removeAttacker",null,c=>
        {
            if(Arena(c) is not {} hall)return true;
            bool add=c.Name.Equals("chsiege_addAttacker",StringComparison.OrdinalIgnoreCase);
            if(HallWar.Of(hall.getId()) is not {} war)return c.Say(NO_WAR);
            var on=war.Attackers;
            if(hall.isInSiege())return c.Say($"The clan hall is in siege, cannot {(add?"add":"remove")} attackers now.");
            Clan? clan;
            if(c.Arg(2) is {} name){clan=GameWorld.Current.Clans.Named(name);if(clan==null)return c.Say("The given clan does not exist!");}
            else if(c.GM.getTarget()==null)return c.Say("You must target a clan member of the attacker!");
            else if(c.Target==null)return c.Say("You must target a player with clan!");
            else{clan=c.Target.getClan();if(clan==null)return c.Say("Your target does not have any clan!");}
            string whose=c.Arg(2)==null?"Your target's clan":"The given clan";
            if(add&&!on.Add(clan.Id))return c.Say(whose+" is alredy participating!");
            if(!add&&!on.Remove(clan.Id))return c.Say(whose+" is not participating!");
            war.Keep();return HallPage(c,hall);
        });
        On("chsiege_clearAttackers",null,c=>
        {
            if(Arena(c) is not {} hall)return true;
            if(hall.isInSiege())return c.Say("The requested hall is in siege right now, cannot clear attacker list!");
            if(HallWar.Of(hall.getId()) is not {} war)return c.Say(NO_WAR);
            war.Attackers.Clear();war.Keep();return HallPage(c,hall);
        });
        On("chsiege_startSiege chsiege_endsSiege chsiege_listAttackers chsiege_forwardSiege",null,c=>
        {
            if(Arena(c) is not {} hall)return true;
            if(HallWar.Of(hall.getId()) is not {} war)return c.Say(NO_WAR);
            switch(c.Name.ToLowerInvariant())
            {
                case "chsiege_startsiege":if(war.isInProgress())c.Say("The requested clan hall is alredy in siege!");else war.StartNow();break;
                case "chsiege_endssiege":if(war.isInProgress())war.Finish();else c.Say("The requested clan hall is not in siege!");break;
                case "chsiege_listattackers":war.Show(c.GM);break;
                default:war.Forward();break;
            }
            return HallPage(c,hall);
        });
        On("fortsiege",null,c=>Keep(c) is {} fort?FortPage(c,fort):true);
        On("add_fortattacker",null,c=>
        {
            if(Keep(c) is not {} fort)return true;
            if(c.Target is not {} p)return c.Tell(M.THAT_IS_AN_INCORRECT_TARGET);
            if(fort.getSiege().addAttacker(p,false)==4)p.sendPacket(new SystemMessage(M.YOUR_CLAN_HAS_BEEN_REGISTERED_TO_S1_S_FORTRESS_BATTLE).addCastleId(fort.getResidenceId()));
            else p.sendMessage("During registering error occurred!");
            return FortPage(c,fort);
        });
        On("clear_fortsiege_list",null,c=>{if(Keep(c) is not {} fort)return true;foreach(var clan in fort.getSiege().getAttackerClans().ToArray())fort.getSiege().removeAttacker(clan);return FortPage(c,fort);});
        On("list_fortsiege_clans",null,c=>
        {
            if(Keep(c) is not {} fort)return true;
            foreach(var clan in fort.getSiege().getAttackerClans())c.Say($"{fort.getName()}: {clan.Name} attacks");
            return FortPage(c,fort);
        });
        On("startfortsiege",null,c=>{if(Keep(c) is not {} fort)return true;fort.getSiege().startSiege();return FortPage(c,fort);});
        On("endfortsiege",null,c=>{if(Keep(c) is not {} fort)return true;fort.getSiege().endSiege();return FortPage(c,fort);});
        On("spawn_fortdoors",null,c=>{if(Keep(c) is not {} fort)return true;foreach(var d in fort.Doors().ToArray()){d.doRevive();d.closeMe();}return FortPage(c,fort);});
        On("setfort",null,c=>
        {
            if(Keep(c) is not {} fort)return true;
            if(c.Target?.getClan() is not {} clan)return c.Tell(M.THAT_IS_AN_INCORRECT_TARGET);
            if(fort.getOwnerClan()!=clan)
            {
                if(fort.getOwnerClan() is {} old){old.Fort=0;old.ContractedCastle=0;old.broadcastClanStatus();}
                clan.Castle=0;clan.Fort=fort.getResidenceId();clan.ContractedCastle=0;clan.broadcastClanStatus();fort.Watch();CastleManager.getInstance().Watch();GameWorld.Current.SaveRequested=true;
            }
            if(fort.getSiege().isInProgress())fort.getSiege().endSiege();
            return FortPage(c,fort);
        });
        On("removefort",null,c=>
        {
            if(Keep(c) is not {} fort)return true;
            if(fort.getOwnerClan() is not {} clan)return c.Say("Unable to remove fort");
            clan.Fort=0;clan.ContractedCastle=0;clan.broadcastClanStatus();fort.Watch();GameWorld.Current.SaveRequested=true;return FortPage(c,fort);
        });
        On("territory_war",null,c=>c.Show("territorywar.htm"));
        On("territory_war_time",null,c=>
        {
            var war=TerritoryWarManager.getInstance();
            if(c.Count>0&&!war.isTWInProgress()&&Shift(c,1,war.getTWStartTimeInMillis()) is {} at)Wage(at);
            return c.Show("territorywartime.htm",("time",Day(war.getTWStartTimeInMillis())));
        });
        On("territory_war_start",null,c=>{var war=TerritoryWarManager.getInstance();if(!war.isTWInProgress()){Wage(GameWorld.Millis);war.Watch();}return true;});
        On("territory_war_end",null,c=>
        {
            var war=TerritoryWarManager.getInstance();if(!war.isTWInProgress())return true;
            Wage(GameWorld.Millis-TerritoryWarManager.WARLENGTH);GameWorld.Current.Clans.TerritoryWar.EndsAt=1;war.Watch();return true;
        });
        On("territory_wards_list",null,c=>
        {
            string Row(string name,IPositionable at)=>$"<table width=270><tr><td width=135 ALIGN=\"LEFT\">{name}</td><td width=135 ALIGN=\"RIGHT\">{Button("TeleTo",$"move_to {at.getX()} {at.getY()} {at.getZ()}",50,20)}</td></tr></table>";
            var battle=GameWorld.Current.Clans.Battle;string rows="";
            if(TerritoryWarManager.getInstance().isTWInProgress())
                foreach(int ward in Enumerable.Range(36572,9))
                    if(battle.Carrier(ward) is {} bearer&&GameWorld.Current.Of(bearer) is {} p)rows+=Row(Zone.Types.GetValueOrDefault(ward)?.Name+" - "+p.getName(),p);
                    else if(HighFiveQuests.WardBattle.Positions.TryGetValue((battle.Owner(ward),ward),out var at))rows+=Row(Zone.Types.GetValueOrDefault(ward)?.Name??"Ward",new Location(at.X,at.Y,at.Z));
            return Html(c.GM,"<html><title>Territory War</title><body><br><center><font color=\"LEVEL\">Active Wards List:</font></center>"+(rows.Length>0?rows:"<br><br><center>The Ward List is empty!<br>TW has probably NOT started!</center>")
                +"<br><center>"+Button("Back","territory_war",50)+"</center></body></html>");
        });
        On("manor",null,c=>
        {
            var m=CastleManorManager.getInstance();string Row(string what,string color,string value)=>$"<tr><td>{what}</td><td><font color={color}>{value}</font></td></tr>";
            string line=new('-',26);
            return c.Show("manor.htm",("status",m.Mode),("change",m.NextChange is {} next?Day(next):"-"),("castleInfo",string.Concat(CastleManager.getInstance().getCastles().Select(k=>
                Row("Name:","008000",k.getName())+Row("Current period cost:","FF9900",$"{m.getManorCost(k.getResidenceId(),false):N0} Adena")+Row("Next period cost:","FF9900",$"{m.getManorCost(k.getResidenceId(),true):N0} Adena")
                +$"<tr><td><font color=808080>{line}</font></td><td><font color=808080>{line}</font></td></tr>"))));
        });
        On("hellbound hellbound_setlevel","Usage: //hellbound_setlevel 0-11",c=>
        {
            var island=HellboundEngine.getInstance();
            if(c.Name=="hellbound_setlevel"){if(c.Int(1) is not (>=0 and <=11 and var level))return false;island.setLevel(level);GameWorld.Current.SaveRequested=true;}
            return c.Show("hellbound.htm",("hbstage",island.getLevel()),("trust",island.getTrust()),("maxtrust",island.getMaxTrust()),("mintrust",island.getMinTrust()));
        });
        On("gracia_seeds",null,Seeds);
        On("kill_tiat",null,c=>
        {
            var sod=SeedOfDestructionManager.getInstance();
            if(sod.getSoDState()==1)sod.increaseSoDTiatKilled();else c.Say("Tiat kills only count while the Seed of Destruction is in state 1.");
            return Seeds(c);
        });
        On("set_sodstate","Usage: //set_sodstate <1-2>",c=>
        {
            if(c.Int(1) is not ((1 or 2) and var state)){Seeds(c);return false;}
            GameWorld.Current.Globals.Destruction(state,GameWorld.Millis);SeedOfDestructionManager.getInstance().Watch();GameWorld.Current.SaveRequested=true;return Seeds(c);
        });
        On("set_soistage","Usage: //set_soistage <1-5>",c=>
        {
            if(c.Int(1) is not (>=1 and <=5 and var stage)){Seeds(c);return false;}
            GameWorld.Current.Infinity.Advance(stage);GameWorld.Current.SaveRequested=true;return Seeds(c);
        });
        On("set_soicount","Usage: //set_soicount <cohemenes|ekimus|hoedef> <count>, count within 0 and the configured threshold.",c=>
        {
            // The seed keeps one count: the one its stage asks for.
            var (stage,most)=c.Arg(1)?.ToLowerInvariant() switch{"cohemenes"=>(1,10),"ekimus"=>(2,5),"hoedef"=>(4,10),_=>(0,0)};var seed=GameWorld.Current.Infinity;
            if(stage==0||c.Int(2) is not (>=0 and var count)||count>most){Seeds(c);return false;}
            if(seed.getCurrentStage()!=stage){c.Say("The Seed of Infinity does not count these in stage "+seed.getCurrentStage()+".");return Seeds(c);}
            if(count==most)seed.Advance(stage+1);else seed.Progress=count;
            GameWorld.Current.SaveRequested=true;return Seeds(c);
        });
        On("grandboss",null,c=>c.Int(1) is {} id?Boss(c,id):c.Show("grandboss/grandboss.htm"));
        On("grandboss_skip","Usage: //grandboss_skip Id",c=>Rouse(c,"SKIP_WAITING",null));
        On("grandboss_respawn","Usage: //grandboss_respawn Id",c=>Rouse(c,"RESPAWN_ANTHARAS","RESPAWN_BAIUM"));
        On("grandboss_minions","Usage: //grandboss_minions Id",c=>Rouse(c,"DESPAWN_MINIONS","DESPAWN_MINIONS"));
        On("grandboss_abort","Usage: //grandboss_abort Id",c=>Rouse(c,"ABORT_FIGHT","ABORT_FIGHT"));
        On("mammon_respawn",null,c=>
        {
            if(!GameWorld.Current.Signs.isSealValidationPeriod())return c.Tell(M.THE_SSQ_COMPETITION_PERIOD_IS_UNDERWAY);
            foreach(var (id,name) in new[]{(31113,"Merchant"),(31126,"Blacksmith")})c.Say($"The {name} of Mammon will respawn in {(AutoSpawns.Own.Of(id)?.Wait??0)/60000} minute(s).");
            return true;
        });
        On("mammon_find","Usage: //mammon_find [teleportIndex] (where 1 = Blacksmith, 2 = Merchant)",c=>
        {
            if(c.Count>0&&c.Int(1)==null)return false;
            if(!GameWorld.Current.Signs.isSealValidationPeriod())return c.Tell(M.THE_SSQ_COMPETITION_PERIOD_IS_UNDERWAY);
            foreach(var (id,name,index) in new[]{(31126,"Blacksmith",1),(31113,"Merchant",2)})
                if(World.getNpc(id) is {} n){c.Say($"{name} of Mammon: {n.X} {n.Y} {n.Z}");if(c.Int(1)==index)c.GM.teleToLocation(n.getLocation(),true);}
                else c.Say(name+" of Mammon isn't registered for spawn.");
            return true;
        });
    }
    static Castle? Hold(Call c)
    {
        if(c.Arg(1) is {} name){if(CastleManager.getInstance().getCastle(name) is {} hold)return hold;c.Say("Castle "+name+" does not exist.");}
        var halls=ClanHallTable.getInstance();string Link(string command,ClanHall h,int wide)=>$"<td fixwidth={wide}><a action=\"bypass admin_{command} {h.getId()}\">{h.getName()}</a></td>";
        c.Show("castles.htm",("castles",Cells(CastleManager.getInstance().getCastles(),3,k=>$"<td fixwidth=90><a action=\"bypass admin_siege {k.getName()}\">{k.getName()}</a></td>")),
            ("siegableHalls",Cells(halls.Everything.Where(h=>halls.IsContested(h)),2,h=>Link("chsiege_siegablehall",h,90))),
            ("clanhalls",Cells(halls.getAuctionable().Where(h=>h.getOwnerId()>0),2,h=>Link("clanhall",h,134))),("freeclanhalls",Cells(halls.getAuctionable().Where(h=>h.getOwnerId()==0),2,h=>Link("clanhall",h,134))));
        return null;
    }
    static bool SiegePage(Call c,Castle hold)=>c.Show("castle.htm",("castleName",hold.getName()));
    /// <summary>A new lord. In the middle of a siege the sides change as if the clan had engraved.</summary>
    static void Give(Castle hold,Clan clan)
    {
        if(clan.Castle>0){clan.Castle=0;CastleManager.getInstance().Watch();}
        if(hold.getSiege().isInProgress()){hold.getSiege().Crown(clan);return;}
        if(hold.getOwner() is {} old){Circlets.Take(old,old.Castle);old.Castle=0;old.broadcastClanStatus();}
        clan.Fort=0;clan.ContractedCastle=0;clan.Castle=hold.getResidenceId();hold.Inner.getSiege().Drop(clan.Id);hold.getSiege().Keep();
        CastleManager.getInstance().Watch();clan.broadcastClanStatus();GameWorld.Current.SaveRequested=true;
    }
    static ClanHall? Hall(Call c)
    {
        if(c.Arg(1)==null)return null;
        var hall=ClanHallTable.getInstance().Everything.FirstOrDefault(h=>h.getId()==c.Int(1));
        if(hall==null)c.Say("Clan hall "+c.Arg(1)+" does not exist.");
        return hall;
    }
    const string NO_WAR="The given hall does not have any attached siege!";
    static ClanHall? Arena(Call c)
    {
        if(c.Arg(1)==null){c.Say("You have to specify the hall id at least");return null;}
        var halls=ClanHallTable.getInstance();var hall=halls.Everything.FirstOrDefault(h=>h.getId()==c.Int(1)&&halls.IsContested(h));
        if(hall==null)c.Say("Could not find he desired siegable hall ("+c.Arg(1)+")");
        return hall;
    }
    static bool HallPage(Call c,ClanHall hall)
    {
        bool arena=ClanHallTable.getInstance().IsContested(hall);
        return c.Show(arena?"siegablehall.htm":"clanhall.htm",("clanhallName",hall.getName()),("clanhallId",hall.getId()),("clanhallOwner",hall.getOwner()?.Name??(arena?"No Owner":"None")));
    }
    static Fort? Keep(Call c)
    {
        if(FortManager.getInstance().getFortById(c.Int(1)??0) is {} fort)return fort;
        c.Show("forts.htm",("forts",Cells(FortManager.getInstance().getForts(),3,f=>$"<td fixwidth=90><a action=\"bypass -h admin_fortsiege {f.getResidenceId()}\">{f.getName()} id: {f.getResidenceId()}</a></td>")));
        return null;
    }
    static bool FortPage(Call c,Fort fort)=>c.Show("fort.htm",("fortName",fort.getName()),("fortId",fort.getResidenceId()));
    static void Wage(long at){GameWorld.Current.Globals.set("TerritoryWarStart",at);GameWorld.Current.SaveRequested=true;}
    static bool Seeds(Call c)
    {
        var g=GameWorld.Current.Globals;int sod=SeedOfDestructionManager.getInstance().getSoDState();var soi=GameWorld.Current.Infinity;int stage=soi.getCurrentStage();
        string Count(int at,int most)=>(stage==at?soi.Progress:stage>at?most:0)+" / "+most;
        long until=g.getLong("TiatUntil");
        return c.Show("graciaseeds.htm",("sodstage",sod+" ("+(sod==1?"Attack":"Conquest Complete")+")"),("sodtiatkill",g.getLong("TiatKills")+" / "+GraciaSeedsConfig.SOD_TIAT_KILL_COUNT),("sodlastchange",g.getLong("SoDChanged") is >0 and var last?When(last):"-"),("sodtime",sod==2?When(until):"-"),
            ("soistage",stage+" ("+stage switch{1=>"Attack Cohemenes",2=>"Attack Ekimus",3=>"Seed Open",4=>"Defense Erosion",_=>"Defense Complete"}+")"),
            ("cohemeneskills",Count(1,GraciaSeedsConfig.SOI_COHEMENES_KILL_COUNT)),("ekimuskills",Count(2,GraciaSeedsConfig.SOI_EKIMUS_KILL_COUNT)),("hoedefcount",Count(4,GraciaSeedsConfig.HALL_OF_EROSION_DEFENCES_COUNT)),("soitime",stage==3?When(soi.OpenUntil*1000):"-"));
    }
    const int ANTHARAS=29068,BAIUM=29020;
    static readonly Dictionary<int,(string Page,int Lair)> lairs=new(){[ANTHARAS]=("antharas",70050),[29028]=("valakas",70052),[BAIUM]=("baium",70051),[29001]=("queenant",0),[29014]=("orfen",0),[29006]=("core",0),[29022]=("zaken",70053),[29045]=("frintezza",70054)};
    static bool Boss(Call c,int id)
    {
        if(!lairs.TryGetValue(id,out var row))return c.Say("Wrong ID!");
        var m=GrandBossManager.getInstance();int now=m.getStatus(id);bool four=id is ANTHARAS or BAIUM or 29028 or 29045;
        var (text,color)=(four,now) switch{(_,0)=>("Alive","00FF00"),(true,1)=>("Waiting","FFFF00"),(true,2)=>("In Fight","FF9900"),(true,3) or (false,1)=>("Dead","FF0000"),_=>("Unknown","777777")};
        return c.Show($"grandboss/grandboss_{row.Page}.htm",("bossStatus",text),("bossColor",color),("respawnTime",now==(four?3:1)?Day(m.getStatSet(id)?.getLong("respawn_time")??0):"Already respawned!"),
            ("playersInside",row.Lair>0&&ZoneManager.getInstance().getZoneById(row.Lair) is {} lair?lair.getPlayersInside().Count():"Zone not found!"));
    }
    static bool Rouse(Call c,string dragon,string? angel)
    {
        if(c.Int(1) is not {} id)return false;
        var (script,word)=id switch{ANTHARAS=>("Antharas",dragon),BAIUM=>("Baium",angel),_=>("",null)};
        if(word==null||GameWorld.Current.Scripts.GetValueOrDefault(script) is not {} one)return c.Say("Wrong ID!");
        one.notifyEvent(word,null,c.GM);return Boss(c,id);
    }
}
