using HighFiveQuests;
using static Wire;
using static WorldPackets;
using System.Text.RegularExpressions;
using System.Net;
using W=HighFiveWorld;

/// <summary>
/// Joins one connected character to the shared world. The character's own quests and field monsters stay with the
/// session; NPCs, bosses, instances and other players come from <see cref="W.GameWorld"/>.
/// </summary>
internal sealed partial class Adventure:W.IWorldSession
{
    const int SharedIds=0x60000000,PickUpRange=36;
    W.GameWorld? shared;
    W.Player? avatar;
    /// <summary>Static spawns the shared world already shows, so the session leaves them out.</summary>
    IReadOnlySet<int> sharedSpawns=new HashSet<int>();
    Hero self=null!;
    Location? slide;
    bool fallen;
    int lastLevel;
    string knownSkills="";
    byte[] lastLook=[];
    long steppedAt;double stepped;
    internal W.Player? Avatar=>avatar;

    internal void JoinWorld(W.GameWorld world,Hero h)
    {
        shared=world;self=h;sharedSpawns=world.StaticSpawns;Retire();
        shownItems=Shown(h);// the list went out with the packets that opened the world
        scene.Abroad=(id,at,random,delay)=>
        {
            shared!.Activate();
            return W.WorldScript.addSpawn(id,new W.Location(at.X,at.Y,at.Z,at.Heading),random,delay,false,player.P.InstanceId) is {} n?Shadow(n):null;
        };
        player.P.Female=h.Sex==1;player.Position=new(h.X,h.Y,h.Z);
        knownSkills=SkillKey();
        world.Join(player,this);
        if(W.PlayerConfig.PLAYER_SPAWN_PROTECTION>0)avatar!.setSpawnProtection(true);
        if(Inventory(h).Any(i=>i.T?.IsQuestItem==true))player.Outbox.Enqueue(QuestItems(h));
    }
    /// <summary>Whether everyone's world already runs this script, which then has no business with that world's units here.</summary>
    bool Common(Quest q)=>q is NpcScript&&shared?.Scripts.ContainsKey(q.Name)==true;
    /// <summary>Stops what the session's copies of shared scripts had begun on their own; they keep serving the monsters of quests and private dungeons.</summary>
    void Retire()
    {
        var common=scripts.Where(Common).ToHashSet();
        scene.Silence(common);
        foreach(var n in scene.Units.Values.ToArray())if(n.Body is {Id:>=0x40000000}&&shared!.Events.Claimed.Contains(n.Id))n.deleteMe();
        zoneScripts=zoneScripts.Where(q=>!common.Contains(q)).ToArray();
    }
    void W.IWorldSession.Attach(W.Player p){avatar=p;p.KnownClass=player.getClassId();}
    internal void LeaveWorld(){if(avatar!=null){FadeAll();shared!.Leave(avatar);}avatar=null;}
    /// <summary>The knock-back or flight the client already saw and the server still has to follow.</summary>
    public Location? TakeSlide(){var to=slide;slide=null;return to;}
    /// <summary>Moves the shared character to where the session has it and keeps the two instance systems apart.</summary>
    void Mirror()
    {
        if(avatar==null)return;
        shared!.Activate();
        // Instances of this session's own dungeons do not exist for others; a negative id hides the character from them.
        int id=player.P.InstanceId,there=id is 0 or >=W.InstanceManager.FIRST?id:-id;
        if(avatar.InstanceId!=there)
        {
            if(avatar.InstanceId>=W.InstanceManager.FIRST){avatar.setInstanceId(0);player.P.InstanceId=id;}
            avatar.EnterPrivate(there);
        }
        if(player.Destination==null&&slide==null&&(avatar.X,avatar.Y,avatar.Z)!=(self.X,self.Y,self.Z)){avatar.Place(self.X,self.Y,self.Z);shared.Moved(avatar);}
    }
    /// <summary>Others see the step the client has just taken.</summary>
    public void Stepped(Hero from,int x,int y,int z)
    {
        steppedAt=Environment.TickCount64;stepped=double.Hypot((double)x-from.X,(double)y-from.Y);
        if(avatar==null)return;
        avatar.onActionRequest();
        avatar.Heading=W.LocationUtil.calculateHeadingFrom(from.X,from.Y,x,y);
        shared!.Broadcast(avatar,Packet(47,from.Id,x,y,z,from.X,from.Y,from.Z));
    }
    public bool Bound=>avatar is {} a&&(a.Feigning||a.isMovementDisabled()||a.isCastingNow()||a.Sitting||a.Stall!=null||a.Vessel!=null);

