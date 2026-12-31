using System.Xml.Linq;
using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>Who holds a cursed sword, and what the holder was before. Kept only while somebody holds it.</summary>
internal sealed class CurseRecord
{
    public int Item {get;set;}
    public int Owner {get;set;}
    public int Karma {get;set;}
    public int PkKills {get;set;}
    public int Kills {get;set;}
    public long Ends {get;set;}
    public long LastKill {get;set;}
}
/// <summary>One of the two cursed swords (Java CursedWeapon).</summary>
internal sealed class CursedWeapon
{
    const long MINUTE=60000;
    internal readonly int Item,Skill,Form;
    internal readonly string Name;
    readonly int vanishes,rate,lasts,hungry;
    internal readonly int Stage,MaxLevel;
    internal CurseRecord? Held {get;private set;}
    DroppedItem? lying;long lyingEnds;
    internal CursedWeapon(XElement e)
    {
        int Of(string part)=>(int)e.Element(part)!.Attribute("val")!;
        Item=(int)e.Attribute("id")!;Skill=(int)e.Attribute("skillId")!;Name=(string)e.Attribute("name")!;
        vanishes=Of("disapearChance");rate=Of("dropRate");lasts=Of("duration");hungry=Of("durationLost");Stage=Of("stageKills");
        MaxLevel=SkillData.getInstance().getMaxLevel(Skill);Form=Item==8190?301:302;
    }
    internal bool OnGround=>lying!=null;
    internal bool Active=>Held!=null||OnGround;
    internal Player? Owner=>Held is {} h?People.Playing(h.Owner):null;
    internal int Kills=>Held?.Kills??0;
    /// <summary>What the client shows around the sword.</summary>
    internal int Level=>Math.Min(Kills/Stage,MaxLevel);
    internal int SkillLevel=>Math.Min(1+Kills/Stage,MaxLevel);
    internal long Left=>(Held?.Ends??lyingEnds)-GameWorld.Millis;
    internal Location? Where=>(Owner as WorldObject??lying)?.getLocation();
    static void Tell(SystemMessage m)=>World.broadcastToAllOnlinePlayers(m);
    static SystemMessage At(M id,WorldObject where,int item)=>new SystemMessage(id).addZoneName(where.X,where.Y,where.Z).addItemName(item);
    static List<CurseRecord> Saved=>GameWorld.Current.Save.Curses;
    static void Save()=>GameWorld.Current.SaveRequested=true;
    internal void Restore(CurseRecord r)=>Held=r;

