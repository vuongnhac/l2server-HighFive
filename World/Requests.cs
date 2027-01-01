using HighFiveQuests;
using static Wire;
namespace HighFiveWorld;

/// <summary>Reads the client's item, trade and social requests and hands them to the part of the world that answers them.</summary>
internal static class Requests
{
    /// <summary>What the dead may still do: talk, write and rearrange their windows.</summary>
    internal static bool ForTheDead(ClientPackets op)=>op is ClientPackets.SAY2 or ClientPackets.REQUEST_SEND_FRIEND_MSG or ClientPackets.REQUEST_FRIEND_LIST or ClientPackets.REQUEST_FRIEND_DEL or ClientPackets.REQUEST_BLOCK
        or ClientPackets.REQUEST_SHORT_CUT_REG or ClientPackets.REQUEST_SHORT_CUT_DEL or ClientPackets.REQUEST_MAKE_MACRO or ClientPackets.REQUEST_DELETE_MACRO or ClientPackets.REQUEST_SHOW_MINI_MAP
        or ClientPackets.REQUEST_SKILL_COOL_TIME or ClientPackets.APPEARING or ClientPackets.DLG_ANSWER
        or ClientPackets.SEND_BYPASS_BUILD_CMD or ClientPackets.REQUEST_GM_COMMAND or ClientPackets.REQUEST_GM_LIST or ClientPackets.REQUEST_PETITION or ClientPackets.REQUEST_PETITION_CANCEL or ClientPackets.REQUEST_PETITION_FEEDBACK or ClientPackets.SNOOP_QUIT;
    static T[] Rows<T>(BinaryReader r,int size,Func<T> read,int most=500)
    {
        int count=r.ReadInt32();
        if(count<1||count>most||(long)count*size!=r.BaseStream.Length-r.BaseStream.Position)return [];
        var rows=new T[count];
        for(int i=0;i<count;i++)rows[i]=read();
        return rows;
    }
    static (int,long)[] Counted(BinaryReader r)=>Rows(r,12,()=>(r.ReadInt32(),r.ReadInt64()));
    static Location Point(BinaryReader r)=>new(r.ReadInt32(),r.ReadInt32(),r.ReadInt32());
    static bool Left(BinaryReader r,int bytes)=>r.BaseStream.Length-r.BaseStream.Position>=bytes;
    /// <returns>Null when the request belongs to someone else, false when it was refused.</returns>
    internal static bool? Handle(Player p,ClientPackets op,BinaryReader r)
    {
        switch(op)
        {
            // Items
            case ClientPackets.REQUEST_UN_EQUIP_ITEM:return ItemDesk.Undress(p,r.ReadInt32());
            case ClientPackets.REQUEST_DROP_ITEM:return ItemDesk.Drop(p,r.ReadInt32(),r.ReadInt64(),r.ReadInt32(),r.ReadInt32(),r.ReadInt32());
            case ClientPackets.REQUEST_DESTROY_ITEM:return ItemDesk.Destroy(p,r.ReadInt32(),r.ReadInt64());
            case ClientPackets.REQUEST_CRYSTALLIZE_ITEM:return ItemDesk.Crystallize(p,r.ReadInt32(),r.ReadInt64());
            // Pets
            case ClientPackets.REQUEST_GIVE_ITEM_TO_PET:return PetBag.Give(p,r.ReadInt32(),r.ReadInt64());
            case ClientPackets.REQUEST_GET_ITEM_FROM_PET:return PetBag.Fetch(p,r.ReadInt32(),r.ReadInt64());
            case ClientPackets.REQUEST_PET_USE_ITEM:return PetBag.Use(p,r.ReadInt32());
            case ClientPackets.REQUEST_PET_GET_ITEM:return PetBag.PickUp(p,r.ReadInt32());
            case ClientPackets.REQUEST_CHANGE_PET_NAME:return PetBag.Rename(p,r.Text(64));
            case ClientPackets.DLG_ANSWER:return p.Reply(r.ReadInt32(),r.ReadInt32(),r.ReadInt32());
            case ClientPackets.REQUEST_SHOW_BOARD:return Boards.Follow(p,GeneralConfig.BBS_DEFAULT);
            case ClientPackets.REQUEST_BBS_WRITE:return Boards.Write(p,r.Text(64),r.Text(256),r.Text(256),r.Text(20000),r.Text(20000),r.Text(256));
            // The staff
            case ClientPackets.SEND_BYPASS_BUILD_CMD:return Admin.Run(p,"admin_"+r.Text(256).Trim());
            case ClientPackets.REQUEST_GM_LIST:return Access.List(p);
            case ClientPackets.REQUEST_GM_COMMAND:string subject=r.Text(32);return StaffView.Show(p,subject,r.ReadInt32());
            case ClientPackets.SNOOP_QUIT:return Access.SnoopEnds(p,r.ReadInt32());
            case ClientPackets.REQUEST_PETITION:string plea=r.Text(1024);return Petitions.Submit(p,plea,r.ReadInt32());
            case ClientPackets.REQUEST_PETITION_CANCEL:return Petitions.Cancel(p);
            case ClientPackets.REQUEST_PETITION_FEEDBACK:r.ReadInt32();int rate=r.ReadInt32();return Petitions.Rate(p,rate,r.Text(1024));
            case ClientPackets.OBSERVER_RETURN:return Audience.Leave(p);
            case ClientPackets.REQUEST_ENCHANT_ITEM:return Enchanting.Finish(p,r.ReadInt32());
            // Merchants
            case ClientPackets.REQUEST_SELL_ITEM:int list=r.ReadInt32();return ItemDesk.Sell(p,list,Rows(r,16,()=>(r.ReadInt32(),r.ReadInt32(),r.ReadInt64())));
            case ClientPackets.REQUEST_PREVIEW_ITEM:r.ReadInt32();int shown=r.ReadInt32();return ItemDesk.TryOn(p,shown,Rows(r,4,r.ReadInt32,100));
            // Warehouse and parcels
            case ClientPackets.SEND_WARE_HOUSE_DEPOSIT_LIST:return Depot.Deposit(p,Counted(r));
            case ClientPackets.SEND_WARE_HOUSE_WITH_DRAW_LIST:return Depot.Withdraw(p,Counted(r));
            case ClientPackets.REQUEST_PACKAGE_SENDABLE_ITEM_LIST:return Depot.Sendable(p,r.ReadInt32());
            case ClientPackets.REQUEST_PACKAGE_SEND:int to=r.ReadInt32();return Depot.Send(p,to,Counted(r));
            // Trade
            case ClientPackets.TRADE_REQUEST:return Barter.Request(p,r.ReadInt32());
            case ClientPackets.ANSWER_TRADE_REQUEST:return Barter.Answer(p,r.ReadInt32());
            case ClientPackets.ADD_TRADE_ITEM:r.ReadInt32();return Barter.Add(p,r.ReadInt32(),r.ReadInt64());
            case ClientPackets.TRADE_DONE:return Barter.Finish(p,r.ReadInt32());
            // Private stores
            case ClientPackets.REQUEST_PRIVATE_STORE_MANAGE_SELL:return true;
            case ClientPackets.REQUEST_PRIVATE_STORE_MANAGE_BUY:return Stores.Setup(p,false,false);
            case ClientPackets.SET_PRIVATE_STORE_LIST_SELL:bool package=r.ReadInt32()==1;return Stores.SetSell(p,package,Rows(r,20,()=>(r.ReadInt32(),r.ReadInt64(),r.ReadInt64())));
            case ClientPackets.SET_PRIVATE_STORE_LIST_BUY:
                return Stores.SetBuy(p,Rows(r,40,()=>
                {
                    int id=r.ReadInt32();r.ReadInt32();long count=r.ReadInt64(),price=r.ReadInt64();r.ReadBytes(16);
                    return (id,count,price);
                }));
            case ClientPackets.REQUEST_PRIVATE_STORE_QUIT_SELL or ClientPackets.REQUEST_PRIVATE_STORE_QUIT_BUY:return Stores.Leave(p);
            case ClientPackets.SET_PRIVATE_STORE_MSG_SELL:return Stores.Name(p,Stall.SELL,r.Text(256));
            case ClientPackets.SET_PRIVATE_STORE_MSG_BUY:return Stores.Name(p,Stall.BUY,r.Text(256));
            case ClientPackets.REQUEST_PRIVATE_STORE_BUY:int seller=r.ReadInt32();return Stores.Buy(p,seller,Rows(r,20,()=>(r.ReadInt32(),r.ReadInt64(),r.ReadInt64())));
            case ClientPackets.REQUEST_PRIVATE_STORE_SELL:
                int buyer=r.ReadInt32();
                return Stores.Sell(p,buyer,Rows(r,28,()=>
                {
                    int oid=r.ReadInt32(),id=r.ReadInt32();r.ReadInt32();
                    return (oid,id,r.ReadInt64(),r.ReadInt64());
                }));
            // Crafting
            case ClientPackets.REQUEST_RECIPE_BOOK_OPEN:return Crafting.Open(p,r.ReadInt32()==0);
            case ClientPackets.REQUEST_RECIPE_BOOK_DESTROY:return Crafting.Forget(p,r.ReadInt32());
            case ClientPackets.REQUEST_RECIPE_ITEM_MAKE_INFO:Crafting.Describe(p,r.ReadInt32());return true;
            case ClientPackets.REQUEST_RECIPE_ITEM_MAKE_SELF:return Crafting.MakeOwn(p,r.ReadInt32());
            case ClientPackets.REQUEST_RECIPE_SHOP_MESSAGE_SET:return Stores.Name(p,Stall.CRAFT,r.Text(256));
            case ClientPackets.REQUEST_RECIPE_SHOP_LIST_SET:return Stores.SetCrafts(p,Counted(r));
            case ClientPackets.REQUEST_RECIPE_SHOP_MANAGE_QUIT:return Stores.Leave(p);
            case ClientPackets.REQUEST_RECIPE_SHOP_MAKE_INFO:return Crafting.ShopInfo(p,r.ReadInt32(),r.ReadInt32());
            case ClientPackets.REQUEST_RECIPE_SHOP_MAKE_ITEM:return Crafting.MakeFor(p,r.ReadInt32(),r.ReadInt32());
            case ClientPackets.REQUEST_RECIPE_SHOP_MANAGE_PREV:return Crafting.Back(p,Left(r,4)?r.ReadInt32():0);
            // Symbols
            case ClientPackets.REQUEST_HENNA_ITEM_LIST:return Henna.List(p,true);
            case ClientPackets.REQUEST_HENNA_REMOVE_LIST:return Henna.List(p,false);
            case ClientPackets.REQUEST_HENNA_ITEM_INFO:return Henna.Describe(p,r.ReadInt32(),true);
            case ClientPackets.REQUEST_HENNA_ITEM_REMOVE_INFO:return Henna.Describe(p,r.ReadInt32(),false);
            case ClientPackets.REQUEST_HENNA_EQUIP:return Henna.Draw(p,r.ReadInt32());
            case ClientPackets.REQUEST_HENNA_REMOVE:return Henna.Erase(p,r.ReadInt32());
            // People
            case ClientPackets.REQUEST_FRIEND_INVITE:return Friends.Invite(p,r.Text(64));
            case ClientPackets.REQUEST_ANSWER_FRIEND_INVITE:return Friends.Answer(p,r.ReadInt32());
            case ClientPackets.REQUEST_FRIEND_LIST:return Friends.List(p);
            case ClientPackets.REQUEST_FRIEND_DEL:return Friends.Delete(p,r.Text(64));
            case ClientPackets.REQUEST_SEND_FRIEND_MSG:return Friends.Whisper(p,r.Text(1000),r.Text(64));
            case ClientPackets.REQUEST_BLOCK:int how=r.ReadInt32();return Friends.Ignore(p,how,how is 0 or 1?r.Text(64):"");
            // Party rooms
            case ClientPackets.REQUEST_PARTY_MATCH_CONFIG:r.ReadInt32();return PartyRooms.Open(p,r.ReadInt32(),r.ReadInt32());
            case ClientPackets.REQUEST_PARTY_MATCH_LIST:
                int room=r.ReadInt32(),seats=r.ReadInt32(),least=r.ReadInt32(),most=r.ReadInt32(),loot=r.ReadInt32();return PartyRooms.Arrange(p,room,seats,least,most,loot,r.Text(256));
            case ClientPackets.REQUEST_PARTY_MATCH_DETAIL:return PartyRooms.Enter(p,r.ReadInt32());
            // Boats
            case ClientPackets.REQUEST_GET_ON_VEHICLE:int boat=r.ReadInt32();return Boat.Enter(p,boat,Point(r));
            case ClientPackets.REQUEST_GET_OFF_VEHICLE:int left=r.ReadInt32();return Boat.Leave(p,left,Point(r));
            case ClientPackets.REQUEST_MOVE_TO_LOCATION_IN_VEHICLE:int on=r.ReadInt32();return Boat.Walk(p,on,Point(r),Point(r));
            case ClientPackets.CANNOT_MOVE_ANYMORE_IN_VEHICLE:int still=r.ReadInt32();return Boat.Halt(p,still,Point(r),r.ReadInt32());
            // Windows of the character
            case ClientPackets.REQUEST_SHORT_CUT_REG:return Shortcuts.Register(p,r.ReadInt32(),r.ReadInt32(),r.ReadInt32(),r.ReadInt32(),r.ReadInt32());
            case ClientPackets.REQUEST_SHORT_CUT_DEL:return Shortcuts.Delete(p,r.ReadInt32());
            case ClientPackets.REQUEST_MAKE_MACRO:return Macros.Make(p,r);
            case ClientPackets.REQUEST_DELETE_MACRO:return Macros.Delete(p,r.ReadInt32());
            case ClientPackets.REQUEST_SHOW_MINI_MAP:return ItemUses.Map(p,1665);
            case ClientPackets.REQUEST_SKILL_COOL_TIME:
                p.Post(p.CoolTime());return true;
            case ClientPackets.BYPASS_USER_CMD:return UserCommands.Run(p,r.ReadInt32());
            case ClientPackets.APPEARING:if(p.Arriving)GameWorld.Current.Arrived(p);p.Changed();return true;
            case ClientPackets.START_ROTATING:
                p.broadcastPacket(new RawPacket(Packet((int)ServerPackets.START_ROTATING,p.ObjectId,r.ReadInt32(),r.ReadInt32(),0)));return true;
            case ClientPackets.FINISH_ROTATING:
                p.Heading=r.ReadInt32()&65535;p.broadcastPacket(new RawPacket(Packet((int)ServerPackets.FINISH_ROTATING,p.ObjectId,p.Heading,0)));return true;
            // Nothing in the game asks these questions about a clan war, so there is nothing to answer.
            case ClientPackets.REQUEST_REPLY_START_PLEDGE or ClientPackets.REQUEST_REPLY_STOP_PLEDGE_WAR or ClientPackets.REQUEST_REPLY_SURRENDER_PLEDGE_WAR:return false;
            // The original server reads these two and does nothing.
            case ClientPackets.MOVE_WITH_DELTA:r.ReadInt32();r.ReadInt32();r.ReadInt32();return true;
            case ClientPackets.REQUEST_PLEDGE_EXTENDED_INFO:r.Text(64);return true;
            case ClientPackets.CANNOT_MOVE_ANYMORE:return Extras.Blocked(p,r.ReadInt32(),r.ReadInt32(),r.ReadInt32(),r.ReadInt32());
            case ClientPackets.REQUEST_RECORD_INFO:return Extras.Again(p);
            case ClientPackets.GAME_GUARD_REPLY:byte[] head=r.ReadBytes(4);r.ReadInt32();return Extras.Guarded(p,head,r.ReadBytes(4));
            case ClientPackets.REQUEST_SSQ_STATUS:return SignsWindow.Show(p,r.ReadByte());
            case ClientPackets.REQUEST_SET_CASTLE_SIEGE_TIME:int home=r.ReadInt32(),hour=r.ReadInt32();return CastleManager.getInstance().getCastleById(home)?.getSiege().Choose(p,hour)==true;
            default:return Pledges.Handle(p,op,r);
        }
    }
    static int[] Ids(BinaryReader r)=>Rows(r,4,r.ReadInt32);
    internal static bool? Extended(Player p,ExClientPackets op,BinaryReader r)
    {
        switch(op)
        {
            // Olympiad
            case ExClientPackets.REQUEST_OLYMPIAD_OBSERVER_END:return Audience.Leave(p);
            case ExClientPackets.REQUEST_OLYMPIAD_MATCH_LIST:return p.Watching is {Id:>=0}&&Audience.Refresh(p);
            case ExClientPackets.REQUEST_EX_OLYMPIAD_MATCH_LIST_REFRESH:return Audience.Refresh(p);
            case ExClientPackets.REQUEST_WRITE_HERO_WORDS:return Heroes.Speak(p,r.Text(2000));
            // Enchanting, attributes and augmentation
            case ExClientPackets.REQUEST_EX_TRY_TO_PUT_ENCHANT_TARGET_ITEM:return Enchanting.Lay(p,r.ReadInt32());
            case ExClientPackets.REQUEST_EX_TRY_TO_PUT_ENCHANT_SUPPORT_ITEM:return Enchanting.LaySupport(p,r.ReadInt32(),r.ReadInt32());
            case ExClientPackets.REQUEST_EX_CANCEL_ENCHANT_ITEM:return Enchanting.Cancel(p);
            case ExClientPackets.REQUEST_EX_ENCHANT_ITEM_ATTRIBUTE:return Attributes.Apply(p,r.ReadInt32());
            case ExClientPackets.REQUEST_EX_REMOVE_ITEM_ATTRIBUTE:return Attributes.Remove(p,r.ReadInt32(),r.ReadInt32());
            case ExClientPackets.REQUEST_CONFIRM_TARGET_ITEM:return Augmenting.PutItem(p,r.ReadInt32());
            case ExClientPackets.REQUEST_CONFIRM_REFINER_ITEM:return Augmenting.PutStone(p,r.ReadInt32(),r.ReadInt32());
            case ExClientPackets.REQUEST_CONFIRM_GEMSTONE:return Augmenting.PutGems(p,r.ReadInt32(),r.ReadInt32(),r.ReadInt32(),r.ReadInt64());
            case ExClientPackets.REQUEST_REFINE:return Augmenting.Refine(p,r.ReadInt32(),r.ReadInt32(),r.ReadInt32(),r.ReadInt64());
            case ExClientPackets.REQUEST_CONFIRM_CANCEL_ITEM:return Augmenting.PutCancel(p,r.ReadInt32());
            case ExClientPackets.REQUEST_REFINE_CANCEL:return Augmenting.Cancel(p,r.ReadInt32());
            // Items
            case ExClientPackets.REQUEST_AUTO_SOULSHOT:Shots.Auto(p,r.ReadInt32(),r.ReadInt32());return true;
            case ExClientPackets.REQUEST_REFUND_ITEM:int list=r.ReadInt32();return ItemDesk.TakeBack(p,list,Ids(r));
            case ExClientPackets.REQUEST_BUI_SELL_UI_CLOSE:return true;
            case ExClientPackets.REQUEST_EX_RQ_ITEM_LINK:return Chat.Links.Show(p,r.ReadInt32());
            case ExClientPackets.REQUEST_SAVE_INVENTORY_ORDER:
                int count=Math.Clamp(r.ReadInt32(),0,125);var order=new List<(int Oid,int At)>();
                for(int i=0;i<count&&Left(r,8);i++)order.Add((r.ReadInt32(),r.ReadInt32()));
                p.P.Bag.Settle(order);return true;
            case ExClientPackets.REQUEST_CHANGE_NICKNAME_COLOR:return ItemUses.ColorTitle(p,r.ReadInt32(),r.Text(64),r.ReadInt32());
            case ExClientPackets.REQUEST_RESET_NICKNAME:return ItemUses.PlainTitle(p);
            case ExClientPackets.EX_BOOKMARK_PACKET:return Bookmarks.Request(p,r);
            case ExClientPackets.SET_PRIVATE_STORE_WHOLE_MSG:return Stores.Name(p,Stall.PACKAGE,r.Text(256));
            // Party rooms and sharing
            case ExClientPackets.REQUEST_OUST_FROM_PARTY_ROOM:return PartyRooms.Oust(p,r.ReadInt32());
            case ExClientPackets.REQUEST_DISMISS_PARTY_ROOM:return PartyRooms.Dismiss(p,r.ReadInt32());
            case ExClientPackets.REQUEST_WITHDRAW_PARTY_ROOM:return PartyRooms.Withdraw(p,r.ReadInt32());
            case ExClientPackets.REQUEST_ASK_JOIN_PARTY_ROOM:return PartyRooms.Invite(p,r.Text(64));
            case ExClientPackets.ANSWER_JOIN_PARTY_ROOM:return PartyRooms.Answer(p,r.ReadInt32());
            case ExClientPackets.REQUEST_LIST_PARTY_MATCHING_WAITING_ROOM:r.ReadInt32();return PartyRooms.Seekers(p,r.ReadInt32(),r.ReadInt32(),r.ReadInt32());
            case ExClientPackets.REQUEST_EXIT_PARTY_MATCHING_WAITING_ROOM:return PartyRooms.StopWaiting(p);
            case ExClientPackets.REQUEST_PARTY_LOOT_MODIFICATION:return PartyLoot.Ask(p,r.ReadInt32());
            case ExClientPackets.ANSWER_PARTY_LOOT_MODIFICATION:return PartyLoot.Answer(p,r.ReadInt32());
            // Airships
            case ExClientPackets.MOVE_TO_LOCATION_IN_AIR_SHIP:int ship=r.ReadInt32();return AirShip.Walk(p,ship,Point(r),Point(r));
            case ExClientPackets.MOVE_TO_LOCATION_AIR_SHIP:int helm=r.ReadInt32(),first=r.ReadInt32();return ClanAirShip.Command(p,helm,first,Left(r,4)?r.ReadInt32():0);
            // Duels
            case ExClientPackets.REQUEST_DUEL_START:string foe=r.Text(64);return Duels.Challenge(p,foe,r.ReadInt32()==1);
            case ExClientPackets.REQUEST_DUAL_ANSWER_START:bool teams=r.ReadInt32()==1;r.ReadInt32();return Duels.Answer(p,teams,r.ReadInt32());
            case ExClientPackets.REQUEST_DUEL_SURRENDER:return Duels.Surrender(p);
            // Skill enchantment
            case ExClientPackets.REQUEST_EX_ENCHANT_SKILL_INFO:return SkillEnchanting.Show(p,r.ReadInt32(),r.ReadInt32());
            case ExClientPackets.REQUEST_EX_ENCHANT_SKILL_INFO_DETAIL:return SkillEnchanting.Price(p,r.ReadInt32(),r.ReadInt32(),r.ReadInt32());
            case ExClientPackets.REQUEST_EX_ENCHANT_SKILL:return SkillEnchanting.Enchant(p,r.ReadInt32(),r.ReadInt32(),false);
            case ExClientPackets.REQUEST_EX_ENCHANT_SKILL_SAFE:return SkillEnchanting.Enchant(p,r.ReadInt32(),r.ReadInt32(),true);
            case ExClientPackets.REQUEST_EX_ENCHANT_SKILL_UNTRAIN:return SkillEnchanting.Untrain(p,r.ReadInt32(),r.ReadInt32());
            case ExClientPackets.REQUEST_EX_ENCHANT_SKILL_ROUTE_CHANGE:return SkillEnchanting.Change(p,r.ReadInt32(),r.ReadInt32());
            // Mail
            case ExClientPackets.REQUEST_POST_ITEM_LIST or ExClientPackets.REQUEST_SEND_POST or ExClientPackets.REQUEST_RECEIVED_POST_LIST or ExClientPackets.REQUEST_DELETE_RECEIVED_POST or ExClientPackets.REQUEST_RECEIVED_POST or ExClientPackets.REQUEST_POST_ATTACHMENT
                or ExClientPackets.REQUEST_REJECT_POST_ATTACHMENT or ExClientPackets.REQUEST_SENT_POST_LIST or ExClientPackets.REQUEST_DELETE_SENT_POST or ExClientPackets.REQUEST_SENT_POST or ExClientPackets.REQUEST_CANCEL_SENT_POST or ExClientPackets.REQUEST_EX_ADD_POST_FRIEND_FOR_POST_BOX or ExClientPackets.REQUEST_EX_DELETE_POST_FRIEND_FOR_POST_BOX or ExClientPackets.REQUEST_EX_SHOW_POST_FRIEND_FOR_POST_BOX when !GeneralConfig.ALLOW_MAIL:return false;
            case ExClientPackets.REQUEST_POST_ITEM_LIST or ExClientPackets.REQUEST_POST_ATTACHMENT or ExClientPackets.REQUEST_REJECT_POST_ATTACHMENT or ExClientPackets.REQUEST_CANCEL_SENT_POST when !GeneralConfig.ALLOW_ATTACHMENTS:return false;
            case ExClientPackets.REQUEST_POST_ITEM_LIST:return Mail.Choices(p);
            case ExClientPackets.REQUEST_SEND_POST:
                string to=r.Text(64);bool paid=r.ReadInt32()!=0;string subject=r.Text(256),text=r.Text(8000);int goods=r.ReadInt32();
                if(goods<0||goods>16||goods*12L+8!=r.BaseStream.Length-r.BaseStream.Position)return false;
                var rows=new (int,long)[goods];
                for(int i=0;i<goods;i++)rows[i]=(r.ReadInt32(),r.ReadInt64());
                return Mail.Send(p,to,paid,subject,text,rows,r.ReadInt64());
            case ExClientPackets.REQUEST_RECEIVED_POST_LIST:return Mail.Received(p);
            case ExClientPackets.REQUEST_DELETE_RECEIVED_POST:return Mail.Delete(p,Ids(r),true);
            case ExClientPackets.REQUEST_RECEIVED_POST:return Mail.Open(p,r.ReadInt32());
            case ExClientPackets.REQUEST_POST_ATTACHMENT:return Mail.Take(p,r.ReadInt32());
            case ExClientPackets.REQUEST_REJECT_POST_ATTACHMENT:return Mail.Reject(p,r.ReadInt32());
            case ExClientPackets.REQUEST_SENT_POST_LIST:return Mail.Sent(p);
            case ExClientPackets.REQUEST_DELETE_SENT_POST:return Mail.Delete(p,Ids(r),false);
            case ExClientPackets.REQUEST_SENT_POST:return Mail.OpenSent(p,r.ReadInt32());
            case ExClientPackets.REQUEST_CANCEL_SENT_POST:return Mail.Cancel(p,r.ReadInt32());
            case ExClientPackets.REQUEST_EX_ADD_POST_FRIEND_FOR_POST_BOX:return Mail.AddContact(p,r.Text(64));
            case ExClientPackets.REQUEST_EX_DELETE_POST_FRIEND_FOR_POST_BOX:return Mail.RemoveContact(p,r.Text(64));
            case ExClientPackets.REQUEST_EX_SHOW_POST_FRIEND_FOR_POST_BOX:return Mail.Contacts(p);
            case ExClientPackets.REQUEST_EX_FRIEND_LIST_FOR_POST_BOX:return Friends.ForMail(p);
            // The character and its surroundings
            case ExClientPackets.ANSWER_COUPLE_ACTION:return Gestures.Answer(p,r.ReadInt32(),r.ReadInt32(),r.ReadInt32());
            case ExClientPackets.REQUEST_DISPEL:
                int who=r.ReadInt32();var buff=SkillData.getInstance().getSkill(r.ReadInt32(),r.ReadInt32());
                if(buff==null||!buff.Cancellable||buff.Dance&&!PlayerConfig.DANCE_CANCEL_BUFF)return false;
                if(who==p.ObjectId)p.stopSkillEffects(SkillFinishType.REMOVED,buff.getId());else if(p.getSummon() is {} pet&&pet.ObjectId==who)pet.stopSkillEffects(SkillFinishType.REMOVED,buff.getId());
                return true;
            case ExClientPackets.REQUEST_CHANGE_PARTY_LEADER:return Leader(p,r.Text(64));
            case ExClientPackets.REQUEST_ALL_CASTLE_INFO:
                var castles=CastleManager.getInstance().getCastles().OrderBy(c=>c.getResidenceId()).ToArray();
                p.Post(WorldPackets.Extended(ServerPackets.EX_SHOW_CASTLE_INFO,[castles.Length,..castles.SelectMany(c=>new object[]{c.getResidenceId(),c.getOwner()?.Name??"",c.getTaxPercent(),c.Inner.getSiege().NextUnix})]));return true;
            case ExClientPackets.REQUEST_ALL_FORTRESS_INFO:
                var forts=FortManager.getInstance().getForts().OrderBy(f=>f.getResidenceId()).ToArray();
                p.Post(WorldPackets.Extended(ServerPackets.EX_SHOW_FORTRESS_INFO,[forts.Length,..forts.SelectMany(f=>new object[]{f.getResidenceId(),f.getOwnerClan()?.Name??"",f.getSiege().isInProgress()?1:0,f.getOwnedTime()})]));return true;
            case ExClientPackets.REQUEST_ALL_AGIT_INGO:
                var halls=ClanHallTable.getInstance().getAuctionable().ToArray();
                p.Post(WorldPackets.Extended(ServerPackets.EX_SHOW_AGIT_INFO,[halls.Length,..halls.SelectMany(h=>new object[]{h.getId(),h.getOwner()?.Name??"",h.getOwner()?.getLeaderName()??"",h.getGrade()<1?1:0})]));return true;
            // Fame, auctions and the shop
            case ExClientPackets.REQUEST_NEW_VOTE_SYSTEM:return Esteem.Vote(p,r.ReadInt32());
            case ExClientPackets.REQUEST_GET_BOSS_RECORD:return RaidFame.Show(p);
            case ExClientPackets.REQUEST_BID_ITEM_AUCTION:int broker=r.ReadInt32();return ItemAuctions.Own.Bid(p,broker,r.ReadInt64());
            case ExClientPackets.REQUEST_INFO_ITEM_AUCTION:return ItemAuctions.Own.Show(p,r.ReadInt32(),true);
            case ExClientPackets.REQUEST_BR_GAME_POINT:return PrimeShop.Balance(p);
            case ExClientPackets.REQUEST_BR_PRODUCT_LIST:return PrimeShop.List(p);
            case ExClientPackets.REQUEST_BR_PRODUCT_INFO:return PrimeShop.Describe(p,r.ReadInt32());
            case ExClientPackets.REQUEST_BR_BUI_PRODUCT:return PrimeShop.Buy(p,r.ReadInt32(),r.ReadInt32());
            case ExClientPackets.REQUEST_BR_RECENT_PRODUCT_LIST:return PrimeShop.Recent(p);
            // No event of this kind runs, so nobody has points in one.
            case ExClientPackets.BR_EVENT_RANKER_LIST:int fair=r.ReadInt32(),day=r.ReadInt32();r.ReadInt32();p.Post(Packets.ExBrLoadEventTopRankers(fair,day,0,0,0));return true;
            case ExClientPackets.REQUEST_WITHDRAW_PREMIUM_ITEM:return Extras.Unwrap(p,r.ReadInt32(),r.ReadInt32(),r.ReadInt64());
            // Maps
            case ExClientPackets.REQUEST_FORTRESS_SIEGE_INFO:return Extras.Fortresses(p);
            case ExClientPackets.REQUEST_FORTRESS_MAP_INFO:return Extras.Fortress(p,r.ReadInt32());
            case ExClientPackets.REQUEST_SEED_PHASE:return Extras.SeedMap(p);
            case ExClientPackets.REQUEST_CURSED_WEAPON_LIST:return Extras.CursedWeapons(p);
            // Only weapons somebody carries or dropped are shown, and none ever appears here.
            case ExClientPackets.REQUEST_CURSED_WEAPON_LOCATION:return Curses.Places(p);
            // Skills, films and the client
            case ExClientPackets.REQUEST_EX_MAGIC_SKILL_USE_GROUND:
                int gx=r.ReadInt32(),gy=r.ReadInt32(),gz=r.ReadInt32(),thrown=r.ReadInt32();return Extras.Throw(p,gx,gy,gz,thrown,r.ReadInt32()!=0);
            case ExClientPackets.END_SCENE_PLAYER:return Extras.FilmOver(p,r.ReadInt32());
            case ExClientPackets.REQUEST_HARDWARE_INFO:return Extras.Hardware(p,r);
            case ExClientPackets.REQUEST_EX_FISH_RANKING:return FishingContest.Own.Standing(p);
            // The original server only writes these two down.
            case ExClientPackets.REQUEST_EX_CHANGE_NAME:int kind=r.ReadInt32();return Extras.Noted(p,$"asks to change a name ({kind}): {r.Text(64)}");
            case ExClientPackets.REQUEST_PCCAFE_COUPON_USE:return Extras.Noted(p,"uses the coupon "+r.Text(64));
            default:return Pledges.Extended(p,op,r);
        }
    }
    static bool Leader(Player p,string name)
    {
        if(p.Q.Group is not {} party)return false;
        var next=party.Members.Find(m=>m.Name.Equals(name,StringComparison.OrdinalIgnoreCase));
        if(!party.isLeader(p.Q)){if(next!=null)p.sendPacket(SystemMessageId.ONLY_THE_LEADER_OF_THE_PARTY_CAN_TRANSFER_PARTY_LEADERSHIP_TO_ANOTHER_PLAYER);return false;}
        if(next==null){p.sendPacket(SystemMessageId.YOU_MAY_ONLY_TRANSFER_PARTY_LEADERSHIP_TO_ANOTHER_MEMBER_OF_THE_PARTY);return false;}
        if(next==p.Q){p.sendPacket(SystemMessageId.SLOW_DOWN_YOU_ARE_ALREADY_THE_PARTY_LEADER);return false;}
        party.Lead(next);return true;
    }
}