    // What scripts of the shared world read and change on this character
    int W.IWorldSession.Hp
    {
        get=>hp;
        set
        {
            int now=Math.Clamp(value,0,TopHp);
            if(now==hp)return;
            hp=player.Hp=now;player.Outbox.Enqueue(Health(player.getObjectId(),hp,TopHp));
        }
    }
    int W.IWorldSession.Mp
    {
        get=>mp;
        set
        {
            int now=Math.Clamp(value,0,TopMp);
            if(now==mp)return;
            mp=player.Mp=now;player.Outbox.Enqueue(Packet(24,player.getObjectId(),1,11,mp));
        }
    }
    int W.IWorldSession.MaxHp=>TopHp;
    int W.IWorldSession.MaxMp=>TopMp;
    bool W.IWorldSession.Moving=>way!=null;
    double W.IWorldSession.BaseStat(string stat)
    {
        long now=Environment.TickCount64;double value=Sheet.Value(stat);
        return stat switch
        {
            "pAtk"=>player.Auras.Modify("pAtk",value,now),"pDef"=>player.Auras.Modify("pDef",value,now)*(1-0.1*player.TarLevel(now)),_=>value
        };
    }
    /// <summary>Stats from level, equipment, symbols, skills and buffs.</summary>
    GearSheet Sheet=>new(player.P,stats,avatar==null?null:avatar.Effects.Modify);
    int TopHp=>Math.Max(1,(int)Sheet.Total("maxHp"));
    int TopMp=>(int)Sheet.Total("maxMp");
    bool W.IWorldSession.Revive()
    {
        if(!Dead)return false;
        Rise();player.Hp=hp;player.Mp=mp;
        var up=Packet(1,self.Id);
        player.Outbox.Enqueue(up);player.Outbox.Enqueue(Info(self,hp,mp,slowUntil!=0,Side,avatar));shared!.Broadcast(avatar!,up);
        return true;
    }
    void W.IWorldSession.Reappear(){foreach(var m in nearby.Values)if(m.Hp>0)player.Post(m.Info());}
    void W.IWorldSession.Teleport(Location to){Stop();target=null;slide=null;player.Destination=to;}
    void W.IWorldSession.Shift(Location to){Stop();slide=to;avatar!.Place(to.X,to.Y,to.Z);}
    void W.IWorldSession.Halt()=>Stop();
    int W.IWorldSession.Reach=>StepLimit;
    Hero W.IWorldSession.Self=>self;
    byte[]? W.IWorldSession.Portrait(W.Npc? image)=>image==null?Look(self,avatar!,Dead,attacking):Look(self,avatar!,image.isDead(),image.isInCombat(),image);
    byte Side=>(byte)(avatar?.getTeam()??0);
    void W.IWorldSession.Defeated(W.Creature? by)
    {
        shared!.Broadcast(avatar!,Packet(0,self.Id,new int[7]));
        if(fallen)return;
        fallen=true;Stop();player.Effects.Remove(4082);player.Outbox.Enqueue(Packet(0,self.Id,avatar!.canStandUp()?1:0,W.Siege.Choices(avatar!)));
    }
    void W.IWorldSession.Changed()=>player.Dirty=true;
    /// <summary>A death by this session's own monsters is news to the shared world.</summary>
    void NoticeDeath()
    {
        if(avatar==null||!Dead||fallen||avatar.InOlympiad)return;
        fallen=true;avatar.Fall(null);
    }
    string SkillKey()=>string.Join(',',player.P.Learned.OrderBy(s=>s.Key).Select(s=>s.Key+"-"+s.Value))+"|"+string.Join(',',GearSheet.Skills(player.P).Select(s=>s.Id+"-"+s.Level).Order())+(player.P.Shape is {} form?"|"+form.Id+"-"+player.P.Level:"");
    /// <summary>Tells the client, the shared scripts and onlookers what changed since the last update.</summary>
    void Announce(Hero h)
    {
        int before=lastLevel;lastLevel=h.Level;
        if(avatar==null)return;
        player.P.Offices=W.Siege.Offices(player);avatar.WearSkills();
        hp=Math.Min(hp,TopHp);mp=Math.Min(mp,TopMp);
        if(SkillKey() is var key&&key!=knownSkills){knownSkills=key;player.Outbox.Enqueue(Skills(h));player.Outbox.Enqueue(Status(h));}
        if(before<h.Level)
        {
            // PlayerStat.addLevel
            avatar.setCurrentCp(avatar.getMaxCp());avatar.broadcastPacket(new W.SocialAction(avatar.ObjectId,W.SocialAction.LEVEL_UP));
            avatar.sendPacket(SystemMessageId.YOUR_LEVEL_HAS_INCREASED);W.Nevit.Add(avatar,2000);
        }
        if(before!=h.Level)shared!.Players.Raise(W.EventType.ON_PLAYER_LEVEL_CHANGED,avatar,new W.OnPlayerLevelChanged(avatar,before,h.Level));
        if(player.P.AcademyMember&&player.classTier()>=2)W.Graduation.Of(avatar);
        if(avatar.KnownClass!=player.getClassId())
        {
            avatar.KnownClass=player.getClassId();
            shared!.Players.Raise(W.EventType.ON_PLAYER_PROFESSION_CHANGE,avatar,new W.OnPlayerProfessionChange(avatar,avatar.getPlayerClass(),avatar.isSubClassActive()));
        }
        var look=Look(h,avatar,Dead,false);
        if(!look.AsSpan(13).SequenceEqual(lastLook.AsSpan(Math.Min(13,lastLook.Length)))){lastLook=look;shared!.Refresh(avatar);}
    }

