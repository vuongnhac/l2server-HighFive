using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>Two characters who are engaged or married.</summary>
internal sealed class CoupleRecord
{
    public int First {get;set;}
    public int Second {get;set;}
    public bool Married {get;set;}
    /// <summary>Unix milliseconds of the engagement and of the wedding.</summary>
    public long Engaged {get;set;}
    public long Wed {get;set;}
    internal int Other(int id)=>id==First?Second:First;
}
/// <summary>Engagements, weddings and what couples can do (CoupleManager and the voiced commands of Wedding.java). Off unless Wedding.ini allows it.</summary>
internal static class Couples
{
    const int ASKED=15000,ESCAPE=1050;
    static List<CoupleRecord> All=>GameWorld.Current.Save.Couples;
    internal static CoupleRecord? Of(Player p)=>WeddingConfig.ALLOW_WEDDING?All.Find(c=>c.First==p.ObjectId||c.Second==p.ObjectId):null;
    internal static Player? Partner(Player p)=>Of(p) is {} c?World.getPlayer(c.Other(p.ObjectId)):null;
    internal static bool Married(Player p)=>Of(p)?.Married==true;
    internal static void Entered(Player p){if(Partner(p) is {} other)other.sendMessage("Your partner has logged in.");}
    internal static void Join(Player a,Player b)
    {
        if(Of(a)!=null||Of(b)!=null)return;
        All.Add(new(){First=a.ObjectId,Second=b.ObjectId,Engaged=GameWorld.Millis});GameWorld.Current.SaveRequested=true;
    }
    internal static void Marry(Player p){if(Of(p) is not {} c)return;c.Married=true;c.Wed=GameWorld.Millis;GameWorld.Current.SaveRequested=true;}
    static bool No(Player p,string why){p.sendMessage(why);return false;}

