using System.Globalization;
using System.Xml.Linq;
using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>What a rank of the staff may do (AccessLevels.xml).</summary>
internal sealed record AccessLevel(int Id,string Name,int NameColor,int TitleColor,bool Staff,bool Views,int Child);
/// <summary>The rank a command asks for and whether it wants a confirmation first (AdminCommands.xml).</summary>
internal sealed record AccessRight(int Level,bool Confirm);
internal static class Access
{
    internal const int MASTER=100;
    static readonly Table<Dictionary<int,AccessLevel>> levelTable=new(()=>XElement.Load(DataFile.At("world","config","AccessLevels.xml")).Elements("access").Select(e=>new AccessLevel((int)e.Attribute("level")!,(string)e.Attribute("name")!,
        Color(e,"nameColor"),Color(e,"titleColor"),(bool)e.Attribute("isGM")!,(bool)e.Attribute("allowAltg")!,(int?)e.Attribute("childAccess")??0)).ToDictionary(l=>l.Id));
    static Dictionary<int,AccessLevel> levels=>levelTable.Value;
    static readonly Table<Dictionary<string,AccessRight>> rightTable=new(()=>XElement.Load(DataFile.At("world","config","AdminCommands.xml")).Elements("admin")
        .GroupBy(e=>(string)e.Attribute("command")!).ToDictionary(g=>g.Key,g=>new AccessRight((int)g.Last().Attribute("accessLevel")!,(bool?)g.Last().Attribute("confirmDlg")==true)));
    static Dictionary<string,AccessRight> rights=>rightTable.Value;
    static int Color(XElement e,string name)=>int.Parse((string)e.Attribute(name)!,NumberStyles.HexNumber,CultureInfo.InvariantCulture);
    internal static AccessLevel Of(int level)=>GeneralConfig.EVERYBODY_HAS_ADMIN_RIGHTS&&level>=0?levels[levels.Keys.Max()]:levels.GetValueOrDefault(level)??levels[level<0?-1:0];
    internal static AccessLevel? Known(int level)=>levels.GetValueOrDefault(level);
    internal static AccessLevel Of(Player p)=>Of(p.P.AccessLevel);
    internal static bool Staff(int level)=>level>0&&Of(level).Staff;
    /// <summary>Ranks include the ones below them. A command nobody listed is for the highest rank only.</summary>
    internal static bool May(Player p,string command)=>May(Of(p),(rights.GetValueOrDefault(command)??new(MASTER,false)).Level);
    static bool May(AccessLevel own,int asked)
    {
        for(int i=0;i<levels.Count;i++)
        {
            if(own.Id==asked)return true;
            if(own.Child<=0||own.Child==own.Id)return false;
            own=Of(own.Child);
        }
        return false;
    }
    internal static bool Confirms(string command)=>rights.GetValueOrDefault(command)?.Confirm==true;

    // Who is on duty
    internal static IEnumerable<Player> OnDuty(bool hidden)=>GameWorld.Current.Everyone.Where(p=>p.isGM()&&(hidden||p.Listed)).ToArray();
    internal static void Tell(string text){foreach(var p in OnDuty(true))p.sendMessage(text);}
    internal static void Tell(byte[] packet){foreach(var p in OnDuty(true))p.Post(packet);}
    internal static bool List(Player p)
    {
        var staff=OnDuty(p.isGM()).ToArray();
        if(staff.Length==0){p.sendPacket(M.THERE_ARE_NO_GMS_CURRENTLY_VISIBLE_IN_THE_PUBLIC_LIST_AS_THEY_MAY_BE_PERFORMING_OTHER_FUNCTIONS_AT_THE_MOMENT);return true;}
        p.sendPacket(M.GM_LIST);
        foreach(var g in staff)p.sendPacket(new SystemMessage(M.GM_C1).addString(g.getName()+(g.Listed?"":" (invis)")));
        return true;
    }
    /// <summary>Members of the staff arrive unseen, untouchable and unlisted (GMStartupBuilderHide), or with what the single keys give them.</summary>
    internal static void Entered(Player p)
    {
        if(p.isGM())
        {
            if(GeneralConfig.GM_STARTUP_BUILDER_HIDE&&May(p,"hide"))
            {
                Hide(p,true);
                foreach(string line in new[]{"hide is default for builder.","FriendAddOff is default for builder.","whisperoff is default for builder."})Note(p,line);
            }
            else
            {
                if(GeneralConfig.GM_STARTUP_INVULNERABLE&&May(p,"invul"))p.setInvul(true);
                if(GeneralConfig.GM_STARTUP_INVISIBLE&&May(p,"invisible"))p.setInvisible(true);
                if(GeneralConfig.GM_STARTUP_SILENCE&&May(p,"silence"))p.P.BlockAll=true;
                if(GeneralConfig.GM_STARTUP_DIET_MODE&&May(p,"diet")){p.P.Diet=true;p.Changed();}
            }
            if(GeneralConfig.GM_STARTUP_AUTO_LIST&&May(p,"gmliston"))p.Listed=true;
            Colour(p);
        }
        Penalties.Entered(p);Petitions.Entered(p);
    }
    /// <summary>Name and title take the colours of the access level.</summary>
    internal static void Colour(Player p){var level=Of(p);p.P.NameColor=level.NameColor;p.P.TitleColor=level.TitleColor;}
    internal static bool Hide(Player p,bool on)
    {
        if(p.Hiding==on)return false;
        p.Hiding=on;p.setInvul(on);p.P.BlockAll=on;p.setInvisible(on);p.Changed();return true;
    }
    /// <summary>A line only the builder sees.</summary>
    internal static void Note(Player p,string text)=>p.Post(Packet((int)ServerPackets.SAY2,0,0,"SYS",-1,text));