    // The character's own quests on shared NPCs
    /// <summary>A shared NPC as the session's quest scripts know it.</summary>
    sealed class Stand(Npc shadow,long born){internal readonly Npc Shadow=shadow;internal readonly long Born=born;internal int Hp,Mp,X,Y,Z,Value;internal bool Aggro,Invul,Core,Rooted,Undying,Running;}
    readonly Dictionary<W.Npc,Stand> stands=[];
    Npc Shadow(W.Npc n)
    {
        if(!stands.TryGetValue(n,out var s)||s.Born!=n.SpawnTime||s.Shadow.Id!=n.getId())
        {
            if(s!=null)s.Shadow.Removed=true;
            var home=n.Point?.getLocation()??n.getLocation();
            var body=new Mob(new Spawn(n.ObjectId,n.T,home.getX(),home.getY(),home.getZ(),n.Heading,0));
            stands[n]=s=new(new(n.getId(),body){Context=scene,Vars=n.QuestVars,Contributors=n.QuestHelpers},n.SpawnTime);
        }
        Pull(n,s);return s.Shadow;
    }
    void Pull(W.Npc n,Stand s)
    {
        var b=s.Shadow.Body!;
        s.Shadow.InstanceId=player.P.InstanceId;
        b.X=s.X=n.X;b.Y=s.Y=n.Y;b.Z=s.Z=n.Z;b.Hp=s.Hp=n.isDead()?0:Math.Max(1,(int)n.getCurrentHp());b.Mp=s.Mp=(int)n.getCurrentMp();
        b.Aggro=s.Aggro=n.getHating(avatar)>0;b.Invulnerable=s.Invul=n.isInvul();b.CoreDisabled=s.Core=n.isCoreAIDisabled();b.Rooted=s.Rooted=n.isImmobilized();
        b.Champion=n.Champion;b.Undying=s.Undying=n.isUndying();b.Running=s.Running=n.isRunning();b.Spoiler=n.Spoiler;b.Overhit=n.Overhit;
        s.Value=n.getScriptValue();s.Shadow.setScriptValue(s.Value);
    }
    /// <summary>Carries what a quest did to its view of the NPC over to the NPC everyone sees.</summary>
    void Push(W.Npc n,Stand s)
    {
        var b=s.Shadow.Body!;
        if(s.Shadow.Removed)
        {
            stands.Remove(n);
            if(b.Hp<=0)n.doDie(avatar);else n.deleteMe();
            return;
        }
        if(n.isDead())return;
        if(b.Hp!=s.Hp)n.setCurrentHp(b.Hp);
        if(b.Mp!=s.Mp)n.setCurrentMp(b.Mp);
        if(b.Invulnerable!=s.Invul)n.setInvul(b.Invulnerable);
        if(b.CoreDisabled!=s.Core)n.disableCoreAI(b.CoreDisabled);
        if(b.Rooted!=s.Rooted)n.setImmobilized(b.Rooted);
        if(b.Undying!=s.Undying)n.setUndying(b.Undying);
        if(b.Running!=s.Running){if(b.Running)n.setRunning();else n.setWalking();}
        if(s.Shadow.getScriptValue()!=s.Value)n.setScriptValue(s.Shadow.getScriptValue());
        if((b.X,b.Y,b.Z)!=(s.X,s.Y,s.Z))n.teleToLocation(b.X,b.Y,b.Z);
        if(b.Aggro&&!s.Aggro)n.addDamageHate(avatar,0,1);
        else if(!b.Aggro&&s.Aggro)n.stopHating(avatar);
        if(s.Shadow.TakeGoal() is {} goal)n.getAI().setIntentionMoveTo((W.Location)goal);
        if(s.Shadow.TakeEscort())n.getAI().setIntentionFollow(avatar);
        Pull(n,s);
    }
    void PullStands()
    {
        if(avatar==null)return;
        if(avatar.Beast is {} beast)PullCompanion(beast);
        foreach(var (n,s) in stands.ToArray())
            if(n.Removed||!n.Present||s.Born!=n.SpawnTime){s.Shadow.Removed=true;stands.Remove(n);}
            else Pull(n,s);
    }
    void PushStands()
    {
        if(avatar!=null)foreach(var (n,s) in stands.ToArray())Push(n,s);
        PushCompanion();
        FlushScene().GetAwaiter().GetResult();
    }
    static Skill? Own(W.Skill? s)=>s==null?null:new(s.getId(),s.getLevel());
    void W.IWorldSession.QuestAttack(W.Npc npc,int damage,bool summon,W.Skill? skill)
    {
        var hooks=scripts.Where(q=>q.Attacks.Contains(npc.getId())&&Active(q)&&!Common(q)).ToArray();
        if(hooks.Length==0)return;
        var unit=Shadow(npc);
        if(damage>0)unit.Contributors.Add(player);
        foreach(var q in hooks)if(!unit.Removed)q.onAttack(unit,player,damage,summon,Own(skill));
        PushStands();player.Dirty=true;
    }
    void W.IWorldSession.QuestSkill(W.Npc npc,W.Skill skill,bool aimed)
    {
        var hooks=scripts.Where(q=>q.SkillSeen.Contains(npc.getId())&&Active(q)&&!Common(q)).ToArray();
        if(hooks.Length==0)return;
        var unit=Shadow(npc);List<object> targets=aimed?[unit]:[];
        foreach(var q in hooks)if(!unit.Removed)q.onSkillSee(unit,player,Own(skill)!,targets,false);
        PushStands();player.Dirty=true;
    }
    void W.IWorldSession.QuestKill(W.Npc npc,bool summon)
    {
        int id=npc.getId();
        player.P.Hellbound.Kill(id);
        var unit=Shadow(npc);unit.Body!.Hp=0;unit.Body.KillingWeapon=player.P.QuestWeapon;
        foreach(var q in scripts.Where(q=>q.Kills.Contains(id)&&!Common(q)&&(Active(q)||q.Id is 457 or 508 or 509 or 510)))q.onKill(unit,player,summon);
        if(player.Guild?.getLeader().Online is {} leader)leader.Dirty=true;
        if(player.Group!=null)foreach(var member in player.Group.Members)member.Dirty=true;
        player.Dirty=true;unit.Removed=true;stands.Remove(npc);PushStands();
    }