    // .engage, .divorce and .gotolove
    internal static bool Run(Player p,string command)=>command.StartsWith("engage")?Engage(p):command.StartsWith("divorce")?Divorce(p):Go(p);
    static bool Divorce(Player p)
    {
        if(Of(p) is not {} c)return false;
        long price=0;
        if(c.Married){p.sendMessage("You are now divorced.");price=p.getAdena()/100*WeddingConfig.WEDDING_DIVORCE_COSTS;p.reduceAdena(ItemProcessType.FEE,price,p,false);}
        else p.sendMessage("You have broken up as a couple.");
        if(World.getPlayer(c.Other(p.ObjectId)) is {} other)
        {
            other.sendMessage(c.Married?"Your spouse has decided to divorce you.":"Your fiance has decided to break the engagement with you.");
            if(price>0)other.addAdena(ItemProcessType.REFUND,price,null,false);
            other.Betrothal.Clear();
        }
        p.Betrothal.Clear();All.Remove(c);GameWorld.Current.SaveRequested=true;return true;
    }
    /// <summary>Whoever is taken and still courts somebody gets a swollen head and a curse.</summary>
    static void Punish(Player p)
    {
        p.Effects.Painted|=AbnormalVisualEffect.Masks["BIG_HEAD"];p.Changed();
        int curse=p.isMageClass()?4362:4361;
        if(!p.isAffectedBySkill(curse))SkillData.getInstance().getSkill(curse,p.getLevel()>40?2:1)?.applyEffects(p,p);
    }
    static bool Engage(Player p)
    {
        if(p.Target is not {} target)return No(p,"You have no one targeted.");
        if(target is not Player to)return No(p,"You can only ask another player to engage you.");
        if(Of(p)!=null)
        {
            p.sendMessage("You are already engaged.");if(WeddingConfig.WEDDING_PUNISH_INFIDELITY)Punish(p);
            return false;
        }
        if(to==p)return No(p,"Is there something wrong with you, are you trying to go out with youself?");
        if(Married(to))return No(p,"Player already married.");
        if(to.Asked(M.S1_3))return No(p,"Player already asked by someone else.");
        if(Of(to)!=null)return No(p,"Player already engaged with someone else.");
        if(to.isFemale()==p.isFemale()&&!WeddingConfig.WEDDING_SAMESEX)return No(p,"Gay marriage is not allowed on this server!");
        if(!to.P.Friends.Contains(p.ObjectId))return No(p,"The player you want to ask is not on your friends list, you must first be on each others friends list before you choose to engage.");
        int suitor=p.ObjectId;
        to.Ask(new SystemMessage(M.S1_3).addString(p.getName()+" is asking to engage you. Do you want to start a new relationship?"),ASKED,0,yes=>
        {
            if(World.getPlayer(suitor) is not {} from)return;
            if(yes)Join(from,to);
            from.sendMessage(yes?"Request to Engage has been >ACCEPTED<":"Request to Engage has been >DENIED<!");
        });
        return true;
    }
    /// <summary>What keeps somebody from going to the partner, or the partner from being visited.</summary>
    static string? Held(Player p,bool own)
    {
        string You(string mine,string theirs)=>own?mine:theirs;
        if(Penalties.Jailed(p))return You("You are in Jail!","Your partner is in Jail.");
        if(p.isCursedWeaponEquipped())return You("While you are holding a Cursed Weapon you can't go to your love!","Your partner is holding a Cursed Weapon and you can't go to your love!");
        if(ZoneManager.getInstance().getZone<BossZone>(p)!=null)return You("You are inside a Boss Zone.","Your partner is inside a Boss Zone.");
        if(own&&p.P.Bag.ContainsKey(ItemDesk.COMBAT_FLAG))return "While you are holding a Combat Flag or Territory Ward you can't go to your love!";
        if(p.isInOlympiadMode())return You("You are in the Olympiad now.","Your partner is in the Olympiad now.");
        if(p.isRegisteredOnEvent())return You("You are registered in an event.","Your partner is registered in an event.");
        if(p.isInDuel())return You("You are in a duel!","Your partner is in a duel.");
        if(Festival.Takes(p))return You("You are in a festival.","Your partner is in a festival.");
        if(Rift.Journey(p)!=null)return You("You are in the dimensional rift.","Your partner is in dimensional rift.");
        if(p.Watching!=null)return You("You are in the observation.","Your partner is in the observation.");
        if(Siege.At(p)?.isInProgress()==true)return You("You are in a siege, you cannot go to your partner.","Your partner is in a siege, you cannot go to your partner.");
        return null;
    }
    static bool Go(Player p)
    {
        if(!WeddingConfig.WEDDING_TELEPORT)return No(p,"The 'Go to Love' teleport feature has been disabled.");
        if(!Married(p))return No(p,"You're not married.");
        if(Held(p,true) is {} why)return No(p,why);
        if(p.isInsideZone(ZoneId.NO_SUMMON_FRIEND))return No(p,"You are in area which blocks summoning.");
        if(Partner(p) is not {} to||!to.isOnline())return No(p,"Your partner is not online.");
        if(to.InstanceId!=p.InstanceId)return No(p,"Your partner is in another World!");
        if(Held(to,false) is {} reason)return No(p,reason);
        if(to.P.InSevenSignsDungeon&&!p.P.InSevenSignsDungeon)
        {
            var signs=GameWorld.Current.Signs;int side=signs.getPlayerCabal(p.ObjectId);
            if(signs.isSealValidationPeriod()){if(side!=signs.getCabalHighestScore())return No(p,"Your Partner is in a Seven Signs Dungeon and you are not in the winner Cabal!");}
            else if(side==SevenSigns.CABAL_NULL)return No(p,"Your Partner is in a Seven Signs Dungeon and you are not registered!");
        }
        if(to.isInsideZone(ZoneId.NO_SUMMON_FRIEND))return No(p,"Your partner is in area which blocks summoning.");
        if(!p.reduceAdena(ItemProcessType.FEE,WeddingConfig.WEDDING_TELEPORT_PRICE,null,true))return false;
        int wait=WeddingConfig.WEDDING_TELEPORT_DURATION*1000;
        p.sendMessage($"You will be teleported to your partner in {WeddingConfig.WEDDING_TELEPORT_DURATION} second(s).");
        p.Session.Halt();p.Target=p;p.setImmobilized(true);p.broadcastPacket(new MagicSkillUse(p,p,ESCAPE,1,wait,0));p.Post(Packets.SetupGauge(p.ObjectId,0,wait,wait));
        var there=to.getLocation();bool below=to.P.InSevenSignsDungeon;
        ThreadPool.schedule(()=>
        {
            p.setImmobilized(false);if(p.isDead()||!p.isOnline())return;
            if(CastleManager.getInstance().getCastles().Any(c=>c.getSiege().isInProgress()&&c.Zone.isInsideZone(there))){p.sendMessage("Your partner is in siege, you can't go to your partner.");return;}
            p.P.InSevenSignsDungeon=below;p.teleToLocation(there);
        },wait);
        return true;
    }
}
/// <summary>How far somebody has come with the ceremony.</summary>
internal sealed class Betrothal
{
    /// <summary>The partner wants to marry now, or this character has agreed.</summary>
    internal bool Asked,Agreed;
    internal void Clear(){Asked=Agreed=false;}
}
/// <summary>The wedding manager (custom/events/Wedding).</summary>
internal sealed class Wedding:WorldScript
{
    const int MANAGER_ID=50007,FORMAL_WEAR=6408,MARCH=2230,FIREWORK=2025;
    public Wedding(){addFirstTalkId(MANAGER_ID);addTalkId(MANAGER_ID);addStartNpc(MANAGER_ID);}
    static bool Dressed(Player p)=>!WeddingConfig.WEDDING_FORMALWEAR||p.P.Bag.Worn(Doll.CHEST)?.Id==FORMAL_WEAR;
    string Page(Npc? npc,Player to,string file,string? from=null,string? value=null)
    {
        string html=getHtm(to,file)??"";if(from!=null)html=html.Replace(from,value);
        to.sendPacket(new NpcHtmlMessage(npc?.ObjectId??0,html));return html;
    }
    public override string? onFirstTalk(Npc npc,Player player)=>getHtm(player,"Start.html")?.Replace("%fee%",WeddingConfig.WEDDING_PRICE.ToString());
    public override string? onEvent(string what,Npc? npc,Player? player)
    {
        if(player==null)return null;
        if(Couples.Of(player) is not {} couple)return "NoPartner.html";
        if(Couples.Partner(player) is not {} partner||!partner.isOnline())return "NotFound.html";
        if(couple.Married)return "Already.html";
        var mine=player.Betrothal;var theirs=partner.Betrothal;
        // The one who asked waits; the one who was asked answers.
        if(mine.Agreed)return "WaitForPartner.html";
        bool dressed=Dressed(player)&&Dressed(partner);
        if(mine.Asked&&what is not("accept" or "decline"))return dressed?getHtm(player,"Ask.html")?.Replace("%player%",partner.getName()):Page(npc,partner,"NoFormal.html");
        switch(what)
        {
            case "ask":
                if(!dressed)return Page(npc,partner,"NoFormal.html");
                mine.Agreed=true;theirs.Asked=true;Page(npc,partner,"Ask.html","%player%",player.getName());
                return getHtm(player,"Requested.html")?.Replace("%player%",partner.getName());
            case "accept" when mine.Asked:
                if(!dressed)return Page(npc,partner,"NoFormal.html");
                int price=WeddingConfig.WEDDING_PRICE;
                if(player.getAdena()<price||partner.getAdena()<price)return Page(npc,partner,"Adena.html","%fee%",price.ToString());
                foreach(var one in new[]{player,partner})one.reduceAdena(ItemProcessType.FEE,price,npc,true);
                Couples.Marry(player);
                foreach(var one in new[]{player,partner})
                {
                    one.sendMessage("Congratulations you are married!");one.Betrothal.Clear();
                    one.broadcastPacket(new MagicSkillUse(one,one,MARCH,1,1,0));if(SkillData.getInstance().getSkill(FIREWORK,1) is {} sparks)one.broadcastPacket(new MagicSkillUse(one,one,sparks.getId(),1,sparks.getHitTime(),sparks.getReuseDelay()));
                }
                World.broadcastToAllOnlinePlayers($"Congratulations to {player.getName()} and {partner.getName()}! They have been married.");
                return Page(npc,partner,"Accepted.html");
            case "decline" when mine.Asked:
                mine.Clear();theirs.Clear();player.sendMessage("You declined your partner's marriage request.");partner.sendMessage("Your partner declined your marriage request.");
                return Page(npc,partner,"Declined.html");
        }
        return null;
    }
}
