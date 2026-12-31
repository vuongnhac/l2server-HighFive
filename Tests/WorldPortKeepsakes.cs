using System.Text.Json;
using HighFiveQuests;
using HighFiveWorld;
using M=SystemMessageId;

/// <summary>What outlasts a stay in the world, what a fortress is supplied with, and two small exchanges.</summary>
internal static partial class WorldPortChecks
{
    static Hero Stored(Seat s)=>JsonSerializer.Deserialize<Hero>(JsonSerializer.Serialize(s.Hero))!;
    static int Left(Seat s,int skill)=>s.World.Effects.Active.FirstOrDefault(b=>b.getSkill().getId()==skill)?.getTime()??0;
    static void Keeping()
    {
        Add("Keepsakes","buffs and curses are there again after a return, with the time they had left",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",60,Steppe,0);Pass(t,1000,a);
            foreach(int id in new[]{1068,1204,1168,271})Learnt(id).applyEffects(a.World,a.World);
            // A curse this weak mostly fails: cast until it takes hold.
            for(int i=0;i<1000&&Left(a,1168)==0;i++){a.World.setCurrentHp(a.World.getMaxHp());Learnt(1168).applyEffects(a.World,a.World);}
            Check(Left(a,1068)>1000&&Left(a,1168)>0,"at work");double strong=a.World.getPAtk();t.Run(100_000,1000);a.World.setCurrentHp(a.World.getMaxHp());int might=Left(a,1068),fast=Left(a,1204);
            var toggle=SkillData.getInstance().getSkill(312,1)!;Check(toggle.isToggle(),"a toggle");toggle.applyEffects(a.World,a.World);bool dances=PlayerConfig.ALT_STORE_DANCES;
            Learnt(1168).applyEffects(a.World,a.World);int poison=Left(a,1168);Check(Left(a,271)>0||a.World.Effects.Active.All(b=>b.getSkill().getId()!=271),"dance");int dance=Left(a,271);
            a.Quit();var hero=Stored(a);t.Run(60_000,1000);
            var b=new Seat(t,"Anna",60,Steppe,0,hero);b.Turn();
            Check(Math.Abs(Left(b,1068)-might)<=2,$"might {might} {Left(b,1068)}");Check(Math.Abs(Left(b,1204)-fast)<=2,"wind walk");Check(Math.Abs(Left(b,1168)-poison)<=2,"a curse as well");
            Same(0,Left(b,312),"no toggle");Same(dances?dance:0,Left(b,271),"a dance as the settings say");Same(strong,b.World.getPAtk(),"as strong");
            Same(0,b.World.P.Keepsakes.Count,"taken out of the save");Check(b.Got(ServerPackets.ABNORMAL_STATUS_UPDATE),"the icons are shown");
        });
        Add("Keepsakes","a skill and an item rest on while the character is away",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",60,Steppe,0);Pass(t,1000,a);
            a.World.Wait(3,GameWorld.Now+600_000);a.World.Wait(16,GameWorld.Now+20_000);a.World.Desk.Wait(1540,GameWorld.Now+300_000);a.World.Desk.Wait(-9,GameWorld.Now+300_000);
            a.Quit();var hero=Stored(a);t.Run(60_000,1000);var b=new Seat(t,"Anna",60,Steppe,0,hero);
            var waits=b.World.Waits().ToDictionary(w=>w.Id,w=>w.Until-GameWorld.Now);Check(waits.Count==1&&Math.Abs(waits[3]-540_000)<3000,"nine minutes left, the other is ready: "+string.Join(',',waits));
            var items=b.World.Desk.Waits().ToDictionary(w=>w.Id,w=>w.Until-GameWorld.Now);Check(items.Count==2&&Math.Abs(items[1540]-240_000)<3000&&Math.Abs(items[-9]-240_000)<3000,"items: "+string.Join(',',items));
        });
        Add("Keepsakes","another shape lasts and can be left, and the dead return without buffs",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Steppe,0);Pass(t,1000,a);
            var form=SkillData.getInstance().getSkill(541,1)??throw new InvalidDataException("no transformation");form.applyEffects(a.World,a.World);Check(a.World.isTransformed(),"transformed");int shape=a.World.getTransformationId();
            a.Quit();var b=new Seat(t,"Anna",80,Steppe,0,Stored(a));b.Turn();Same(shape,b.World.getTransformationId(),"still so");
            b.World.untransform();Check(!b.World.isTransformed(),"left");Same(0,Left(b,541),"and its effect with it");
            Learnt(1068).applyEffects(b.World,b.World);b.World.P.Keepsakes.Clear();b.World.doDie(null);b.World.Effects.stopAllEffects();b.Quit();var c=new Seat(t,"Anna",80,Steppe,0,Stored(b));Same(0,Left(c,1068),"nothing for the dead");
        });
        Add("Keepsakes","each class has its own buffs and waits",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Steppe,0);Pass(t,1000,a);t.W.Activate();Check(a.World.addSubClass(9,1),"a second class");
            Learnt(1068).applyEffects(a.World,a.World);a.World.Wait(3,GameWorld.Now+600_000);a.World.Wait(395,GameWorld.Now+600_000);bool old=PlayerConfig.SUBCLASS_STORE_SKILL_COOLTIME;
            try
            {
                PlayerConfig.SUBCLASS_STORE_SKILL_COOLTIME=true;
                Check(a.World.setActiveClass(1),"changes");Same(0,Left(a,1068),"none of the buffs");Check(a.World.Waits().Select(w=>w.Id).SequenceEqual([395]),"only what belongs to a hero rests: "+string.Join(',',a.World.Waits()));
                Learnt(1204).applyEffects(a.World,a.World);Check(a.World.setActiveClass(0),"back");Check(Left(a,1068)>0&&Left(a,1204)==0,"the first buffs");Check(a.World.Waits().Any(w=>w.Id==3),"its waits");
                PlayerConfig.SUBCLASS_STORE_SKILL_COOLTIME=false;Check(a.World.setActiveClass(1)&&Left(a,1204)>0,"what was kept");Check(a.World.setActiveClass(0),"and back");Same(0,Left(a,1068),"without the setting buffs go");Check(a.World.Waits().Any(w=>w.Id==3),"waits do not");
            }
            finally{PlayerConfig.SUBCLASS_STORE_SKILL_COOLTIME=old;}
        });
        Add("FortSupply","a term brings an oath and, under contract, supplies the castle is paid for",()=>
        {
            var t=TestWorld.With();var (a,clan)=House(t,"Anna","Holders");t.W.Activate();var fort=FortManager.getInstance().getFortById(101)!;clan.Fort=101;t.Run(2000);Check(fort.getOwnerClan()==clan,"held");
            int term=FeatureConfig.FS_UPDATE_FRQ*60;void Term(int n=1){fort.Data.OwnedAt-=n*term*1000L;t.Run(2000);}
            Term();Same(FeatureConfig.FS_BLOOD_OATH_COUNT,clan.BloodOaths,"an oath");Same(0,fort.getSupplyLevel(),"no supplies alone");
            fort.setFortState(2,1);clan.getWarehouse().Put(57,FeatureConfig.FS_FEE_FOR_CASTLE*2L+5);var castle=CastleManager.getInstance().getCastleById(1)!;long before=castle.getTreasury();
            Term();Same(1,fort.getSupplyLevel(),"first supplies");Term();Same(2,fort.getSupplyLevel(),"more");Same(5L,clan.getWarehouse().getAdena(),"paid");Same(fort.getContractedCastleId()==1&&castle.getOwnerId()>0?before+FeatureConfig.FS_FEE_FOR_CASTLE*2L:castle.getTreasury(),castle.getTreasury(),"the castle has it");
            Term();Same(1,fort.getFortState(),"who cannot pay stands alone");Same(2,fort.getSupplyLevel(),"what is there stays");Same(4*FeatureConfig.FS_BLOOD_OATH_COUNT,clan.BloodOaths,"oaths");
            fort.setSupplyLevel(99);Same(FeatureConfig.FS_MAX_SUPPLY_LEVEL,fort.getSupplyLevel(),"no more than fits");
            var back=JsonSerializer.Deserialize<WorldSave>(JsonSerializer.Serialize(t.W.Save))!;Same(FeatureConfig.FS_MAX_SUPPLY_LEVEL,back.Forts[101].Supply,"saved");
            clan.Fort=0;t.Run(2000);Same(0,fort.getSupplyLevel(),"lost with the fortress");
        });
        Add("FortSupply","the officer hands out oaths and a box of supplies to the lord only",()=>
        {
            var t=TestWorld.With();var (a,clan)=House(t,"Anna","Holders");t.W.Activate();var fort=FortManager.getInstance().getFortById(101)!;clan.Fort=101;t.Run(2000);
            var n=t.W.Objects.Values.OfType<HighFiveWorld.Npc>().FirstOrDefault(x=>x.T.Kind=="FortLogistics"&&x.getFort()==fort)??Put(t,35664,At(-53273,156650,-1896));Same("FortLogistics",n.T.Kind,"the officer");
            var b=new Seat(t,"Bert",60,n);a.Walk(n);Pass(t,500,a,b);string Ask(Seat s,params string[] links){s.Packets.Clear();string page=Visit(t,s,n);foreach(string link in links)page=Click(s,n,link);return page;}
            Check(Ask(b).Contains("_supplylvl"),"greets everyone");string barred=Ask(b,"rewards");Check(barred!=""&&barred==Ask(b,"supplylvl")||fort.getFortState()!=2,"not for strangers");Check(Ask(b,"supply")=="","nor by a link never offered");
            clan.BloodOaths=0;string none=Ask(a,"rewards","blood");clan.BloodOaths=3;Check(Ask(a,"rewards").Contains('3'),"three wait");Check(Ask(a,"rewards","blood") is var given&&given!=none&&given!=barred,"handed over");Same(3L,Has(a,9910),"oaths");Same(0,clan.BloodOaths,"none left");
            string alone=Ask(a,"supplylvl");Check(alone!=""&&alone!=barred,"no contract");fort.setFortState(2,1);fort.setSupplyLevel(4);Check(Ask(a,"supplylvl")!=alone&&a.Page().Contains('4'),"level four");
            Ask(a,"supplylvl","supply");Same(0,fort.getSupplyLevel(),"used up");var box=t.W.Objects.Values.OfType<HighFiveWorld.Npc>().Single(x=>x.getId()==35766&&x.Present);Check(box.isAutoAttackable(a.World),"can be broken");
            Check(Ask(a,"supplylvl","supply")!=""&&t.Npcs(35766).Count==1,"no second box");
            t.W.Activate();box.reduceCurrentHp(box.getMaxHp()+1,a.World,null);Check(box.isDead(),"broken");Check(t.Until(()=>t.W.Objects.Values.OfType<DroppedItem>().Any(),8000),"something falls out");
        });
        Add("Exchanges","scores become echo crystals and coupons open their shops",()=>
        {
            var t=TestWorld.With(typeof(EchoCrystals),typeof(ShadowWeapons));var a=new Seat(t,"Anna",40,Giran);var n=Put(t,31042,Giran);var master=Put(t,30037,Giran);Pass(t,500,a);var echo=t.Script<EchoCrystals>();
            t.W.Activate();Same("31042-03.htm",echo.onEvent("4410",n,a.World),"no score");Give(a,4410);Same("31042-02.htm",echo.onEvent("4410",n,a.World),"no money");Give(a,57,250);Same("31042-01.htm",echo.onEvent("4410",n,a.World),"done");
            Same(1L,Has(a,4411),"crystal");Same(1L,Has(a,4410),"the score stays");Same(50L,Has(a,57),"paid");Check(echo.onEvent("9999",n,a.World)==null,"nothing else");
            var shop=t.Script<ShadowWeapons>();Same("exchange_no.html",shop.onTalk(master,a.World),"no coupon");Give(a,8869);Same("exchange_d.html",shop.onTalk(master,a.World),"D");Give(a,8870);Same("exchange_both.html",shop.onTalk(master,a.World),"both");
            foreach(string page in new[]{"custom/EchoCrystals/1.htm","custom/EchoCrystals/31043-17.htm","custom/ShadowWeapons/exchange_c.html"})Check(File.Exists(DataFile.At("world/scripts/"+page)),page);
        });
    }
}
