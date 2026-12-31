namespace HighFiveWorld;
using System.Globalization;
using HighFiveQuests;
using M=SystemMessageId;
internal static partial class Admin
{
    /// <summary>Punishments, petitions and rescuing characters that are stuck.</summary>
    static void Order(Register On)
    {
        On("punishment",null,Penalty);
        On("punishment_add",null,c=>Punish(c,c.Arg(1),c.Arg(2),c.Arg(3),c.Arg(4),c.From(5)));
        On("punishment_remove",null,c=>Pardon(c,c.Arg(1),c.Arg(2),c.Arg(3)));
        void Pair(string on,string off,PenaltyAffect affect,PenaltyType type,string reason)
        {
            On(on,$"Usage: //{on.Split(' ')[0]} <name>",c=>c.Arg(1) is {} name&&Punish(c,name,affect.ToString(),type.ToString(),"0",reason));
            On(off,$"Usage: //{off.Split(' ')[0]} <name>",c=>c.Arg(1) is {} name&&Pardon(c,name,affect.ToString(),type.ToString()));
        }
        Pair("ban_acc","unban_acc",PenaltyAffect.ACCOUNT,PenaltyType.BAN,"Banned by admin");
        Pair("ban_char","unban_char",PenaltyAffect.CHARACTER,PenaltyType.BAN,"Banned by admin");
        Pair("ban_chat banchat chatban","unban_chat unbanchat chatunban",PenaltyAffect.CHARACTER,PenaltyType.CHAT_BAN,"Chat banned by admin");
        Pair("jail","unjail",PenaltyAffect.CHARACTER,PenaltyType.JAIL,"Jailed by admin");
        On("ban_menu",null,c=>{if(c.Arg(1) is {} name)Also(c.GM,"ban_char "+name);return c.Show("charmanage.htm");});
        On("unban_menu",null,c=>{if(c.Arg(1) is {} name)Also(c.GM,"unban_char "+name);return c.Show("charmanage.htm");});
        On("hide","//hide [on|off]",c=>c.Arg(1) switch
        {
            "on"=>c.Say(Access.Hide(c.GM,true)?"Now, you cannot be seen.":"Currently, you cannot be seen."),
            "off"=>c.Say(Access.Hide(c.GM,false)?"Now, you can be seen.":"Currently, you can be seen."),_=>false
        });

        On("view_petitions",null,c=>{Petitions.Overview(c.GM);return true;});
        On("view_petition","Usage: //view_petition <id>",c=>{if(c.Int(1) is not {} id)return false;Petitions.View(c.GM,id);return true;});
        On("accept_petition","Usage: //accept_petition <id>",c=>
        {
            if(c.Int(1) is not {} id)return false;
            if(Petitions.Talking(c.GM))return c.Tell(M.YOU_MAY_ONLY_SUBMIT_ONE_PETITION_ACTIVE_AT_A_TIME);
            if(Petitions.Taken(id))return c.Tell(M.YOUR_PETITION_IS_BEING_PROCESSED);
            return Petitions.Accept(c.GM,id)||c.Tell(M.NOT_UNDER_PETITION_CONSULTATION);
        });
        On("reject_petition","Usage: //reject_petition <id>",c=>
        {
            if(c.Int(1) is not {} id)return false;
            if(!Petitions.Reject(c.GM,id))c.Tell(M.FAILED_TO_CANCEL_PETITION_PLEASE_TRY_AGAIN_LATER);
            Petitions.Overview(c.GM);return true;
        });
        On("reset_petitions",null,c=>{if(Petitions.Busy)return c.Tell(M.YOUR_PETITION_IS_BEING_PROCESSED);Petitions.Reset();return true;});
        On("force_peti","Usage: //force_peti text",c=>
        {
            if(c.Rest.Length==0)return false;
            if(c.Target is not {} p)return c.Tell(M.INVALID_TARGET);
            Petitions.Force(c.GM,p,c.Rest);return true;
        });
        On("repair restore","Usage: //repair <player_name>",c=>
        {
            // The rescued character has to be out of the world, or it would overwrite its own rescue.
            if(c.Arg(1) is not {} name)return false;
            if(World.getPlayer(name)!=null)return c.Say($"{name} is in the game.");
            return c.Say(GameWorld.Current.Realm?.Repair(name)==true?$"{name} was brought to safety.":"Character not found.");
        });
    }
    /// <summary>The key punishments of a name are kept under. Null, with an answer, when there is no such name.</summary>
    static string? Key(Call c,string name,PenaltyAffect affect)
    {
        var realm=GameWorld.Current.Realm;
        if(affect==PenaltyAffect.CHARACTER)
        {
            int id=World.getPlayer(name)?.ObjectId??realm?.Everyone.FirstOrDefault(h=>h.Name.equalsIgnoreCase(name))?.Id??0;
            if(id!=0)return id.ToString(CultureInfo.InvariantCulture);
        }
        else if(affect!=PenaltyAffect.ACCOUNT||realm?.HasAccount(name)==true)return name;
        c.GM.sendPacket(new SystemMessage(M.S1_DOES_NOT_EXIST).addString(name));return null;
    }
    static bool Penalty(Call c)
    {
        string types=string.Join(';',Enum.GetNames<PenaltyType>()),affects=string.Join(';',Enum.GetNames<PenaltyAffect>());
        switch(c.Arg(1))
        {
            case "info":
                if(c.Arg(2) is not {} name||c.Arg(3) is not {} kind)return c.Say("Not enough data specified!");
                if(!Enum.TryParse(kind,true,out PenaltyAffect affect)||!Enum.IsDefined(affect))return c.Say("Incorrect value specified for affect type!");
                return Key(c,name,affect) is not {} key||c.Show("punishments/punishment-info.htm",("player_name",name),("affects",affects),("affect_type",affect),
                    ("punishments",string.Concat(Enum.GetValues<PenaltyType>().Select(t=>Penalties.Find(key,affect,t)).OfType<PenaltyRecord>().Select(r=>
                        $"<tr><td><font color=\"LEVEL\">{r.Type}</font></td><td>{(r.Expires>0?When(r.Expires):"never")}</td><td>{LINK}punishment_remove {name} {affect} {r.Type}\">Remove</a></td></tr>"))));
            case "player":
                if(((c.Arg(2) is {} who?World.getPlayer(who):null)??c.Target) is not {} p)return c.Say("You must target player!");
                return c.Show("punishments/punishment-player.htm",("player_name",p.getName()),("punishments",types),("acc",GameWorld.Current.Realm?.NameOfAccount(p.ObjectId)??""),("char",p.getName()),("ip","N/A"),("hwid","Unknown"));
            default:return c.Show("punishments/punishment.htm",("punishments",types),("affects",affects));
        }
    }
    static bool Punish(Call c,string? name,string? on,string? what,string? minutes,string reason)
    {
        if(name==null||on==null||what==null||minutes==null||reason.Length==0)return c.Say("Please fill all the fields!");
        if(!long.TryParse(minutes,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out long time)||time is < -1 or >int.MaxValue)return c.Say("Incorrect value specified for expiration time!");
        if(!Enum.TryParse(on,true,out PenaltyAffect affect)||!Enum.TryParse(what,true,out PenaltyType type)||!Enum.IsDefined(affect)||!Enum.IsDefined(type))return c.Say("Incorrect value specified for affect/punishment type!");
        // Everybody connects through this computer, so an address or a machine stands for nobody.
        if(affect is PenaltyAffect.IP or PenaltyAffect.HWID){c.Say("You've entered an incorrect IP address!");c.GM.sendMessage("You cannot ban any local address!");return true;}
        if(Key(c,name,affect) is not {} key)return true;
        if(Penalties.Find(key,affect,type)!=null)return c.Say("Target is already affected by that punishment.");
        Penalties.Start(new(){Key=key,Affect=affect,Type=type,Expires=time>0?GameWorld.Millis+time*60000:0,Reason=reason.Replace("<","&lt;").Replace(">","&gt;"),By=c.GM.getName()});
        c.Say($"Punishment {type} have been applied to: {affect} {name}!");
        return Penalty(new(c.GM,$"punishment info {name} {affect}"));
    }
    static bool Pardon(Call c,string? name,string? on,string? what)
    {
        if(name==null||on==null||what==null)return c.Say("Not enough data specified!");
        if(!Enum.TryParse(on,true,out PenaltyAffect affect)||!Enum.TryParse(what,true,out PenaltyType type)||!Enum.IsDefined(affect)||!Enum.IsDefined(type))return c.Say("Incorrect value specified for affect/punishment type!");
        if(Key(c,name,affect) is not {} key)return true;
        if(Penalties.Find(key,affect,type) is not {} r)return c.Say("Target is not affected by that punishment!");
        Penalties.Stop(r);c.Say($"Punishment {type} have been stopped to: {affect} {name}!");
        return Penalty(new(c.GM,$"punishment info {name} {affect}"));
    }

