using System.Globalization;
using System.Xml.Linq;
using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>Creatures that pass for players (Custom/FakePlayers.ini).</summary>
internal static class FakePlayersConfig
{
    static FakePlayersConfig()=>Settings.Fill(typeof(FakePlayersConfig));
    public static bool FAKE_PLAYERS_ENABLED=false;
    public static bool FAKE_PLAYER_CHAT=false;
    public static bool FAKE_PLAYER_USE_SHOTS=false;
    public static bool FAKE_PLAYER_KILL_PVP=false;
    public static bool FAKE_PLAYER_KILL_KARMA=false;
    public static bool FAKE_PLAYER_AUTO_ATTACKABLE=false;
    public static bool FAKE_PLAYER_AGGRO_MONSTERS=false;
    public static bool FAKE_PLAYER_AGGRO_PLAYERS=false;
    public static bool FAKE_PLAYER_AGGRO_FPC=false;
    public static bool FAKE_PLAYER_CAN_DROP_ITEMS=false;
    public static bool FAKE_PLAYER_CAN_PICKUP=false;
}
/// <summary>What a creature with the look of a player wears and how it presents itself (FakePlayerHolder).</summary>
internal sealed class Guise
{
    internal readonly int ClassId,Hair,HairColor,Face,NameColor,TitleColor,Head,RHand,LHand,Gloves,Chest,Legs,Feet,Cloak,Hat,Hat2,Agathion,WeaponEnchant,BaitX,BaitY,BaitZ,Recommends,Noble,Clan,PledgeStatus,Store,MountType,MountNpc;
    internal readonly bool Female,Fishing,Hero,Sitting,Talkable,Bold;
    internal readonly string StoreMessage;
    internal Guise(XElement npc,XElement e)
    {
        int I(string key,int usual=0)
        {
            string? v=(string?)e.Attribute(key);
            return v==null?usual:v.StartsWith("0x",StringComparison.OrdinalIgnoreCase)?int.Parse(v[2..],NumberStyles.HexNumber,CultureInfo.InvariantCulture):int.Parse(v,CultureInfo.InvariantCulture);
        }
        bool B(string key,bool usual=false)=>(bool?)e.Attribute(key)??usual;
        ClassId=I("classId",1);Hair=I("hair",1);HairColor=I("hairColor",1);Face=I("face",1);NameColor=I("nameColor",0xFFFFFF);TitleColor=I("titleColor",0xECF9A2);
        Head=I("equipHead");RHand=I("equipRHand");LHand=I("equipLHand");Gloves=I("equipGloves");Chest=I("equipChest");Legs=I("equipLegs");Feet=I("equipFeet");Cloak=I("equipCloak");Hat=I("equipHair");Hat2=I("equipHair2");
        Agathion=I("agathionId");WeaponEnchant=I("weaponEnchantLevel");Fishing=B("fishing");BaitX=I("baitLocationX");BaitY=I("baitLocationY");BaitZ=I("baitLocationZ");
        Recommends=I("recommends");Noble=I("nobleLevel");Hero=B("hero");Clan=I("clanId");PledgeStatus=I("pledgeStatus");Sitting=B("sitting");Store=I("privateStoreType");StoreMessage=(string?)e.Attribute("privateStoreMessage")??"";
        MountType=I("mountType");MountNpc=I("mountNpcId");Talkable=B("fakePlayerTalkable",true);
        Female=((string?)npc.Element("sex"))?.Trim()=="FEMALE";Bold=(bool?)npc.Element("ai")?.Attribute("isAggressive")!=false;
    }
}
/// <summary>The rules a creature with the look of a player follows where other creatures follow theirs.</summary>
internal static class Fakes
{
    /// <summary>From here on the ids of the ones made up while the server runs.</summary>
    internal const int FIRST_RANDOM=8000000;
    const int SOUL_GLOW=2154,SPIRIT_GLOW=2159,GUILT=150;
    static bool Works(Species s)=>s.Look!=null&&(FakePlayersConfig.FAKE_PLAYERS_ENABLED||s.Id>=FIRST_RANDOM);
    /// <summary>Whether the settings leave this kind out of the world.</summary>
    internal static bool Hidden(Species s)=>s.Look!=null&&!Works(s);
    /// <summary>The kind that goes by a name, however it is written.</summary>
    internal static Species? Named(string name)
    {
        foreach(var s in Zone.Types.Values)if(s.Look!=null&&s.Name.Equals(name,StringComparison.OrdinalIgnoreCase)&&Works(s))return s;
        return null;
    }
    static bool Is(WorldObject? o)=>o is Npc{T.Look:not null};
    static bool Person(WorldObject? o)=>o!=null&&(o.isPlayable()||Is(o));
    /// <summary>Whether laying a hand on it makes a player fair game.</summary>
    internal static bool Counts(Creature c)=>Is(c)&&!FakePlayersConfig.FAKE_PLAYER_AUTO_ATTACKABLE;
    /// <summary>Two of them leave each other alone unless the settings say otherwise.</summary>
    internal static bool Truce(Creature from,Creature to)=>Is(from)&&Is(to)&&!FakePlayersConfig.FAKE_PLAYER_AGGRO_FPC;