    internal bool MayDrop(Npc from,Player to)
    {
        if(Rnd.get(100000)>=rate)return false;
        lyingEnds=GameWorld.Millis+lasts*MINUTE;Lie(Rewards.Drop(from,to,Item,1));
        World.broadcastToAllOnlinePlayers(new RawPacket(Packets.ExRedSky(10)));World.broadcastToAllOnlinePlayers(new Earthquake(to.X,to.Y,to.Z,14,3));
        Tell(At(M.S2_WAS_DROPPED_IN_THE_S1_REGION,to,Item));return true;
    }
    void Lie(DroppedItem? thing)=>lying=thing;
    /// <summary>The sword has come into somebody's bag.</summary>
    internal void Seize(Player p,ItemStack sword)
    {
        if(p.isMounted()&&!p.dismount())
        {
            p.sendPacket(new SystemMessage(M.YOU_HAVE_FAILED_TO_PICK_UP_S1).addItemName(Item));
            if(p.P.Bag.Take(sword,1) is {} part)
            {
                if(lyingEnds<=GameWorld.Millis)lyingEnds=GameWorld.Millis+lasts*MINUTE;
                Lie(new DroppedItem(p,part,p.getLocation()));
            }
            p.Changed();return;
        }
        long ends=lyingEnds>GameWorld.Millis?lyingEnds:GameWorld.Millis+lasts*MINUTE;
        lying=null;lyingEnds=0;
        Held=new(){Item=Item,Owner=p.ObjectId,Karma=p.getKarma(),PkKills=p.getPkKills(),Ends=ends,LastKill=GameWorld.Millis};
        Saved.RemoveAll(r=>r.Item==Item);Saved.Add(Held);Save();
        p.P.Cursed=Item;p.P.PkKills=0;p.setKarma(9999999);
        p.Q.Group?.Leave(p.Q);
        Possess(p);
        ItemDesk.Force(p,sword);
        p.sendPacket(new SystemMessage(M.YOU_HAVE_EQUIPPED_YOUR_S1).addItemName(Item));
        p.setCurrentHp(p.getMaxHp());p.setCurrentMp(p.getMaxMp());p.setCurrentCp(p.getMaxCp());p.Changed();p.Relate();
        ThreadPool.schedule(()=>{if(p.Present)p.broadcastPacket(new SocialAction(p.ObjectId,17));},300);
        Tell(At(M.THE_OWNER_OF_S2_HAS_APPEARED_IN_THE_S1_REGION,p,Item));
    }
    /// <summary>The holder takes the shape of the sword and learns its skill.</summary>
    void Possess(Player p)
    {
        p.P.CurseSkill=SkillLevel;p.WearSkills();p.transform(Form);p.Changed();
    }
    /// <summary>Another sword found while holding this one: it feeds on it.</summary>
    internal void Feed(){if(Held==null)return;Held.Kills=(Held.Kills/Stage+1)*Stage-1;Killed();}
    internal void Killed()
    {
        if(Held==null)return;
        Held.Kills++;Held.LastKill=GameWorld.Millis;Save();
        if(Owner is not {} p)return;
        p.P.PkKills=Held.Kills;p.P.CurseSkill=SkillLevel;p.WearSkills();p.Changed();
    }
    /// <summary>Makes the holder an ordinary character again, whether playing or not.</summary>
    static void Free(Progress p,CurseRecord was){p.Karma=was.Karma;p.PkKills=was.PkKills;Curses.Cleanse(p);}
    /// <summary>The holder died.</summary>
    internal void Fall(Player p)
    {
        if(Rnd.get(100)<vanishes){End();return;}
        var was=Held!;ItemStack? part=null;
        if(p.P.Bag.Any(Item) is {} sword){if(sword.Worn)ItemDesk.TakeOff(p,sword.Slot,false);part=p.P.Bag.Take(sword,1);}
        lyingEnds=was.Ends;Forget();
        if(part!=null)Lie(new DroppedItem(p,part,p.getLocation()));
        Release(p,was);
        Tell(At(M.S2_WAS_DROPPED_IN_THE_S1_REGION,p,Item));
    }
    void Release(Player p,CurseRecord was)
    {
        p.abortAttack();p.setKarma(was.Karma);Free(p.P,was);p.WearSkills();p.untransform();p.Changed();p.Relate();
    }
    void Forget(){Held=null;Saved.RemoveAll(r=>r.Item==Item);Save();}
    /// <summary>The sword leaves the world, wherever it is.</summary>
    internal void End()
    {
        if(Held is {} was)
        {
            var p=Owner;var home=p?.P??People.ProgressOf(was.Owner);
            if(p!=null&&home!.Bag.Any(Item) is {Worn:true} sword)ItemDesk.TakeOff(p,sword.Slot,false);
            home?.Bag.Remove(Item);Forget();
            if(p!=null)Release(p,was);else if(home!=null){Free(home,was);if(home.Form==Form){home.Form=0;home.FormExpiry=0;}}
        }
        lying?.decayMe();lying=null;lyingEnds=0;
        Tell(new SystemMessage(M.S1_HAS_DISAPPEARED).addItemName(Item));
    }
    internal void Watch()
    {
        if(!Active)return;
        if(Left<=0||Held is {} h&&GameWorld.Millis>=h.LastKill+hungry*MINUTE)End();
    }
    internal void Returned(Player p)
    {
        p.P.Cursed=Item;Possess(p);
        Tell(At(M.S2_S_OWNER_HAS_LOGGED_INTO_THE_S1_REGION,p,Item));
        p.sendPacket(new SystemMessage(M.S1_HAS_S2_MINUTE_S_OF_USAGE_TIME_REMAINING).addItemName(Item).addInt((int)(Left/MINUTE)));
    }
}
/// <summary>Zariche and Akamanah (Java CursedWeaponsManager).</summary>
internal sealed class Curses
{
    /// <summary>Those too young neither hurt the holder nor are hurt.</summary>
    const int YOUNG=20;
    internal static Curses Own=>GameWorld.Current.Service<Curses>();
    static readonly Lazy<int[]> ids=new(()=>[..XElement.Load(DataFile.At("CursedWeapons.xml")).Elements("item").Select(i=>(int)i.Attribute("id")!)]);
    static readonly HashSet<string> without=["Defender","RiftInvader","FestivalMonster","Guard","GrandBoss","FeedableBeast","FortCommander"];
    readonly List<CursedWeapon> all=[];
    public Curses()
    {
        Load();
        ThreadPool.scheduleAtFixedRate(()=>{foreach(var w in all.ToArray())w.Watch();},60000,60000);
    }
    internal void Load()
    {
        foreach(var w in all.Where(w=>w.OnGround))w.End();
        all.Clear();
        if(!GeneralConfig.ALLOW_CURSED_WEAPONS)return;
        all.AddRange(XElement.Load(DataFile.At("CursedWeapons.xml")).Elements("item").Select(e=>new CursedWeapon(e)));
        foreach(var r in GameWorld.Current.Save.Curses.ToArray())Of(r.Item)?.Restore(r);
    }
    internal IReadOnlyList<CursedWeapon> All=>all;
    internal CursedWeapon? Of(int item)=>all.Find(w=>w.Item==item);
    internal static int[] Ids=>ids.Value;
    internal static bool Is(int item)=>GeneralConfig.ALLOW_CURSED_WEAPONS&&Array.IndexOf(ids.Value,item)>=0;
    internal static void Fallen(Npc from,Player to)
    {
        if(!GeneralConfig.ALLOW_CURSED_WEAPONS||without.Contains(from.T.Kind))return;
        foreach(var w in Own.all)if(!w.Active&&w.MayDrop(from,to))break;
    }
    /// <summary>A sword came into a bag, from the ground or from the staff.</summary>
    internal static void Taken(Player p,ItemStack sword)
    {
        if(Own.Of(sword.Id) is not {} weapon)return;
        if(p.isCursedWeaponEquipped()&&Own.Of(p.P.Cursed) is {} first)
        {
            p.P.Bag.Take(sword,sword.Count);weapon.End();first.Feed();p.Changed();return;
        }
        weapon.Seize(p,sword);
    }
    internal static CursedWeapon? Of(Player p)=>p.isCursedWeaponEquipped()?Own.Of(p.P.Cursed):null;
    internal static int LevelOf(Player? p)=>p==null?0:Of(p)?.Level??0;
    internal static void Cleanse(Progress p){p.Cursed=0;p.CurseSkill=0;}
    internal static void Entered(Player p)
    {
        if(GeneralConfig.ALLOW_CURSED_WEAPONS&&Own.all.Find(w=>w.Held?.Owner==p.ObjectId) is {} mine&&p.P.Bag.Any(mine.Item)!=null){mine.Returned(p);return;}
        // Swords nobody is known to hold are not real ones.
        foreach(int id in Ids)
        {
            if(p.P.Bag.Any(id) is {Worn:true} sword)ItemDesk.TakeOff(p,sword.Slot,false);
            if(p.P.Bag.Remove(id))p.Changed();
        }
        if(p.P.Cursed==0)return;
        Cleanse(p.P);p.WearSkills();p.setKarma(0);p.P.PkKills=0;p.untransform();
    }
    /// <summary>Nobody helps the holder, and the holder helps nobody.</summary>
    internal static bool Refuses(Creature from,Creature to,Skill skill)=>
        !skill.isBad()&&from.isPlayable()&&to.isPlayable()&&from.asPlayer() is {} a&&to.asPlayer() is {} b&&a!=b&&(a.isCursedWeaponEquipped()||b.isCursedWeaponEquipped());
    internal static bool TooYoung(Player a,Player b)=>a.isCursedWeaponEquipped()&&b.getLevel()<=YOUNG||b.isCursedWeaponEquipped()&&a.getLevel()<=YOUNG;
    /// <summary>A blow of the holder, or of a hero at the holder, breaks through all courage.</summary>
    internal static void Pierce(Creature from,Creature to)
    {
        if(from is Player a&&to is Player b&&(a.isCursedWeaponEquipped()||a.isHero()&&b.isCursedWeaponEquipped()))b.setCurrentCp(0);
    }
    /// <summary>REQUEST_CURSED_WEAPON_LOCATION: where the swords are, for the map.</summary>
    internal static bool Places(Player p)
    {
        var known=Own.all.Where(w=>w.Active).Select(w=>(w,At:w.Where)).Where(w=>w.At!=null).ToArray();
        if(known.Length>0)p.Post(WorldPackets.Extended(ServerPackets.EX_CURSED_WEAPON_LOCATION,[known.Length,..known.SelectMany(k=>(object[])[k.w.Item,k.w.Held!=null?1:0,k.At!.getX(),k.At.getY(),k.At.getZ()])]));
        return true;
    }
}
internal static partial class Admin
{
    static void Cursed(Register On)
    {
        const string usage="Usage: //cw_remove|//cw_goto|//cw_add <itemid|name>";
        On("cw_info",null,c=>
        {
            c.Say("====== Cursed Weapons: ======");
            foreach(var w in Curses.Own.All)
            {
                c.Say($"> {w.Name} ({w.Item})");
                if(w.Held is {} h){c.Say("  Player holding: "+(w.Owner?.getName()??"null"));c.Say("    Player karma: "+h.Karma);}
                else if(w.OnGround)c.Say("  Lying on the ground.");
                else c.Say("  Don't exist in the world.");
                if(w.Active){c.Say($"    Time Remaining: {w.Left/60000} min.");c.Say("    Kills : "+w.Kills);}
                c.Tell(M.EMPTY_3);
            }
            return true;
        });
        On("cw_info_menu",null,c=>
        {
            var page=new System.Text.StringBuilder();
            string Button(string text,string name,int id,int width)=>$"<td><button value=\"{text}\" action=\"bypass -h admin_{name} {id}\" width={width} height=21 back=\"L2UI_ct1.button_df\" fore=\"L2UI_ct1.button_df\"></td>";
            string Row(string key,object value)=>$"<tr><td>{key}:</td><td>{value}</td></tr>";
            foreach(var w in Curses.Own.All)
            {
                page.Append("<table width=270>").Append(Row("Name",w.Name));
                if(w.Held is {} h)page.Append(Row("Weilder",w.Owner?.getName()??"null")).Append(Row("Karma",h.Karma)).Append(Row("Kills",h.PkKills+"/"+h.Kills)).Append(Row("Time remaining",w.Left/60000+" min."));
                else if(w.OnGround)page.Append(Row("Position","Lying on the ground")).Append(Row("Time remaining",w.Left/60000+" min.")).Append(Row("Kills",w.Kills));
                else page.Append(Row("Position","Doesn't exist."));
                page.Append("<tr>").Append(w.Active?Button("Remove","cw_remove",w.Item,73)+Button("Go","cw_goto",w.Item,73):Button("Give to Target","cw_add",w.Item,130)+"<td></td>").Append("</tr></table><br>");
            }
            return c.Show("cwinfo.htm",("cwinfo",page.ToString()));
        });
        On("cw_reload",null,c=>{Curses.Own.Load();return true;});
        void One(string name,Action<Call,CursedWeapon> run)=>On(name,usage,c=>
        {
            if(c.Arg(1) is not {} word)return false;
            string text=word.Replace('_',' ');
            var weapon=int.TryParse(word,out int id)?Curses.Own.Of(id):Curses.Own.All.FirstOrDefault(w=>w.Name.Contains(text,StringComparison.OrdinalIgnoreCase));
            if(weapon==null)return c.Say("Unknown cursed weapon ID.");
            run(c,weapon);return true;
        });
        One("cw_remove",(c,w)=>w.End());
        One("cw_goto",(c,w)=>{if(w.Where is {} at)c.GM.teleToLocation(at.getX(),at.getY(),at.getZ(),true);else c.Say(w.Name+" isn't in the World.");});
        One("cw_add",(c,w)=>{if(w.Active)c.Say("This cursed weapon is already active.");else (c.Target??c.GM).addItem(ItemProcessType.QUEST,w.Item,1,c.GM,true);});
    }
}
