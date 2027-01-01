using System.Text.RegularExpressions;
using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>Everything characters say to each other (handlers/chat).</summary>
internal static class Chat
{
    const int GENERAL=0,SHOUT=1,WHISPER=2,PARTY=3,CLAN=4,TO_STAFF=6,TO_PLAYER=7,TRADE=8,ALLIANCE=9,ROOM=14,CHANNEL=15,CHANNEL_ALL=16,HERO=17;
    const int NEAR=1250,LONGEST=105,LONGEST_LINKED=500,TRADE_LEVEL=20,CHANNEL_PARTIES=5,HERO_PAUSE=10000;
    const char MARK=(char)8;
    static byte[] Line(Player from,int type,string text,string? name=null)=>Packet((int)ServerPackets.SAY2,from.ObjectId,type,name??from.getName(),-1,text);
    /// <summary>Whether someone refuses to hear a character.</summary>
    internal static bool Refuses(Player who,Player from)=>who.P.BlockAll&&!(PlayerConfig.SILENCE_MODE_EXCLUDE&&who.Listens.Contains(from.ObjectId))||who.P.Blocked.Contains(from.ObjectId);
    internal static bool Say(Player p,string text,int type,string to)
    {
        if(text.Length==0)return false;
        if(type==GENERAL&&Voiced.Run(p,text))return true;
        if(text.Length>(text.Contains(MARK)?LONGEST_LINKED:LONGEST))
        {
            p.sendPacket(M.WHEN_A_USER_S_KEYBOARD_INPUT_EXCEEDS_A_CERTAIN_CUMULATIVE_SCORE_A_CHAT_BAN_WILL_BE_APPLIED_THIS_IS_DONE_TO_DISCOURAGE_SPAMMING_PLEASE_AVOID_POSTING_THE_SAME_MESSAGE_MULTIPLE_TIMES_DURING_A_SHORT_PERIOD);return false;
        }
        if(p.isCursedWeaponEquipped()&&type is SHOUT or TRADE){p.sendPacket(M.SHOUT_AND_TRADE_CHATTING_CANNOT_BE_USED_WHILE_POSSESSING_A_CURSED_WEAPON);return false;}
        if(text.Contains(MARK)&&!Links.Publish(p,text))return false;
        if(type is TO_STAFF or TO_PLAYER)return Petitions.Say(p,text);
        if(Penalties.Silences(p,type))return false;
        if(type is GENERAL or SHOUT&&p.getLevel()<GeneralConfig.MINIMUM_CHAT_LEVEL&&!p.isGM()){p.sendMessage($"Players can {(type==SHOUT?"Shout":"use general chat")} after Lv. {GeneralConfig.MINIMUM_CHAT_LEVEL}.");return false;}
        if(type==WHISPER&&Doorway.Bot(p,text))return false;
        text=Decent(text);
        // Whoever listens in on a character reads what it says and, for whispers, what it is told.
        if(p.Snoopers.Count>0)Access.Overheard(p,type,p.getName(),text);
        if(type==WHISPER&&People.Playing(to) is {Snoopers.Count:>0} heard)Access.Overheard(heard,type,p.getName(),text);
        switch(type)
        {
            case GENERAL:
                p.Post(Line(p,type,text));
                foreach(var o in Others(p))if(o.InstanceId==p.InstanceId&&o.isInsideRadius3D(p,NEAR)&&!Refuses(o,p))o.Post(Line(p,type,Factions.Cut(p,o)?Factions.Gibberish(text):text));
                return true;
            case SHOUT or TRADE:
                if(type==TRADE&&p.getLevel()<TRADE_LEVEL){p.sendMessage("Players can use Trade chat after Lv. 20.");return false;}
                int region=Region(p);
                p.Post(Line(p,type,text));
                foreach(var o in Others(p))if(o.InstanceId==p.InstanceId&&Region(o)==region&&!Refuses(o,p)&&Factions.Hears(p,o))o.Post(Line(p,type,text));
                return true;
            case WHISPER:
                if(FakePlayerChatManager.getInstance().Whispered(p,to,text,n=>Line(p,type,text,"->"+n)))return true;
                if(p.P.BlockAll&&!PlayerConfig.SILENCE_MODE_EXCLUDE){p.sendPacket(M.WHILE_BLOCKING_EVERYTHING_WHISPERING_IS_NOT_POSSIBLE);return false;}
                if(People.Playing(to) is not {} one){p.sendPacket(M.THAT_PLAYER_IS_NOT_ONLINE);return false;}
                if(Refuses(one,p)){p.sendPacket(M.THAT_PERSON_IS_IN_MESSAGE_REFUSAL_MODE);return false;}
                if(Factions.Cut(p,one)){p.sendMessage("Player belongs to the opposing faction.");return false;}
                // Whoever is written to in silence may answer.
                if(p.P.BlockAll)p.Listens.Add(one.ObjectId);
                one.Post(Line(p,type,text));p.Post(Line(p,type,text,"->"+one.getName()));return true;
            case PARTY:
                if(p.Q.Group is not {} party)return false;
                foreach(var m in party.Members)m.Post(Line(p,type,text));return true;
            case CLAN:
                if(p.getClan() is not {} clan){p.sendMessage("You are not in a clan.");return false;}
                foreach(var o in GameWorld.Current.Everyone)if(o.getClan()==clan&&!o.P.Blocked.Contains(p.ObjectId))o.Post(Line(p,type,text));return true;
            case ALLIANCE:
                if(p.getClan() is not {AllyId:>0} side){p.sendMessage("You are not in an alliance.");return false;}
                foreach(var o in GameWorld.Current.Everyone)if(o.getClan()?.AllyId==side.AllyId&&!o.P.Blocked.Contains(p.ObjectId))o.Post(Line(p,type,text));return true;
            case CHANNEL or CHANNEL_ALL:
                if(p.Q.Group?.Channel is not {} channel)return false;
                // The leader commands everyone, party leaders talk among themselves.
                if(type==CHANNEL?channel.Teams[0].getLeader()!=p.Q:!p.Q.Group.isLeader(p.Q))return false;
                if(channel.Teams.Count<CHANNEL_PARTIES){p.sendPacket(M.THE_COMMAND_CHANNEL_IS_ACTIVATED_ONLY_WHEN_THERE_ARE_AT_LEAST_5_PARTIES_PARTICIPATING);return false;}
                foreach(var m in channel.Teams.SelectMany(t=>t.Members))m.Post(Line(p,type,text));return true;
            case HERO:
                if(!p.isHero()){p.sendMessage("Only Heroes can enter the Hero channel.");return false;}
                if(GameWorld.Now<p.Desk.NextHeroVoice){p.sendMessage("Action failed. Heroes are only able to speak in the global channel once every 10 seconds.");return false;}
                p.Desk.NextHeroVoice=GameWorld.Now+HERO_PAUSE;
                foreach(var o in GameWorld.Current.Everyone)if(o==p||!Refuses(o,p)&&Factions.Hears(p,o))o.Post(Line(p,type,text));return true;
            case ROOM:
                if(PartyRooms.Of(p) is not {} room)return false;
                foreach(var o in room.Members.ToArray())if(!Refuses(o,p)&&Factions.Hears(p,o))o.Post(Line(p,type,text));return true;
            default:return false;
        }
    }
    /// <summary>Words nobody wants to read, as patterns, one to a line of chatfilter.txt.</summary>
    static readonly Lazy<Regex[]> foul=new(()=>[..File.ReadLines(DataFile.At("world","config","chatfilter.txt")).Select(l=>l.Trim('\uFEFF',' ','\t')).Where(l=>l.Length>0&&l[0]!='#').Select(l=>new Regex(l,RegexOptions.IgnoreCase|RegexOptions.CultureInvariant))]);
    internal static string Decent(string text)=>GeneralConfig.USE_SAY_FILTER?foul.Value.Aggregate(text,(t,word)=>word.Replace(t,_=>GeneralConfig.CHAT_FILTER_CHARS)):text;
    static IEnumerable<Player> Others(Player p)=>GameWorld.Current.Everyone.Where(o=>o!=p);
    static int Region(Player p)=>MapRegionData.getInstance().getMapRegion(p.X,p.Y)?.LocId??0;
    /// <summary>Items people linked in a message may be looked at by anyone who read it.</summary>
    internal sealed class Links
    {
        readonly Dictionary<int,Player> shown=[];
        internal static bool Publish(Player p,string text)
        {
            var ids=new List<int>();
            foreach(string part in text.Split(MARK).Where((_,i)=>i%2==1))
            {
                if(Regex.Match(part,@"ID=(\d{1,10})") is not {Success:true} m||!int.TryParse(m.Groups[1].Value,out int oid)||p.P.Bag.Find(oid)==null)return false;
                ids.Add(oid);
            }
            foreach(int id in ids)GameWorld.Current.Service<Links>().shown[id]=p;
            return true;
        }
        internal static bool Show(Player p,int oid)
        {
            if(GameWorld.Current.Service<Links>().shown.GetValueOrDefault(oid) is not {} owner||owner.P.Bag.Find(oid) is not {} item)return false;
            p.Post(WorldPackets.Extended(ServerPackets.EX_RP_ITEM_LINK,[..WorldPackets.Entry(item)]));return true;
        }
    }
}
/// <summary>The friend list and the list of people whose messages are refused.</summary>
internal static class Friends
{
    const int MOST=128,LONGEST=300;
    const string ASK="friend";
    static bool Tell(Player p,M id,string? name=null){p.sendPacket(name==null?new SystemMessage(id):new SystemMessage(id).addString(name));return true;}
    static object[] Row(int id){bool on=People.Playing(id)!=null;return [id,People.NameOf(id)??"",on?1:0,on?id:0];}
    static byte[] Whole(Player p){Tidy(p);return Packet((int)ServerPackets.L2_FRIEND_LIST,[p.P.Friends.Count,..p.P.Friends.SelectMany(Row)]);}
    static byte[] Change(int id,int kind)=>Packet((int)ServerPackets.L2_FRIEND,[kind,..Row(id)]);
    /// <summary>Forgets characters that no longer exist.</summary>
    static void Tidy(Player p){if(GameWorld.Current.Realm!=null)p.P.Friends.RemoveWhere(id=>People.NameOf(id)==null);}
    /// <summary>Tells the friends of someone who comes or goes.</summary>
    internal static void Presence(Player p,bool on)
    {
        if(on&&p.P.Friends.Count>0)p.Post(Whole(p));
        foreach(int id in p.P.Friends)
            if(People.Playing(id) is {} friend&&friend!=p)
            {
                if(on)friend.sendPacket(new SystemMessage(M.YOUR_FRIEND_S1_JUST_LOGGED_IN).addString(p.getName()));
                friend.Post(Packet((int)ServerPackets.L2_FRIEND_STATUS,on?1:0,p.getName(),p.ObjectId));
            }
    }
    internal static bool Invite(Player p,string name)
    {
        if(People.Playing(name) is not {} to)return Tell(p,M.THE_USER_WHO_REQUESTED_TO_BECOME_FRIENDS_IS_NOT_FOUND_IN_THE_GAME);
        if(OlympiadRules.Apart(p,to))return Tell(p,M.A_USER_CURRENTLY_PARTICIPATING_IN_THE_OLYMPIAD_CANNOT_SEND_PARTY_AND_FRIEND_INVITATIONS);
        if(to==p)return Tell(p,M.YOU_CANNOT_ADD_YOURSELF_TO_YOUR_OWN_FRIEND_LIST);
        if(Chat.Refuses(to,p)){p.sendMessage("You are in target's block list.");return true;}
        if(Chat.Refuses(p,to))return Tell(p,M.YOU_HAVE_BLOCKED_C1,to.getName());
        if(p.P.Friends.Contains(to.ObjectId))return Tell(p,M.THIS_PLAYER_IS_ALREADY_REGISTERED_ON_YOUR_FRIENDS_LIST);
        if(p.P.Friends.Count>=MOST)return Tell(p,M.YOU_CAN_ONLY_ENTER_UP_128_NAMES_IN_YOUR_FRIENDS_LIST);
        if(Barter.Busy(to))return Tell(p,M.C1_IS_ON_ANOTHER_TASK_PLEASE_TRY_AGAIN_LATER,to.getName());
        Barter.Put(p,to,ASK);to.Post(Packet((int)ServerPackets.FRIEND_ADD_REQUEST,p.getName(),0));
        return Tell(p,M.YOU_VE_REQUESTED_C1_TO_BE_ON_YOUR_FRIENDS_LIST,to.getName());
    }
    internal static bool Answer(Player p,int yes)
    {
        if(Barter.Take(p,ASK,out bool late) is not {} from||late)return false;
        if(yes!=1)return Tell(from,M.YOU_HAVE_FAILED_TO_ADD_A_FRIEND_TO_YOUR_FRIENDS_LIST);
        if(p.P.Friends.Count>=MOST||from.P.Friends.Count>=MOST){Tell(p,M.YOU_CAN_ONLY_ENTER_UP_128_NAMES_IN_YOUR_FRIENDS_LIST);return Tell(from,M.YOU_HAVE_FAILED_TO_ADD_A_FRIEND_TO_YOUR_FRIENDS_LIST);}
        if(!from.P.Friends.Add(p.ObjectId)|!p.P.Friends.Add(from.ObjectId))return true;
        Tell(from,M.THAT_PERSON_HAS_BEEN_SUCCESSFULLY_ADDED_TO_YOUR_FRIEND_LIST);Tell(from,M.S1_HAS_BEEN_ADDED_TO_YOUR_FRIENDS_LIST,p.getName());Tell(p,M.S1_HAS_JOINED_AS_A_FRIEND,from.getName());
        from.Post(Change(p.ObjectId,1));p.Post(Change(from.ObjectId,1));from.store();return true;
    }
    internal static bool Delete(Player p,string name)
    {
        if(People.Find(name) is not {} who||!p.P.Friends.Remove(who.Id))return Tell(p,M.C1_IS_NOT_ON_YOUR_FRIEND_LIST,name);
        People.ProgressOf(who.Id)?.Friends.Remove(p.ObjectId);
        Tell(p,M.S1_HAS_BEEN_DELETED_FROM_YOUR_FRIENDS_LIST,who.Name);p.Post(Change(who.Id,3));
        People.Playing(who.Id)?.Post(Change(p.ObjectId,3));p.store();return true;
    }
    internal static bool List(Player p)
    {
        Tidy(p);p.sendPacket(M.FRIENDS_LIST);
        foreach(int id in p.P.Friends)Tell(p,People.Playing(id)!=null?M.S1_CURRENTLY_ONLINE:M.S1_CURRENTLY_OFFLINE,People.NameOf(id)??"");
        p.sendPacket(M.EMPTY_3);return true;
    }
    internal static bool Whisper(Player p,string text,string name)
    {
        if(text.Length is 0 or >LONGEST)return false;
        if(People.Playing(name) is not {} to||!to.P.Friends.Contains(p.ObjectId))return Tell(p,M.THAT_PLAYER_IS_NOT_ONLINE);
        to.Post(Packet((int)ServerPackets.L2_FRIEND_SAY,0,to.getName(),p.getName(),text));return true;
    }
    /// <summary>Friends as the mail window lists them.</summary>
    internal static bool ForMail(Player p)
    {
        Tidy(p);
        p.Post(Packet((int)ServerPackets.FRIEND_LIST,[p.P.Friends.Count,..p.P.Friends.SelectMany(id=>
        {
            var on=People.Playing(id);var hero=GameWorld.Current.Realm?.Everyone.FirstOrDefault(h=>h.Id==id);
            return (object[])[..Row(id),on?.getClassId()??hero?.Profession??0,on?.getLevel()??hero?.Level??1];
        })]));return true;
    }