    // The look
    /// <summary>CharInfo of somebody who is no character (FakePlayerInfo).</summary>
    internal static IEnumerable<byte[]> Shown(Npc n)
    {
        var t=n.T;var g=t.Look!;var clan=g.Clan>0?GameWorld.Current.Clans.Get(g.Clan):null;bool rides=n.Rides;
        int right=rides?0:g.RHand,left=rides?0:g.LHand,fly=t.Flying?t.Run:0,glide=t.Flying?t.Walk:0;
        yield return Wired.Plain(ServerPackets.CHAR_INFO,n.X,n.Y,n.Z,0,n.ObjectId,n.getName(),(int)n.getRace(),Wired.Flag(g.Female),g.ClassId,
            new[]{0,g.Head,right,left,g.Gloves,g.Chest,g.Legs,g.Feet,g.Cloak,right,g.Hat,g.Hat2,0,0,0,0,0,0,0,0,0},new int[21],0,1,n.getScriptValue(),n.getKarma(),n.getMAtkSpd(),n.getPAtkSpd(),0,
            new[]{t.Run,t.Walk,t.Run,t.Walk,fly,glide,fly,glide},n.MoveHaste,n.AttackHaste,n.getCollisionRadius(),n.getCollisionHeight(),g.Hair,g.HairColor,g.Face,t.Title,clan?.Id??0,clan?.CrestId??0,clan?.AllyId??0,clan?.AllyCrestId??0,
            !g.Sitting,n.isRunning(),n.isInCombat(),n.isDead(),n.isInvisible(),(byte)(rides?g.MountType:0),(byte)g.Store,(short)0,false,n.Effects.VisualMask,
            n.isInsideZone(ZoneId.WATER),(short)g.Recommends,rides&&g.MountNpc>0?g.MountNpc+1000000:0,g.ClassId,0,(byte)(rides?0:g.WeaponEnchant),(byte)n.Side,clan?.CrestLargeId??0,
            (byte)g.Noble,g.Hero,g.Fishing,g.BaitX,g.BaitY,g.BaitZ,g.NameColor,n.Heading,g.PledgeStatus,0,g.TitleColor,0,0,0,g.Agathion,1,n.Effects.SpecialMask);
        if(g.StoreMessage.Length>0&&g.Store is Stall.SELL or Stall.BUY)yield return Wired.Plain(g.Store==Stall.SELL?ServerPackets.PRIVATE_STORE_SELL_MSG:ServerPackets.PRIVATE_STORE_BUY_MSG,n.ObjectId,g.StoreMessage);
    }
    internal static RawPacket Saddle(Npc n)=>new(Wired.Plain(ServerPackets.RIDE,n.ObjectId,Wired.Flag(n.Rides),n.Rides?n.T.Look!.MountType:0,(n.Rides?n.T.Look!.MountNpc:0)+1000000,n.X,n.Y,n.Z));