    /// <summary>Quests of players, scripts of units and the zones around.</summary>
    static void Events(Register On)
    {
        On("charquestmenu","Usage: //charquestmenu <player_name>",c=>
        {
            var p=c.Arg(1) is {} name?World.getPlayer(name):c.Target;
            if(p==null)return c.Tell(M.INVALID_TARGET);
            switch(c.Arg(2))
            {
                case null:return Html(c.GM,$"<html><body><table width=270><tr><td width=45>{Button("Main","admin",45)}</td><td width=180><center>Player: {p.getName()}</center></td><td width=45>{Button("Back","admin6",45)}</td></tr></table>"
                    +$"Quest Menu for <font color=\"LEVEL\">{p.getName()}</font> (ID:{p.ObjectId})<br><center><table width=250>"
                    +string.Concat(new[]{("CREATED",0),("STARTED",1),("COMPLETED",2),("All",3)}.Select(x=>$"<tr><td>{Button(x.Item1,$"charquestmenu {p.getName()} {x.Item2}",85)}</td></tr>"))
                    +$"<tr><td><br><br>Manual Edit by Quest number:<br></td></tr><tr><td><edit var=\"qn\" width=50 height=15><br>{Button("Edit",$"charquestmenu {p.getName()} $qn custom",50)}</td></tr></table></center></body></html>");
                case "0" or "1" or "2" or "3" when c.Arg(3)!="custom":
                    int want=c.Int(2)!.Value;
                    var (rows,pager)=Page(Quest.All.Where(q=>q.Id>0&&p.P.Stages.TryGetValue(q.Id,out int stage)&&(want==3||stage switch{0=>0,<0=>2,_=>1}==want)).OrderBy(q=>q.Id).ToArray(),20,c.Page,$"bypass -h admin_charquestmenu {p.getName()} {want}");
                    return Html(c.GM,$"<html><body>Character: <font color=\"LEVEL\">{p.getName()}</font><br>Quests with state: <font color=\"LEVEL\">{(want==3?"All":phases[want])}</font><br><table width=250>"
                        +string.Concat(rows.Select(q=>$"<tr><td>{LINK}charquestmenu {p.getName()} {q.Name}\">{q.Name}</a></td></tr>"))+"</table>"+pager+"</body></html>");
                case {} id:
                    if(Find(id) is {} quest)return QuestPage(c.GM,p,quest);
                    return Html(c.GM,$"<html><body><center><font color=\"ee0000\">Quest with number </font><font color=\"LEVEL\">{id.Replace("<","&lt;")}</font><font color=\"ee0000\"> doesn't exist!</font></center></body></html>");
            }
        });
        On("setcharquest","Usage: //setcharquest <player_name> <quest> <state|variable> <value>",c=>
        {
            if(c.Count<4||Find(c.Arg(2)!) is not {} quest)return false;
            if(World.getPlayer(c.Arg(1)!) is not {} p)return c.Tell(M.INVALID_TARGET);
            string key=c.Arg(3)!,value=c.Arg(4)!;var held=new HighFiveQuests.QuestState(quest,p.Q);
            if(key=="state")
                switch(value)
                {
                    case "COMPLETED":held.exitQuest(c.Arg(5)=="1");break;
                    case "DELETE":held.exitQuest(true);break;
                    case "CREATE":held.setCond(1);break;
                    case "CC":held.exitQuest(false);break;
                    default:return false;
                }
            else if(value=="delete")held.unset(key);
            else if(key=="cond"){if(!int.TryParse(value,out int cond)||cond<0)return false;held.setCond(cond);}
            else held.set(key,value);
            p.Changed();return QuestPage(c.GM,p,quest);
        });
        On("show_quests",null,c=>
        {
            if(c.GM.getTarget()==null)return c.Say("Get a target first.");
            if(c.GM.getTarget() is not Creature who)return c.Say("Invalid Target.");
            int id=who.getId();
            var names=GameWorld.Current.Scripts.Values.Where(s=>s.Watches(id)).Select(s=>s.getName()).Concat(who is Player?[]:Quest.All.Where(q=>q.Starts.Contains(id)||q.Talk.Contains(id)||q.Kills.Contains(id)).Select(q=>q.Name)).Distinct().Order(StringComparer.Ordinal);
            return c.Show("npc-quests.htm",("quests",string.Concat(names.Select(n=>$"<tr><td colspan=\"4\"><font color=\"LEVEL\">{LINK}quest_info {n}\">{n}</a></font></td></tr>"))),("objid",who.ObjectId),("questName",""));
        });
        On("quest_info","Usage: //quest_info <script>",c=>
        {
            if(c.Arg(1) is not {} name)return false;
            string Row(string what,object value)=>$"<tr><td colspan=\"4\"><table width=270 border=0 bgcolor=131210><tr><td width=270><font color=\"LEVEL\">{what}:</font> <font color=00FF00>{value}</font></td></tr></table></td></tr>";
            string List(ICollection<int> ids,int most)=>ids.Count+": "+string.Join(", ",ids.Order().Take(most));
            string rows;
            if(GameWorld.Current.Scripts.GetValueOrDefault(name) is {} script)
            {
                var hooks=script.Watching.ToArray();
                rows=Row("ID",-1)+Row("Name",script.getName())+Row("Path",script.getPath())+Row("Events",hooks.Select(h=>h.Hook).Distinct().Count()+": "+string.Join(", ",hooks.Select(h=>h.Hook).Distinct().Take(10)))
                    +Row("NPCs",List(hooks.Select(h=>h.Id).ToHashSet(),50))+Row("Timers",script.PendingTimers);
            }
            else if(Find(name) is {} quest)
                rows=Row("ID",quest.Id)+Row("Name",quest.Name)+Row("NPCs",List(quest.Starts.Concat(quest.Talk).Concat(quest.Kills).ToHashSet(),50))+(quest.Items.Count>0?Row("Items",List(quest.Items,20)):"");
            else return c.Say($"Couldn't find quest or script with name {name}!");
            return c.Show("npc-quests.htm",("quests",rows),("questName",name));
        });
        On("zone_check",null,c=>
        {
            var p=c.GM;string Yes(ZoneId z)=>p.isInsideZone(z)?"<font color=\"LEVEL\">YES</font>":"NO";
            c.Show("zone.htm",("PEACE",Yes(ZoneId.PEACE)),("PVP",Yes(ZoneId.PVP)),("SIEGE",Yes(ZoneId.SIEGE)),("TOWN",Yes(ZoneId.TOWN)),("CASTLE",Yes(ZoneId.CASTLE)),("FORT",Yes(ZoneId.FORT)),("HQ",Yes(ZoneId.HQ)),("CLANHALL",Yes(ZoneId.CLAN_HALL)),
                ("LAND",Yes(ZoneId.LANDING)),("NOLAND",Yes(ZoneId.NO_LANDING)),("NOSUMMON",Yes(ZoneId.NO_SUMMON_FRIEND)),("WATER",Yes(ZoneId.WATER)),("SWAMP",Yes(ZoneId.SWAMP)),("DANGER",Yes(ZoneId.DANGER_AREA)),("NOSTORE",Yes(ZoneId.NO_STORE)),("SCRIPT",Yes(ZoneId.SCRIPT)),
                ("ZLIST",string.Concat(ZoneManager.getInstance().Around(p).Select(z=>z.getName().Length>0?z.getName()+(z.getId()<300000?$" ({z.getId()})":"")+"<br1> ":z.getId()+" "))));
            int x=(p.X>>15)+20,y=(p.Y>>15)+18;var region=MapRegionData.getInstance().getMapRegion(p.X,p.Y);
            c.Say($"MapRegion: x:{x} y:{y} ({region?.LocId??0})");c.Say($"GeoRegion: {x}_{y}");c.Say("Closest Town: "+(region?.Town??"none"));
            if(p.getInstanceId()==0)
                foreach(var (name,where) in new[]{("Castle",TeleportWhereType.CASTLE),("ClanHall",TeleportWhereType.CLANHALL),("SiegeFlag",TeleportWhereType.SIEGEFLAG),("Town",TeleportWhereType.TOWN)})
                {
                    var at=MapRegionData.getInstance().getTeleToLocation(p,where);c.Say($"TeleToLocation ({name}): x:{at.getX()} y:{at.getY()} z:{at.getZ()}");
                }
            return true;
        });
    }
    static readonly string[] phases=["CREATED","STARTED","COMPLETED"];
    static Quest? Find(string name)=>int.TryParse(name,out int id)?Quest.All.FirstOrDefault(q=>q.Id==id&&id>0):Quest.All.FirstOrDefault(q=>q.Name==name);
    static bool QuestPage(Player gm,Player p,Quest quest)
    {
        string To(string text,string rest,int width)=>Button(text,$"setcharquest {p.getName()} {quest.Name} {rest}",width);
        string head=$"<html><body>Character: <font color=\"LEVEL\">{p.getName()}</font><br>Quest: <font color=\"LEVEL\">{quest.Name}</font><br>State: <font color=\"LEVEL\">";
        if(!p.P.Stages.TryGetValue(quest.Id,out int stage))
            return Html(gm,head+$"N/A</font><br><br><center>Start this Quest for player:<br>{To("Create Quest","state CREATE",100)}<br><br><font color=\"ee0000\">Only for Unrepeateble quests:</font><br>{To("Create & Complete","state CC",130)}<br><br></center></body></html>");
        string prefix=quest.Id+"/";
        var values=p.P.Vars.Where(v=>v.Key.StartsWith(prefix,StringComparison.Ordinal)).Select(v=>(Key:v.Key[prefix.Length..],v.Value)).OrderBy(v=>v.Key,StringComparer.Ordinal).ToList();
        if(stage>0)values.Insert(0,("cond",stage.ToString(CultureInfo.InvariantCulture)));
        return Html(gm,head+$"{phases[stage<0?2:stage>0?1:0]}</font><br><br><center><table width=250><tr><td>Var</td><td>Value</td><td>New Value</td><td>&nbsp;</td></tr>"
            +string.Concat(values.Select(v=>$"<tr><td>{v.Key}</td><td>{v.Value.Replace("<","&lt;")}</td><td><edit var=\"var{v.Key}\" width=80 height=15></td><td>{To("Set",$"{v.Key} $var{v.Key}",30)}</td><td>{To("Del",v.Key+" delete",30)}</td></tr>"))
            +$"</table><br><br><table width=250><tr><td>Repeatable quest:</td><td>Unrepeatable quest:</td></tr><tr><td>{To("Quest Complete","state COMPLETED 1",120)}</td><td>{To("Quest Complete","state COMPLETED 0",120)}</td></tr></table><br><br>"
            +$"<font color=\"ff0000\">Delete Quest from DB:</font><br>{To("Quest Delete","state DELETE",120)}</center></body></html>");
    }
}