    // Ignoring people
    internal static bool Ignore(Player p,int what,string name)
    {
        switch(what)
        {
            case 0 or 1:
                if(People.Find(name) is not {} who||who.Id==p.ObjectId)return Tell(p,M.YOU_HAVE_FAILED_TO_REGISTER_THE_USER_TO_YOUR_IGNORE_LIST);
                if(what==1){if(p.P.Blocked.Remove(who.Id))Tell(p,M.S1_HAS_BEEN_REMOVED_FROM_YOUR_IGNORE_LIST,who.Name);p.store();return true;}
                if(p.P.Friends.Contains(who.Id))return Tell(p,M.THIS_PLAYER_IS_ALREADY_REGISTERED_ON_YOUR_FRIENDS_LIST);
                if(p.P.Blocked.Count>=MOST)return Tell(p,M.YOU_CAN_ONLY_ENTER_UP_TO_128_NAMES_IN_YOUR_BLOCK_LIST);
                if(!p.P.Blocked.Add(who.Id))return Tell(p,M.YOU_HAVE_FAILED_TO_REGISTER_THE_USER_TO_YOUR_IGNORE_LIST);
                Tell(p,M.S1_HAS_BEEN_ADDED_TO_YOUR_IGNORE_LIST,who.Name);
                if(People.Playing(who.Id) is {} other)Tell(other,M.S1_HAS_PLACED_YOU_ON_HIS_HER_IGNORE_LIST,p.getName());
                p.store();return true;
            case 2:
                var names=p.P.Blocked.Select(People.NameOf).OfType<string>().ToArray();
                p.Post(Packet((int)ServerPackets.BLOCK_LIST,[names.Length,..names.SelectMany(n=>new object[]{n,""})]));return true;
            case 3:p.P.BlockAll=true;return Tell(p,M.YOU_ARE_NOW_BLOCKING_EVERYTHING);
            case 4:p.P.BlockAll=false;return Tell(p,M.YOU_ARE_NO_LONGER_BLOCKING_EVERYTHING);
            default:return false;
        }
    }
}
/// <summary>The key bar.</summary>
internal static class Shortcuts
{
    const int BAR=12,LAST_PAGE=10;
    static List<Shortcut> Keys(Player p)=>p.P.Keys(p.Q.InitialJob);
    internal static bool Register(Player p,int type,int place,int id,int level,int character)
    {
        if(place<0||place/BAR>LAST_PAGE)return false;
        var kind=type is <1 or >6?ShortcutKind.NONE:(ShortcutKind)type;var keys=Keys(p);int group=-1;
        if(kind==ShortcutKind.ITEM)
        {
            if(p.P.Bag.Find(id) is not {} item)return false;
            group=item.T?.Field("shared_reuse_group")??0;
        }
        var key=new Shortcut(place,kind,id,level,character,group);
        keys.RemoveAll(k=>k.Slot==place);keys.Add(key);p.Post(WorldPackets.ShortcutAdded(key));return true;
    }
    internal static bool Delete(Player p,int place)
    {
        var keys=Keys(p);
        if(keys.Find(k=>k.Slot==place) is not {} old)return false;
        keys.Remove(old);
        if(old.Kind==ShortcutKind.ITEM&&p.P.Bag.Find(old.Id) is {} item&&p.Desk.AutoShots.Contains(item.Id))Shots.Auto(p,item.Id,0);
        p.Post(WorldPackets.Shortcuts(keys));Shots.Resend(p);return true;
    }
}
internal static class Macros
{
    const int MOST=48,STEPS=12,FIRST=1000;
    static bool No(Player p,M id){p.sendPacket(id);return false;}
    /// <summary>One packet for every macro. The client replaces its list when the revision grows.</summary>
    internal static void Send(Player p)
    {
        int rev=++p.P.MacroRevision;var all=p.P.Macros;
        if(all.Count==0){p.Post(Packet((int)ServerPackets.MACRO_LIST,rev,(byte)0,(byte)0,(byte)0));return;}
        foreach(var m in all)
            p.Post(Packet((int)ServerPackets.MACRO_LIST,[rev,(byte)0,(byte)all.Count,(byte)1,m.Id,m.Name,m.Description,m.Acronym,(byte)m.Icon,(byte)m.Steps.Count,
                ..m.Steps.SelectMany((s,i)=>new object[]{(byte)(i+1),(byte)s.Type,s.First,(byte)s.Second,s.Text})]));
    }
    internal static bool Make(Player p,BinaryReader r)
    {
        int id=r.ReadInt32();string name=r.Text(256),about=r.Text(256),mark=r.Text(256);
        int icon=r.ReadByte(),count=Math.Min((int)r.ReadByte(),STEPS),length=0;var steps=new List<MacroStep>();
        for(int i=0;i<count;i++)
        {
            int entry=r.ReadByte(),type=r.ReadByte(),first=r.ReadInt32(),second=r.ReadByte();string text=r.Text(512);
            length+=text.Length;steps.Add(new(entry,type is <1 or >6?0:type,first,second,text));
        }
        var all=p.P.Macros;
        if(name.Length==0)return No(p,M.ENTER_THE_NAME_OF_THE_MACRO);
        if(length>255||name.Length>40||mark.Length>4)return No(p,M.INVALID_MACRO_REFER_TO_THE_HELP_FILE_FOR_INSTRUCTIONS);
        if(id==0&&all.Count>=MOST)return No(p,M.YOU_MAY_CREATE_UP_TO_48_MACROS);
        if(all.Exists(m=>m.Id!=id&&m.Name.Equals(name,StringComparison.OrdinalIgnoreCase)))return No(p,M.THAT_NAME_IS_ALREADY_ASSIGNED_TO_ANOTHER_MACRO);
        if(about.Length>32)return No(p,M.MACRO_DESCRIPTIONS_MAY_CONTAIN_UP_TO_32_CHARACTERS);
        int at=all.FindIndex(m=>m.Id==id);
        if(id!=0&&at<0)return false;
        if(id==0)id=Enumerable.Range(FIRST,MOST+1).First(n=>!all.Exists(m=>m.Id==n));
        var made=new Macro(id,name,about,mark,icon,steps);
        if(at<0)all.Add(made);else all[at]=made;
        Send(p);return true;
    }
    internal static bool Delete(Player p,int id)
    {
        if(p.P.Macros.RemoveAll(m=>m.Id==id)==0)return false;
        foreach(var k in p.P.Keys(p.Q.InitialJob).Where(k=>k.Kind==ShortcutKind.MACRO&&k.Id==id).ToArray())Shortcuts.Delete(p,k.Slot);
        Send(p);return true;
    }
}
/// <summary>The windows of symbol makers. The dialog pages of the symbol maker script share the same data.</summary>
internal static class Henna
{
    static readonly int[] makers=[31046,31047,31048,31049,31050,31051,31052,31053,31264,31308,31953];
    /// <summary>The symbol maker spoken to last, if still in reach.</summary>
    static Npc? Maker(Player p)=>p.Folk is {} n&&makers.Contains(n.getId())&&n.Present&&n.canInteract(p)?n:null;
    static List<int> Mine(Progress p,int job)=>p.Symbols.GetValueOrDefault(job)??[];
    static object[] Totals(Player p,int change=0,int sign=1)
    {
        var now=Trade.SymbolStats(p.P,p.getClassId());var extra=change==0?new int[6]:Trade.Dye(change)!.Stats;
        string[] order=["INT","STR","CON","MEN","DEX","WIT"];int[] at=[3,0,2,5,1,4];
        return order.Select((s,i)=>(Now:(int)p.Stat(s),i)).SelectMany(x=>new object[]{x.Now,(byte)(x.Now+Math.Min(5,now[at[x.i]]+sign*extra[at[x.i]])-Math.Min(5,now[at[x.i]]))}).ToArray();
    }
    /// <summary>What the symbols add, shown in the status window.</summary>
    internal static byte[] Info(Progress p,int job,int tier)
    {
        var s=Trade.SymbolStats(p,job);var mine=Mine(p,job);
        return Packet((int)ServerPackets.HENNA_INFO,[..new[]{3,0,2,5,1,4}.Select(i=>(object)unchecked((byte)Math.Min(5,s[i]))),Slots(tier),mine.Count,..mine.SelectMany(id=>new object[]{id,1})]);
    }
    /// <summary>The symbol makers.</summary>
    internal static readonly int[] Artists=[31046,31047,31048,31049,31050,31051,31052,31053,31264,31308,31953];
    internal static int Slots(int tier)=>tier switch{0=>0,1=>2,_=>3};
    static bool Suits(Player p,Trade.DyeInfo d)=>d.Jobs.Contains(p.getClassId());
    internal static bool List(Player p,bool draw)
    {
        if(Maker(p)==null)return false;
        if(draw)
        {
            var rows=Trade.AllDyes.Where(d=>Suits(p,d)&&p.P.Bag.ContainsKey(d.Item)).ToArray();
            p.Post(Packet((int)ServerPackets.HENNA_EQUIP_LIST,[p.getAdena(),3,rows.Length,..rows.SelectMany(d=>new object[]{d.Id,d.Item,(long)d.WearCount,d.WearFee,1})]));
        }
        else
        {
            var mine=Mine(p.P,p.getClassId()).Select(Trade.Dye).OfType<Trade.DyeInfo>().ToArray();
            p.Post(Packet((int)ServerPackets.HENNA_UNEQUIP_LIST,[p.getAdena(),0,mine.Length,..mine.SelectMany(d=>new object[]{d.Id,d.Item,d.CancelCount,0,d.CancelFee,0,1})]));
        }
        return true;
    }
    internal static bool Describe(Player p,int id,bool draw)
    {
        if(Maker(p)==null||Trade.Dye(id) is not {} d||!draw&&!Mine(p.P,p.getClassId()).Contains(id))return false;
        p.Post(Packet((int)(draw?ServerPackets.HENNA_ITEM_INFO:ServerPackets.HENNA_UNEQUIP_INFO),[d.Id,d.Item,(long)(draw?d.WearCount:d.CancelCount),draw?d.WearFee:(long)d.CancelFee,!draw||Suits(p,d)?1:0,p.getAdena(),..Totals(p,id,draw?1:-1)]));return true;
    }
    static bool Done(Player p){p.Post(Info(p.P,p.getClassId(),p.Q.classTier()));p.Changed();return true;}
    internal static bool Draw(Player p,int id)
    {
        if(Maker(p)==null||Trade.Dye(id) is not {} d)return false;
        int job=p.getClassId();var mine=Mine(p.P,job);
        if(mine.Count>=Slots(p.Q.classTier())){p.sendPacket(M.NO_SLOT_EXISTS_TO_DRAW_THE_SYMBOL);return false;}
        if(!Suits(p,d)||mine.Contains(id)||p.P.Bag.GetValueOrDefault(d.Item)<d.WearCount||p.getAdena()<d.WearFee){p.sendPacket(M.THE_SYMBOL_CANNOT_BE_DRAWN);return false;}
        p.P.Grant(d.Item,-d.WearCount);p.P.Grant(57,-d.WearFee);mine.Add(id);p.P.Symbols[job]=mine;
        p.sendPacket(M.THE_SYMBOL_HAS_BEEN_ADDED);return Done(p);
    }
    internal static bool Erase(Player p,int id)
    {
        int job=p.getClassId();var mine=Mine(p.P,job);
        if(Maker(p)==null||!mine.Contains(id)||Trade.Dye(id) is not {} d)return false;
        if(p.getAdena()<d.CancelFee){p.sendPacket(M.YOU_DO_NOT_HAVE_ENOUGH_ADENA);return false;}
        mine.Remove(id);p.P.Grant(57,-d.CancelFee);
        if(d.CancelCount>0){p.P.Grant(d.Item,d.CancelCount);p.sendPacket(new SystemMessage(M.YOU_HAVE_EARNED_S2_S1_S).addItemName(d.Item).addLong(d.CancelCount));}
        p.sendPacket(M.THE_SYMBOL_HAS_BEEN_DELETED);return Done(p);
    }
}
/// <summary>Gestures, alone or with someone, and the pose of the character.</summary>
internal static class Gestures
{
    const int COUPLE_NEAR=15,COUPLE_FAR=125;
    static readonly Dictionary<int,int> alone=new(){[12]=2,[13]=3,[14]=4,[24]=6,[25]=5,[26]=7,[29]=8,[30]=9,[31]=10,[33]=11,[34]=12,[35]=13,[62]=14,[66]=15};
    /// <summary>REQUEST_ACTION_USE for everything but servitors.</summary>
    internal static bool Do(Player p,int action,bool force=false)
    {
        if(!p.FormActs(action))return false;
        if(PetOrders.Do(p,action,force) is {} done)return done;
        if(p.isControlBlocked()||p.Effects.Has(EffectFlag.FEAR))return false;
        if(alone.TryGetValue(action,out int social))return Act(p,social);
        switch(action)
        {
            case 0:
                if(p.Stall!=null||p.isMounted())return false;
                if(p.Sitting)p.StandUp();else if(p.getTarget() is StaticObject throne&&throne.Seats(p))p.SitOn(throne);else p.SitDown();
                return true;
            case 1:p.Pace(!p.Walking);return true;
            case 65:return BotReports.Report(p);
            case 10:return Stores.Setup(p,true,false);
            case 61:return Stores.Setup(p,true,true);
            case 28:return Stores.Setup(p,false,false);
            case 37 or 51:return Stores.CraftSetup(p,action==37);
            case 67:return (p.Vessel as ClanAirShip)?.Take(p)==true;
            case 68:return (p.Vessel as ClanAirShip)?.Release(p)==true;
            case 69:return ClanAirShip.Destinations(p);
            case 70:
                if(p.Vessel is not AirShip craft)return false;
                if((craft as ClanAirShip)?.Release(p)==true)return true;
                if(craft.Dock==0)return false;
                craft.Oust(p);return true;
            case 71 or 72 or 73:return Invite(p,action-55);
            default:return false;
        }
    }
    static bool Act(Player p,int social)
    {
        if(p.isFishing()){p.sendPacket(M.YOU_CANNOT_DO_THAT_WHILE_FISHING_3);return false;}
        if(p.Stall!=null||Barter.Busy(p)||p.isDead()||p.isCastingNow()||p.isAttackingNow()||p.Sitting||p.isMounted())return false;
        p.broadcastPacket(new SocialAction(p.ObjectId,social));return true;
    }
    static M? Prevents(Player p)=>p.InOlympiad||p.Watching!=null?M.C1_IS_PARTICIPATING_IN_THE_OLYMPIAD_AND_CANNOT_BE_REQUESTED_FOR_A_COUPLE_ACTION:p.isDead()?M.C1_IS_CURRENTLY_DEAD_AND_CANNOT_BE_REQUESTED_FOR_A_COUPLE_ACTION:
        p.Stall!=null?M.C1_IS_IN_PRIVATE_SHOP_MODE_OR_IN_A_BATTLE_AND_CANNOT_BE_REQUESTED_FOR_A_COUPLE_ACTION:
        p.isInCombat()||p.isAttackingNow()||p.isCastingNow()?M.C1_IS_IN_A_BATTLE_AND_CANNOT_BE_REQUESTED_FOR_A_COUPLE_ACTION:
        p.isFishing()?M.C1_IS_FISHING_AND_CANNOT_BE_REQUESTED_FOR_A_COUPLE_ACTION:p.isCursedWeaponEquipped()?M.C1_IS_IN_A_CHAOTIC_STATE_AND_CANNOT_BE_REQUESTED_FOR_A_COUPLE_ACTION:
        HallWar.FoughtBy(p)>0?M.C1_IS_PARTICIPATING_IN_A_HIDEOUT_SIEGE_AND_CANNOT_BE_REQUESTED_FOR_A_COUPLE_ACTION:p.isInsideZone(ZoneId.SIEGE)&&p.getSiegeState()!=0?M.C1_IS_IN_A_CASTLE_SIEGE_AND_CANNOT_BE_REQUESTED_FOR_A_COUPLE_ACTION:
        p.isMounted()||p.isFlyingMounted()?M.C1_IS_RIDING_A_SHIP_STEED_OR_STRIDER_AND_CANNOT_BE_REQUESTED_FOR_A_COUPLE_ACTION:
        p.isTransformed()?M.C1_IS_CURRENTLY_TRANSFORMING_AND_CANNOT_BE_REQUESTED_FOR_A_COUPLE_ACTION:null;
    static string About(int social)=>"couple"+social;
    static bool Apart(Player a,Player b)=>a.calculateDistance2D(b) is >COUPLE_FAR or <COUPLE_NEAR;
    static bool Invite(Player p,int social)
    {
        if(p.Target is not Player to||to==p){p.sendPacket(M.INVALID_TARGET);return false;}
        if(Apart(p,to)){p.sendPacket(M.THE_REQUEST_CANNOT_BE_COMPLETED_BECAUSE_THE_TARGET_DOES_NOT_MEET_LOCATION_REQUIREMENTS);return false;}
        foreach(var who in new[]{p,to})
        {
            if((Prevents(who)??(Barter.Busy(who)?M.C1_IS_ALREADY_PARTICIPATING_IN_A_COUPLE_ACTION_AND_CANNOT_BE_REQUESTED_FOR_ANOTHER_COUPLE_ACTION:null)) is not {} why)continue;
            p.sendPacket(new SystemMessage(why).addPcName(who));return false;
        }
        Barter.Put(p,to,About(social));
        p.sendPacket(new SystemMessage(M.YOU_HAVE_REQUESTED_A_COUPLE_ACTION_WITH_C1).addPcName(to));
        to.Post(WorldPackets.Extended(ServerPackets.EX_ASK_COUPLE_ACTION,social,p.ObjectId));return true;
    }
    internal static bool Answer(Player p,int social,int answer,int who)
    {
        if(People.Playing(who)==null||Barter.Take(p,About(social),out bool late) is not {} from||from.ObjectId!=who||late)return false;
        if(answer==0){from.sendPacket(M.THE_COUPLE_ACTION_WAS_DENIED);return true;}
        if(answer!=1){from.sendPacket(new SystemMessage(M.C1_IS_SET_TO_REFUSE_COUPLE_ACTIONS_AND_CANNOT_BE_REQUESTED_FOR_A_COUPLE_ACTION).addPcName(p));return true;}
        if(from.InstanceId!=p.InstanceId||Apart(p,from)||Prevents(p)!=null||Prevents(from)!=null)
        {
            foreach(var one in new[]{p,from})one.sendPacket(M.THE_REQUEST_CANNOT_BE_COMPLETED_BECAUSE_THE_TARGET_DOES_NOT_MEET_LOCATION_REQUIREMENTS);
            return true;
        }
        foreach(var (one,other) in new[]{(p,from),(from,p)})
        {
            one.Heading=LocationUtil.calculateHeadingFrom(one.X,one.Y,other.X,other.Y);
            one.broadcastPacket(new RawPacket(WorldPackets.Extended(ServerPackets.EX_ROTATION,one.ObjectId,one.Heading)));
        }
        foreach(var one in new[]{p,from})one.broadcastPacket(new SocialAction(one.ObjectId,social));
        return true;
    }
}
/// <summary>Commands typed with a slash that the client passes on by number (handlers/bypass/user).</summary>
internal static class UserCommands
{
    const int ESCAPE=2099,STAFF_ESCAPE=2100;
    internal static bool Run(Player p,int id)
    {
        switch(id)
        {
            case 0:
                int region=MapRegionData.getInstance().getMapRegion(p.X,p.Y)?.LocId??0;
                if(region<=0)p.sendPacket(new SystemMessage(M.CURRENT_LOCATION_S1).addString($"{p.X},{p.Y},{p.Z}"));
                else
                {
                    var place=new SystemMessage((M)region);
                    if(((M)region).ToString().Contains("S1"))place.addInt(p.X).addInt(p.Y).addInt(p.Z);
                    p.sendPacket(place);
                }
                return true;
            case 109:return Olympiad.Report(p);
            case 52:
                if(Penalties.Jailed(p)){p.sendMessage("You cannot use this function while you are jailed.");return false;}
                if(p.InOlympiad||p.Watching!=null){p.sendPacket(M.YOU_CANNOT_USE_THAT_SKILL_IN_A_GRAND_OLYMPIAD_MATCH);return false;}
                if(p.isRegisteredOnEvent()||p.isCastingNow()||p.isMovementDisabled()||p.Effects.Has(EffectFlag.FEAR)||p.Sitting||p.isDead()||p.P.Bag.Worn(Doll.RHAND)?.Id==ItemDesk.COMBAT_FLAG)return false;
                if(Factions.On&&!p.isGM()&&p.P.Faction==0){p.sendMessage("You cannot use this function while you are neutral.");return false;}
                if(p.isGM())return SkillCaster.Cast(p,SkillData.getInstance().getSkill(STAFF_ESCAPE,1)!);
                int wait=PlayerConfig.UNSTUCK_INTERVAL;var away=SkillData.getInstance().getSkill(ESCAPE,1)!;
                if(wait==300){p.sendPacket(M.YOU_ARE_STUCK_YOU_WILL_BE_TRANSPORTED_TO_THE_NEAREST_VILLAGE_IN_FIVE_MINUTES);return SkillCaster.Cast(p,away);}
                p.sendMessage(wait>100?$"You use Escape: {wait/60} minutes.":$"You use Escape: {wait} seconds.");
                return SkillCaster.Cast(p,away.Lasting(wait*1000));
            case 62:return p.dismount();
            case 77:
                // Six hours of the game pass in one hour outside.
                var now=DateTimeOffset.FromUnixTimeMilliseconds(GameWorld.Millis).LocalDateTime;
                p.sendPacket(new SystemMessage(GameClock.Night(now)?M.THE_CURRENT_TIME_IS_S1_S2_2:M.THE_CURRENT_TIME_IS_S1_S2).addString((now.Hour%4*6+now.Minute/10).ToString()).addString((now.Minute%10*6+now.Second/10).ToString("00")));
                if(ServerTimeConfig.DISPLAY_SERVER_TIME)p.sendMessage("Server time is "+now.ToString("HH:mm:ss"));
                return true;
            case 81:
                p.sendPacket(M.PARTY_INFORMATION);
                if(p.Q.Group is {} party)
                {
                    p.sendPacket(party.Distribution switch{1=>M.LOOTING_METHOD_RANDOM,2=>M.LOOTING_METHOD_RANDOM_INCLUDING_SPOIL,3=>M.LOOTING_METHOD_BY_TURN,4=>M.LOOTING_METHOD_BY_TURN_INCLUDING_SPOIL,_=>M.LOOTING_METHOD_FINDERS_KEEPERS});
                    if(!party.isLeader(p.Q))p.sendPacket(new SystemMessage(M.PARTY_LEADER_C1).addString(party.getLeader().Name));
                    p.sendMessage($"Members: {party.getMemberCount()}/9");
                }
                p.sendPacket(M.EMPTY_3);return true;
            case 61:return p.isMounted()||PetRides.Toggle(p);
            case 88 or 89 or 90:return SlashReports.Wars(p,id);
            case 93:
                if(p.Q.Group?.Channel is not {} mine||mine.Teams[0]!=p.Q.Group||!p.Q.Group.isLeader(p.Q))return false;
                foreach(var m in mine.Teams.SelectMany(t=>t.Members))m.Post(new SystemMessage(M.THE_COMMAND_CHANNEL_HAS_BEEN_DISBANDED).Encode());
                foreach(var team in mine.Teams.ToArray())mine.Leave(team);
                return true;
            case 97:
                if(p.Q.Group?.Channel is not {} all)return false;
                p.Post(WorldPackets.Extended(ServerPackets.EX_MULTI_PARTY_COMMAND_CHANNEL_INFO,[all.Teams[0].getLeader().Name,0,all.getMemberCount(),all.Teams.Count,
                    ..all.Teams.SelectMany(t=>new object[]{t.getLeader().Name,t.getLeaderObjectId(),t.getMemberCount()})]));
                return true;
            case 99:return SlashReports.Sieges(p);
            case 100:return SlashReports.Penalties(p);
            case 114:return SlashReports.Zones(p);
            case 126:return SlashReports.Birthday(p);
            case 96:
                if(p.Q.Group?.isLeader(p.Q)!=true){p.sendPacket(M.ONLY_A_PARTY_LEADER_CAN_LEAVE_A_COMMAND_CHANNEL);return false;}
                if(p.Q.Group.Channel is not {} channel)return false;
                channel.Leave(p.Q.Group);p.sendPacket(M.YOU_HAVE_QUIT_THE_COMMAND_CHANNEL);
                foreach(var m in channel.Teams.SelectMany(t=>t.Members))m.Post(new SystemMessage(M.C1_S_PARTY_HAS_LEFT_THE_COMMAND_CHANNEL).addPcName(p).Encode());
                return true;
            default:return false;
        }
    }
}
