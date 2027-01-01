using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>How somebody hunts without a hand on the keys. Kept with the character.</summary>
internal sealed class AutoSettings
{
    public bool Active {get;set;}
    public bool Attack {get;set;}
    public bool Loot {get;set;}=true;
    public bool Respect {get;set;}=true;
    public bool Near {get;set;}
    /// <summary>0 any target, 1 monsters, 2 characters, 3 other units.</summary>
    public int Mode {get;set;}=1;
    public int Percent {get;set;}=50;
    public int Potion {get;set;}
    public List<int> Supplies {get;set;}=[];
    public List<int> Buffs {get;set;}=[];
    public List<int> Skills {get;set;}=[];
}
/// <summary>Somebody who goes on hunting while its player is away.</summary>
internal sealed class HunterRecord
{
    public int Id {get;set;}
    public List<int> Shots {get;set;}=[];
    public bool Sips {get;set;}
    /// <summary>The leader of the group it hunts with, if the leader is away, too.</summary>
    public int Leader {get;set;}
    public int Sharing {get;set;}
}
/// <summary>What the hunt has in hand at the moment.</summary>
internal sealed class Hunting
{
    internal bool On;
    internal long NextLook,NextUse;
    internal int Turn,Idle;
    internal Creature? Foe;
}
/// <summary>Asks for something as the client of a character would.</summary>
internal interface IHands
{
    void Ask(ClientPackets op,params object[] fields);
    void Go(IPositionable to);
}
/// <summary>Characters that hunt by themselves (AutoPlayTaskManager, AutoUseTaskManager and the .play command). They act through the same requests a client sends.</summary>
internal static class AutoPlay
{
    const int LOOK=700,USE=300,LOOT_RANGE=200,CASTER=900,SPOIL=254,SPOIL_FESTIVAL=302,SWEEPER=42,SWEEPER_FESTIVAL=444,PAGE=7,MARGIN=3,DEAD_FOR=10000;
    static AutoSettings Of(Player p)=>p.P.Auto??=new();
    internal static void Entered(Player p)
    {
        if(AutoPlayConfig.ENABLE_AUTO_PLAY)
        {
            if(AutoPlayConfig.AUTO_PLAY_LOGIN_MESSAGE.Length>0)p.Post(Bulletins.Line(AutoPlayConfig.AUTO_PLAY_LOGIN_MESSAGE,false,"AutoPlay"));
            if(p.P.Auto is {Active:true} own){if(AutoPlayConfig.RESUME_AUTO_PLAY)Start(p);else own.Active=false;}
        }
        if(OfflinePlayConfig.ENABLE_OFFLINE_PLAY_COMMAND&&OfflinePlayConfig.OFFLINE_PLAY_LOGIN_MESSAGE.Length>0)p.Post(Bulletins.Line(OfflinePlayConfig.OFFLINE_PLAY_LOGIN_MESSAGE,false,"OfflinePlay"));
    }
    internal static void Start(Player p){p.onActionRequest();p.Hunting.On=Of(p).Active=true;p.Q.Dirty=true;}
    internal static void Stop(Player p)
    {
        if(!p.Hunting.On)return;
        p.Hunting.On=Of(p).Active=false;p.Hunting.Foe=null;p.Hunting.Turn=p.Hunting.Idle=0;p.Q.Dirty=true;
        if(p.Beast is {} beast&&!beast.isDead())beast.getAI().setIntentionActive();
    }

