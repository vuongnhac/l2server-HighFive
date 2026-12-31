using HighFiveWorld;
using System.Text;
using System.Text.Json;
using M=SystemMessageId;
using Location=HighFiveWorld.Location;

internal static partial class WorldPortChecks
{
    static readonly DateTime Noon=new(2026,12,15,12,0,0);
    static TestWorld Dated(DateTime at,WorldSave? save=null)=>new(_=>false,save,new DateTimeOffset(at));
    static WorldSave Copy(WorldSave s)=>JsonSerializer.Deserialize<WorldSave>(JsonSerializer.Serialize(s))!;
    static bool ObeyedEx(Seat s,ExClientPackets op,params object[] body){s.Packets.Clear();return s.SendEx(op,body)&&!s.Got(ServerPackets.ACTION_FAIL);}
    static void Extra()
    {
        Add("Esteem","a recommendation moves one point, and every refusal has its reason",()=>
        {
            var t=TestWorld.With();var s=Two(t,20);var (a,b)=(s[0],s[1]);bool Vote(int id)=>ObeyedEx(a,ExClientPackets.REQUEST_NEW_VOTE_SYSTEM,id);
            Check(a.GotEx(ServerPackets.EX_VOTE_SYSTEM_INFO),"told on arrival");Same("20,0,",string.Join(',',Ints(LastEx(a,ServerPackets.EX_VOTE_SYSTEM_INFO),0).Take(2))+",","starts with twenty");
            Check(!Vote(b.World.ObjectId)&&Said(a,M.SELECT_TARGET),"no target");
            a.World.setTarget(a.World);Check(!Vote(a.World.ObjectId)&&Said(a,M.YOU_CANNOT_RECOMMEND_YOURSELF),"not oneself");
            var wolf=Put(t,20120,Giran,60);a.World.setTarget(wolf);Check(!Vote(wolf.ObjectId)&&Said(a,M.THAT_IS_AN_INCORRECT_TARGET),"not a monster");
            a.World.setTarget(b.World);b.Packets.Clear();Check(Vote(b.World.ObjectId)&&Said(a,M.YOU_HAVE_RECOMMENDED_C1_YOU_HAVE_S2_RECOMMENDATIONS_LEFT),"given");b.Turn();
            Same((19,1),(a.World.P.EsteemLeft,b.World.P.Esteem),"moved");Check(Said(b,M.YOU_HAVE_BEEN_RECOMMENDED_BY_C1),"the other knows");
            var info=Ints(LastEx(b,ServerPackets.EX_VOTE_SYSTEM_INFO),0);Check(info[1]==1&&info[2]is >3500 and <=3600&&info[3]==12&&info[4]==0,"bonus of level 20: "+string.Join(',',info));
            b.World.P.Esteem=255;Check(!Vote(b.World.ObjectId)&&Said(a,M.YOUR_SELECTED_TARGET_CAN_NO_LONGER_RECEIVE_A_RECOMMENDATION),"full");
            a.World.P.EsteemLeft=0;Check(!Vote(b.World.ObjectId)&&Said(a,M.YOU_ARE_OUT_OF_RECOMMENDATIONS_TRY_AGAIN_LATER),"none left");Same(255,b.World.P.Esteem,"unchanged");
        });
        Add("Esteem","the bonus is paid on experience for an hour, and stops with the hourglass",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",20,Giran);Pass(t,500,a);var p=a.World;
            Same(1000L,Rewards.Divide(p,1000,100).Xp,"nothing without recommendations");p.P.Esteem=35;Same((1500L,150L),Rewards.Divide(p,1000,100),"fourth step at level 20");p.P.Esteem=5;Same(1120L,Rewards.Divide(p,1000,100).Xp,"first step");
            t.Run(1_000_000,5000);a.Quit();Check(p.P.EsteemTime is >2_500_000 and <2_650_000,"the rest is kept: "+p.P.EsteemTime);
            var back=new Seat(t,"Anna",20,Giran,0,a.Hero);t.Run(2_700_000,5000);back.Turn();Same(1000L,Rewards.Divide(back.World,1000,100).Xp,"over");Same(10,Ints(LastEx(back,ServerPackets.EX_VOTE_SYSTEM_INFO),0)[4],"shown as over");
        });
        Add("Esteem","two hours of play earn ten to give, each further hour one, and half past six starts a new day",()=>
        {
            var t=Dated(Noon);t.W.Service<Daily>();var a=new Seat(t,"Anna",20,Giran);a.World.P.EsteemLeft=0;a.World.P.Esteem=50;
            t.Run(7_190_000,10_000);Same(0,a.World.P.EsteemLeft,"not yet");t.Run(20_000);a.Turn();Same(10,a.World.P.EsteemLeft,"two hours");Check(Said(a,M.YOU_OBTAINED_S1_RECOMMENDATION_S),"told");
            t.Run(3_600_000,10_000);Same(11,a.World.P.EsteemLeft,"three hours");t.Run(16*3_600_000,30_000);Same((20+1,30),(a.World.P.EsteemLeft,a.World.P.Esteem),"next morning, and half an hour later one more");
            var late=new HighFiveQuests.Progress{Xp=Realm.Data.ExpForLevel(20),Esteem=70,EsteemLeft=3,EsteemTime=0,EsteemDay=new DateTimeOffset(Noon.Date.AddDays(-2).AddHours(6.5)).ToUnixTimeMilliseconds()};
            Check(Esteem.Renew(late),"days away");Same((10,20,3600000L),(late.Esteem,late.EsteemLeft,late.EsteemTime),"three mornings");Check(!Esteem.Renew(late),"only once");
        });
        Add("Esteem","an item gives recommendations to hand out up to the most, and staff may set them",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",40,Giran);Pass(t,500,a);var gift=Enumerable.Range(9100,100).Select(i=>SkillData.getInstance().getSkill(i,1)).First(x=>x?.Has("GiveRecommendation")==true)!;
            t.W.Activate();gift.applyEffects(a.World,a.World);Same(30,a.World.P.EsteemLeft,"ten more");a.World.P.EsteemLeft=250;gift.applyEffects(a.World,a.World);Same(255,a.World.P.EsteemLeft,"the most");
            a.Turn();a.Packets.Clear();gift.applyEffects(a.World,a.World);a.Turn();Check(Said(a,M.NOTHING_HAPPENED),"no more");
            var gm=Staff(t,"Boss");Aim(gm,a.World);Check(Order(gm,"rec 42"),"order");Same(42,a.World.P.Esteem,"set");
        });
        Add("RaidFame","a fallen raid boss gives points to the whole party, a ranking and a monthly prize",()=>
        {
            var t=Dated(new DateTime(2026,12,31,20,0,0));t.W.Service<Daily>();var s=Two(t,80,0,Steppe);var (a,b)=(s[0],s[1]);var (c,clan)=House(t,"Cora","Oaks");Band(0,a,b);
            Check(ObeyedEx(a,ExClientPackets.REQUEST_GET_BOSS_RECORD,0),"empty");Alike([0,0,0,0,0,0],Ints(LastEx(a,ServerPackets.EX_GET_BOSS_RECORD),0),"nobody yet");
            var boss=Put(t,25001,Steppe,80);Check(boss.isRaid(),"a raid boss");int half=boss.getLevel()/2;a.Packets.Clear();b.Packets.Clear();t.W.Activate();boss.doDie(a.World);a.Turn();b.Turn();
            foreach(var x in s){Check(Said(x,M.CONGRATULATIONS_YOUR_RAID_WAS_SUCCESSFUL),"praised");Check(Math.Abs(RaidFame.Total(x.World.ObjectId)-half)<=5,"points");}
            RaidFame.Add(b.World,25002,100);Check(ObeyedEx(b,ExClientPackets.REQUEST_GET_BOSS_RECORD,0),"record");var r=Ints(LastEx(b,ServerPackets.EX_GET_BOSS_RECORD),0);Same((1,2,9),(r[0],r[2],r.Length),"first with two bosses");Same(r[1],r[4]+r[7],"total");
            Same(2,Copy(t.W.Save).RaidPoints.Count,"saved");RaidFame.Add(c.World,25001,500);RaidFame.Crown();Same(1250,clan.Reputation,"first of the month");Same(0,t.W.Save.RaidPoints.Count,"starts again");
            RaidFame.Add(c.World,25001,500);t.Run(9*3_600_000+60_000,30_000);Same((2500,0),(clan.Reputation,t.W.Save.RaidPoints.Count),"at five on the first");
        });
        Add("ItemAuction","bids hold the money, the winner finds the item in the warehouse and the loser takes the money back",()=>
        {
            var t=Dated(Noon);var s=Two(t,80);var (a,b)=(s[0],s[1]);t.W.Activate();var auctions=ItemAuctions.Own;int id=auctions.Brokers.First();var broker=Put(t,id,Giran,40);
            const int bid=(int)ExClientPackets.REQUEST_BID_ITEM_AUCTION;bool Bid(Seat x,long n){var ok=ObeyedEx(x,(ExClientPackets)bid,id,n);return ok;}
            t.W.Activate();Check(NpcLinks.Run(a.World,broker,"ItemAuction show"),"asked");a.Turn();Check(Said(a,M.IT_IS_NOT_AN_AUCTION_PERIOD),"not yet");
            var hall=auctions.Of(id)!;var next=hall.Next!;var lot=hall.Lots.First(l=>l.Id==next.Lot);Check(next.Start>GameWorld.Millis&&next.End==next.Start+lot.Minutes*60000L,"planned");
            long floor=lot.Floor;Give(a,57,floor*4);Give(b,57,floor*4);long money=Has(a,57);
            // The date is moved, not the clock: an auction may be days away.
            next.Start=GameWorld.Millis+61_000;next.End=next.Start+20*60_000;var save=Copy(t.W.Save);var u=new TestWorld(_=>false,save,DateTimeOffset.FromUnixTimeMilliseconds(GameWorld.Millis));
            a=new Seat(u,"Anna",80,Giran,0,a.Hero);b=new Seat(u,"Bert",80,Giran,0,b.Hero);u.W.Activate();auctions=ItemAuctions.Own;hall=auctions.Of(id)!;broker=Put(u,id,Giran,40);var on=hall.Next!;Same(next.Id,on.Id,"after a restart");
            u.Run(62_000);Check(hall.Current==on&&on.State==AuctionState.STARTED&&hall.Next!=null&&hall.Next!=on,"started");
            u.W.Activate();NpcLinks.Run(a.World,broker,"ItemAuction show");a.Turn();var show=LastEx(a,ServerPackets.EX_ITEM_AUCTION_INFO);Check(show[0]==1&&BitConverter.ToInt32(show,1)==id&&BitConverter.ToInt64(show,5)==floor&&BitConverter.ToInt32(show,13)is >1190 and <=1200&&BitConverter.ToInt32(show,21)==lot.Item,"window");
            Check(!Bid(a,floor-1)&&Said(a,M.YOUR_BID_PRICE_MUST_BE_HIGHER_THAN_THE_MINIMUM_PRICE_CURRENTLY_BEING_BID),"too low");Check(Bid(a,floor)&&Said(a,M.YOU_HAVE_SUBMITTED_A_BID_FOR_THE_AUCTION_OF_S1),"bid");Same(money-floor,Has(a,57),"money held");
            a.Packets.Clear();Check(Bid(b,floor+500),"outbid");a.Turn();Check(Said(a,M.YOU_HAVE_BEEN_OUTBID),"told");Check(!Bid(a,floor+1)&&Said(a,M.YOUR_BID_MUST_BE_HIGHER_THAN_THE_CURRENT_HIGHEST_BID),"below the best");
            Check(Bid(a,floor+1000),"again");Same(money-floor-1000,Has(a,57),"only the difference");
            u.W.Activate();NpcLinks.Run(a.World,broker,"ItemAuction cancel");Same(money-floor-1000,Has(a,57),"the best bid stays");NpcLinks.Run(b.World,broker,"ItemAuction cancel");b.Turn();Check(Said(b,M.YOU_HAVE_CANCELED_YOUR_BID),"cancelled");Same(money,Has(b,57),"refunded");
            Check(!Bid(b,floor*9)&&Said(b,M.YOU_DO_NOT_HAVE_ENOUGH_ADENA_FOR_THIS_BID)&&!ObeyedEx(b,(ExClientPackets)bid,id,-5L)&&Has(b,57)==money,"no money, no bid");
            Check(ObeyedEx(a,ExClientPackets.REQUEST_INFO_ITEM_AUCTION,id)&&LastEx(a,ServerPackets.EX_ITEM_AUCTION_INFO)[0]==0,"refresh");
            // Late bids move the end by five minutes, then once by three when another bidder comes.
            u.Run(11*60_000,1000);long end=on.End;Check(Bid(b,floor+2000),"late");Same(end+300_000,on.End,"five minutes");Bid(a,floor+3000);Same(end+300_000,on.End,"early enough again");u.Run(5*60_000,1000);Bid(a,floor+3500);Same(end+480_000,on.End,"three more");u.Run(4*60_000,1000);Bid(b,floor+4000);Same(end+480_000,on.End,"no further");Bid(a,floor+5000);
            b.Quit();u.Run(20*60_000,1000);a.Turn();Same(AuctionState.FINISHED,on.State,"over");
            Check(a.World.P.Warehouse.Items.Any(i=>i.Id==lot.Item&&i.Count==lot.Count&&i.Enchant==lot.Enchant)&&Said(a,M.YOU_HAVE_BID_THE_HIGHEST_PRICE_AND_HAVE_WON_THE_ITEM_THE_ITEM_CAN_BE_FOUND_IN_YOUR_PERSONAL_WAREHOUSE),"in the warehouse");
            b=new Seat(u,"Bert",80,Giran,0,b.Hero);u.W.Activate();NpcLinks.Run(b.World,broker,"ItemAuction cancel");Same(money,Has(b,57),"money of the loser");Same(null,on.Of(b.World.ObjectId),"bid removed");
            b.Turn();b.Packets.Clear();u.W.Activate();NpcLinks.Run(b.World,broker,"ItemAuction cancel");b.Turn();Check(Said(b,M.THERE_ARE_NO_OFFERINGS_I_OWN_OR_I_MADE_A_BID_FOR),"only once");
        });
        Add("ItemAuction","a winner who is away finds the item in the save",()=>
        {
            string folder=Path.Combine(Path.GetTempPath(),"hf-auction-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
            try
            {
                var realm=new Realm(folder);Check(realm.Add("tester","secret123"),"account");
                var m=new MemoryStream();var w=new BinaryWriter(m);w.Write(Encoding.Unicode.GetBytes("Lost\0"));foreach(int v in new[]{0,0,0,0,0,0,0,0,0,0,0,0})w.Write(v);m.Position=0;realm.Create("tester",new BinaryReader(m));int who=realm.Heroes("tester").Single().Id;
                var world=new GameWorld(1_000_000,new DateTimeOffset(Noon).ToUnixTimeMilliseconds(),new WorldSave(),realm);world.Activate();var hall=ItemAuctions.Own.Of(ItemAuctions.Own.Brokers.First())!;var plan=hall.Next!;var lot=hall.Lots.First(l=>l.Id==plan.Lot);
                plan.Start=GameWorld.Millis+61_000;plan.End=plan.Start+60_000;world.Services.Remove(typeof(ItemAuctions));hall=ItemAuctions.Own.Of(hall.Id)!;world.Tick(1_062_000);Same(AuctionState.STARTED,plan.State,"on");plan.Bids.Add(new(){Who=who,Amount=lot.Floor});world.Tick(1_123_000);
                Same(AuctionState.FINISHED,plan.State,"over");Check(new Realm(folder).Heroes("tester").Single().Progress.Warehouse.Items.Any(i=>i.Id==lot.Item&&i.Count==lot.Count),"written down");
            }
            finally{Directory.Delete(folder,true);}
        });
        Add("ItemAuction","dates follow the day and hour each broker keeps",()=>
        {
            var t=Dated(Noon);t.W.Activate();foreach(int id in ItemAuctions.Own.Brokers)
            {
                var e=System.Xml.Linq.XElement.Load(DataFile.At("ItemAuctions.xml")).Elements("instance").First(x=>(int)x.Attribute("id")! ==id);var b=ItemAuctions.Own.Of(id)!;long first=b.Next!.Start;
                var at=DateTimeOffset.FromUnixTimeMilliseconds(first).LocalDateTime;Same((int)e.Attribute("hour_of_day")!,at.Hour,"hour");if((int?)e.Attribute("day_of_week") is int day)Same(day%7,(int)at.DayOfWeek,"day");
                Check(at>Noon&&at<=Noon.AddDays(14),"soon: "+at);Check(b.After(first+60_000)>first,"moves on");
            }
        });
        Add("PrimeShop","closed it shows nothing; open it sells for points of the account",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Giran);Pass(t,500,a);
            Check(ObeyedEx(a,ExClientPackets.REQUEST_BR_GAME_POINT),"balance");Same(0L,BitConverter.ToInt64(LastEx(a,ServerPackets.EX_BR_GAME_POINT),4),"no points");
            Check(ObeyedEx(a,ExClientPackets.REQUEST_BR_PRODUCT_LIST),"list");Same(0,Ints(LastEx(a,ServerPackets.EX_BR_PRODUCT_LIST),0)[0],"empty");
            int Result()=>BitConverter.ToInt32(LastEx(a,ServerPackets.EX_BR_BUY_PRODUCT),0);bool Buy(int id,int n)=>ObeyedEx(a,ExClientPackets.REQUEST_BR_BUI_PRODUCT,id,n);
            Buy(1050021,1);Same(-2,Result(),"nothing for sale");
            PrimeShop.Open=true;
            try
            {
                ObeyedEx(a,ExClientPackets.REQUEST_BR_PRODUCT_LIST);var list=LastEx(a,ServerPackets.EX_BR_PRODUCT_LIST);Check(BitConverter.ToInt32(list,0)==PrimeShop.Goods.Length&&PrimeShop.Goods.Length>10&&(list.Length-4)%PrimeShop.Goods.Length==0,"goods");
                Check(ObeyedEx(a,ExClientPackets.REQUEST_BR_PRODUCT_INFO,1050021),"info");var info=Ints(LastEx(a,ServerPackets.EX_BR_PRODUCT_INFO),0);Same((1050021,3,1,22025,1),(info[0],info[1],info[2],info[3],info[4]),"product");
                Buy(1050021,2);Same(-1,Result(),"no points");PrimeShop.Set(a.World,10);Check(!ObeyedEx(a,ExClientPackets.REQUEST_BR_BUI_PRODUCT,1050021,0)&&!ObeyedEx(a,ExClientPackets.REQUEST_BR_BUI_PRODUCT,1050021,100),"odd counts");
                Check(Buy(1050021,2),"bought");Same(1,Result(),"well");Same((2L,4L),(Has(a,22025),PrimeShop.Points(a.World)),"goods for points");
                Check(ObeyedEx(a,ExClientPackets.REQUEST_BR_RECENT_PRODUCT_LIST),"recent");Same((1,1050021),(Ints(LastEx(a,ServerPackets.EX_BR_RECENT_PRODUCT_LIST),0)[0],Ints(LastEx(a,ServerPackets.EX_BR_RECENT_PRODUCT_LIST),0)[1]),"remembered");
            }
            finally{PrimeShop.Open=false;}
        });
        Add("Extras","items waiting at a dimensional merchant are announced, listed and handed over in parts",()=>
        {
            var t=TestWorld.With();var hero=new Hero(0x10300001,"Anna",0,0,0,0,0,Giran.getX(),Giran.getY(),Giran.getZ()){Progress=new(){Xp=Realm.Data.ExpForLevel(40)}};hero.Progress.Dimensional[1]=new(){Id=57,Count=1000,Sender="Fair"};
            var a=new Seat(t,"Anna",40,Giran,0,hero);Check(a.GotEx(ServerPackets.EX_NOTIFY_PREMIUM_ITEM),"announced");t.W.Activate();Check(NpcLinks.Run(a.World,Put(t,30059,Giran,30),"ReceivePremium"),"asked");a.Turn();
            var list=Ints(LastEx(a,ServerPackets.EX_GET_PREMIUM_ITEM_LIST)[..16],0);Same((1,1,a.World.ObjectId,57),(list[0],list[1],list[2],list[3]),"list");bool Take(int place,int who,long n)=>ObeyedEx(a,ExClientPackets.REQUEST_WITHDRAW_PREMIUM_ITEM,place,who,n);
            long had=Has(a,57);int me=a.World.ObjectId;Check(!Take(1,me,1001)&&!Take(2,me,1)&&!Take(1,me+1,1)&&!Take(1,me,0)&&!Take(1,me,-1),"refused");Same(had,Has(a,57),"nothing given");
            Check(Take(1,me,400),"part");Same(had+400,Has(a,57),"given");Check(Take(1,me,600)&&Said(a,M.THERE_ARE_NO_MORE_DIMENSIONAL_ITEMS_TO_BE_FOUND),"the rest");Same((had+1000,0),(Has(a,57),a.World.P.Dimensional.Count),"all");
            var kept=JsonSerializer.Deserialize<HighFiveQuests.Progress>(JsonSerializer.Serialize(new HighFiveQuests.Progress{Dimensional={[3]=new(){Id=57,Count=5}}}))!;Same(5L,kept.Dimensional[3].Count,"saved");
        });
        Add("Extras","the Seven Signs record shows shares, members and what would become of the seals",()=>
        {
            var t=TestWorld.With();var s=Two(t,60);var (a,b)=(s[0],s[1]);var signs=t.W.Signs;signs.OverrideTime=new DateTime(2024,1,1,18,0,0).AddDays(3);foreach(var x in s)signs.Register(x.World.ObjectId,x.World.P);
            Check(signs.Enroll(a.World.ObjectId,2,1)&&signs.Enroll(b.World.ObjectId,1,2),"both sides");Give(a,6360,30);Give(b,6362,1);Check(signs.Deposit(a.World.ObjectId,6360,30)&&signs.Deposit(b.World.ObjectId,6362,1),"stones");
            byte[] Page(int n){Check(Obeyed(a,ClientPackets.REQUEST_SSQ_STATUS,(byte)n),"page "+n);return Last(a,ServerPackets.SSQ_STATUS);}
            var p1=Page(1);Same((1,1,1),((int)p1[1],(int)p1[2],BitConverter.ToInt32(p1,3)),"first period of the first cycle");Same((2,1,30),((int)p1[15],(int)p1[16],BitConverter.ToInt32(p1,17)),"own side, seal and stones");
            Same((30L,90L),(BitConverter.ToInt64(p1,17),BitConverter.ToInt64(p1,25)),"stones, and what they may bring");Same((50L,0L),(BitConverter.ToInt64(p1,33),BitConverter.ToInt64(p1,41)),"dusk without festivals");Same((50L,10,450L,90),(BitConverter.ToInt64(p1,49),(int)p1[57],BitConverter.ToInt64(p1,74),(int)p1[82]),"scores of 500");
            Page(2);var p3=Page(3);Same((10,35,3),((int)p3[3],(int)p3[4],(int)p3[5]),"thresholds");Same((1,0,0,100),((int)p3[6],(int)p3[7],(int)p3[8],(int)p3[9]),"avarice is wanted by Dawn");Same((2,0,100,0),((int)p3[10],(int)p3[11],(int)p3[12],(int)p3[13]),"gnosis by Dusk");
            var p4=Page(4);Same((2,3,1,2),((int)p4[3],(int)p4[4],(int)p4[5],(int)p4[6]),"Dawn leads and would take avarice");Same(0,(int)p4[12],"but not gnosis");
            Check(!Obeyed(a,ClientPackets.REQUEST_SSQ_STATUS,(byte)5)&&!Obeyed(a,ClientPackets.REQUEST_SSQ_STATUS,(byte)0),"no such page");signs.OverrideTime=signs.OverrideTime.Value.AddDays(6);Check(!Obeyed(a,ClientPackets.REQUEST_SSQ_STATUS,(byte)4),"decided already");
            Same((2,M.SINCE_THE_SEAL_WAS_OWNED_DURING_THE_PREVIOUS_PERIOD_AND_10_OR_MORE_PEOPLE_HAVE_PARTICIPATED),SignsWindow.Forecast(2,2,_=>10),"kept");Same(0,SignsWindow.Forecast(2,2,_=>9).Side,"lost");Same(1,SignsWindow.Forecast(2,1,c=>c==1?35:50).Side,"taken over");
        });
        Add("Extras","after a siege the lord chooses the hour of the next one, once and within a day",()=>
        {
            var t=TestWorld.With();var (a,own)=House(t,"Anna","Oaks");own.Castle=3;var (b,_)=House(t,"Bert","Elms");War(t).Plan();var s=Field3(t);s.NextUnix=(int)(GameWorld.Millis/1000)+3;t.Run(5000);a.Turn();a.Packets.Clear();
            var day=DateTimeOffset.FromUnixTimeSeconds(s.NextUnix).LocalDateTime.Date;int Hour(double h)=>(int)new DateTimeOffset(day.AddHours(h)).ToUnixTimeSeconds();bool Choose(Seat x,int at)=>Obeyed(x,ClientPackets.REQUEST_SET_CASTLE_SIEGE_TIME,3,at);
            t.W.Activate();t.W.Clans.getCastleById(3)!.showSiegeInfo(a.World.Q);t.Run(300);a.Turn();var info=Last(a,ServerPackets.CASTLE_SIEGE_INFO);Alike([0,2,Hour(16),Hour(20)],Ints(info[^16..],0),"offered");
            Check(!Choose(b,Hour(20))&&!Choose(a,Hour(18))&&!Choose(a,Hour(44)),"others, other hours and other days");Check(Choose(a,Hour(20)),"chosen");Same(Hour(20),s.NextUnix,"date");Same(Hour(20),t.W.Save.Castles[3].SiegeAt,"saved");
            a.Turn();Check(Said(a,M.S1_HAS_ANNOUNCED_THE_NEXT_CASTLE_SIEGE_TIME),"announced");Check(!Choose(a,Hour(16)),"only once");
        });
        Add("Extras","a clan surrenders a war; answers nobody asked for are refused",()=>
        {
            var t=TestWorld.With();var (a,one)=House(t,"Anna","Oaks");var (b,two)=House(t,"Bert","Elms");one.Wars.Add(two.Id);bool Yield(Seat s,string n)=>Obeyed(s,ClientPackets.REQUEST_SURRENDER_PLEDGE_WAR,n);
            Check(!Yield(a,"Nobody")&&!Yield(b,"Oaks"),"no such war");Check(Yield(a,"Elms")&&Said(a,M.YOU_HAVE_SURRENDERED_TO_THE_S1_CLAN),"surrendered");Same(0,one.Wars.Count,"over");
            foreach(var op in new[]{ClientPackets.REQUEST_REPLY_START_PLEDGE,ClientPackets.REQUEST_REPLY_STOP_PLEDGE_WAR,ClientPackets.REQUEST_REPLY_SURRENDER_PLEDGE_WAR})Check(!Obeyed(a,op,"Elms",1),op.ToString());
        });
        Add("Extras","forts, seeds, cursed weapons and fishing have their windows",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Giran);Pass(t,500,a);t.W.Activate();
            var fort=FortManager.getInstance().getForts().First(f=>f.getFortType()==0);Check(ObeyedEx(a,ExClientPackets.REQUEST_FORTRESS_MAP_INFO,fort.getResidenceId()),"map");Alike([fort.getResidenceId(),0,3,0,0,0],Ints(LastEx(a,ServerPackets.EX_SHOW_FORTRESS_MAP_INFO),0),"at peace");
            Check(!ObeyedEx(a,ExClientPackets.REQUEST_FORTRESS_MAP_INFO,7),"no such fort");Check(ObeyedEx(a,ExClientPackets.REQUEST_FORTRESS_SIEGE_INFO)&&!a.GotEx(ServerPackets.EX_SHOW_FORTRESS_SIEGE_INFO),"no battle, no news");
            Check(ObeyedEx(a,ExClientPackets.REQUEST_SEED_PHASE),"seeds");Alike([2,-246857,251960,4331,2771,-213770,210760,4400,2766],Ints(LastEx(a,ServerPackets.EX_SHOW_SEED_MAP_INFO),0),"places");
            Check(ObeyedEx(a,ExClientPackets.REQUEST_CURSED_WEAPON_LIST),"cursed");Alike([2,8190,8689],Ints(LastEx(a,ServerPackets.EX_CURSED_WEAPON_LIST),0),"two weapons");Check(ObeyedEx(a,ExClientPackets.REQUEST_CURSED_WEAPON_LOCATION),"none about");
            Check(ObeyedEx(a,ExClientPackets.REQUEST_EX_FISH_RANKING)&&a.Page().Contains("being determined"),"counting first");Check(ObeyedEx(a,ExClientPackets.REQUEST_EX_FISH_RANKING)&&a.Page().Contains("800000")&&!a.Page().Contains("%"),"contest: "+a.Page());
            Check(ObeyedEx(a,ExClientPackets.BR_EVENT_RANKER_LIST,20090801,0,0),"event");Alike([20090801,0,0,0,0],Ints(LastEx(a,ServerPackets.EX_BR_LOAD_EVENT_TOP_RANKERS),0),"no event");
        });
        Add("Extras","the fort map counts the barracks that fell",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Giran);Pass(t,500,a);t.W.Activate();
            foreach(int barracks in new[]{3,4})
            {
                var fort=FortManager.getInstance().getForts().First(f=>f.getSiege().Barracks.Length==barracks);var siege=fort.getSiege();t.W.Activate();fort.Data.Attackers.Add(99);siege.startSiege();Check(siege.isInProgress()&&siege.Standing==barracks,"begun");int id=fort.getResidenceId();
                int[] Map(){ObeyedEx(a,ExClientPackets.REQUEST_FORTRESS_MAP_INFO,id);return Ints(LastEx(a,ServerPackets.EX_SHOW_FORTRESS_MAP_INFO),0);}
                Alike(barracks==3?[id,1,3,0,0,0]:[id,1,5,0,0,0,1,0],Map(),"all stand");
                var first=t.Npcs(siege.Barracks[0]).First();t.W.Activate();first.doDie(a.World);Alike(barracks==3?[id,1,3,1,0,0]:[id,1,5,1,0,0,1,0],Map(),"one fell");
                a.Packets.Clear();ObeyedEx(a,ExClientPackets.REQUEST_FORTRESS_SIEGE_INFO);Alike(barracks==3?[id,3,1]:[id,5,2],Ints(LastEx(a,ServerPackets.EX_SHOW_FORTRESS_SIEGE_INFO),0),"summary");t.W.Activate();siege.endSiege();
            }
        });
        Add("Extras","a blocked step, an attack request, a film and the client's own reports",()=>
        {
            var t=TestWorld.With();var s=Two(t,80,0,Steppe);var (a,b)=(s[0],s[1]);var there=At(Steppe.getX()+200,Steppe.getY(),Steppe.getZ());b.Packets.Clear();
            Check(Obeyed(a,ClientPackets.CANNOT_MOVE_ANYMORE,there.getX(),there.getY(),there.getZ(),1000),"blocked");Same((there.getX(),1000),(a.Hero.X,a.World.Heading),"stands there");b.Turn();Check(b.Got(ServerPackets.STOP_MOVE),"others see it");
            Check(!Obeyed(a,ClientPackets.CANNOT_MOVE_ANYMORE,there.getX()+9000,there.getY(),there.getZ(),0),"not across the map");Same(there.getX(),a.Hero.X,"stays");
            var wolf=Put(t,20120,there,60);Pass(t,1000,a);Check(a.Send(ClientPackets.ATTACK_REQUEST,wolf.ObjectId,a.Hero.X,a.Hero.Y,a.Hero.Z,(byte)0)&&a.World.Target==wolf,"attack");for(int i=0;i<20&&wolf.getCurrentHp()==wolf.getMaxHp()&&!wolf.isDead();i++)Pass(t,1000,a);Check(wolf.isDead()||wolf.getCurrentHp()<wolf.getMaxHp(),"hurt");
            Check(!ObeyedEx(a,ExClientPackets.END_SCENE_PLAYER,5),"no film");t.W.Activate();a.World.playMovie(Movie.SC_BOSS_TIAT_OPENING);a.Turn();Check(!ObeyedEx(a,ExClientPackets.END_SCENE_PLAYER,(int)Movie.SC_BOSS_TIAT_OPENING+1),"another film");
            Check(ObeyedEx(a,ExClientPackets.END_SCENE_PLAYER,(int)Movie.SC_BOSS_TIAT_OPENING)&&a.Got(ServerPackets.CHAR_INFO)&&a.World.Film==0,"over, all shown again");
            Check(Obeyed(a,ClientPackets.REQUEST_RECORD_INFO)&&a.Got(ServerPackets.CHAR_INFO),"shown on request");Check(Obeyed(a,ClientPackets.MOVE_WITH_DELTA,1,2,3)&&Obeyed(a,ClientPackets.REQUEST_PLEDGE_EXTENDED_INFO,"Oaks"),"read");
            Check(Obeyed(a,ClientPackets.GAME_GUARD_REPLY,1,2,3)&&!a.World.Guarded,"a wrong answer");
            Check(ObeyedEx(a,ExClientPackets.REQUEST_HARDWARE_INFO,"00-11",2,6,1,7601,9,0,new byte[16],"CPU",3000,(byte)8,0,1,2,3,4,5,(byte)0,6,0,(short)7,"Card","1.0"),"hardware");Same(new Machine("00-11","2.6.1.7601","CPU","Card"),a.World.Machine,"kept");
            Check(ObeyedEx(a,ExClientPackets.REQUEST_EX_CHANGE_NAME,1,"New",0)&&ObeyedEx(a,ExClientPackets.REQUEST_PCCAFE_COUPON_USE,"ABC"),"written down");
        });
        Add("Channel","Volcano strikes the chosen place every two seconds, costs MP each time and ends without it",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Steppe,10);Pass(t,500,a);a.World.P.Learned[1419]=1;var spell=SkillData.getInstance().getSkill(1419,1)!;a.World.Skills[1419]=spell;Give(a,8876,2);
            var spot=At(Steppe.getX()+500,Steppe.getY(),Steppe.getZ());var near=Put(t,20120,spot,50);var far=Put(t,20120,spot,900);foreach(var n in new[]{near,far}){n.Toughness=10000;n.setImmobilized(true);n.RegenStopped=true;}Pass(t,500,a);
            int hits=0,strays=0;near.Wounded=()=>hits++;far.Wounded=()=>strays++;
            bool Throw(Location at)=>ObeyedEx(a,ExClientPackets.REQUEST_EX_MAGIC_SKILL_USE_GROUND,at.getX(),at.getY(),at.getZ(),1419,0,(byte)0);
            Check(!Throw(At(Steppe.getX()+3000,Steppe.getY(),Steppe.getZ()))&&Said(a,M.YOUR_TARGET_IS_OUT_OF_RANGE),"too far");a.World.setCurrentMp(36+80*3+20);int mp=(int)a.World.getCurrentMp();
            Check(Throw(spot),"thrown");var use=Last(a,ServerPackets.MAGIC_SKILL_USE);Check(use.Length==1+4*9+4+12+12&&BitConverter.ToInt32(use,41)==spot.getX(),"the place is in the packet");Same(1L,Has(a,8876),"a symbol");
            Pass(t,300,a);Same(1,hits,"first beat");Check(near.getCurrentHp()<near.getMaxHp(),"it hurts");Same(mp-36-80,(int)a.World.getCurrentMp(),"cost");Pass(t,2000,a);Same((2,0),(hits,strays),"second beat, nobody outside the circle");Check(a.World.isCastingNow(),"goes on");
            a.Packets.Clear();Pass(t,4500,a);Check(!a.World.isCastingNow()&&Said(a,M.YOUR_SKILL_WAS_DEACTIVATED_DUE_TO_LACK_OF_MP),"out of MP");Same(3,hits,"three beats paid");Pass(t,4500,a);Same(3,hits,"stopped");
            Check(!Throw(spot),"rests first");a.World.Skills.Remove(1419);a.World.P.Learned.Remove(1419);Check(!Throw(spot),"unknown skill");
            var town=new Seat(t,"Bert",80,Giran,10);Pass(t,500,town);town.World.Skills[1419]=spell;Give(town,8876);Check(!ObeyedEx(town,ExClientPackets.REQUEST_EX_MAGIC_SKILL_USE_GROUND,Giran.getX(),Giran.getY(),Giran.getZ(),1419,0,(byte)0)&&Said(town,M.A_MALICIOUS_SKILL_CANNOT_BE_USED_IN_A_PEACE_ZONE),"not in town");Same(1L,Has(town,8876),"kept");
        });
        Add("Channel","a force grows with every caster and lets go when the casting ends",()=>
        {
            var t=TestWorld.With();var s=Two(t,80,0,Steppe);var skill=SkillData.getInstance().getSkill(426,1)!;var lone=s[0];lone.World.Skills[426]=skill;Check(Cast(lone,426),"cast");Pass(t,500,lone);
            Same(1,lone.World.Effects.getBuffInfoBySkillId(5104)?.getSkill().getLevel()??0,"first level");Same(1,lone.World.Channellers[5104].Count,"held by one");t.W.Activate();lone.World.abortCast();Same(0,lone.World.Channellers[5104].Count,"let go");
            var hold=SkillData.getInstance().getSkill(3626,1)!;var beasts=new[]{Put(t,20120,Steppe,100),Put(t,20120,Steppe,140)};var foe=Put(t,20120,Steppe,120);t.W.Activate();
            foreach(var n in beasts){n.setTarget(foe);Check(SkillCaster.Cast(n,hold),"cast "+n.getId());}Same(false,foe.Channellers.Count>0,"starts with the clock");t.Run(2600);Same(2,foe.Channellers[5106].Count,"two hold it");Same(2,foe.Effects.getBuffInfoBySkillId(5106)?.getSkill().getLevel()??0,"second level");
        });
        Add("Channel","an area skill reaches no more targets than its limit",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Steppe);Pass(t,500,a);var area=Enumerable.Range(1,1600).Select(i=>SkillData.getInstance().getSkill(i,1)).First(k=>k is {Scope:"POINT_BLANK",AffectLimit:"5-12",AffectObject:"NOT_FRIEND"}&&k.getAffectRange()>=150)!;
            for(int i=0;i<30;i++)Put(t,20120,Steppe,20+i,30);t.W.Activate();var counts=Enumerable.Range(0,200).Select(_=>SkillCaster.Targets(a.World,a.World,area).Count).ToArray();Check(counts.Min()>=5&&counts.Max()<=16&&counts.Max()>counts.Min(),$"{counts.Min()}-{counts.Max()}");
        });
    }
}