    // Dialogs
    readonly HashSet<string> pageLinks=[];
    W.Npc? talker;
    bool offerQuests;
    void W.IWorldSession.Dialog(W.NpcHtmlMessage page)
    {
        links.Clear();pageLinks.Clear();
        if(page.Npc!=0)talker=W.World.findObject(page.Npc) as W.Npc;else talker=null;
        if(talker!=null)avatar!.Folk=talker;
        string html=page.Html;
        if(offerQuests&&!html.Contains("bypass -h Script\"")&&!html.Contains("bypass Script\""))
        {
            int end=html.LastIndexOf("</body>",StringComparison.OrdinalIgnoreCase);
            const string more="<br><a action=\"bypass -h Script\">Quest</a>";
            html=end<0?html+more:html.Insert(end,more);
        }
        if(html.Length>17200)html="<html><body>Dialogue too long.</body></html>";
        foreach(Match a in Regex.Matches(html,"action=\"bypass (?:-h )?([^\"]+)\"",RegexOptions.IgnoreCase))pageLinks.Add(a.Groups[1].Value);
        foreach(Match a in Regex.Matches(html,"action=\"(link [^\"]+)\"",RegexOptions.IgnoreCase))pageLinks.Add(a.Groups[1].Value);
        player.Outbox.Enqueue(Packet(25,page.Npc,html,page.Item));
    }
    /// <summary>Links of windows the client keeps open by itself. Null for any other command.</summary>
    /// <summary>Shift-click: picks a creature and shows what it is. False when this click means nothing special.</summary>
    bool Examined(Hero h,int id,W.WorldObject? thing)
    {
        if(!W.NpcView.Allowed(avatar!))return false;
        W.Creature? on;
        if(thing==null){if(!nearby.TryGetValue(id,out var m)||AsPrey(m) is not {} prey)return false;Stop();target=m;avatar!.Target=null;on=prey;}
        else
        {
            if(thing is W.Npc{T.Look:not null}&&!avatar!.isGM())return false;
            if(thing==avatar||!avatar!.Visible.ContainsKey(thing)||!(thing is W.Npc and not W.Summon||thing is W.Player&&avatar.isGM()))return false;
            Stop();target=null;forced=null;avatar.Target=on=(W.Creature)thing;
        }
        player.Post(Packet(185,id,(short)(Hostile(on)?h.Level-on.getLevel():0),0));
        player.Post(Packet(35,h.Id,id,h.X,h.Y,h.Z,0));
        player.Post(Health(id,(int)on.getCurrentHp(),on.getMaxHp()));
        if(on is W.Npc n)W.NpcView.Open(avatar!,n);else W.Admin.Run(avatar!,"admin_character_info "+on.getName());
        player.Post([31]);return true;
    }
    bool? Free(string command)
    {
        if(command.StartsWith("admin_"))return W.Admin.Run(avatar!,command.TrimEnd());
        if(command.StartsWith("_diary?")||command.StartsWith("_match?"))return W.Heroes.Follow(avatar!,command);
        if(W.SellBuffs.Knows(command))return W.SellBuffs.Run(avatar!,command);
        if(command.StartsWith("voice .",StringComparison.Ordinal))return Offered(command)&&W.Voiced.Run(avatar!,command[6..].TrimEnd());
        if(W.Captcha.Knows(command))return W.Captcha.Run(avatar!,command);
        if(W.Rebirth.Knows(command))return W.Rebirth.Run(avatar!,command);
        if(W.NpcView.Knows(command))return (avatar!.isGM()||Offered(command))&&W.NpcView.Run(avatar,command);
        if(W.Boards.Knows(command))return W.Boards.Follow(avatar!,command);
        const string move="_olympiad?command=move_op_field&field=";
        if(command.StartsWith(move))return int.TryParse(command[move.Length..],out int field)&&W.Audience.Watch(avatar!,field-1);
        return null;
    }
    /// <summary>Only what the last page offered may be asked for. "$" marks where the client puts typed text.</summary>
    bool Offered(string command)=>pageLinks.Contains(command)||command.StartsWith("manor_menu_select?",StringComparison.Ordinal)&&talker!=null
        ||command.Length<=300&&!command.Any(c=>char.IsControl(c)&&!(c is '\r' or '\n'&&command.Contains("_auction ")))&&pageLinks.Any(l=>l.IndexOf('$') is >0 and var at&&command.StartsWith(l[..at],StringComparison.Ordinal));
    List<Quest> Offers(W.Npc n)=>scripts.Where(q=>!shared!.Scripts.ContainsKey(q.Name)).Where(q=>q!=tutorial||TutorialEnabled).Where(q=>q.Starts.Contains(n.getId())||(q.First.Contains(n.getId())||q.Talk.Contains(n.getId()))&&Active(q)).ToList();
    void Meet(Hero h,W.Npc n)
    {
        if(!n.canInteract(avatar!)||Math.Abs(n.Z-h.Z)>180){player.Post([31]);return;}
        // Nobody wants to talk to the bearer of a cursed sword.
        if(avatar!.isCursedWeaponEquipped()){avatar.Target=avatar;player.Post([31]);return;}
        avatar!.Folk=n;var offers=Offers(n);offerQuests=offers.Count>0;
        try
        {
            var first=shared!.Events.For(W.Hook.FIRST_TALK,n.getId()).FirstOrDefault();
            if(first!=null){shared.Events.Count(first,W.Hook.FIRST_TALK);W.GameWorld.Guard(()=>first.notifyFirstTalk(n,avatar!));}
            else if(offers.Find(q=>q.First.Contains(n.getId())) is {} own)Consult(h,n,own,["Script",own.Name],true);
            else if(offers.Find(q=>q.Greets.Contains(n.getId())) is {} host)Consult(h,n,host,["Script",host.Name],true);
            else n.showChatWindow(avatar!,0);
        }
        finally{offerQuests=false;}
        avatar.StillUntil=W.GameWorld.Now+W.PlayerConfig.PLAYER_MOVEMENT_BLOCK_TIME;
        player.Post([31]);
    }
    void Consult(Hero h,W.Npc n,Quest quest,string[] parts,bool greet=false)
    {
        string? html=Answer(h,n.getId(),n.ObjectId,Shadow(n),quest,parts,greet).GetAwaiter().GetResult();
        PushStands();
        if(html!=null)((W.IWorldSession)this).Dialog(new(n.ObjectId,html));
    }
    void QuestList(Hero h,W.Npc n)
    {
        var offers=Offers(n);
        if(offers.Count==0){((W.IWorldSession)this).Dialog(new(n.ObjectId,W.WorldScript.getNoQuestMsg(avatar!)));return;}
        if(offers.Count==1){Consult(h,n,offers[0],["Script",offers[0].Name]);return;}
        ((W.IWorldSession)this).Dialog(new(n.ObjectId,"<html><body>"+string.Join("<br>",offers.Select(q=>$"<a action=\"bypass -h Script {q.Name}\">{q.Title}</a>"))+"</body></html>"));
    }
    void Follow(Hero h,string command)
    {
        var n=talker;
        if(n!=null&&(!n.Present||!n.canInteract(avatar!))){player.Post([31]);return;}
        if(command.StartsWith("player_help ",StringComparison.Ordinal))W.ItemUses.Help(avatar!,command[12..]);
        else if(n==null)shared!.Players.Raise(W.EventType.ON_PLAYER_BYPASS,avatar,new W.OnPlayerBypass(avatar!,command));
        else if(command=="Script")QuestList(h,n);
        else if(command.StartsWith("Script ",StringComparison.Ordinal))
        {
            var parts=command.Split(' ',3,StringSplitOptions.RemoveEmptyEntries);
            if(parts is ["Script","SymbolMaker","Draw" or "Remove"]&&W.Henna.Artists.Contains(n.getId()))W.Henna.List(avatar!,parts[2]=="Draw");
            else if(parts.Length>1&&shared!.Scripts.TryGetValue(parts[1],out var script))
                W.GameWorld.Guard(()=>{if(parts.Length==3)script.notifyEvent(parts[2].Trim(),n,avatar);else script.notifyTalk(n,avatar!);});
            else if(parts.Length>1&&Offers(n).Find(q=>q.Name==parts[1]) is {} quest)Consult(h,n,quest,parts);
        }
        else if(command.StartsWith("manor_menu_select?",StringComparison.Ordinal))W.ManorRequests.Menu(avatar!,n,command);
        else if(command.StartsWith($"npc_{n.ObjectId}_",StringComparison.Ordinal))W.GameWorld.Guard(()=>W.NpcLinks.Run(avatar!,n,command[$"npc_{n.ObjectId}_".Length..]));
        player.Post([31]);
    }