    // Fights
    internal static bool Fair(Npc n,Creature? by)=>!(by?.isPlayable()==true&&Outlaws.Peaceful(by,n))&&(FakePlayersConfig.FAKE_PLAYER_AUTO_ATTACKABLE||n.isInCombat()||by?.isMonster()==true||n.getScriptValue()>0);
    /// <summary>It has raised its hand against a player, or one that passes for one: its name turns purple for a while.</summary>
    internal static void Strikes(Creature from,Creature to)
    {
        if(from is not Npc{T.Look:not null} n||FakePlayersConfig.FAKE_PLAYER_AUTO_ATTACKABLE||!Person(to)||n.isScriptValue(1))return;
        n.setScriptValue(1);n.broadcastInfo();
        GameWorld.Current.Scripts.GetValueOrDefault(nameof(PvpFlaggingStopTask))?.notifyEvent("FLAG_CHECK",n,null);
    }
    /// <summary>What it looks for by itself: the nearest prey, or what its last prey left behind.</summary>
    internal static void Forage(Npc n)
    {
        if(n.Spoils.Count==0)
        {
            bool Prey(Creature c)=>c!=n&&!c.isDead()&&n.getHating(c)==0&&(Is(c)?FakePlayersConfig.FAKE_PLAYER_AGGRO_FPC:c.isMonster()?FakePlayersConfig.FAKE_PLAYER_AGGRO_MONSTERS:c is Player&&FakePlayersConfig.FAKE_PLAYER_AGGRO_PLAYERS);
            if(n.getAggroRange()>0&&World.getNearestVisibleObjectInRange<Creature>(n,n.getAggroRange(),Prey) is {} prey)n.addDamageHate(prey,0,1);
            return;
        }
        if(n.isInCombat())return;
        var loot=n.Spoils[^1];
        if(!loot.Present)n.Spoils.RemoveAt(n.Spoils.Count-1);
        else if(n.calculateDistance2D(loot)>50)n.MoveTo(loot.X,loot.Y,loot.Z);
        else
        {
            n.Spoils.RemoveAt(n.Spoils.Count-1);loot.EatenBy(n);
            if(ItemData.getInstance().getTemplate(loot.getId()) is {} t&&t.hasExImmediateEffect())Swallow(n,t);
        }
        n.setRunning();
    }
    static void Swallow(Npc n,ItemTemplate herb){foreach(var s in herb.Skills)SkillCaster.triggerCast(n,null,s.getSkill());n.broadcastInfo();}
    /// <summary>What a creature leaves when only one of them fought it.</summary>
    internal static void Reap(Npc dead,Npc by)
    {
        if(!FakePlayersConfig.FAKE_PLAYER_CAN_DROP_ITEMS)return;
        foreach(var (id,count) in Leavings.Drops(dead.T,Rewards.Of(dead,null) with{KillerLevel=by.getLevel()}))
        {
            if(ItemData.getInstance().getTemplate(id) is not {} t)continue;
            // What would go straight to a player's bag is of no use to it.
            if(PlayerConfig.AUTO_LOOT_ITEM_IDS.Contains(id)||dead.T.Flying||!t.hasExImmediateEffect()&&(dead.isRaid()?PlayerConfig.AUTO_LOOT_RAIDS:PlayerConfig.AUTO_LOOT))continue;
            if(t.hasExImmediateEffect()&&PlayerConfig.AUTO_LOOT_HERBS)Swallow(by,t);
            else if(Rewards.Drop(dead,null,id,count) is {} lies&&FakePlayersConfig.FAKE_PLAYER_CAN_PICKUP)by.Spoils.Add(lies);
        }
    }
    /// <summary>What killing it brings a player. As in Java the karma only grows for one whose own karma is below zero, which none has.</summary>
    internal static void Slain(Npc n,Creature? killer)
    {
        if(killer?.isPlayable()!=true||killer.asPlayer() is not {} p)return;
        bool murder=n.isScriptValue(0)&&n.getKarma()<0;
        if(murder?!FakePlayersConfig.FAKE_PLAYER_KILL_KARMA:!FakePlayersConfig.FAKE_PLAYER_KILL_PVP)return;
        if(murder){p.setKarma(p.getKarma()+Player.KarmaGain(p.getPkKills(),killer.isSummon()));p.P.PkKills++;}
        else {p.P.PvpKills++;PvpColours.Update(p);}
        p.Changed();PvpHonours.Paid(p,n,murder);if(!p.isGM())PvpHonours.Told(p.getName(),n.getName(),murder,M.S1_3);
    }
    /// <summary>One of them has killed a player who had done nothing.</summary>
    internal static void Murdered(Player dead,Npc by)
    {
        if(!FakePlayersConfig.FAKE_PLAYER_KILL_KARMA||dead.getPvpFlag()!=0||dead.getKarma()>0)return;
        by.Karma+=GUILT;by.broadcastInfo();
    }
    /// <summary>It never runs out of shots.</summary>
    internal static void Load(Npc n,bool magic)
    {
        if(!FakePlayersConfig.FAKE_PLAYER_USE_SHOTS||(magic?n.SpiritLit:n.SoulLit))return;
        n.broadcastPacket(new MagicSkillUse(n,n,magic?SPIRIT_GLOW:SOUL_GLOW,1,0,0));
        if(magic)n.SpiritLit=true;else n.SoulLit=true;
    }
}
/// <summary>Prizes and announcements for the kill of another player (Custom/PvpRewardItem.ini, Custom/PvpAnnounce.ini).</summary>
internal static class PvpRewardItemConfig
{
    static PvpRewardItemConfig()=>Settings.Fill(typeof(PvpRewardItemConfig));
    public static bool REWARD_PVP_ITEM=false,REWARD_PVP_ITEM_MESSAGE=true,REWARD_PK_ITEM=false,REWARD_PK_ITEM_MESSAGE=true,DISABLE_REWARDS_IN_INSTANCES=true,DISABLE_REWARDS_IN_PVP_ZONES=true;
    public static int REWARD_PVP_ITEM_ID=57,REWARD_PVP_ITEM_AMOUNT=1000,REWARD_PK_ITEM_ID=57,REWARD_PK_ITEM_AMOUNT=500;
}
internal static class PvpAnnounceConfig
{
    static PvpAnnounceConfig()=>Settings.Fill(typeof(PvpAnnounceConfig));
    public static bool ANNOUNCE_PK_PVP=false,ANNOUNCE_PK_PVP_NORMAL_MESSAGE=true;
    public static string ANNOUNCE_PK_MSG="$killer has slaughtered $target",ANNOUNCE_PVP_MSG="$killer has defeated $target";
}
internal static class PvpHonours
{
    internal static void Paid(Player p,Creature dead,bool murder)
    {
        if(!(murder?PvpRewardItemConfig.REWARD_PK_ITEM:PvpRewardItemConfig.REWARD_PVP_ITEM)||PvpRewardItemConfig.DISABLE_REWARDS_IN_INSTANCES&&dead.InstanceId!=0||PvpRewardItemConfig.DISABLE_REWARDS_IN_PVP_ZONES&&dead.isInsideZone(ZoneId.PVP))return;
        if(murder)p.addItem(ItemProcessType.REWARD,PvpRewardItemConfig.REWARD_PK_ITEM_ID,PvpRewardItemConfig.REWARD_PK_ITEM_AMOUNT,dead,PvpRewardItemConfig.REWARD_PK_ITEM_MESSAGE);
        else p.addItem(ItemProcessType.REWARD,PvpRewardItemConfig.REWARD_PVP_ITEM_ID,PvpRewardItemConfig.REWARD_PVP_ITEM_AMOUNT,dead,PvpRewardItemConfig.REWARD_PVP_ITEM_MESSAGE);
    }
    internal static void Told(string killer,string dead,bool murder,M line)
    {
        if(!PvpAnnounceConfig.ANNOUNCE_PK_PVP)return;
        string text=(murder?PvpAnnounceConfig.ANNOUNCE_PK_MSG:PvpAnnounceConfig.ANNOUNCE_PVP_MSG).Replace("$killer",killer).Replace("$target",dead);
        if(PvpAnnounceConfig.ANNOUNCE_PK_PVP_NORMAL_MESSAGE)World.broadcastToAllOnlinePlayers(new SystemMessage(line).addString(text));else World.broadcastToAllOnlinePlayers(text);
    }
    /// <summary>A player has fallen to another, or to somebody who passes for one.</summary>
    internal static void Fallen(Player dead,Creature? killer)
    {
        var p=killer?.asPlayer();var fake=killer as Npc;if(fake?.T.Look==null)fake=null;
        if(p==dead||p==null&&fake==null)return;
        bool murder=dead.getPvpFlag()==0;
        if(p!=null)Paid(p,dead,murder);
        if(p?.isGM()!=true)Told(p?.getName()??fake!.getName(),dead.getName(),murder,M.S1);
        if(fake!=null)Fakes.Murdered(dead,fake);
    }
}
/// <summary>What the ones who pass for players say, and what they answer to a whisper.</summary>
internal sealed class FakePlayerChatManager
{
    sealed record Answer(string Name,string Method,string[] Words,string[] Lines);
    sealed record Book(List<Answer> Answers,List<string> General,List<string> Shouts);
    const int MIN_DELAY=5000,MAX_DELAY=15000,MIN_RANDOM_CHAT_DELAY=120000,MAX_RANDOM_CHAT_DELAY=240000,GENERAL=0,SHOUT=1,WHISPER=2;
    /// <summary>Nobody says the same line again for a quarter of an hour.</summary>
    const long MESSAGE_COOLDOWN=900000;
    public static FakePlayerChatManager getInstance()=>GameWorld.Current.Service<FakePlayerChatManager>();
    static readonly Table<Book> book=new(()=>
    {
        var all=new Book([],[],[]);
        foreach(var e in XElement.Load(DataFile.At("world","FakePlayerChatData.xml")).Elements("fakePlayerChat"))
        {
            string method=(string)e.Attribute("method")!,text=(string)e.Attribute("text")!;
            if(method is "RANDOM_GENERAL" or "RANDOM_SHOUT")(method=="RANDOM_SHOUT"?all.Shouts:all.General).AddRange(text.Split(';',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries));
            else all.Answers.Add(new((string)e.Attribute("fpcName")!,method,text.Split(';'),((string?)e.Attribute("answers")??"").Split(';')));
        }
        return all;
    });
    readonly Dictionary<string,long> said=[];
    /// <summary>Who goes by a name now, or did last.</summary>
    readonly Dictionary<string,Npc> known=new(StringComparer.OrdinalIgnoreCase);
    static byte[] Line(Npc n,int type,string name,string text)=>Wired.Plain(ServerPackets.SAY2,n.ObjectId,type,name,-1,text);

