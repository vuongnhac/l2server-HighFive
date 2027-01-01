using C=HighFiveWorld.PlayerConfig;
using HighFiveQuests;
using static Wire;

internal static class WorldPackets
{
    /// <summary>Everything the character carries, the starting equipment included.</summary>
    internal static IReadOnlyList<ItemStack> Inventory(Hero h){h.Progress.Outfit(h.Job);return h.Progress.Bag.Items;}
    /// <summary>Takes a weapon in hand or puts it away. Accepts an object id, or a position counted from the character's id.</summary>
    internal static bool ToggleWeapon(Hero h,int oid)
    {
        var items=Inventory(h);var bag=h.Progress.Bag;
        var item=bag.Find(oid)??((long)oid-h.Id-1 is >=0 and <int.MaxValue and var at?items.ElementAtOrDefault((int)at):null);
        if(item?.T?.isWeapon()!=true)return false;
        return item.Worn?bag.Strip(item.Slot):bag.Wear(item);
    }
    static readonly int[] order=[Doll.UNDER,Doll.REAR,Doll.LEAR,Doll.NECK,Doll.RFINGER,Doll.LFINGER,Doll.HEAD,Doll.RHAND,Doll.LHAND,Doll.GLOVES,Doll.CHEST,Doll.LEGS,Doll.FEET,Doll.CLOAK,Doll.RHAND,Doll.HAIR,Doll.HAIR2,
        Doll.RBRACELET,Doll.LBRACELET,17,18,19,20,21,22,Doll.BELT];
    /// <summary>What is worn, in the order the client lists it.</summary>
    static int[] Paper(Hero h,Func<ItemStack,int>? read=null)
    {
        Inventory(h);var worn=new int[Doll.TOTAL];
        foreach(var item in h.Progress.Bag.Wearing)worn[item.Slot]=read==null?HighFiveWorld.Wardrobe.Shown(item):read(item);
        return order.Select(slot=>worn[slot]).ToArray();
    }
    /// <summary>The glow of the weapon.</summary>
    static byte Glow(Hero h)=>(byte)Math.Min(127,h.Progress.Bag.Worn(Doll.RHAND)?.Enchant??0);
    public static byte[] Choices()
    {
        var fields=new List<int>{Realm.Jobs.Count};
        foreach(var t in Realm.Jobs.Values)
        {
            fields.AddRange([t.Race,t.Job]);
            foreach(int v in t.Stats)fields.AddRange([70,v,10]);
        }
        return Packet(13,fields.ToArray());
    }
    public static byte[] List(string name,int key,Hero[] heroes)
    {
        List<object> f=[heroes.Length,HighFiveWorld.ServerConfig.MAX_CHARACTERS_NUMBER_PER_ACCOUNT,false];
        foreach(var h in heroes)
        {
            var sheet=new GearSheet(h.Progress,h.Frame);double hp=(int)sheet.Total("maxHp"),mp=(int)sheet.Total("maxMp");
            f.AddRange([h.Name,h.Id,name,key,0,0,h.Sex,h.Body.Race,h.BaseClass,1,h.X,h.Y,h.Z,hp,mp,h.Progress.Sp,h.Progress.Xp,h.Ratio,
                h.Level,h.Progress.Karma,h.Progress.PkKills,h.Progress.PvpKills,new int[7],Paper(h),h.Progress.HairStyle??h.Hair,h.Progress.HairColor??h.Color,h.Progress.FaceStyle??h.Face,hp,mp,h.Doomed,h.Profession,h==heroes[^1]?1:0,
                Glow(h),new int[6],0d,0d,20000]);
        }
        return Packet(9,f.ToArray());
    }
    public static byte[] Selected(Hero h,int key)
    {
        var t=h.Frame;var sheet=new GearSheet(h.Progress,t);
        var s=t.Stats;
        return Packet(11,h.Name,h.Id,"",key,0,0,h.Sex,h.Body.Race,h.Profession,1,h.X,h.Y,h.Z,
            (double)HighFiveWorld.Java.Int(sheet.Total("maxHp")),(double)HighFiveWorld.Java.Int(sheet.Total("maxMp")),h.Progress.Sp,h.Progress.Xp,h.Level,h.Progress.Karma,h.Progress.PkKills,s[3],s[0],s[2],s[5],s[1],s[4],
            720,0,h.Profession,new int[4],new byte[64],0);
    }
    public static byte[] Info(Hero h,int? currentHp=null,int? currentMp=null,bool slow=false,byte team=0,HighFiveWorld.Player? seen=null)
    {
        var t=h.Frame;var body=h.Body;
        var shape=body.Static.Element(h.Sex==0?"collisionMale":"collisionFemale")!;
        Inventory(h);var p=h.Progress;
        var sheet=new GearSheet(p,t,seen==null?null:seen.Effects.Modify);
        int V(string stat)=>HighFiveWorld.Java.Int(sheet.Total(stat));
        int hp=V("maxHp"),mp=V("maxMp"),cp=V("maxCp");
        double slowed=slow?.7:1;var clan=seen?.getClan();
        var (element,power)=sheet.Attack;var haste=sheet.Haste(sheet.Total("runSpd")*slowed,V("pAtkSpd"));
        return Packet(50,h.X,h.Y,h.Z,seen?.Vessel?.ObjectId??0,h.Id,p.Shape?.Name??h.Name,body.Race,h.Sex,h.BaseClass,h.Level,h.Progress.Xp,h.Ratio,new[]{V("STR"),V("DEX"),V("CON"),V("INT"),V("WIT"),V("MEN")},
            hp,currentHp??hp,mp,currentMp??mp,p.Sp,(int)Math.Min(int.MaxValue,p.Bag.Weight),V("weightLimit"),p.Bag.Worn(Doll.RHAND)!=null?40:20,Paper(h,i=>i.Oid),Paper(h),Paper(h,i=>i.Augment),
            GearSheet.Talismans(p),GearSheet.Cloak(p)?1:0,V("pAtk"),V("pAtkSpd"),V("pDef"),V("rEvas"),V("accCombat"),V("critRate"),V("mAtk"),V("mAtkSpd"),V("pAtkSpd"),V("mDef"),seen?.getPvpFlag()??0,p.Karma,
            (int)sheet.BarePace("runSpd"),(int)sheet.BarePace("walkSpd"),50,50,Wings(seen,sheet),
            haste.Move,haste.Attack,Girth(h,shape,true),Girth(h,shape,false),
            h.Progress.HairStyle??h.Hair,h.Progress.HairColor??h.Color,h.Progress.FaceStyle??h.Face,HighFiveWorld.Access.Staff(p.AccessLevel)?1:0,seen is {} s&&s.isGM()&&s.isInvisible()?"[Invisible]":p.Shape?.Title??p.Title,p.ClanId,clan?.CrestId??0,clan?.AllyId??0,clan?.AllyCrestId??0,seen==null?0:(seen.isClanLeader()?0x40:0)|seen.getSiegeState()switch{1=>0x180,2=>0x80,_=>0},(byte)(seen?.getMountType()??0),(byte)(seen?.Stall?.Type??0),p.Learned.ContainsKey(248),p.PkKills,p.PvpKills,Cubes(seen),
            false,seen==null?0:seen.isInvisible()?seen.Effects.VisualMask|HighFiveWorld.AbnormalVisualEffect.STEALTH:seen.Effects.VisualMask,(byte)(seen?.isInsideZone(HighFiveWorld.ZoneId.WATER)==true?1:seen?.isFlyingMounted()==true?2:0),clan?.PowersOf(h.Id,p)??0,(short)p.EsteemLeft,(short)p.Esteem,seen?.getMountNpcId() is >0 and var ride?ride+1000000:0,(short)Places(h),h.Profession,0,cp,(int)(seen?.getCurrentCp()??cp),seen?.isMounted()==true||seen?.Vessel is HighFiveWorld.ClanAirShip craft&&craft.IsCaptain(seen)?(byte)0:Glow(h),team,clan?.CrestLargeId??0,
            h.Progress.Noble,h.Progress.HeroStatus||HighFiveWorld.GeneralConfig.GM_HERO_AURA&&HighFiveWorld.Access.Staff(h.Progress.AccessLevel),seen?.isFishing()==true,Hook(seen)?.getX()??0,Hook(seen)?.getY()??0,Hook(seen)?.getZ()??0,p.NameColor,seen?.Walking!=true,seen==null?0:HighFiveWorld.PledgeSkills.ClassOf(seen.Q),p.AcademyMember?-1:p.ClanUnitId,p.TitleColor,HighFiveWorld.Curses.LevelOf(seen),seen?.FormDisplay??0,(short)(element<0?-2:element),(short)power,Resists(sheet),seen?.Agathion??0,p.Fame,1,p.Vitality,seen?.Effects.SpecialMask??0);
    }
    /// <summary>Speeds in the air, as fast as on foot.</summary>
    static int[] Wings(HighFiveWorld.Player? p,GearSheet s){int run=(int)s.BarePace("runSpd"),walk=(int)s.BarePace("walkSpd");return p?.isFlying()==true?[run,walk,run,walk]:new int[4];}
    /// <summary>Size of the body: that of the form, or of the class.</summary>
    static double Girth(Hero h,System.Xml.Linq.XElement body,bool radius)=>h.Progress.Shape?.Of(h.Sex==1) is {} f&&(radius?f.Radius:f.Height) is >0 and var size?size:(double)body.Element(radius?"radius":"height")!;
    /// <summary>How many cubics fly around a character, and which.</summary>
    static short[] Cubes(HighFiveWorld.Player? p){var ids=p?.getCubicList().Select(c=>(short)c.Id).ToArray()??[];return [(short)ids.Length,..ids];}
    /// <summary>Object ids, item ids and augmentations of everything worn.</summary>
    internal static int[] Worn(Hero h)=>[..Paper(h,i=>i.Oid),..Paper(h),..Paper(h,i=>i.Augment)];
    internal static byte[] Resists(GearSheet s)=>new[]{"fireRes","waterRes","windRes","earthRes","holyRes","darkRes"}.SelectMany(r=>BitConverter.GetBytes((short)s.Total(r))).ToArray();
    /// <summary>How many different items fit in the bag.</summary>
    internal static int Places(Hero h)=>Limits(h)[0];
    static readonly int[] visibleSlots=[0,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25];
    /// <summary>How this character looks to other players (CharInfo).</summary>
    public static byte[] Look(Hero h,HighFiveWorld.Player p,bool dead,bool fighting,HighFiveWorld.Npc? image=null)
    {
        var t=h.Frame;var body=h.Body;
        var shape=body.Static.Element(h.Sex==0?"collisionMale":"collisionFemale")!;
        var paper=Paper(h);var glint=Paper(h,i=>i.Augment);
        var sheet=new GearSheet(h.Progress,t);var haste=sheet.Haste(p.getRunSpeed(),p.getPAtkSpd());
        var clan=p.isCursedWeaponEquipped()?null:p.getClan();
        return Packet((int)ServerPackets.CHAR_INFO,image?.X??p.Deck?.getX()??p.X,image?.Y??p.Deck?.getY()??p.Y,image?.Z??p.Deck?.getZ()??p.Z,image!=null?0:p.Vessel?.ObjectId??0,image?.ObjectId??h.Id,p.ShownName,body.Race,h.Sex,h.BaseClass,visibleSlots.Select(i=>paper[i]).ToArray(),visibleSlots.Select(i=>glint[i]).ToArray(),
            GearSheet.Talismans(h.Progress),GearSheet.Cloak(h.Progress)?1:0,p.getPvpFlag(),p.getKarma(),p.getMAtkSpd(),p.getPAtkSpd(),0,(int)sheet.BarePace("runSpd"),(int)sheet.BarePace("walkSpd"),50,50,Wings(p,sheet),haste.Move,haste.Attack,Girth(h,shape,true),Girth(h,shape,false),
            h.Progress.HairStyle??h.Hair,h.Progress.HairColor??h.Color,h.Progress.FaceStyle??h.Face,p.ShownTitle,clan?.Id??0,clan?.CrestId??0,clan?.AllyId??0,clan?.AllyCrestId??0,
            !p.Sitting,!p.Walking,fighting,dead||p.Feigning,p.isInvisible(),(byte)p.getMountType(),(byte)(p.Stall?.Type??0),Cubes(p),false,p.Effects.VisualMask,
            (byte)(p.isInsideZone(HighFiveWorld.ZoneId.WATER)?1:p.isFlyingMounted()?2:0),(short)h.Progress.Esteem,p.getMountNpcId()+1000000,h.Profession,0,p.isMounted()?(byte)0:Glow(h),(byte)p.getTeam(),clan?.CrestLargeId??0,
            p.isNoble(),p.isHero(),p.isFishing(),Hook(p)?.getX()??0,Hook(p)?.getY()??0,Hook(p)?.getZ()??0,p.Shade??h.Progress.NameColor,image?.Heading??p.Heading,HighFiveWorld.PledgeSkills.ClassOf(p.Q),h.Progress.AcademyMember?-1:h.Progress.ClanUnitId,h.Progress.TitleColor,HighFiveWorld.Curses.LevelOf(p),clan?.Reputation??0,p.FormDisplay,p.Agathion,1,p.Effects.SpecialMask);
    }
    /// <summary>One item as every inventory window reads it.</summary>
    internal static IEnumerable<object> Entry(ItemStack i,long? count=null)
    {
        var t=i.T;
        return [i.Oid,i.Id,i.Worn?i.Slot:i.Place,count??i.Count,(short)(t?.getType2()??5),(short)i.Kind1,(short)(i.Worn?1:0),t?.getBodyPart()??0,(short)i.Enchant,(short)(i.Named?1:i.Kind2),i.Augment,i.Mana,
            i.Expires==0?-9999:(int)Math.Max(0,(i.Expires-DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())/1000),..Aspects(i)];
    }
    /// <summary>One item as trade and store windows read it.</summary>
    internal static IEnumerable<object> TradeEntry(ItemStack i,long? count=null)
    {
        var t=i.T;
        return [(short)(t?.Type1??4),i.Oid,i.Id,count??i.Count,(short)(t?.getType2()??5),(short)i.Kind1,t?.getBodyPart()??0,(short)i.Enchant,(short)0,(short)(i.Named?1:i.Kind2),..Aspects(i)];
    }
    /// <summary>Attributes and enchant options, the end of every item entry.</summary>
    internal static IEnumerable<object> Aspects(ItemStack i)
    {
        yield return (short)(i.Element<0?-2:i.Element);yield return (short)i.Power;
        foreach(int v in i.Defence())yield return (short)v;
        foreach(int v in GearData.EnchantOptions(i))yield return (short)v;
    }
    public static byte[] Items(Hero h)=>Items(h,false);
    /// <summary>The inventory window. Quest items have a list of their own.</summary>
    public static byte[] Items(Hero h,bool open)
    {
        var items=Inventory(h).Where(i=>i.T?.IsQuestItem!=true).ToArray();
        return Packet(17,[(short)(open?1:0),(short)items.Length,..items.SelectMany(i=>Entry(i)),(short)0]);
    }
    /// <summary>Only what came (1), changed (2) or went (3); the client leaves every other item in its cell.</summary>
    internal static byte[] ItemChanges(IReadOnlyCollection<(int Change,ItemStack Item,long Count)> all)
        =>Packet((int)ServerPackets.INVENTORY_UPDATE,[(short)all.Count,..all.SelectMany(r=>(object[])[(short)r.Change,..Entry(r.Item,r.Count)])]);
    public static byte[] QuestItems(Hero h)
    {
        var items=Inventory(h).Where(i=>i.T?.IsQuestItem==true).ToArray();
        return Extended(ServerPackets.EX_QUEST_ITEM_LIST,[(short)items.Length,..items.SelectMany(i=>Entry(i)),(short)0]);
    }
    static object[] Key(Shortcut k)=>[(int)k.Kind,k.Slot,k.Id,..k.Kind switch
    {
        ShortcutKind.ITEM=>new object[]{k.Character,k.Group,0,0,0},ShortcutKind.SKILL=>[k.Level,false,k.Character],_=>[k.Character]
    }];
    internal static byte[] ShortcutAdded(Shortcut k)=>Packet((int)ServerPackets.SHORT_CUT_REGISTER,Key(k));
    public static byte[] Shortcuts(Hero h)
    {
        Inventory(h);return Shortcuts(h.Progress.Keys(h.Job));
    }
    internal static byte[] Shortcuts(IReadOnlyList<Shortcut> keys)=>Packet(69,[keys.Count,..keys.SelectMany(Key)]);
    public static bool CanSpoil(Hero h)=>h.Profession is 54 or 55 or 117 || (h.Profession==53&&h.Level>=10);
    public static byte[] Skills(Hero h)
    {
        var skills=Realm.Jobs[h.Job].Skills;
        if(h.Progress.PowerStrike)skills=[..skills,(3,1)];
        if(CanSpoil(h)&&!skills.Any(s=>s.Id==254))skills=[..skills,(254,1)];
        var learned=h.Progress.Learned;
        skills=[..skills.Where(s=>!learned.ContainsKey(s.Id)),..learned.OrderBy(s=>s.Key).Select(s=>(s.Key,s.Value))];
        var worn=GearSheet.Skills(h.Progress).GroupBy(s=>s.Id).Select(g=>(Id:g.Key,Level:g.Max(s=>s.Level))).Where(s=>!skills.Any(o=>o.Id==s.Id)).ToArray();
        var gear=worn.Select(s=>s.Id).ToHashSet();skills=[..skills,..worn];
        // A transformed character has the skills of its form instead of its own, which only go on working where they are passive.
        var form=h.Progress.Shape?.SkillsAt(h.Sex==1,h.Level);
        if(h.Progress.Shape?.isFlying()==true)
            foreach(var s in HighFiveWorld.SkillTreeData.getInstance().getCollectSkillTree().Values)
                if(learned.TryGetValue(s.getSkillId(),out int known)&&known>form!.GetValueOrDefault(s.getSkillId()))form![s.getSkillId()]=known;
        if(form!=null)skills=[..skills.Where(s=>Passive(s)&&!form.ContainsKey(s.Id))];
        bool Passive((int Id,int Level) s)=>learned.ContainsKey(s.Id)||gear.Contains(s.Id)?HighFiveWorld.SkillData.getInstance().getSkill(s.Id,s.Level)?.isPassive()==true:s.Id is not (3 or 1177 or 1216 or 1001 or 254);
        List<object> fields=[skills.Length+(form?.Count??0)];
        foreach(var s in skills)
        {
            fields.AddRange([Passive(s)?1:0,s.Level,s.Id,false,HighFiveWorld.EnchantRoutes.Of(s.Id) is {} ways&&s.Level>=ways.Top]);
        }
        foreach(var (id,level) in form??[])fields.AddRange([0,level,id,false,false]);
        return Packet(95,fields.ToArray());
    }
    static HighFiveWorld.Location? Hook(HighFiveWorld.Player? p)=>p?.Angler?.Hook;
    public static byte[] Extended(ServerPackets op,params object[] data)
    {
        if (((int)op & 255)!=254) throw new ArgumentException(nameof(op));
        return Packet(254,[(short)((int)op>>8),.. data]);
    }
    /// <summary>Room in bag, warehouses, stores and recipe books.</summary>
    internal static int[] Limits(Hero h)
    {
        if(HighFiveWorld.GameWorld.Current!=null&&HighFiveWorld.People.Playing(h.Id) is {} p)
            return [p.getInventoryLimit(),p.getWareHouseLimit(),C.WAREHOUSE_SLOTS_CLAN,p.getPrivateSellStoreLimit(),p.getPrivateBuyStoreLimit(),p.getRecipeLimit(true),p.getRecipeLimit(false),(int)p.Stat("inventoryLimit"),C.INVENTORY_MAXIMUM_QUEST_ITEMS];
        bool dwarf=h.Body.Race==4,staff=HighFiveWorld.Access.Staff(h.Progress.AccessLevel);
        return [staff?C.INVENTORY_MAXIMUM_GM:dwarf?C.INVENTORY_MAXIMUM_DWARF:C.INVENTORY_MAXIMUM_NO_DWARF,dwarf?C.WAREHOUSE_SLOTS_DWARF:C.WAREHOUSE_SLOTS_NO_DWARF,C.WAREHOUSE_SLOTS_CLAN,
            dwarf?C.MAX_PVTSTORESELL_SLOTS_DWARF:C.MAX_PVTSTORESELL_SLOTS_OTHER,dwarf?C.MAX_PVTSTOREBUY_SLOTS_DWARF:C.MAX_PVTSTOREBUY_SLOTS_OTHER,C.DWARF_RECIPE_LIMIT,C.COMMON_RECIPE_LIMIT,0,C.INVENTORY_MAXIMUM_QUEST_ITEMS];
    }
    /// <summary>Load, grade and death penalties next to the character's name.</summary>
    internal static byte[] Status(Hero h)=>Status(h.Progress);
    internal static byte[] Status(Progress p,bool charmed=false,HighFiveWorld.Player? who=null)
    {
        var skills=GearSheet.Skills(p).ToArray();int Of(int id)=>skills.Where(s=>s.Id==id).Select(s=>s.Level).DefaultIfEmpty(0).Max();
        return Packet(249,who?.Charges??0,Of(4270),0,0,Of(6209),Of(6213),charmed?1:0,p.DeathPenaltyLevel,who?.Souls??0);
    }
    static readonly int[] Actions = [.. Enumerable.Range(0,74),.. Enumerable.Range(1000,99),.. Enumerable.Range(5000,16)];
    public static IEnumerable<byte[]> Enter(Hero h)
    {
        yield return Info(h);
        yield return Items(h);
        yield return HighFiveWorld.Bookmarks.List(h.Progress);
        yield return Skills(h);
        yield return Shortcuts(h);
        var actions=h.Progress.Shape?.Of(h.Sex==1) is {Actions.Length:>0} form?form.Actions:Actions;
        yield return Extended(ServerPackets.EX_BASIC_ACTION_LIST,actions.Length,actions);
        yield return HighFiveWorld.Henna.Info(h.Progress,h.Profession,HighFiveQuests.Player.Tier(h.Profession));
        yield return Adventure.Journal(h);
        yield return Extended(ServerPackets.EX_ROTATION,h.Id,0);
        yield return Status(h);
        yield return Extended(ServerPackets.EX_STORAGE_MAX_COUNT,Limits(h));
        yield return Packet(117,0);
        yield return Packet(98,(int)SystemMessageId.WELCOME_TO_THE_WORLD_OF_LINEAGE_II,0);
        yield return Packet(199,0);
        yield return Extended(ServerPackets.EX_RECEIVE_SHOW_POST_FRIEND,[h.Progress.Contacts.Count,..h.Progress.Contacts]);
        yield return Packet(121,h.Id,h.X,h.Y,h.Z,0);
        yield return Packet(31);
    }
}