    // Listening in
    internal static void Snoop(Player staff,Player on){on.Snoopers.Add(staff);}
    internal static bool SnoopEnds(Player staff,int id)=>World.getPlayer(id)?.Snoopers.Remove(staff)==true;
    internal static void Overheard(Player p,int type,string speaker,string text)
    {
        p.Snoopers.RemoveWhere(s=>!s.isOnline());
        foreach(var s in p.Snoopers)s.Post(Packet((int)ServerPackets.SNOOP,p.ObjectId,p.getName(),0,type,speaker,text));
    }
    /// <summary>Shows somebody the door. The connection closes once the last packets are out.</summary>
    internal static void Kick(Player p,bool closing=false){p.Post(closing?Packets.ServerClose():Packets.LeaveWorld());p.Kicked=true;}
}

internal enum PenaltyAffect {ACCOUNT,CHARACTER,IP,HWID}
internal enum PenaltyType {BAN,CHAT_BAN,PARTY_BAN,JAIL}
internal sealed class PenaltyRecord
{
    public string Key {get;set;}="";
    public PenaltyAffect Affect {get;set;}
    public PenaltyType Type {get;set;}
    /// <summary>Unix milliseconds, 0 for ever.</summary>
    public long Expires {get;set;}
    public string Reason {get;set;}="";
    public string By {get;set;}="";
}
/// <summary>Bans, muted and jailed characters (PunishmentManager). Every player connects from this computer, so addresses are never punished.</summary>
internal static class Penalties
{
    static readonly Location cell=new(-114356,-249645,-2984),gate=new(17836,170178,-3507);
    static List<PenaltyRecord> All=>GameWorld.Current.Save.Penalties;
    static bool Counts(PenaltyRecord r,long now)=>r.Expires<=0||r.Expires>now;
    internal static PenaltyRecord? Find(string key,PenaltyAffect affect,PenaltyType type)=>All.Find(r=>r.Affect==affect&&r.Type==type&&r.Key.Equals(key,StringComparison.OrdinalIgnoreCase)&&Counts(r,GameWorld.Millis));
    internal static string? Account(int id)=>GameWorld.Current.Realm?.NameOfAccount(id);
    internal static bool Has(int id,PenaltyType type)=>All.Count>0&&(Find(id.ToString(),PenaltyAffect.CHARACTER,type)!=null||Account(id) is {} name&&Find(name,PenaltyAffect.ACCOUNT,type)!=null);
    internal static bool Has(Player p,PenaltyType type)=>Has(p.ObjectId,type);
    internal static bool Jailed(Player p)=>Has(p,PenaltyType.JAIL);
    /// <summary>Whether an account may bring this character into the world.</summary>
    internal static bool Barred(string account,int id)=>All.Count>0&&(Find(account,PenaltyAffect.ACCOUNT,PenaltyType.BAN)!=null||Find(id.ToString(),PenaltyAffect.CHARACTER,PenaltyType.BAN)!=null);
    /// <summary>Five seconds after somebody was caught cheating, what the settings say happens (IllegalPlayerActionTask).</summary>
    internal static void Illegal(Player p,string what,string? penalty=null)
    {
        string how=penalty??Settings.Text("General.ini","DefaultPunish","KICK").ToUpperInvariant();
        string[] said=how switch{"KICK"=>["You will be kicked for illegal action, GM informed."],"KICKBAN"=>["You are banned for illegal action, GM informed."],"JAIL"=>["Illegal action performed!","You will be teleported to GM Consultation Service area and jailed."],_=>[]};
        foreach(string s in said)p.sendMessage(s);
        ThreadPool.schedule(()=>
        {
            Java.LOGGER.info($"AUDIT, {what}, [{p.ObjectId}], {how}");if(p.isGM())return;
            if(how=="BROADCAST"){foreach(var g in GameWorld.Current.Everyone.Where(g=>g.isGM()))g.sendMessage(what);return;}
            if(how is not ("KICK" or "KICKBAN" or "JAIL"))return;
            if(how!="KICK")Start(new(){Key=p.ObjectId.ToString(),Affect=PenaltyAffect.CHARACTER,Type=how=="JAIL"?PenaltyType.JAIL:PenaltyType.BAN,Expires=GeneralConfig.DEFAULT_PUNISH_PARAM<=0?0:GameWorld.Millis+GeneralConfig.DEFAULT_PUNISH_PARAM*1000,Reason=what});
            else if(p.Present)Access.Kick(p);
        },5000);
    }
    static IEnumerable<Player> Struck(PenaltyRecord r)=>GameWorld.Current.Everyone.Where(p=>r.Affect==PenaltyAffect.CHARACTER?p.ObjectId.ToString()==r.Key:r.Affect==PenaltyAffect.ACCOUNT&&r.Key.Equals(Account(p.ObjectId),StringComparison.OrdinalIgnoreCase)).ToArray();
    internal static void Start(PenaltyRecord r)
    {
        All.Add(r);GameWorld.Current.SaveRequested=true;
        foreach(var p in Struck(r))
            switch(r.Type)
            {
                case PenaltyType.BAN:Access.Kick(p);break;
                case PenaltyType.JAIL:Lock(p,r);break;
                case PenaltyType.CHAT_BAN:
                    long left=(r.Expires-GameWorld.Millis)/1000;
                    if(r.Expires>0){p.sendPacket(M.CHAT_DISABLED);p.sendMessage("You've been chat banned for "+(left>60?left/60+" minutes.":left+" seconds."));}else p.sendMessage("You've been chat banned forever.");
                    p.Changed();break;
            }
    }
    internal static void Stop(PenaltyRecord r)
    {
        All.Remove(r);GameWorld.Current.SaveRequested=true;
        foreach(var p in Struck(r))
            switch(r.Type)
            {
                case PenaltyType.CHAT_BAN when !Has(p,PenaltyType.CHAT_BAN):p.sendPacket(M.CHAT_ENABLED);p.Changed();break;
                case PenaltyType.JAIL when !Jailed(p):
                    ThreadPool.schedule(()=>{if(p.isOnline()){p.setInstanceId(0);p.teleToLocation(gate);}},2000);
                    var page=new NpcHtmlMessage(0);if(page.setFile(p,"data/html/jail_out.htm"))p.sendPacket(page);else p.sendMessage("You are free for now, respect server rules!");break;
            }
    }
    static void Lock(Player p,PenaltyRecord r)
    {
        OlympiadManager.getInstance().unRegisterNoble(p);if(p.Watching!=null)Audience.Leave(p);
        // The watch takes the prisoner away two seconds from now.
        p.EscapedAt=GameWorld.Now;
        var page=new NpcHtmlMessage(0);
        if(page.setFile(p,"data/html/jail_in.htm")){page.replace("%reason%",r.Reason);page.replace("%punishedby%",r.By);p.sendPacket(page);}else p.sendMessage("You have been put in jail by an admin.");
        if(r.Expires>0){long left=(r.Expires-GameWorld.Millis)/1000;p.sendMessage("You've been jailed for "+(left>60?left/60+" minutes.":left+" seconds."));}
        else p.sendMessage("You've been jailed forever.");
    }
    internal static void Entered(Player p){if(Jailed(p)&&!p.isInsideZone(ZoneId.JAIL))p.teleToLocation(cell);}
    /// <summary>Once a second: sentences that are served end, and nobody walks out of jail before.</summary>
    internal static void Watch()
    {
        if(All.Count==0)return;
        long now=GameWorld.Millis;
        foreach(var r in All.Where(r=>!Counts(r,now)).ToArray())Stop(r);
        foreach(var p in GameWorld.Current.Everyone.ToArray())
        {
            if(!Jailed(p)||p.isInsideZone(ZoneId.JAIL)||p.isDead()){p.EscapedAt=0;continue;}
            if(p.EscapedAt==0){p.EscapedAt=GameWorld.Now;p.sendMessage("You cannot cheat your way out of here. You must wait until your jail time is over.");}
            else if(GameWorld.Now-p.EscapedAt>=2000){p.EscapedAt=0;p.setInstanceId(0);p.teleToLocation(cell);}
        }
    }
    /// <summary>What someone behind bars or with a gag may not say. True when the line goes nowhere.</summary>
    internal static bool Silences(Player p,int type)
    {
        const int SHOUT=1,WHISPER=2,TRADE=8,HERO=17;
        // BanChatChannels: general, shout, whisper, trade and heroes.
        if(Has(p,PenaltyType.CHAT_BAN)){if(type is 0 or SHOUT or WHISPER or TRADE or HERO)p.sendPacket(M.CHATTING_IS_CURRENTLY_PROHIBITED);return true;}
        if(type is SHOUT or WHISPER or TRADE or HERO&&GeneralConfig.JAIL_DISABLE_CHAT&&Jailed(p)){p.sendMessage("You can not chat with players outside of the jail.");return true;}
        return false;
    }
}

