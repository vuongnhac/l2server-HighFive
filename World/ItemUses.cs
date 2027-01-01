using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>What happens when an item is used (handlers/items). Items that simply cast a skill are in <see cref="ItemHandler"/>.</summary>
internal static class ItemUses
{
    /// <summary>The use for a handler name, or null when nothing on this server answers to it.</summary>
    internal static Func<Player,ItemStack,bool>? Find(string? handler)=>handler switch
    {
        "Recipes"=>Crafting.Learn,"EnchantScrolls"=>Enchanting.Begin,"EnchantAttribute"=>Attributes.Begin,"ExtractableItems"=>Unpack,
        "SoulShots"=>(p,i)=>Shots.Load(p,i,Shots.SOUL),"SpiritShot"=>(p,i)=>Shots.Load(p,i,Shots.SPIRIT),"BlessedSpiritShot"=>(p,i)=>Shots.Load(p,i,Shots.BLESSED),"FishShots"=>(p,i)=>Shots.Load(p,i,Shots.FISH),
        "BeastSoulShot" or "BeastSpiritShot"=>BeastShots.Load,
        "Book"=>(p,i)=>Read(p,i,"help"),"Bypass"=>(p,i)=>Read(p,i,"item"),
        "RollingDice"=>Dice,"CharmOfCourage"=>Charm,"Seed"=>Sow,"Harvester"=>Harvest,"Disguise"=>Disguise,"TeleportBookmark"=>Bookmarks.Extend,
        "NicknameColor"=>(p,i)=>{p.Post(WorldPackets.Extended(ServerPackets.EX_REQUEST_CHANGE_NICKNAME_COLOR,i.Oid));return true;},
        "Maps"=>(p,i)=>Map(p,i.Id),"SevenSignsRecord"=>(p,_)=>SignsWindow.Show(p,1),
        "Calculator"=>(p,i)=>{p.Post(Packet((int)ServerPackets.SHOW_CALC,i.Id));return true;},
        "SpecialXMas"=>(p,i)=>{p.Post(Packet((int)ServerPackets.SHOW_XMAS_SEAL,i.Id));return true;},
        "PetFood"=>PetFood.Use,"MercTicket"=>Mercenaries.Post,"SummonItems"=>PetCalls.Use,
        _=>null
    };
    static bool No(Player p,M id){p.sendPacket(id);return false;}
    static bool Unsuitable(Player p,ItemStack i){p.sendPacket(new SystemMessage(M.S1_CANNOT_BE_USED_DUE_TO_UNSUITABLE_TERMS).addItemName(i.Id));return false;}
    internal static bool Map(Player p,int id){p.Post(Packet((int)ServerPackets.SHOW_MINIMAP,id,(byte)GameWorld.Current.Signs.getCurrentPeriod()));return true;}

