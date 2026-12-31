using HighFiveWorld;
using M=SystemMessageId;

internal static partial class WorldPortChecks
{
    static void Tunings()
    {
        Add("Tunings","the shipped files carry the numbers of the game",()=>
        {
            Same(3000000000000000L,Inventory.MAX_ADENA,"most adena");Same(200,PlayerConfig.WAREHOUSE_SLOTS_CLAN,"clan vault");Same(7,PlayerConfig.DELETE_DAYS,"days before deletion");
            Same(5,OlympiadConfig.OLYMPIAD_CLASSED,"classed");Same(9,OlympiadConfig.OLYMPIAD_NONCLASSED,"open to all");Same((13722,50L),OlympiadConfig.Reward(HighFiveQuests.CompetitionType.CLASSED).Single(),"prize");
            Same(75000,FeatureConfig.CLAN_LEVEL_11_COST,"last level");Same(300000,NpcConfig.RAID_DROP_PROTECTION_TIME,"spoils of a raid");Same(600,PlayerConfig.PLAYER_SPAWN_PROTECTION,"protection");
        });
        Add("Tunings","speed, evasion and critical rate stop at their caps, and the staff runs on",()=>
        {
            var t=TestWorld.With();var s=Two(t);var p=s[0].World;
            Tuned(typeof(PlayerConfig),"Player.ini",()=>
            {
                Same(60d,p.getRunSpeed(),"run");Check(p.getWalkSpeed()<=60,"walk");Same(120,p.getPAtkSpd(),"strikes");Same(130,p.getMAtkSpd(),"casts");
                Same(20,(int)StatCaps.Of("rEvas",80,true,false),"evasion");Same(5d,StatCaps.Of("critRate",300,false,false),"critical");
                p.P.AccessLevel=100;Check(p.isGM(),"staff");Check(p.getRunSpeed()>60&&p.getPAtkSpd()>120,"no cap for the staff");Same(130,p.getMAtkSpd(),"casting has one for all");
            },("MaxRunSpeed","60"),("MaxPAtkSpeed","120"),("MaxMAtkSpeed","130"),("MaxEvasion","20"),("MaxPCritRate","5"));
            Check(p.getMAtkSpd()>130,"back to normal");
        });
        Add("Tunings","room in bags, stores and books",()=>
        {
            var t=TestWorld.With();var s=Two(t);var p=s[0].World;int before=p.getInventoryLimit();Same(80,before,"bag");
            Tuned(typeof(PlayerConfig),"Player.ini",()=>
            {
                Same(33,p.getInventoryLimit(),"bag");Same(44,p.getWareHouseLimit(),"store room");Same(2,p.getPrivateSellStoreLimit(),"counter");Same(7,p.getPrivateBuyStoreLimit(),"wishes");Same(11,p.getRecipeLimit(false),"book");
                Same("33,44,55,2,7,50,11,0,66",string.Join(',',WorldPackets.Limits(s[0].Hero)),"what the client is told");
                p.P.AccessLevel=100;Same(99,p.getInventoryLimit(),"staff");
            },("MaximumSlotsForNoDwarf","33"),("MaximumWarehouseSlotsForNoDwarf","44"),("MaximumWarehouseSlotsForClan","55"),("MaxPvtStoreSellSlotsOther","2"),("MaxPvtStoreBuySlotsOther","7"),("CommonRecipeLimit","11"),("MaximumSlotsForQuestItems","66"),("MaximumSlotsForGMPlayer","99"));
        });
        Add("Tunings","loot goes to the bag when the settings say so, and always from flying prey",()=>
        {
            var t=TestWorld.With();var s=Two(t,Zone.Types[20120].Level);var p=s[0].World;var wolf=Put(t,20120,Giran);var table=wolf.T;
            HighFiveQuests.Player Q()=>p.Q;long Lying(int id)=>t.W.Objects.Values.OfType<DroppedItem>().Count(d=>d.getId()==id);
            Check(!Rewards.Fetched(wolf,1864),"left on the ground");Rewards.Drop(wolf,p,1864,3);Same(1L,Lying(1864),"lies there");
            Tuned(typeof(PlayerConfig),"Player.ini",()=>
            {
                Check(Rewards.Fetched(wolf,1864)&&!Rewards.Fetched(wolf,8600),"things but no herbs");
                var old=table.Drops;
                try{table.Drops=[new(100,[new(1865,4,4,100)],true)];long had=Has(s[0],1865);Rewards.Roll(wolf,table,p);Same(had+4,Has(s[0],1865),"in the bag");Same(0L,Lying(1865),"nothing on the ground");}
                finally{table.Drops=old;}
            },("AutoLoot","true"));
            Tuned(typeof(PlayerConfig),"Player.ini",()=>Check(Rewards.Fetched(wolf,8600)&&!Rewards.Fetched(wolf,1864),"herbs only"),("AutoLootHerbs","true"));
            var flying=Zone.Types.Values.First(x=>x.Flying&&x.Kind=="Monster");Check(Rewards.Fetched(Put(t,flying.Id,Giran),1864),"from the sky");Check(Q()!=null,"player");
        });
        Add("Tunings","nobody attacks a newcomer before the first step",()=>
        {
            var t=TestWorld.With();var at=Steppe;
            var kind=Zone.Types.Values.First(x=>x.Kind=="Monster"&&x.Hostile&&x.Aggro>=300&&x.Level is >20 and <40&&!x.Flying);
            var beast=Put(t,kind.Id,at);var s=new Seat(t,"Anna",60,At(at.getX()+100,at.getY(),at.getZ()));var p=s.World;
            Check(!p.isInsideZone(ZoneId.PEACE),"out in the wild");Check(p.isSpawnProtected(),"protected");Pass(t,8000,s);Check(beast.Target!=p&&!beast.Hate.ContainsKey(p),"left alone");
            s.Packets.Clear();s.Walk(At(at.getX()+120,at.getY(),at.getZ()));Check(!p.isSpawnProtected(),"over");Check(Said(s,M.YOU_ARE_NO_LONGER_PROTECTED_FROM_AGGRESSIVE_MONSTERS),"told");
            Pass(t,8000,s);Check(beast.Hate.ContainsKey(p),"hunted now");
            p.setSpawnProtection(true);t.Run(PlayerConfig.PLAYER_SPAWN_PROTECTION*1000+1000,5000);Check(!p.isSpawnProtected(),"ends by itself");
        });
        Add("Tunings","the eleventh clan level needs a territory, and a new clan waits ten days",()=>
        {
            var t=TestWorld.With();var (a,c)=House(t,"Anna","Oaks",10);c.Reputation=80000;
            Tuned(typeof(FeatureConfig),"Feature.ini",()=>
            {
                Check(!c.RaiseRank(a.World.Q),"no territory");c.Castle=1;
                Check(c.RaiseRank(a.World.Q),"raised");Same(11,c.Level,"level");Same(5000,c.Reputation,"price");Check(!c.RaiseRank(a.World.Q),"nothing above");c.Castle=0;
            },("ClanLevel11Requirement","1"));
            t.W.Clans.Dissolve(c);Check(a.World.P.NoNewClanUntil>0,"must wait");Check(!t.W.Clans.Create(a.World.Q,"Elms"),"refused");
            a.World.P.NoNewClanUntil=0;Check(t.W.Clans.Create(a.World.Q,"Elms"),"ten days later");
        });
    }
}