internal enum PetitionState {PENDING,RESPONDER_CANCEL,RESPONDER_MISSING,RESPONDER_REJECT,RESPONDER_COMPLETE,PETITIONER_CANCEL,PETITIONER_MISSING,IN_PROCESS,COMPLETED}
internal sealed class Petition(int id,Player from,string text,int type)
{
    static readonly string[] kinds=["IMMOBILITY","RECOVERY RELATED","BUG REPORT","QUEST RELATED","BAD USER","SUGGESTIONS","GAME TIP","OPERATION RELATED","OTHER"];
    internal readonly int Id=id,From=from.ObjectId;
    internal readonly string Name=from.getName(),Text=text,Kind=kinds[type-1];
    internal readonly long Sent=GameWorld.Millis;
    internal readonly List<byte[]> Log=[];
    internal PetitionState State;
    internal int Staff;
    internal string StaffName="";
}
internal sealed class FeedbackRecord
{
    public string Name {get;set;}="";
    public string Staff {get;set;}="";
    public int Rate {get;set;}
    public string Text {get;set;}="";
    public long At {get;set;}
}
/// <summary>Calls for help to the staff (PetitionManager). They live as long as the server runs, as in Java.</summary>
internal sealed class Petitions
{
    static int PER_PLAYER=>PlayerConfig.MAX_PETITIONS_PER_PLAYER;static int PENDING=>PlayerConfig.MAX_PETITIONS_PENDING;
    const int LONGEST=255,TO_STAFF=6,TO_PLAYER=7,HERO_VOICE=17,LONGEST_FEEDBACK=1000,FEEDBACKS=1000;
    readonly SortedDictionary<int,Petition> open=[];
    readonly List<Petition> done=[];
    int last;
    static Petitions Desk=>GameWorld.Current.Service<Petitions>();
    static byte[] Voice(Player p,string text)=>Packet((int)ServerPackets.SAY2,p.ObjectId,HERO_VOICE,"Petition System",-1,text);
    static bool Tell(Player p,M id,int? value=null){p.sendPacket(value==null?new SystemMessage(id):new SystemMessage(id).addInt(value.Value));return true;}
    static Petition? Own(Player p)=>Desk.open.Values.FirstOrDefault(x=>x.From==p.ObjectId);
    static Petition? Talk(Player p)=>Desk.open.Values.FirstOrDefault(x=>x.State==PetitionState.IN_PROCESS&&(x.From==p.ObjectId||x.Staff==p.ObjectId));
    static int Count(Player p)=>Desk.open.Values.Concat(Desk.done).Count(x=>x.From==p.ObjectId);
    internal static bool Submit(Player p,string text,int type)
    {
        if(type is <=0 or >=10)return false;
        if(!PlayerConfig.PETITIONING_ALLOWED)return Tell(p,M.THE_GAME_CLIENT_ENCOUNTERED_AN_ERROR_AND_WAS_UNABLE_TO_CONNECT_TO_THE_PETITION_SERVER);
        if(!Access.OnDuty(false).Any())return Tell(p,M.THERE_ARE_NO_GMS_CURRENTLY_VISIBLE_IN_THE_PUBLIC_LIST_AS_THEY_MAY_BE_PERFORMING_OTHER_FUNCTIONS_AT_THE_MOMENT);
        if(Own(p)!=null)return Tell(p,M.YOU_MAY_ONLY_SUBMIT_ONE_PETITION_ACTIVE_AT_A_TIME);
        int waiting=Desk.open.Count,count=Count(p)+1;
        if(waiting>=PENDING)return Tell(p,M.THE_PETITION_SYSTEM_IS_CURRENTLY_UNAVAILABLE_PLEASE_TRY_AGAIN_LATER);
        if(count>PER_PLAYER)return Tell(p,M.WE_HAVE_RECEIVED_S1_PETITIONS_FROM_YOU_TODAY_AND_THAT_IS_THE_MAXIMUM_THAT_YOU_CAN_SUBMIT_IN_ONE_DAY_YOU_CANNOT_SUBMIT_ANY_MORE_PETITIONS,PER_PLAYER);
        if(text.Length>LONGEST)return Tell(p,M.PETITIONS_CANNOT_EXCEED_255_CHARACTERS);
        var made=File(p,text,type);
        Tell(p,M.YOUR_PETITION_APPLICATION_HAS_BEEN_ACCEPTED_N_RECEIPT_NO_IS_S1,made.Id);
        p.sendPacket(new SystemMessage(M.YOU_HAVE_SUBMITTED_S1_PETITION_S_N_YOU_MAY_SUBMIT_S2_MORE_PETITION_S_TODAY).addInt(count).addInt(PER_PLAYER-count));
        return Tell(p,M.THERE_ARE_S1_PETITIONS_CURRENTLY_ON_THE_WAITING_LIST,waiting);
    }
    static Petition File(Player p,string text,int type)
    {
        var made=new Petition(++Desk.last,p,text,type);Desk.open[made.Id]=made;
        Access.Tell(Voice(p,p.getName()+" has submitted a new petition."));return made;
    }
    /// <summary>The staff starts the conversation.</summary>
    internal static bool Force(Player staff,Player to,string text)=>Accept(staff,File(to,text,9).Id);
    internal static bool Talking(Player p)=>Talk(p)!=null;
    internal static bool Taken(int id)=>Desk.open.GetValueOrDefault(id)?.State==PetitionState.IN_PROCESS;
    internal static bool Cancel(Player p)
    {
        if(Talk(p) is {} talk)
        {
            if(!p.isGM())return Tell(p,M.YOUR_PETITION_IS_BEING_PROCESSED);
            if(talk.Staff==p.ObjectId)End(talk,PetitionState.COMPLETED);
            return true;
        }
        if(Own(p) is not {} own)return Tell(p,M.YOU_HAVE_NOT_SUBMITTED_A_PETITION);
        End(own,PetitionState.PETITIONER_CANCEL);
        p.sendPacket(new SystemMessage(M.THE_PETITION_WAS_CANCELED_YOU_MAY_SUBMIT_S1_MORE_PETITION_S_TODAY).addString((PER_PLAYER-Count(p)).ToString()));
        Access.Tell(Voice(p,p.getName()+" has canceled a pending petition."));return true;
    }
    static void End(Petition x,PetitionState state)
    {
        bool talked=x.State==PetitionState.IN_PROCESS;x.State=state;
        var from=World.getPlayer(x.From);
        if(World.getPlayer(x.Staff) is {} staff)
        {
            if(state==PetitionState.RESPONDER_REJECT)from?.sendMessage("Your petition was rejected. Please try again later.");
            else
            {
                staff.sendPacket(new SystemMessage(M.ENDING_PETITION_CONSULTATION_WITH_C1).addString(x.Name));
                if(state==PetitionState.PETITIONER_CANCEL)Tell(staff,M.RECEIPT_NO_S1_PETITION_CANCELLED,x.Id);
            }
        }
        if(talked&&from!=null){Tell(from,M.THIS_ENDS_THE_GM_PETITION_CONSULTATION_NPLEASE_GIVE_US_FEEDBACK_ON_THE_PETITION_SERVICE);from.Post(Packets.PetitionVotePacket());}
        Desk.done.Add(x);Desk.open.Remove(x.Id);
    }
    internal static bool Accept(Player staff,int id)
    {
        if(Desk.open.GetValueOrDefault(id) is not {Staff:0} x)return false;
        x.Staff=staff.ObjectId;x.StaffName=staff.getName();x.State=PetitionState.IN_PROCESS;
        if(World.getPlayer(x.From) is {} from){Tell(from,M.PETITION_APPLICATION_ACCEPTED);from.PetitionStaff=x.StaffName;}
        Tell(staff,M.YOUR_PETITION_APPLICATION_HAS_BEEN_ACCEPTED_N_RECEIPT_NO_IS_S1,x.Id);
        staff.sendPacket(new SystemMessage(M.STARTING_PETITION_CONSULTATION_WITH_C1).addString(x.Name));return true;
    }
    internal static bool Reject(Player staff,int id)
    {
        if(Desk.open.GetValueOrDefault(id) is not {Staff:0} x)return false;
        x.Staff=staff.ObjectId;End(x,PetitionState.RESPONDER_REJECT);return true;
    }
    internal static bool Busy=>Desk.open.Values.Any(x=>x.State==PetitionState.IN_PROCESS);
    internal static void Reset()=>Desk.open.Clear();
    /// <summary>The two chat channels of a petition.</summary>
    internal static bool Say(Player p,string text)
    {
        if(Penalties.Has(p,PenaltyType.CHAT_BAN))return Tell(p,M.CHATTING_IS_CURRENTLY_PROHIBITED_IF_YOU_TRY_TO_CHAT_BEFORE_THE_PROHIBITION_IS_REMOVED_THE_PROHIBITION_TIME_WILL_INCREASE_EVEN_FURTHER);
        if(Penalties.Jailed(p)&&!p.isGM())return Tell(p,M.CHATTING_IS_CURRENTLY_PROHIBITED);
        if(Talk(p) is not {} x)return Tell(p,M.YOU_ARE_CURRENTLY_NOT_IN_A_PETITION_CHAT);
        var line=Packet((int)ServerPackets.SAY2,p.ObjectId,p.ObjectId==x.From?TO_STAFF:TO_PLAYER,p.getName(),-1,text);x.Log.Add(line);
        var staff=World.getPlayer(x.Staff);staff?.Post(line);World.getPlayer(x.From)?.Post(line);
        if(staff==null)End(x,PetitionState.RESPONDER_MISSING);
        return true;
    }
    /// <summary>Somebody whose petition is still open hears the whole conversation again.</summary>
    internal static void Entered(Player p)
    {
        if(!PlayerConfig.PETITIONING_ALLOWED||Own(p) is not {} x)return;
        if(x.State==PetitionState.IN_PROCESS)p.PetitionStaff=x.StaffName;
        foreach(var line in x.Log)p.Post(line);
    }
    internal static bool Rate(Player p,int rate,string text)
    {
        if(p.PetitionStaff==null||rate is <0 or >4||text.Length>LONGEST_FEEDBACK)return false;
        var all=GameWorld.Current.Save.Feedback;all.Add(new(){Name=p.getName(),Staff=p.PetitionStaff,Rate=rate,Text=text,At=GameWorld.Millis});
        if(all.Count>FEEDBACKS)all.RemoveAt(0);
        p.PetitionStaff=null;GameWorld.Current.SaveRequested=true;return true;
    }
    static string Button(string text,string action,int width)=>$"<button value=\"{text}\" action=\"bypass -h {action}\" width=\"{width}\" height=\"21\" back=\"L2UI_ct1.button_df\" fore=\"L2UI_ct1.button_df\">";
    static string Time(long at)=>DateTimeOffset.FromUnixTimeMilliseconds(at).LocalDateTime.ToString("yyyy-MM-dd HH:mm",CultureInfo.InvariantCulture);
    static string Light(int id)=>World.getPlayer(id)!=null?"00FF00":"999999";
    internal static void Overview(Player p)
    {
        const int MOST=11;bool dark=true;
        var html=new System.Text.StringBuilder($"<html><body><center><table width=270><tr><td width=45>{Button("Main","admin_admin",45)}</td><td width=180><center>Petition Menu</center></td><td width=45>{Button("Back","admin_admin7",45)}</td></tr></table><br><table width=\"270\"><tr><td><table width=\"270\"><tr><td>{Button("Reset","admin_reset_petitions",80)}</td><td align=right>{Button("Refresh","admin_view_petitions",80)}</td></tr></table><br></td></tr>");
        html.Append(Desk.open.Count==0?"<tr><td>There are no currently pending petitions.</td></tr>":"<tr><td><font color=\"LEVEL\">Current Petitions:</font><br></td></tr>");
        foreach(var x in Desk.open.Values.Take(MOST))
        {
            html.Append($"<tr><td width=\"270\"><table width=\"270\" cellpadding=\"2\" bgcolor={(dark?"131210":"444444")}><tr><td width=\"130\">{Time(x.Sent)}</td><td width=\"140\" align=right><font color=\"{Light(x.From)}\">{x.Name}</font></td></tr><tr><td width=\"130\">");
            html.Append(x.State!=PetitionState.IN_PROCESS?$"<table width=\"130\" cellpadding=\"2\"><tr><td>{Button("View","admin_view_petition "+x.Id,50)}</td><td>{Button("Reject","admin_reject_petition "+x.Id,50)}</td></tr></table>":$"<font color=\"{Light(x.Staff)}\">{x.StaffName}</font>");
            html.Append($"</td><td width=\"140\" align=right>{x.Kind}</td></tr></table></td></tr>");dark=!dark;
        }
        if(Desk.open.Count>MOST)html.Append("<tr><td><font color=\"LEVEL\">There is more pending petition...</font><br></td></tr>");
        p.sendPacket(new NpcHtmlMessage(0,html.Append("</table></center></body></html>").ToString()));
    }
    internal static void View(Player p,int id)
    {
        if(Desk.open.GetValueOrDefault(id) is not {} x)return;
        var html=new NpcHtmlMessage(0);html.setFile(p,"data/html/admin/petition.htm");
        html.replace("%petition%",x.Id);html.replace("%time%",Time(x.Sent));html.replace("%type%",x.Kind);html.replace("%petitioner%",x.Name);html.replace("%online%",Light(x.From));
        html.replace("%text%",x.Text.Replace("<","&lt;").Replace(">","&gt;"));p.sendPacket(html);
    }
}