    // Thinking
    internal static void Think(Player p,IHands hands)
    {
        var h=p.Hunting;if(!h.On)return;
        if(!AutoPlayConfig.ENABLE_AUTO_PLAY||!p.isOnline()||p.Detached&&!p.Hunts){Stop(p);return;}
        long now=GameWorld.Now;
        if(p.isDead()||p.Arriving||p.Sitting||p.Stall!=null||p.Watching!=null||p.Vessel!=null)return;
        if(now>=h.NextLook&&!p.isCastingNow()){h.NextLook=now+LOOK;Look(p,Of(p),hands);}
        if(now>=h.NextUse&&!p.isControlBlocked()&&!p.isStunned()&&!p.isMounted()){h.NextUse=now+USE;Use(p,Of(p),hands);}
    }
    static bool Sees(Player p,WorldObject o)=>GeoEngine.getInstance().canSeeTarget(p,o);
    static Creature? Aim(Player p)=>p.Target as Creature??p.Session.Prey();
    static bool Suits(int mode,Player p,Creature c)
    {
        if(c==p||c==p.Beast||c is Npc n&&(!n.T.Targetable||n.isInvul()||!n.T.ShowName))return false;
        bool npc=c is Npc&&!c.isPlayable(),calm=c.isInsideZone(ZoneId.PEACE);
        return mode switch
        {
            1=>npc&&c.isMonster()&&!c.isRaid()&&Fair(p,c),2=>c.isPlayable()&&Fair(p,c),3=>npc&&!c.isMonster()&&!calm,_=>npc&&!calm||c.isPlayable()&&Fair(p,c)
        };
    }
    static bool Fair(Player p,Creature c)=>c.isPlayable()?Outlaws.MayForce(p,c,false):c is Npc n&&n.isAutoAttackable(p);
    static void Look(Player p,AutoSettings s,IHands hands)
    {
        var h=p.Hunting;
        if(Aim(p) is {} aim)
        {
            if(aim.isDead()||!Suits(s.Mode,p,aim)){if(Sweep(p,s,aim,hands))return;h.Foe=null;p.Target=null;}
            else if(!Sees(p,aim)){h.Foe=null;hands.Ask(ClientPackets.REQUEST_TARGET_CANCELD,(short)1);return;}
            else
            {
                h.Foe=aim;Send(p,aim);
                if(aim is not Npc foe||foe.Target==null||foe.Target==p||foe.Target==p.Beast){Fight(p,s,aim,hands);return;}
            }
        }
        else if(h.Foe is {} last&&last.isDead()){h.Foe=null;if(Sweep(p,s,last,hands)){h.Foe=last;return;}}
        h.Idle=0;
        if(s.Loot&&Loot(p,hands))return;
        if(Leader(p) is {} leader)
        {
            if(leader.calculateDistance3D(p)>=PlayerConfig.ALT_PARTY_RANGE*2)return;
            if(leader.Target is Creature goal&&!goal.isDead()&&(goal is Npc&&!goal.isPlayable()&&goal.isAttackable()||goal.isPlayable()&&goal.asPlayer() is {} rival&&rival.Q.Group!=p.Q.Group))Take(p,s,goal,hands);
            else if(!p.Session.Moving&&leader.calculateDistance2D(p)>150)hands.Go(leader);
            return;
        }
        int range=s.Near&&s.Mode!=2?AutoPlayConfig.AUTO_PLAY_SHORT_RANGE:AutoPlayConfig.AUTO_PLAY_LONG_RANGE;
        var geo=GeoEngine.getInstance();
        var next=GameWorld.Current.Within(p,range).OfType<Creature>().Concat(p.Session.Field(p,range))
            .Where(c=>!c.isDead()&&c.Present&&!(s.Respect&&c is Npc&&!c.isPlayable()&&c.Target is Player other&&other!=p)&&Math.Abs(c.Z-p.Z)<800&&Suits(s.Mode,p,c))
            .OrderBy(c=>c.calculateDistance3D(p)).FirstOrDefault(c=>Sees(p,c)&&geo.canMoveToTarget(p,c));
        if(next!=null)Take(p,s,next,hands);
    }
    static Player? Leader(Player p)=>AutoPlayConfig.ENABLE_AUTO_ASSIST&&p.getParty()?.getLeader() is {} leader&&leader!=p&&!leader.isDead()?leader:null;
    static void Take(Player p,AutoSettings s,Creature foe,IHands hands)
    {
        p.Hunting.Foe=foe;p.Hunting.Turn=0;
        if(Aim(p)!=foe)hands.Ask(ClientPackets.ACTION,foe.ObjectId,p.X,p.Y,p.Z,(byte)0);
        Send(p,foe);Fight(p,s,foe,hands);
    }
    /// <summary>A pet or servitor goes for the same target.</summary>
    static void Send(Player p,Creature foe)
    {
        if(p.Beast is {} beast&&!beast.isDead()&&!beast.isMoving()&&!beast.isAttackingDisabled()&&beast.getAI().getIntention() is not (Intention.ATTACK or Intention.CAST)&&Fair(p,foe))beast.getAI().setIntentionAttack(foe);
    }
    static void Fight(Player p,AutoSettings s,Creature foe,IHands hands)
    {
        var h=p.Hunting;bool busy=p.Session.Moving||p.isCastingNow()||p.isAttackingDisabled();
        if(!s.Attack)
        {
            // Those who cast only have to come near enough, unless a companion does the fighting.
            if(!busy&&p.Beast==null&&p.calculateDistance2D(foe)>CASTER)hands.Go(foe);
            return;
        }
        if(busy||p.isAttackingNow()){h.Idle=0;return;}
        hands.Ask(ClientPackets.ATTACK,foe.ObjectId,p.X,p.Y,p.Z,(byte)0);
        if(p.isAttackingNow()||p.Session.Moving){h.Idle=0;return;}
        if(++h.Idle<=10)return;
        // Stuck: a step to the other side of the target often helps.
        h.Idle=0;double away=(p.getCollisionRadius()+foe.getCollisionRadius())*2,angle=Math.Atan2(foe.Y-p.Y,foe.X-p.X);
        hands.Go(new Location((int)(foe.X+Math.Cos(angle)*away),(int)(foe.Y+Math.Sin(angle)*away),p.Z));
    }
    static bool Sweep(Player p,AutoSettings s,Creature corpse,IHands hands)
    {
        if(corpse is not Npc {Sweep:not null,Removed:false} body||!body.isDead()||!s.Skills.Contains(SPOIL)&&!s.Skills.Contains(SPOIL_FESTIVAL)||!Rewards.Spoiled(p,body,false))return false;
        var sweeper=(s.Skills.Contains(SPOIL_FESTIVAL)?p.getKnownSkill(SWEEPER_FESTIVAL):null)??p.getKnownSkill(SWEEPER);if(sweeper==null)return false;
        if(p.calculateDistance2D(body)>40){if(!p.Session.Moving)hands.Go(body);return true;}
        p.Target=body;hands.Ask(ClientPackets.REQUEST_MAGIC_SKILL_USE,sweeper.getId(),0,(byte)0);return true;
    }
    static bool Loot(Player p,IHands hands)
    {
        bool room=p.isInventoryUnder90(false);var geo=GeoEngine.getInstance();
        var item=GameWorld.Current.Within(p,LOOT_RANGE).OfType<DroppedItem>().Where(i=>!AutoPlayConfig.IGNORED_AUTO_PICK_ITEMS.Contains(i.getId())&&i.Free(p)
            &&(room||ItemStack.Stackable(i.getId())&&p.P.Bag.ContainsKey(i.getId()))&&geo.canMoveToTarget(p,i)).MinBy(i=>i.calculateDistance3D(p));
        if(item==null)return false;
        if(!p.Session.Moving)hands.Ask(ClientPackets.ACTION,item.ObjectId,p.X,p.Y,p.Z,(byte)0);
        return true;
    }