    // Fighting shared units
    bool Hostile(W.Creature c)=>c switch{W.Npc n=>n.isTargetable()&&n.isAutoAttackable(avatar),W.Door d=>d.isTargetable()&&d.AttackableBy(avatar!)&&!d.isOpen(),W.Player p=>p.isAutoAttackable(avatar),_=>false};
    /// <summary>How far away the weapon in hand still hits.</summary>
    double Range=>Math.Max(115,75+W.Shots.Reach(player.P));
    bool InReach(W.Creature c)=>avatar!.calculateDistance2D(c)<=Range+c.getCollisionRadius()&&Math.Abs(avatar.Z-c.Z)<=180;
    void Collect(Hero h,W.DroppedItem loot)
    {
        long gold=h.Progress.Bag.GetValueOrDefault(57);
        // As in Java the client is told to stop before the item goes. Otherwise it waits for ever to reach what is no longer there.
        StandStill(h);loot.PickUp(avatar!);player.Post([31]);
        if(h.Level<6&&h.Progress.Bag.GetValueOrDefault(57)>gold)tutorial.Notify(player,2097152);
    }
    /// <summary>The player struck with Ctrl held, who is not fair game otherwise.</summary>
    W.Creature? forced;
    bool Strikes(W.Creature t)=>!W.Outlaws.Shielded(avatar!,t)&&(Hostile(t)||forced==t&&W.Outlaws.MayForce(avatar!,t,true));
    const int STANCE=15000;
    bool posed;
    /// <summary>
    /// The fighting stance as others see it. It lasts fifteen seconds after the last blow (Java AttackStanceTaskManager). Ending it
    /// as soon as a monster falls takes the arrow on its way, and the light of the shot on the monster, from the client.
    /// </summary>
    void Pose(Hero h)
    {
        if(avatar==null||W.GameWorld.Now<avatar.FightUntil==posed)return;
        posed=!posed;var pose=Packet(posed?37:38,h.Id);player.Outbox.Enqueue(pose);shared?.Broadcast(avatar,pose);
    }
    void Swing()
    {
        if(avatar?.Target is not W.Creature t||t.isDead()||!t.Present||t.InstanceId!=avatar.InstanceId||!Strikes(t)||!InReach(t)){Stop();return;}
        avatar.FightUntil=W.GameWorld.Now+15000;
        if(avatar.isAttackingNow()||avatar.isCastingNow()||avatar.isAttackingDisabled())return;
        W.Combat.AutoAttack(avatar,t);
    }
    /// <summary>Requests aimed at the shared world. False leaves the request to the session.</summary>
    bool Shared(Hero h,ClientPackets op,BinaryReader r,long now)
    {
        if(avatar==null)return false;
        long start=r.BaseStream.Position;
        bool Leave(){r.BaseStream.Position=start;return false;}
        bool Refuse(string why=""){if(why!="")SkillLog.Note(h.Id,"REFUSED "+why);player.Post([31]);return true;}
        if(op==ClientPackets.REQUEST_MAGIC_SKILL_USE&&SkillLog.On)
        {
            int asked=r.BaseStream.Length-start>=4?r.ReadInt32():0;Leave();
            SkillLog.Asked(h.Id,asked,$"level={avatar.getKnownSkill(asked)?.Rank??0} target={(avatar.Target??AsPrey(target))?.ObjectId??0} mp={mp} fighting={attacking} pAtkSpd={avatar.getPAtkSpd()} mAtkSpd={avatar.getMAtkSpd()} at={h.X},{h.Y},{h.Z} lastStep={(steppedAt==0?"none":Environment.TickCount64-steppedAt+" ms ago, "+(int)stepped+" units")}");
        }
        if(Dead&&avatar.InOlympiad&&op==ClientPackets.REQUEST_RESTART_POINT)return Refuse();
        if(op is ClientPackets.ACTION or ClientPackets.ATTACK or ClientPackets.ATTACK_REQUEST or ClientPackets.REQUEST_MAGIC_SKILL_USE or ClientPackets.USE_ITEM)avatar.onActionRequest();
        if(avatar.Watching!=null&&op is ClientPackets.ACTION or ClientPackets.ATTACK or ClientPackets.ATTACK_REQUEST or ClientPackets.USE_ITEM or ClientPackets.REQUEST_MAGIC_SKILL_USE or ClientPackets.REQUEST_ACTION_USE or ClientPackets.REQUEST_DROP_ITEM or ClientPackets.TRADE_REQUEST)
        {avatar.sendPacket(SystemMessageId.OBSERVERS_CANNOT_PARTICIPATE);return Refuse();}
        if(op==ClientPackets.REQUEST_RESTART_POINT&&Dead)return Return(r.BaseStream.Length-start>=4?r.ReadInt32():0)||Leave();
        if(Dead&&!W.Requests.ForTheDead(op)){if(op==ClientPackets.REQUEST_MAGIC_SKILL_USE)SkillLog.Note(h.Id,"REFUSED dead");return false;}
        switch(op)
        {
            case ClientPackets.ATTACK_REQUEST when avatar.Vessel!=null:avatar.sendPacket(SystemMessageId.THIS_IS_NOT_ALLOWED_WHILE_RIDING_A_FERRY_OR_BOAT);return Refuse();
            case ClientPackets.ACTION or ClientPackets.ATTACK or ClientPackets.ATTACK_REQUEST:
                int id=r.ReadInt32();
                var thing=W.World.findObject(id);
                if(thing==avatar&&op==ClientPackets.ACTION)
                {
                    // Picking oneself is how a player aims a skill that needs a target at the own character.
                    if(avatar.Target==avatar)return Refuse();
                    Stop();target=null;avatar.Target=avatar;
                    avatar.Post(Packet(185,id,(short)0,0));avatar.Post(Health(id,hp,TopHp));shared!.Broadcast(avatar,Packet(35,h.Id,id,h.X,h.Y,h.Z,0));return true;
                }
                if(thing==null&&Carcass(id) is {} body)
                {
                    Stop();target=null;avatar.Target=body;
                    avatar.Post(Packet(185,id,(short)0,0));avatar.Post(Packet(35,h.Id,id,h.X,h.Y,h.Z,0));return true;
                }
                // Position of the character, then 1 for a click with Shift held down.
                if(op==ClientPackets.ACTION&&r.BaseStream.Length-r.BaseStream.Position>=13&&r.ReadBytes(12).Length==12&&r.ReadByte()==1&&Examined(h,id,thing))return true;
                if(thing==null||thing==avatar||!avatar.Visible.ContainsKey(thing))return id>=SharedIds?Refuse():Leave();
                if(thing is W.Summon own&&own==avatar.Beast&&avatar.Target==own){avatar.Post(Packet((int)ServerPackets.PET_STATUS_SHOW,own.Type));return Refuse();}
                if(thing is W.DroppedItem loot)
                {
                    if(W.Mercenaries.Refuses(avatar,loot.getId())){Stop();avatar.Target=loot;return Refuse();}
                    if(avatar.calculateDistance2D(loot)<=PickUpRange&&Math.Abs(avatar.Z-loot.Z)<=180){Collect(h,loot);return true;}
                    return Pursue(h,new(id,Place(loot),PickUpRange-6,10,(at,_)=>{Collect(at,loot);return Task.CompletedTask;},true),now)||Refuse();
                }
                if(thing is W.StaticObject fixture)
                {
                    if(avatar.Target!=fixture)
                    {
                        Stop();target=null;forced=null;avatar.Target=fixture;
                        player.Post(Packet(185,id,(short)0,0));player.Post(Packet(35,h.Id,id,h.X,h.Y,h.Z,0));return true;
                    }
                    if(!avatar.isInsideRadius2D(fixture,W.StaticObject.REACH))return Pursue(h,new(id,Place(fixture),W.StaticObject.REACH-20,20,Repeat(ClientPackets.ACTION,id)),now)||Refuse();
                    fixture.Use(avatar);return Refuse();
                }
                if(thing is not W.Creature on||on is W.Npc {T.Targetable:false})return Refuse();
                bool again=avatar.Target==on,enemy=Hostile(on);
                Stop();target=null;avatar.Target=on;forced=null;
                if(again&&!enemy&&(on.isPlayable()||on is W.Npc{T.Look:not null})&&op!=ClientPackets.ACTION)
                {
                    if(!W.Outlaws.MayForce(avatar,on,true))return Refuse();
                    enemy=true;forced=on;
                }
                if(enemy&&W.Outlaws.Shielded(avatar,on)){avatar.sendPacket(SystemMessageId.THAT_IS_AN_INCORRECT_TARGET);return Refuse();}
                player.Outbox.Enqueue(Packet(185,id,(short)(enemy?h.Level-on.getLevel():0),0));
                player.Outbox.Enqueue(Packet(35,h.Id,id,h.X,h.Y,h.Z,0));
                player.Outbox.Enqueue(Health(id,(int)on.getCurrentHp(),on.getMaxHp()));
                if(!again&&op==ClientPackets.ACTION)return true;
                if(enemy)
                {
                    if(on.isDead()||avatar.isTransformed()&&avatar.getTransformation() is {CanAttack:false}||avatar.Sitting||avatar.Stall!=null||avatar.isAttackingDisabled())return Refuse();
                    if(avatar.calculateDistance2D(on)>Arm(on.getCollisionRadius()))return Pursue(h,new(id,Place(on),Arm(on.getCollisionRadius())-5,W.Shots.Reach(player.P),Repeat(ClientPackets.ATTACK,id)),now)||Refuse();
                    if(!InReach(on))return Refuse();
                    Halt(h);
                    attacking=true;avatar.FightUntil=W.GameWorld.Now+STANCE;Pose(h);Swing();return true;
                }
                if(on is W.Door gate&&W.Stewards.Keeps(avatar,gate))
                {
                    if(avatar.calculateDistance2D(gate)>W.Stewards.REACH)return Pursue(h,new(id,Place(gate),W.Stewards.REACH-10,10,Repeat(ClientPackets.ACTION,id)),now)||Refuse();
                    W.Stewards.Knock(avatar,gate);return Refuse();
                }
                if(on is W.Player {Stall:not null} keeper)return W.Stores.Visit(avatar,keeper)||Refuse();
                if(on is W.Npc folk&&!folk.isDead()&&(!folk.IsEnemy||folk.T.Look!=null))
                {
                    // Too far away to talk: goes there first, as in the original.
                    if(!folk.canInteract(avatar)&&Pursue(h,new(id,Place(folk),W.Npc.TALK-30,36,Repeat(ClientPackets.ACTION,id)),now))return true;
                    Meet(h,folk);return true;
                }
                return Refuse();
            case ClientPackets.REQUEST_TARGET_CANCELD:
                avatar.Target=null;
                // A skill can be broken off until it is launched.
                if(r.BaseStream.Length-start>=2&&r.ReadInt16()==0)
                {
                    if(ownCast is {Launched:false})StopOwnSkill(h).GetAwaiter().GetResult();
                    else if(avatar.isCastingNow()&&!avatar.Launched)avatar.abortCast();
                }
                return Leave();
            case ClientPackets.REQUEST_MAGIC_SKILL_USE when avatar.Sitting||avatar.Stall!=null:avatar.sendPacket(SystemMessageId.YOU_CANNOT_MOVE_WHILE_SITTING);return Refuse("sitting or keeping a store");
            case ClientPackets.REQUEST_MAGIC_SKILL_USE:
                int spell=r.ReadInt32();if(!avatar.FormAllows(spell))return Refuse("not a skill of the form");bool force=r.BaseStream.Length-r.BaseStream.Position>=4&&r.ReadInt32()!=0;
                if(spell is 844 or 845 or 847||avatar.Target==null&&spell is 3 or 254 or 1177 or 1216)return Leave();
                var skill=avatar.getKnownSkill(spell)??(spell==254&&CanSpoil(h)?W.SkillData.getInstance().getSkill(254,1):null);
                if(skill==null)return Leave();
                if(skill.isPassive()||now<cast||player.isAffectedBySkill(6148))return Refuse(now<cast?$"own skill still busy for {cast-now} ms":"passive skill or sealed");
                SkillLog.Note(h.Id,"FLOW shared world");
                if(W.Angling.Refuses(avatar,skill) is {} hooked)return Refuse(hooked);
                if(skill.isToggle()&&avatar.isAffectedBySkill(spell)){avatar.getEffectList().stopSkillEffects(spell);return true;}
                if(spell==3&&player.getActiveWeaponInstance()?.getItemType() is not (WeaponType.SWORD or WeaponType.BLUNT))return Refuse("needs a sword or blunt weapon");
                // Skills reach the monsters of the character's own field through their view in the shared world.
                // The client still has the monster it has just killed for a target.
                bool field=avatar.Target==null&&(AsPrey(target)??(skill.Target=="NPC_BODY"||skill.Has("Sweeper")?Carcass(lastFallen):null)) is {};if(field)avatar.Target=AsPrey(target)??Carcass(lastFallen);
                try{
                if(!W.SkillCaster.CanReach(avatar,skill,force)){avatar.sendPacket(SystemMessageId.THAT_IS_AN_INCORRECT_TARGET);return Refuse("incorrect target");}
                if(!skill.TargetsSelf&&skill.getCastRange()>0&&avatar.Target is W.Creature aim&&avatar.calculateDistance2D(aim)>skill.getCastRange()+avatar.getCollisionRadius()+aim.getCollisionRadius())
                {
                    if(!W.SkillCaster.checkUseConditions(avatar,skill))return Refuse("cannot be used now");
                    if(avatar.getTransformation() is {UsesWeapon:false}){avatar.sendPacket(SystemMessageId.THE_DISTANCE_IS_TOO_FAR_AND_SO_THE_CASTING_HAS_BEEN_STOPPED);return Refuse("target out of range");}
                    double reach=skill.getCastRange()+avatar.getCollisionRadius()+aim.getCollisionRadius();
                    var place=field&&target is {} prey?Place(prey):Place(aim,aim.isDead());
                    if(Pursue(h,new(aim.ObjectId,place,reach-5,skill.getCastRange(),Repeat(op,spell,force?1:0)),now)){SkillLog.Note(h.Id,"RUNS to the target");return true;}
                    avatar.sendPacket(SystemMessageId.YOUR_TARGET_IS_OUT_OF_RANGE);return Refuse("target out of range");
                }
                Halt(h);
                if(!W.SkillCaster.Cast(avatar,skill))return Refuse();
                avatar.FightUntil=skill.isBad()?W.GameWorld.Now+15000:avatar.FightUntil;return true;
                }finally{if(field)avatar.Target=null;}
            case ClientPackets.USE_ITEM:
                int oid=r.ReadInt32();bool ctrl=r.BaseStream.Length-r.BaseStream.Position>=4&&r.ReadInt32()!=0;
                if(player.P.Bag.Find(oid) is not {} item)return Leave();
                bool aimed=Q00350_EnhanceYourWeapon.Crystals.ContainsKey(item.Id)||item.Id is 9672 or 6643 or 6644 or 9688;
                if(aimed?avatar.Target==null:NpcBuffersData.Items.ContainsKey(item.Id)||item.Id==15487&&!shared!.Scripts.ContainsKey("Maguen")||scripts.Any(q=>q.ItemTalk.Contains(item.Id)))return Leave();
                return W.ItemDesk.Use(avatar,item,ctrl)||Refuse();
            case ClientPackets.REQUEST_BYPASS_TO_SERVER:
                string command=r.Text(512);
                if(Free(command) is {} known)return known||Refuse();
                if(links.Contains(command)||!Offered(command)&&!(talker?.getId()==W.Transmog.ZUMZI&&command.StartsWith("Script Transmog ",StringComparison.Ordinal)))return Leave();
                Follow(h,command);return true;
            case ClientPackets.REQUEST_TUTORIAL_QUESTION_MARK:
                shared!.Players.Raise(W.EventType.ON_PLAYER_PRESS_TUTORIAL_MARK,avatar,new W.OnPlayerPressTutorialMark(avatar,r.ReadInt32()));return Leave();
            case ClientPackets.REQUEST_TUTORIAL_PASS_CMD_TO_SERVER:
                shared!.Players.Raise(W.EventType.ON_PLAYER_BYPASS,avatar,new W.OnPlayerBypass(avatar,r.Text(128)));return Leave();
            case ClientPackets.MULTI_SELL_CHOOSE:
                return W.MultisellData.getInstance().Choose(avatar,r.ReadInt32(),r.ReadInt32(),r.ReadInt64())||Refuse();
            case ClientPackets.REQUEST_BUY_ITEM:
                int list=r.ReadInt32();
                return W.BuyList.Buy(avatar,list,Rows(r,12,()=>(r.ReadInt32(),r.ReadInt64())))||Refuse();
            case ClientPackets.REQUEST_BUY_SEED:
                int manor=r.ReadInt32();
                W.ManorRequests.BuySeed(avatar,talker,manor,Rows(r,12,()=>(r.ReadInt32(),r.ReadInt64())));return true;
            case ClientPackets.REQUEST_ACQUIRE_SKILL_INFO or ClientPackets.REQUEST_ACQUIRE_SKILL:
                int lesson=r.ReadInt32(),level=r.ReadInt32();var kind=(W.AcquireSkillType)r.ReadInt32();
                if(talker==null)return Refuse();
                return (op==ClientPackets.REQUEST_ACQUIRE_SKILL?W.RequestAcquireSkill.Learn(avatar,talker,lesson,level,kind):W.RequestAcquireSkill.Describe(avatar,talker,lesson,level,kind))||Refuse();
            case ClientPackets.SAY2:
                string said=r.Text(2000);int channel=r.ReadInt32();
                if(scene.IslandScripts.Command(player,scene.Hellbound,said)){Update(h,h.Level).GetAwaiter().GetResult();return true;}
                return W.Chat.Say(avatar,said,channel,channel==2?r.Text(64):"")||Refuse();
            case ClientPackets.REQUEST_ACTION_USE:
                int gesture=r.ReadInt32();bool done=W.Gestures.Do(avatar,gesture,r.BaseStream.Length-r.BaseStream.Position>=4&&r.ReadInt32()!=0);
                // The tutorial also wants to know when someone sits down.
                return gesture==0?Leave():done||Refuse();
            case ClientPackets.REQUEST_QUEST_ABORT:
                int dropped=r.ReadInt32();
                if(scripts.FirstOrDefault(q=>q.Id==dropped&&!q.Custom)?.getQuestState(player,false) is not {} state||state.isCompleted())return Refuse();
                state.exitQuest(true);Update(h,h.Level).GetAwaiter().GetResult();return true;
            case ClientPackets.REQUEST_LINK_HTML:
                string file=r.Text(256);
                if(file.Length==0||file.Contains("..")||!pageLinks.Contains("link "+file)||talker!=null&&!talker.canInteract(avatar))return Refuse();
                var linked=new W.NpcHtmlMessage(talker?.ObjectId??0);linked.setFile(avatar,"data/html/"+file);avatar.sendPacket(linked);return true;
            default:
                return W.Requests.Handle(avatar,op,r) switch{null=>Leave(),true=>true,false=>Refuse()};
        }
    }
    /// <summary>A counted list from the client, empty unless its size matches the rest of the packet.</summary>
    static T[] Rows<T>(BinaryReader r,int size,Func<T> read)
    {
        int count=r.ReadInt32();
        if(count is <1 or >500||(long)count*size!=r.BaseStream.Length-r.BaseStream.Position)return [];
        var rows=new T[count];
        for(int i=0;i<count;i++)rows[i]=read();
        return rows;
    }
    /// <summary>Where the dead go. Outside shared dungeons and battlefields the session's own rule applies.</summary>
    bool Return(int choice)
    {
        if(!avatar!.canStandUp()||avatar.PitState!=0){player.Post([31]);return true;}
        if(avatar.isOnEvent()&&avatar.Skirmish is {} fight){fight.Raise(avatar);return true;}
        // The fallen of the Festival of Darkness rise where they lie.
        if(W.Festival.Takes(avatar)){avatar.teleToLocation(avatar.getLocation());avatar.doRevive();return true;}
        var clan=player.Guild;
        W.TeleportWhereType? where=choice switch
        {
            1 when clan?.Hideout>0=>W.TeleportWhereType.CLANHALL,2 when clan?.Castle>0||W.Siege.At(avatar)?.checkIsDefender(clan)==true=>W.TeleportWhereType.CASTLE,4 when W.Siege.Refuge(avatar)!=null=>W.TeleportWhereType.SIEGEFLAG,3 when clan?.Fort>0=>W.TeleportWhereType.FORTRESS,_=>null
        };
        bool lair=avatar.InstanceId>=W.InstanceManager.FIRST||W.ZoneManager.getInstance().getZone<W.BossZone>(avatar)!=null||avatar.isInsideZone(W.ZoneId.SIEGE);
        if(where==null&&!lair&&player.P.InstanceId!=0)return false;
        // The rooms of a residence give back part of what death took.
        int care=where switch{W.TeleportWhereType.CLANHALL=>W.ClanHallTable.getInstance().Of(clan)?.Rent.Level(W.ClanHall.FUNC_RESTORE_EXP)??0,
            W.TeleportWhereType.CASTLE=>W.CastleManager.getInstance().getCastleById(clan!.Castle)?.Rent.Level(W.Castle.FUNC_RESTORE_EXP)??0,
            W.TeleportWhereType.FORTRESS=>W.FortManager.getInstance().getFortById(clan!.Fort)?.Rent.Level(W.Fort.FUNC_RESTORE_EXP)??0,_=>0};
        if(care>0)avatar.restoreExp(care);
        player.P.InSevenSignsDungeon=false;avatar.setInstanceId(0);avatar.teleToLocation(where??W.TeleportWhereType.TOWN);avatar.doRevive();return true;
    }
    /// <summary>Extended requests of the manor, territory war, cleft and block checker windows.</summary>
    public bool Extension(Hero h,ExClientPackets op,BinaryReader r)
    {
        Bind(h,Environment.TickCount64);
        if(avatar==null)return false;
        var cubes=W.HandysBlockCheckerManager.getInstance();
        switch(op)
        {
            case ExClientPackets.REQUEST_MANOR_LIST:
                var castles=W.CastleManager.getInstance().getCastles().OrderBy(c=>c.getResidenceId()).ToArray();
                player.Outbox.Enqueue(Extended(ServerPackets.EX_SEND_MANOR_LIST,[castles.Length,..castles.SelectMany(c=>new object[]{c.getResidenceId(),c.getName().ToLowerInvariant()})]));return true;
            case ExClientPackets.REQUEST_PROCEDURE_CROP_LIST:
                W.ManorRequests.SellCrops(avatar,talker,Rows(r,20,()=>
                {
                    int id=r.ReadInt32(),item=r.ReadInt32(),manor=r.ReadInt32();
                    return (id,item,manor,r.ReadInt64());
                }));return true;
            case ExClientPackets.REQUEST_SET_SEED:
                int seeds=r.ReadInt32();W.ManorRequests.SetSeed(avatar,talker,seeds,Rows(r,20,()=>(r.ReadInt32(),r.ReadInt64(),r.ReadInt64())));return true;
            case ExClientPackets.REQUEST_SET_CROP:
                int crops=r.ReadInt32();W.ManorRequests.SetCrop(avatar,talker,crops,Rows(r,21,()=>(r.ReadInt32(),r.ReadInt64(),r.ReadInt64(),(int)r.ReadByte())));return true;
            case ExClientPackets.REQUEST_EX_JOIN_DOMINION_WAR:
                W.TerritoryWarManager.getInstance().Join(avatar,r.ReadInt32(),r.ReadInt32()==1,r.ReadInt32()==1);return true;
            case ExClientPackets.REQUEST_EX_DOMINION_INFO:
                foreach(var packet in W.TerritoryWarManager.getInstance().Overview())player.Outbox.Enqueue(packet);
                return true;
            case ExClientPackets.REQUEST_EX_CLEFT_ENTER:W.AerialCleftManager.getInstance().registerPlayer(avatar);return true;
            case ExClientPackets.REQUEST_EX_CUBE_GAME_CHANGE_TEAM:
                int arena=r.ReadInt32()+1,team=r.ReadInt32();
                if(arena is <0 or >3||cubes.arenaIsBeingUsed(arena))return true;
                if(team is 0 or 1){if(avatar.getBlockCheckerArena()==arena)cubes.changePlayerToTeam(avatar,arena);}
                else if(team==-1&&cubes.getHolder(arena).getPlayerTeam(avatar) is >-1 and var mine)cubes.removePlayer(avatar,arena,mine);
                return true;
            case ExClientPackets.REQUEST_EX_CUBE_GAME_READY_ANSWER:
                int room=r.ReadInt32()+1;
                if(room is >=0 and <=3&&r.ReadInt32()==1&&avatar.getBlockCheckerArena()==room)cubes.increaseArenaVotes(room);
                return true;
            default:return !Dead&&W.Requests.Extended(avatar,op,r)==true;
        }
    }
}