    /// <summary>Opens a pack. Every kind of content has its own chance.</summary>
    static bool Unpack(Player p,ItemStack pack)
    {
        if(pack.T is not {Contents.Length:>0} t)return false;
        if(!p.isInventoryUnder80(false)){p.sendMessage("You've exceeded the limit and cannot retrieve the item. Please check your limit in the inventory.");return false;}
        if(p.P.Bag.Take(pack,1)==null)return false;
        bool any=false;
        foreach(var c in t.Contents)
        {
            if(Rnd.get(100000)>(int)(c.Chance*1000))continue;
            long least=(long)(c.Min*RatesConfig.RATE_EXTRACTABLE),most=(long)(c.Max*RatesConfig.RATE_EXTRACTABLE),count=most>least?Random.Shared.NextInt64(least,most+1):most;
            if(count<=0)continue;
            if(c.Id==CafePoints.ITEM){any=true;CafePoints.Change(p,count,1);p.sendMessage($"You earned {count} PC Point(s).");continue;}
            any=true;p.P.Bag.Add(c.Id,count);
            p.sendPacket(count>1?new SystemMessage(M.YOU_HAVE_OBTAINED_S2_S1).addItemName(c.Id).addLong(count):new SystemMessage(M.YOU_HAVE_OBTAINED_S1).addItemName(c.Id));
        }
        if(!any)p.sendPacket(M.THERE_WAS_NOTHING_FOUND_INSIDE);
        p.Changed();return true;
    }
    /// <summary>Further pages of the help book: "file" or "file#item".</summary>
    internal static void Help(Player p,string page)
    {
        var parts=page.Trim().Split(' ')[0].Split('#');
        if(parts[0].Length==0||parts[0].Contains(".."))return;
        var html=new NpcHtmlMessage(0,"",parts.Length>1&&int.TryParse(parts[1],out int item)?item:0);
        html.setFile(p,"data/html/help/"+parts[0]);p.sendPacket(html);
    }
    static bool Read(Player p,ItemStack i,string shelf)
    {
        string path=$"data/html/{shelf}/{i.Id}.htm";var page=new NpcHtmlMessage(0,"",i.Id);
        page.setFile(p,path);page.replace("%itemId%",i.Oid);p.sendPacket(page);return true;
    }
    static bool Dice(Player p,ItemStack i)
    {
        if(p.InOlympiad)return No(p,M.YOU_CANNOT_USE_THAT_ITEM_IN_A_GRAND_OLYMPIAD_MATCH);
        if(GameWorld.Now<p.Desk.NextDice)return No(p,M.YOU_MAY_NOT_THROW_THE_DICE_AT_THIS_TIME_TRY_AGAIN_LATER);
        p.Desk.NextDice=GameWorld.Now+4200;
        int number=Rnd.get(1,6);double angle=LocationUtil.convertHeadingToDegree(p.Heading)*Math.PI/180;
        p.broadcastPacket(new RawPacket(Packet((int)ServerPackets.DICE,p.ObjectId,i.Id,number,p.X+(int)(Math.Cos(angle)*40),p.Y+(int)(Math.Sin(angle)*40),p.Z)));
        var said=new SystemMessage(M.C1_HAS_ROLLED_A_S2).addString(p.getName()).addInt(number);
        p.sendPacket(said);
        if(p.isInsideZone(ZoneId.PEACE))foreach(var o in World.getVisibleObjectsInRange<Player>(p,2000))o.sendPacket(said);
        else if(p.Q.Group is {} party)foreach(var m in party.Members)if(m!=p.Q)m.Post(said.Encode());
        return true;
    }
    static bool Charm(Player p,ItemStack i)
    {
        int bracket=p.getLevel() switch{<20=>0,<40=>1,<52=>2,<61=>3,<76=>4,_=>5};
        if((i.T?.GradeLevel??0)<bracket)return Unsuitable(p,i);
        if(p.P.Bag.Take(i,1)==null)return false;
        const int LASTS=1200000;
        p.Desk.CharmUntil=GameWorld.Now+LASTS;Status(p);
        ThreadPool.schedule(()=>{if(p.Present&&GameWorld.Now>=p.Desk.CharmUntil)Status(p);},LASTS);
        p.Changed();return true;
    }
    static void Status(Player p)=>p.Post(WorldPackets.Status(p.P,p.Desk.CharmUntil>GameWorld.Now));
    static bool Disguise(Player p,ItemStack i)
    {
        var war=TerritoryWarManager.getInstance();int side=war.SideOf(p);
        if(side==0)return No(p,M.THE_TERRITORY_WAR_EXCLUSIVE_DISGUISE_AND_TRANSFORMATION_CAN_BE_USED_20_MINUTES_BEFORE_THE_START_OF_THE_TERRITORY_WAR_TO_10_MINUTES_AFTER_ITS_END);
        if(side!=i.Id-13596)return No(p,M.THE_DISGUISE_SCROLL_CANNOT_BE_USED_BECAUSE_IT_IS_MEANT_FOR_USE_IN_A_DIFFERENT_TERRITORY);
        if(p.getClan()?.Castle>0)return No(p,M.A_TERRITORY_OWNING_CLAN_MEMBER_CANNOT_USE_A_DISGUISE_SCROLL);
        if(p.P.Bag.Take(i,1)==null)return false;
        war.Disguise(p);p.Changed();return true;
    }