    // Items and skills
    static void Use(Player p,AutoSettings s,IHands hands)
    {
        bool calm=p.isInsideZone(ZoneId.PEACE);
        if(!calm&&AutoPlayConfig.ENABLE_AUTO_ITEM)
            foreach(int id in s.Supplies.ToArray())
            {
                if(p.P.Bag.Any(id) is not {} item){s.Supplies.Remove(id);continue;}
                if(p.InOlympiad||item.T is not {} t||t.Skills.Any(k=>k.getSkill() is {} skill&&(p.isAffectedBySkill(skill.getId())||p.isSkillDisabled(skill))))continue;
                if(Rested(p,item))ItemDesk.Use(p,item,false);
            }
        if(!calm&&AutoPlayConfig.ENABLE_AUTO_POTION&&s.Potion>0&&p.getCurrentHpPercent()<s.Percent)
        {
            if(p.P.Bag.Any(s.Potion) is not {} potion)s.Potion=0;
            else if(Rested(p,potion))ItemDesk.Use(p,potion,false);
        }
        if(!AutoPlayConfig.ENABLE_AUTO_SKILL||p.isCastingNow())return;
        if(!calm&&!p.isAttackingNow())
            foreach(int id in s.Buffs.ToArray())
            {
                if(p.getKnownSkill(id) is not {} skill){s.Buffs.Remove(id);continue;}
                if(Bless(p,skill,hands))return;
            }
        for(int left=s.Skills.Count;left>0;left--)
        {
            if(Aim(p) is not {} foe||foe==p||foe.isDead()||foe.isInsideZone(ZoneId.PEACE)||!Fair(p,foe)||foe is Npc {T.Kind:"Guard"}&&s.Mode is not(0 or 3))return;
            if(p.Hunting.Turn>=s.Skills.Count)p.Hunting.Turn=0;
            int id=s.Skills[p.Hunting.Turn];
            if(p.getKnownSkill(id) is not {} skill){s.Skills.Remove(id);p.Hunting.Turn=0;return;}
            // Whoever is on the way to cast gets there first.
            if(p.Session.Moving&&!p.Session.Fighting)return;
            p.Hunting.Turn++;
            if(!Able(p,skill)||id is SPOIL or SPOIL_FESTIVAL&&foe is Npc {Spoiler:not 0})continue;
            hands.Ask(ClientPackets.REQUEST_MAGIC_SKILL_USE,id,0,(byte)0);return;
        }
    }
    static bool Rested(Player p,ItemStack i)=>p.Desk.Reuse(i)<=0&&p.Desk.GroupReuse(i.T?.Field("shared_reuse_group")??0)<=0;
    static bool Able(Player p,Skill skill)
        =>SkillCaster.checkUseConditions(p,skill)&&(skill.getItemConsumeId()<=0||p.P.Bag.GetValueOrDefault(skill.getItemConsumeId())>=skill.getItemConsumeCount());
    /// <summary>A beneficial skill for a friend who is the target, otherwise for oneself.</summary>
    static bool Bless(Player p,Skill skill,IHands hands)
    {
        var aim=p.Target;Creature on=p;
        if(!skill.TargetsSelf&&aim is Creature friend&&friend.isPlayable()&&friend!=p&&!friend.isDead()&&friend.asPlayer() is {} other&&(!other.Flagged&&other.getKarma()<=0||other.Q.Group!=null&&other.Q.Group==p.Q.Group))on=friend;
        if(on!=p&&p.calculateDistance3D(on)>skill.getCastRange()||!Able(p,skill)||!Wanted(on,skill))return false;
        p.Target=on;hands.Ask(ClientPackets.REQUEST_MAGIC_SKILL_USE,skill.getId(),0,(byte)0);bool cast=p.isCastingNow();p.Target=aim;return cast;
    }
    static bool Wanted(Creature on,Skill skill)
    {
        var own=on.Effects.getBuffInfoBySkillId(skill.getId());
        if(!skill.HasAbnormalType||skill.getAbnormalType()==AbnormalType.NONE||on.Effects.getBuffInfoByAbnormalType(skill.getAbnormalType()) is not {} alike)return own==null;
        return own!=null?alike==own&&(own.getTime()<=MARGIN||own.getSkill().getLevel()<skill.getLevel()):alike.getSkill().getAbnormalLevel()<skill.getAbnormalLevel();
    }