/// <summary>Counts down to the end of the server (Shutdown).</summary>
internal sealed class Closing
{
    const int RESTART=2;
    static readonly HashSet<int> marks=[540,480,420,360,300,240,180,120,60,30,10,5,4,3,2,1];
    ScheduledFuture? clock;
    int left;
    bool again;
    static Closing Own=>GameWorld.Current.Service<Closing>();
    internal static int? Left=>Own.clock==null?null:Own.left;
    static void Warn(int seconds)=>World.broadcastToAllOnlinePlayers(new SystemMessage(M.THE_SERVER_WILL_BE_COMING_DOWN_IN_S1_SECOND_S_PLEASE_FIND_A_SAFE_PLACE_TO_LOG_OUT).addInt(seconds));
    internal static void Start(int seconds,bool restart)
    {
        var own=Own;own.clock?.cancel(false);own.left=Math.Max(0,seconds);own.again=restart;
        if(!marks.Contains(seconds))Warn(seconds);
        own.clock=ThreadPool.scheduleAtFixedRate(own.Count,0,1000);
    }
    internal static bool Abort()
    {
        if(Own.clock is not {} running)return false;
        running.cancel(false);Own.clock=null;
        World.broadcastToAllOnlinePlayers("Server aborts "+(Own.again?"restarting":"shutting down")+" and continues normal operation!");return true;
    }
    void Count()
    {
        if(left<=0)
        {
            clock?.cancel(false);clock=null;
            foreach(var p in World.getPlayers())Access.Kick(p,true);
            // The start script looks for this code when the server should come up again.
            GameWorld.Current.Stop?.Invoke(again?RESTART:0);return;
        }
        if(marks.Contains(left))Warn(left);
        left--;
    }
}