    // Manor
    static bool Sow(Player p,ItemStack i)
    {
        if(p.Target is not Npc n)return No(p,M.INVALID_TARGET);
        if(!n.isMonster()||n.isRaid()||n.T.Kind=="Chest")return No(p,M.THE_TARGET_IS_UNAVAILABLE_FOR_SEEDING);
        if(n.isDead())return No(p,M.INVALID_TARGET);
        if(n.Sown||CastleManorManager.getInstance().getSeed(i.Id) is not {} seed)return false;
        if(n.getCastle().getResidenceId()!=seed.getCastleId())return No(p,M.THIS_SEED_MAY_NOT_BE_SOWN_HERE);
        n.Seed=seed;n.Seeder=p.ObjectId;
        return CastAll(p,i);
    }
    static bool Harvest(Player p,ItemStack i)=>p.Target is Npc n&&n.isMonster()&&n.isDead()?CastAll(p,i):No(p,M.INVALID_TARGET);
    static bool CastAll(Player p,ItemStack i){bool any=false;foreach(var s in i.T!.Skills)any|=SkillCaster.Cast(p,s.getSkill());return any;}
    static int Falling(int chance,int apart)=>apart>5?chance-5*(apart-5):chance;
    /// <summary>The seed takes root, or not. It is used up either way.</summary>
    internal static void Sowing(Player p,Npc n)
    {
        if(n.isDead()||!n.T.CanBeSown||n.Sown||n.Seeder!=p.ObjectId||n.Seed is not {} seed||!p.destroyItemByItemId(ItemProcessType.FEE,seed.getSeedId(),1,n,false))return;
        int chance=seed.isAlternative()?20:90,level=n.getLevel();
        if(level<seed.getLevel()-5)chance-=5*(seed.getLevel()-5-level);
        if(level>seed.getLevel()+5)chance-=5*(level-seed.getLevel()-5);
        bool grown=Rnd.get(99)<Math.Max(1,Falling(chance,Math.Abs(p.getLevel()-level)));
        if(grown)
        {
            p.sendPacket(new PlaySound(QuestSound.ITEMSOUND_QUEST_ITEMGET));n.Sown=true;
            // Beasts with strong growth skills bear more fruit.
            long fruit=1;foreach(var (id,_) in n.T.SkillRows)if(id is >=4303 and <=4310)fruit*=id-4301;
            n.Crop=(seed.getCropId(),(fruit+Math.Max(0,level-seed.getLevel()-5))*RatesConfig.RATE_DROP_MANOR);
        }
        var said=new SystemMessage(grown?M.THE_SEED_WAS_SUCCESSFULLY_SOWN:M.THE_SEED_WAS_NOT_SOWN);
        if(p.Q.Group is {} party)foreach(var m in party.Members)m.Post(said.Encode());else p.sendPacket(said);
        n.getAI().setIntentionIdle();
    }
    internal static void Harvesting(Player p,Npc n)
    {
        if(!n.isDead())return;
        if(n.Seeder!=p.ObjectId){p.sendPacket(M.YOU_ARE_NOT_AUTHORIZED_TO_HARVEST);return;}
        if(!n.Sown){p.sendPacket(M.THE_HARVEST_FAILED_BECAUSE_THE_SEED_WAS_NOT_SOWN);return;}
        if(Rnd.get(99)>=Math.Max(1,Falling(100,Math.Abs(p.getLevel()-n.getLevel())))){p.sendPacket(M.THE_HARVEST_HAS_FAILED);return;}
        if(n.Crop is not {} crop)return;
        n.Crop=null;p.P.Bag.Add(crop.Id,crop.Count);p.Changed();
        p.sendPacket(crop.Count==1?new SystemMessage(M.YOU_HAVE_OBTAINED_S1).addItemName(crop.Id):new SystemMessage(M.YOU_HAVE_OBTAINED_S2_S1).addItemName(crop.Id).addLong(crop.Count));
        if(p.Q.Group is not {} party)return;
        var told=crop.Count==1?new SystemMessage(M.C1_HARVESTED_S2).addString(p.getName()).addItemName(crop.Id):new SystemMessage(M.C1_HARVESTED_S3_S2_S).addString(p.getName()).addLong(crop.Count).addItemName(crop.Id);
        foreach(var m in party.Members)if(m!=p.Q)m.Post(told.Encode());
    }