    // The .play pages
    static void Say(Player p,string text){p.sendPacket(new ExShowScreenMessage(text,5000));p.sendMessage(text);p.sendPacket(ActionFailed.STATIC_PACKET);}
    const string ONLY_PREMIUM="This command is only available to premium players.";
    static string File(Player p,string name)=>HtmCache.getInstance().getHtm(p,$"data/html/mods/AutoPlay/{name}.htm")??"";
    internal static bool Run(Player p,string verb,string? rest)
    {
        if(AutoPlayConfig.AUTO_PLAY_PREMIUM&&!Premium.Has(p)){Say(p,ONLY_PREMIUM);return false;}
        var s=Of(p);var words=rest?.ToLowerInvariant().Split(' ',StringSplitOptions.RemoveEmptyEntries)??[];p.Q.Dirty=true;
        switch(verb)
        {
            case "play":
                switch(words.FirstOrDefault())
                {
                    case "attack":s.Attack=!s.Attack;break;case "loot":s.Loot=!s.Loot;break;case "respect":s.Respect=!s.Respect;break;case "range":s.Near=!s.Near;break;
                    case "mode0" or "mode1" or "mode2" or "mode3":s.Mode=words[0][4]-'0';break;
                    case "percent" when words.Length>1&&int.TryParse(words[1],out int share):s.Percent=Math.Clamp(share,0,100);break;
                    case "start":Start(p);break;case "stop":Stop(p);break;
                }
                p.sendPacket(new NpcHtmlMessage(0,Front(p,s)));return true;
            case "playskills":
                var known=Choices(p);
                if(words.Length>1&&int.TryParse(words[1],out int skill)&&AutoPlayConfig.ENABLE_AUTO_SKILL&&known.Find(k=>k.getId()==skill) is {} picked)Turn(picked.isBad()?s.Skills:s.Buffs,skill);
                p.sendPacket(new NpcHtmlMessage(0,File(p,"Skills").Replace("%skills%",Table(verb,"skills",words,[..known.Select(k=>("skill",k.getId(),k.getName(),s.Buffs.Contains(k.getId())||s.Skills.Contains(k.getId())))]))));return true;
            case "playitems" or "playpotion":
                bool heal=verb=="playpotion";var goods=Goods(p,heal);
                if(words.Length>1&&int.TryParse(words[1],out int item)&&(heal?AutoPlayConfig.ENABLE_AUTO_POTION:AutoPlayConfig.ENABLE_AUTO_ITEM)&&goods.Exists(g=>g.Id==item)){if(heal)s.Potion=s.Potion==item?0:item;else Turn(s.Supplies,item);}
                p.sendPacket(new NpcHtmlMessage(0,File(p,heal?"Potion":"Items").Replace("%items%",Table(verb,heal?"potions":"items",words,[..goods.Select(g=>("item",g.Id,g.Name,heal?s.Potion==g.Id:s.Supplies.Contains(g.Id)))]))));return true;
        }
        return false;
    }
    static void Turn(List<int> list,int id){if(!list.Remove(id))list.Add(id);}
    static List<Skill> Choices(Player p)
    {
        // What the gear lends is not offered.
        var lent=p.P.Bag.Items.Where(i=>i.Worn).SelectMany(i=>i.T?.Skills??[]).Select(k=>k.Id).ToHashSet();
        return [..p.getAllSkills().Where(k=>!k.isPassive()&&!k.isToggle()&&!SkillData.SiegeSkills.Contains(k.getId())&&!lent.Contains(k.getId())&&!AutoPlayConfig.DISABLED_AUTO_SKILLS.Contains(k.getId())).DistinctBy(k=>k.getId())];
    }
    static List<(int Id,string Name)> Goods(Player p,bool heal)
        =>[..p.P.Bag.Items.Where(i=>i.T is {Equipable:false} t&&!AutoPlayConfig.DISABLED_AUTO_ITEMS.Contains(i.Id)&&t.Skills.Any(k=>k.getSkill() is {} skill&&(skill.HasAbnormalType&&skill.getAbnormalType()==AbnormalType.HP_RECOVER?heal:!heal&&skill.isContinuous())))
            .DistinctBy(i=>i.Id).Select(i=>(i.Id,i.T!.getName()))];
    static string Button(string action,string value,int width=200,int height=31)=>$"<button action=\"bypass voice .{action}\" value=\"{value}\" width={width} height={height} back=\"L2UI_CT1.Button_DF_Down\" fore=\"L2UI_CT1.Button_DF\">";
    static string Front(Player p,AutoSettings s)
    {
        static string Box(bool on)=>on?"L2UI.CheckBox_checked":"L2UI.CheckBox";
        static string Row(string inside)=>$"<table width=295><tr><td height=31><center>{inside}</center></td></tr></table>";
        string page=File(p,"Main").Replace("%attack%",Box(s.Attack)).Replace("%loot%",Box(s.Loot)).Replace("%respect%",Box(s.Respect)).Replace("%range%",Box(!s.Near));
        for(int m=0;m<4;m++)page=page.Replace($"%mode{m}%",s.Mode==m?"L2UI_CH3.radiobutton2":"L2UI_CH3.radiobutton1");
        string percent=$"<table width=150><tr><td width=120><font color=\"CDB67F\">HP Percent ({s.Percent})</font></td><td><edit var=\"percentbox\" width=30 height=15></td><td>{Button("play percent $percentbox","Apply",45,21)}</td></tr></table>";
        return page.Replace("%skill_button%",AutoPlayConfig.ENABLE_AUTO_SKILL?"<br>"+Row(Button("playskills","Select Skills")):"").Replace("%item_button%",AutoPlayConfig.ENABLE_AUTO_ITEM?"<br>"+Row(Button("playitems","Select Supply Items")):"")
            .Replace("%potion_button%",AutoPlayConfig.ENABLE_AUTO_POTION?"<br>"+Row(Button("playpotion","Select Healing Potion"))+Row(percent):"").Replace("%status_button%",Row(p.Hunting.On?Button("play stop","Stop"):Button("play start","Start")));
    }
    static string Table(string verb,string what,string[] words,(string Kind,int Id,string Name,bool On)[] rows)
    {
        if(rows.Length==0)return $"<center><br>No {what} found.<br></center>";
        int last=(rows.Length+PAGE-1)/PAGE,page=Math.Clamp(words.Length>0&&int.TryParse(words[0],out int asked)?asked:1,1,last),n=0;
        const string LINE="<img src=\"L2UI.SquareGray\" width=295 height=1>";var html=new System.Text.StringBuilder();
        foreach(var (kind,id,name,on) in rows.Skip((page-1)*PAGE).Take(PAGE))
        {
            string zoom=on?"out":"in";
            html.Append($"<table width=\"295\"{(n++%2==0?" bgcolor=\"000000\"":"")}><tr><td height=40 width=40><img src=\"{NpcView.Icon(kind,id,kind=="skill"?"icon.skill0000":"icon.etc_question_mark_i00")}\" width=32 height=32></td>")
                .Append($"<td width=190>{(on?name:$"<font color=\"B09878\">{name}</font>")}</td><td><button value=\" \" action=\"bypass voice .{verb} {page} {id}\" width=32 height=32 back=\"L2UI_CH3.mapbutton_zoom{zoom}2\" fore=\"L2UI_CH3.mapbutton_zoom{zoom}1\"></td></tr></table>{LINE}");
        }
        string Turn(bool may,int to,string text)=>may?$"<a action=\"bypass voice .{verb} {to}\"><font color=\"CDB67F\">{text}</font></a>":$"<font color=\"B09878\">{text}</font>";
        return html.Append($"<br>{LINE}<table width=\"100%\" bgcolor=000000><tr><td align=left width=70>{Turn(page>1,page-1,"Previous")}</td><td align=center width=100>Page {page} of {last}</td><td align=right width=70>{Turn(page<last,page+1,"Next")}</td></tr></table>{LINE}").ToString();
    }

    // Going on without a player
    static string? Hindrance(Player p)
    {
        if(OfflinePlayConfig.OFFLINE_PLAY_PREMIUM&&!Premium.Has(p))return ONLY_PREMIUM;
        if(!p.Hunting.On)return "You need to enable auto play before exiting.";
        if(p.Vessel!=null||p.isInsideZone(ZoneId.PEACE)){p.sendPacket(M.YOU_MAY_NOT_LOG_OUT_FROM_THIS_LOCATION);return "You may not log out from this location.";}
        if(p.InstanceId!=0)return "You cannot enter offline play inside an instance.";
        int usual=Premium.Has(p)&&DualboxCheckConfig.DUALBOX_CHECK_MAX_OFFLINEPLAY_PREMIUM_PER_IP>0?DualboxCheckConfig.DUALBOX_CHECK_MAX_OFFLINEPLAY_PREMIUM_PER_IP:DualboxCheckConfig.DUALBOX_CHECK_MAX_OFFLINEPLAY_PER_IP;
        if(p.Address.Length>0&&DualboxCheckConfig.Most(usual,p.Address) is {} most&&GameWorld.Current.Everyone.Count(o=>o.Hunts&&o.Detached&&o.Address==p.Address)>=most)return $"Only {most} offline players allowed per IP.";
        return p.isRegisteredOnEvent()?"Cannot use this command while registered on an event.":null;
    }
    internal static bool AskToStay(Player p)
    {
        if(Hindrance(p) is {} why){Say(p,why);return false;}
        p.Ask(new SystemMessage(M.S1_3).addString("Do you wish to exit and continue auto play?"),0,0,yes=>
        {
            if(!yes)return;
            if(Hindrance(p) is {} late){p.sendMessage(late);return;}
            p.Quits=p.Hunts=true;
        });
        return true;
    }
    internal static void Begin(Player p)
    {
        p.Detached=p.Hunts=true;
        if(OlympiadManager.getInstance().isRegistered(p))OlympiadManager.getInstance().unRegisterNoble(p);
        Paint(p);Record(p);GameWorld.Current.Clans.Away(p.Q);
    }
    static void Paint(Player p)
    {
        if(OfflinePlayConfig.OFFLINE_PLAY_SET_NAME_COLOR)p.Shade=OfflinePlayConfig.OFFLINE_PLAY_NAME_COLOR;
        OfflineTrade.Mark(p,OfflinePlayConfig.OFFLINE_PLAY_ABNORMAL_EFFECTS);p.Changed();
    }
    static List<HunterRecord> Away=>GameWorld.Current.Save.OfflineHunters;
    static void Record(Player p)
    {
        Forget(p.ObjectId);if(!OfflinePlayConfig.RESTORE_AUTO_PLAY_OFFLINERS)return;
        Away.Add(new(){Id=p.ObjectId,Shots=[..p.Desk.AutoShots],Sips=p.Sips!=null});GameWorld.Current.SaveRequested=true;
    }
    internal static void Forget(int id){if(Away.RemoveAll(r=>r.Id==id)>0)GameWorld.Current.SaveRequested=true;}
    /// <summary>Who hunts alone is gone ten seconds after its death.</summary>
    internal static void Died(Player p)
    {
        if(!p.Hunts||!OfflinePlayConfig.OFFLINE_PLAY_LOGOUT_ON_DEATH)return;
        ThreadPool.schedule(()=>{if(p.isDead()&&p.Hunts){Forget(p.ObjectId);p.Kicked=true;}},DEAD_FOR);
    }
    /// <summary>The server ends: groups that hunt together are remembered.</summary>
    internal static void Shut(IEnumerable<Player> away)
    {
        foreach(var p in away)
            if(p.Hunts&&Away.Find(r=>r.Id==p.ObjectId) is {} row){row.Leader=p.Q.Group is {} group&&GameWorld.Current.Of(group.getLeader()) is {Hunting.On:true} leader&&leader!=p?leader.ObjectId:0;row.Sharing=p.Q.Group?.Distribution??0;GameWorld.Current.SaveRequested=true;}
    }
    internal static int[] Waiting()=>AutoPlayConfig.ENABLE_AUTO_PLAY&&OfflinePlayConfig.ENABLE_OFFLINE_PLAY_COMMAND&&OfflinePlayConfig.RESTORE_AUTO_PLAY_OFFLINERS?[..Away.Select(r=>r.Id)]:[];
    internal static bool Restore(Player p)
    {
        if(Away.Find(r=>r.Id==p.ObjectId) is not {} row||p.isDead()){Forget(p.ObjectId);return false;}
        foreach(int shot in row.Shots)p.Desk.AutoShots.Add(shot);
        if(row.Sips&&AutoPotionsConfig.AUTO_POTIONS_ENABLED)Potions.Begin(p);
        p.Detached=p.Hunts=true;Paint(p);Start(p);return true;
    }
    /// <summary>Those who hunted together do so again.</summary>
    internal static void Regroup()
    {
        if(!AutoPlayConfig.ENABLE_AUTO_ASSIST)return;
        foreach(var row in Away.Where(r=>r.Leader!=0))
        {
            if(World.getPlayer(row.Id) is not {Q.Group:null} p||World.getPlayer(row.Leader) is not {} leader)continue;
            var group=leader.Q.Group??=new(leader.Q,row.Sharing);
            group.Members.Add(p.Q);p.Q.Group=group;group.Publish();
        }
    }
}