    internal void Appeared(Npc n){known[n.getName()]=n;scheduleRandomChat(n);}
    public void scheduleRandomChat(Npc n)
    {
        // Whoever minds a store stays silent.
        if(!FakePlayersConfig.FAKE_PLAYER_CHAT||n.T.Look is not {Store:0}||book.Value is {General.Count:0,Shouts.Count:0})return;
        long since=n.SpawnTime;
        ThreadPool.schedule(()=>{if(n.SpawnTime==since)sayRandom(n);},Rnd.get(MIN_RANDOM_CHAT_DELAY,MAX_RANDOM_CHAT_DELAY));
    }
    internal void sayRandom(Npc n)
    {
        if(!n.Present||n.isDead())return;
        bool shout=book.Value.Shouts.Count>0&&(book.Value.General.Count==0||Rnd.get(4)==0);
        n.broadcastPacket(new RawPacket(Line(n,shout?SHOUT:GENERAL,n.getName(),Fresh(shout?book.Value.Shouts:book.Value.General))));
        scheduleRandomChat(n);
    }
    string Fresh(List<string> lines)
    {
        string line="";
        for(int i=0;i<10;i++){line=lines[Rnd.get(lines.Count)];if(!said.TryGetValue(line,out long until)||until<GameWorld.Now)break;}
        said[line]=GameWorld.Now+MESSAGE_COOLDOWN;return line;
    }
    /// <summary>A whisper to one of them. False when nobody of that name passes for a player.</summary>
    internal bool Whispered(Player p,string name,string text,Func<string,byte[]> echo)
    {
        if(!FakePlayersConfig.FAKE_PLAYERS_ENABLED||Fakes.Named(name) is not {} kind)return false;
        if(!kind.Look!.Talkable)p.sendPacket(M.THAT_PLAYER_IS_NOT_ONLINE);
        else if(!FakePlayersConfig.FAKE_PLAYER_CHAT)p.sendPacket(M.THAT_PERSON_IS_IN_MESSAGE_REFUSAL_MODE);
        else {p.Post(echo(kind.Name));manageChat(p,kind.Name,text);}
        return true;
    }
    public void manageChat(Player p,string name,string text)=>ThreadPool.schedule(()=>{if(!p.Leaving)Respond(p,name,text.ToLowerInvariant());},Rnd.get(MIN_DELAY,MAX_DELAY));
    void Respond(Player p,string name,string text)
    {
        static string One(params string[] of)=>Rnd.nextBoolean()?of[0]:Rnd.nextBoolean()?of[1]:of[2];
        if(text.Contains("can you see me")&&known.TryGetValue(name,out var n))
        {
            sendChat(p,name,n.calculateDistance2D(p)>=3000?One("nope, can't see you","nope","no")
                :GeoEngine.getInstance().canSeeTarget(n,p)&&!p.isInvisible()?One("i am not blind","of course i can","yes"):One("i know you are around","not at the moment :P","no, where are you?"));
            return;
        }
        foreach(var a in book.Value.Answers)
            if((a.Name==name||a.Name=="ALL")&&(a.Method switch{"EQUALS"=>text==a.Words[0],"STARTS_WITH"=>text.StartsWith(a.Words[0],StringComparison.Ordinal),"CONTAINS"=>a.Words.All(text.Contains),_=>false}))
                sendChat(p,name,a.Lines[Rnd.get(a.Lines.Length)]);
    }
    public void sendChat(Player p,string name,string text){if(known.TryGetValue(name,out var n))p.Post(Line(n,WHISPER,name,text));}
}
internal static partial class Admin
{
    /// <summary>Those who pass for players (AdminFakePlayers).</summary>
    static void Actors(Register On)
    {
        On("fakechat",null,c=>
        {
            if(c.Count<3)return c.Say("Usage: //fakechat playername fpcname message");
            if(World.getPlayer(c.Arg(1)!) is not {} p)return c.Say("Player not found.");
            if(Fakes.Named(c.Arg(2)!) is not {} kind)return c.Say("Fake player not found.");
            FakePlayerChatManager.getInstance().sendChat(p,kind.Name,string.Join(' ',c.Words.Skip(3)));return c.Say("Your message has been sent.");
        });
        On("spawnfake",null,c=>
        {
            var spawn=new SpawnPoint(RandomFakePlayerGenerator.Make());
            spawn.setXYZ(c.GM);spawn.setHeading(c.GM.Heading);spawn.setAmount(1);spawn.setInstanceId(c.GM.InstanceId);
            SpawnTable.getInstance().addSpawn(spawn);spawn.init();spawn.stopRespawn();
            return spawn.getLastSpawn() is not {} n||c.Say($"Spawned fake player {n.getName()} (npcId {n.getId()}).");
        });
        On("fakeinfo",null,c=>
        {
            if(c.Aim is not Npc{T.Look:{} g} n)return c.Say("Target a fake player first.");
            bool whole=ItemData.getInstance().getTemplate(g.Chest)?.getBodyPart()==Part.FULL_ARMOR;
            c.Say($"=== Fake Player: {n.getName()} ===");
            c.Say($"Class: {(PlayerClass)g.ClassId} | Level: {n.T.Level} | Race: {n.T.Race} | Sex: {(g.Female?"FEMALE":"MALE")}");
            (string Slot,int Id,bool Needed)[] worn=[("Weapon",g.RHand,true),("Shield",g.LHand,false),("Head",g.Head,true),("Chest",g.Chest,true),("Legs",g.Legs,!whole),("Gloves",g.Gloves,true),("Feet",g.Feet,true)];
            foreach(var (slot,id,_) in worn)c.Say(slot=="Legs"&&whole?"Legs: covered by full armor":id<=0?slot+": -- MISSING --":$"{slot}: {ItemData.getInstance().getTemplate(id)?.getName()??"?"} ({id})");
            string missing=string.Join(", ",worn.Where(w=>w.Needed&&w.Id<=0).Select(w=>w.Slot));
            return c.Say("Missing parts: "+(missing.Length==0?"none":missing));
        });
    }
}