    // Titles in color
    static readonly int[] colors=[0x9393FF,0x7C49FC,0x97F8FC,0xFA9AEE,0xFF5D93,0x00FCA0,0xA0A601,0x7898AF,0x486295,0x999999];
    internal static bool ColorTitle(Player p,int color,string title,int oid)
    {
        if((uint)color>=colors.Length||title.Length>16||p.P.Bag.Find(oid) is not {} item||item.T?.getHandlerName()!="NicknameColor"||p.P.Bag.Take(item,1)==null)return false;
        p.P.Title=title;p.P.TitleColor=colors[color];p.Changed();return true;
    }
    internal static bool PlainTitle(Player p){p.P.Title="";p.P.TitleColor=0xFFFF77;p.Changed();return true;}
}
/// <summary>"My Teleports": places a character has marked and can return to with a scroll.</summary>
internal static class Bookmarks
{
    const int SCROLL=13016,SKILL=2588,MOST=9,NAME=50;
    static bool No(Player p,M id){p.sendPacket(id);return false;}
    internal static byte[] List(Progress p)=>WorldPackets.Extended(ServerPackets.EX_GET_BOOKMARK_INFO,[0,p.BookmarkSlots,p.Bookmarks.Count,..p.Bookmarks.SelectMany(b=>new object[]{b.Id,b.X,b.Y,b.Z,b.Name,b.Icon,b.Tag})]);
    static bool Send(Player p){p.Post(List(p.P));return true;}
    /// <summary>The spellbook that makes room for three more places.</summary>
    internal static bool Extend(Player p,ItemStack book)
    {
        if(p.P.BookmarkSlots>=MOST)return No(p,M.YOUR_NUMBER_OF_MY_TELEPORTS_SLOTS_HAS_REACHED_ITS_MAXIMUM_LIMIT);
        if(p.P.Bag.Take(book,1)==null)return false;
        p.P.BookmarkSlots+=3;p.sendPacket(M.THE_NUMBER_OF_MY_TELEPORTS_SLOTS_HAS_BEEN_INCREASED);
        p.sendPacket(new SystemMessage(M.S1_HAS_DISAPPEARED).addItemName(book.Id));Send(p);p.Changed();return true;
    }
    static M? Prevents(Player p,bool marking)
    {
        if(p.isInCombat())return M.YOU_CANNOT_USE_MY_TELEPORTS_DURING_A_BATTLE;
        if(p.getSiegeState()!=0)return M.YOU_CANNOT_USE_MY_TELEPORTS_WHILE_PARTICIPATING_A_LARGE_SCALE_BATTLE_SUCH_AS_A_CASTLE_SIEGE_FORTRESS_SIEGE_OR_HIDEOUT_SIEGE;
        if(p.isFlying())return M.YOU_CANNOT_USE_MY_TELEPORTS_WHILE_FLYING;
        if(p.isParalyzed())return M.YOU_CANNOT_USE_MY_TELEPORTS_WHILE_YOU_ARE_IN_A_PETRIFIED_OR_PARALYZED_STATE;
        if(p.isDead())return M.YOU_CANNOT_USE_MY_TELEPORTS_WHILE_YOU_ARE_DEAD;
        if(marking&&(p.P.InSevenSignsDungeon||Rift.Journey(p)!=null))return M.YOU_CANNOT_USE_MY_TELEPORTS_TO_REACH_THIS_AREA;
        if(p.isInsideZone(ZoneId.WATER))return M.YOU_CANNOT_USE_MY_TELEPORTS_UNDERWATER;
        ZoneId[] closed=[ZoneId.SIEGE,ZoneId.CLAN_HALL,ZoneId.JAIL,ZoneId.CASTLE,ZoneId.NO_SUMMON_FRIEND,ZoneId.FORT];
        if(marking&&(closed.Any(p.isInsideZone)||p.InstanceId!=0))return M.YOU_CANNOT_USE_MY_TELEPORTS_TO_REACH_THIS_AREA;
        if(p.isInsideZone(ZoneId.NO_BOOKMARK))return marking?M.YOU_CANNOT_USE_MY_TELEPORTS_TO_REACH_THIS_AREA:M.YOU_CANNOT_USE_MY_TELEPORTS_IN_THIS_AREA;
        return null;
    }
    internal static bool Request(Player p,BinaryReader r)
    {
        switch(r.ReadInt32())
        {
            case 0:return Send(p);
            case 1:
                string name=r.Text(256);int icon=r.ReadInt32();string tag=r.Text(256);
                if(name.Length>NAME||tag.Length>NAME)return false;
                if(Prevents(p,true) is {} why)return No(p,why);
                if(p.P.Bookmarks.Count>=p.P.BookmarkSlots)return No(p,M.YOU_HAVE_NO_SPACE_TO_SAVE_THE_TELEPORT_LOCATION);
                if(GeneralConfig.BOOKMARK_CONSUME_ITEM_ID is >0 and var flag&&!p.destroyItemByItemId(ItemProcessType.FEE,flag,1,p,false))
                    return No(p,flag==20033?M.YOU_CANNOT_BOOKMARK_THIS_LOCATION_BECAUSE_YOU_DO_NOT_HAVE_A_MY_TELEPORT_FLAG:M.INCORRECT_ITEM_COUNT_2);
                p.P.Bookmarks.Add(new(Enumerable.Range(1,MOST).First(n=>!p.P.Bookmarks.Exists(b=>b.Id==n)),p.X,p.Y,p.Z,icon,tag,name));
                return Send(p);
            case 2:
                int id=r.ReadInt32();name=r.Text(256);icon=r.ReadInt32();tag=r.Text(256);
                if(name.Length>NAME||tag.Length>NAME||p.P.Bookmarks.FindIndex(b=>b.Id==id) is not (>=0 and var at))return false;
                p.P.Bookmarks[at]=p.P.Bookmarks[at] with {Icon=icon,Tag=tag,Name=name};return Send(p);
            case 3:
                int gone=r.ReadInt32();
                return p.P.Bookmarks.RemoveAll(b=>b.Id==gone)>0&&Send(p);
            case 4:
                int to=r.ReadInt32();
                if(Prevents(p,false) is {} not)return No(p,not);
                if(!p.P.Bookmarks.Exists(b=>b.Id==to))return false;
                if(!p.P.Bag.ContainsKey(SCROLL))return No(p,M.YOU_CANNOT_TELEPORT_BECAUSE_YOU_DO_NOT_HAVE_A_TELEPORT_ITEM);
                p.Desk.Bookmark=to;return SkillCaster.Cast(p,SkillData.getInstance().getSkill(SKILL,1)!);
            default:return false;
        }
    }
    /// <summary>The end of the teleport spell.</summary>
    internal static void Go(Player p)
    {
        int id=p.Desk.Bookmark;p.Desk.Bookmark=0;
        if(p.P.Bookmarks.Find(b=>b.Id==id) is not {} mark)return;
        if(Prevents(p,false) is {} why){p.sendPacket(why);return;}
        if(!p.destroyItemByItemId(ItemProcessType.FEE,SCROLL,1,p,false)){p.sendPacket(M.YOU_CANNOT_TELEPORT_BECAUSE_YOU_DO_NOT_HAVE_A_TELEPORT_ITEM);return;}
        p.sendPacket(new SystemMessage(M.S1_HAS_DISAPPEARED).addItemName(SCROLL));
        p.teleToLocation(mark.X,mark.Y,mark.Z,p.Heading,0);Send(p);
    }
}
