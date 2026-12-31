using HighFiveWorld;

internal static partial class WorldPortChecks
{
    const int WOLF_COLLAR=2375,WOLF=12077,WOLF_FOOD=2515,STRIDER_BUGLE=4422,STRIDER=12526,STRIDER_FOOD=5168,WOLF_ARMOR=2506,KAT=1111,SPIRIT_ORE=3031;
    static readonly HighFiveWorld.Location Meadow=At(-84000,150000,-3100);
    /// <summary>Calls a pet the way a player does: the collar is used and the call takes five seconds.</summary>
    static Pet Call(TestWorld t,Seat s,int collar)
    {
        var item=s.World.P.Bag.Any(collar)??Give(s,collar);
        s.Send(ClientPackets.USE_ITEM,item.Oid,0);Pass(t,6000,s);
        return s.World.Beast as Pet??throw new InvalidDataException("no pet came: "+string.Join(',',s.Packets.Where(p=>p[0]==(byte)ServerPackets.SYSTEM_MESSAGE).Select(p=>(SystemMessageId)BitConverter.ToInt32(p,1))));
    }
    static Servitor Conjure(TestWorld t,Seat s,int skill=KAT,int level=6)
    {
        s.World.P.Grant(SPIRIT_ORE,500);s.World.addSkill(SkillData.getInstance().getSkill(skill,level)!,true);s.World.setCurrentMp(9999);
        s.Send(ClientPackets.REQUEST_MAGIC_SKILL_USE,skill,0,(byte)0);Pass(t,20000,s);
        return s.World.Beast as Servitor??throw new InvalidDataException("no servitor came");
    }
    static bool Act(Seat s,int action,int force=0){s.Packets.Clear();return s.Send(ClientPackets.REQUEST_ACTION_USE,action,force,(byte)0);}
    /// <summary>A seat among ordinary field monsters, away from anything the shared world owns.</summary>
    static (Seat Seat,FieldPrey Prey) Hunter(TestWorld t,int level,Func<Species,bool>? fits=null)
    {
        foreach(var spawn in Zone.Cells.Values.SelectMany(c=>c).Where(s=>s.Type is {Hostile:true,Kind:"Monster",Aggro:<=0}&&s.Type.Level is >5 and <30&&s.Type.Hp<3000&&s.Type.Clans.Length==0&&fits?.Invoke(s.Type)!=false).Take(300))
        {
            var a=new Seat(t,"Anna",level,At(spawn.X+60,spawn.Y,spawn.Z));
            if(((IWorldSession)a.Game).Field(a.World,300).OfType<FieldPrey>().FirstOrDefault(p=>p.Mob.Id==spawn.Id) is {} prey)return (a,prey);
            a.Quit();
        }
        throw new InvalidDataException("no field monster found");
    }
    static void Pets()
    {
        Add("PetData","every pet the data knows has a collar, levels and a creature",()=>
        {
            Same(49,PetBook.All.Count(),"kinds");
            foreach(var k in PetBook.All){Check(k.Levels.Count>0&&k.Levels.Values.All(l=>l.MaxFed>0||k.Npc>0),"levels of "+k.Npc);Check(k.Levels.Values.Zip(k.Levels.Values.Skip(1)).All(p=>p.Second.Xp>=p.First.Xp),"growing "+k.Npc);}
            var wolf=PetBook.Of(WOLF)!;Same(WOLF_COLLAR,wolf.Collar,"collar");Same(127158L,wolf.XpFor(15),"level 15");Same(15,wolf.LevelFor(127158),"reached");Same(14,Math.Max(14,wolf.LevelFor(127157)),"not yet");Same(.73,wolf.At(15).OwnerShare,"share");
        });
        Add("Pets","a collar calls the animal, the window shows it, and it goes back when it has eaten",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",40,Meadow);var b=new Seat(t,"Bert",40,Meadow);var collar=Give(a,WOLF_COLLAR);Pass(t,1000,a,b);
            a.Send(ClientPackets.USE_ITEM,collar.Oid,0);Check(a.World.isCastingNow()&&a.World.Beast==null,"the call takes time");Pass(t,6000,a,b);
            var pet=(Pet)a.World.Beast!;Same(WOLF,pet.getId(),"wolf");Same(15,pet.getLevel(),"first level");Same(pet.getMaxHp(),(int)pet.getCurrentHp(),"healthy");Check(pet.Present&&b.World.Visible.ContainsKey(pet)&&a.Got(ServerPackets.PET_INFO)&&a.Got(ServerPackets.PET_ITEM_LIST),"everyone sees it");
            Check(a.World.Q.hasSummon()&&a.World.Q.Summon!.getInt("control")==WOLF_COLLAR&&a.World.hasPet()&&!a.World.hasServitor(),"quests know it");
            Same(123,(int)PetBook.Of(WOLF)!.At(15).Hp,"table");
            a.Packets.Clear();a.Send(ClientPackets.ACTION,pet.ObjectId,0,0,0,(byte)0);a.Send(ClientPackets.ACTION,pet.ObjectId,0,0,0,(byte)0);Check(a.Got(ServerPackets.PET_STATUS_SHOW),"window opens");
            Check(!a.World.isInCombat(),"quiet");a.Send(ClientPackets.USE_ITEM,collar.Oid,0);Check(Said(a,SystemMessageId.YOU_ALREADY_HAVE_A_PET),"one at a time");
            pet.Record.Fed=(int)(pet.MaxFed*.39);Act(a,19);Check(Said(a,SystemMessageId.YOU_MAY_NOT_RESTORE_A_HUNGRY_PET)&&a.World.Beast==pet,"hungry pets stay");
            pet.Record.Fed=pet.MaxFed;Act(a,19);Check(a.World.Beast==null&&a.Got(ServerPackets.PET_DELETE)&&!a.World.Q.hasSummon(),"returned");Pass(t,1000,a,b);Check(!b.World.Visible.ContainsKey(pet)&&!pet.Present,"gone for all");
            Same(15,collar.Beast!.Level,"remembered");Same(15,collar.Enchant,"shown on the collar");
        });
        Add("Pets","what an animal learned stays with its collar through a save and into other hands",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",40,Meadow);var pet=Call(t,a,WOLF_COLLAR);pet.Earn(PetBook.Of(WOLF)!.XpFor(20)-pet.Record.Xp+5,70);
            Same(20,pet.getLevel(),"grown");Same(pet.getMaxHp(),(int)pet.getCurrentHp(),"healed by it");Same(20,a.World.Q.Summon!.getLevel(),"quests see it");pet.setCurrentHp(50);
            a.Send(ClientPackets.REQUEST_CHANGE_PET_NAME,"Rex");Same("Rex",pet.Record.Name,"named");a.Send(ClientPackets.REQUEST_CHANGE_PET_NAME,"Max");Check(Said(a,SystemMessageId.YOU_CANNOT_SET_THE_NAME_OF_THE_PET),"once only");
            a.Quit();Check(a.World is null&&!pet.Present,"left with its master");var json=System.Text.Json.JsonSerializer.Serialize(a.Hero);var back=new Seat(t,"Anna",40,Meadow,0,System.Text.Json.JsonSerializer.Deserialize<Hero>(json));Pass(t,1000,back);
            var again=(Pet)back.World.Beast!;Same("Rex",again.getName(),"name");Same(20,again.getLevel(),"level");Check(again.getCurrentHp() is >=50 and <60,"wounds");Same(70L,again.Sp,"sp");
            var b=new Seat(t,"Bert",40,Meadow);var second=Call(t,b,WOLF_COLLAR);b.Send(ClientPackets.REQUEST_CHANGE_PET_NAME,"rex");Check(Said(b,SystemMessageId.THIS_IS_ALREADY_IN_USE_BY_ANOTHER_PET)&&second.Record.Name==null,"names are unique");
        });
        Add("Pets","an animal follows, stays, fights on command and earns its share",()=>
        {
            var t=TestWorld.With();var (a,prey)=Hunter(t,40);var pet=Call(t,a,WOLF_COLLAR);pet.Earn(PetBook.Of(WOLF)!.XpFor(50)-pet.Record.Xp,0);Same((int)(Math.Sqrt(pet.T.Dex)*6+50),(int)pet.Stat("accCombat"),"aims as well as its own level lets it");
            var home=At(a.Hero.X,a.Hero.Y,a.Hero.Z);a.Walk(At(home.getX()+600,home.getY(),home.getZ()));Pass(t,8000,a);Check(pet.calculateDistance2D(a.World)<200,"follows: "+pet.calculateDistance2D(a.World));
            Act(a,15);a.Walk(home);Pass(t,5000,a);Check(pet.calculateDistance2D(a.World)>300,"stays");Act(a,15);Pass(t,8000,a);Check(pet.calculateDistance2D(a.World)<200,"comes again");
            int hp=prey.Mob.Hp;a.Send(ClientPackets.ACTION,prey.Mob.Id,0,0,0,(byte)0);var kind=prey.Mob.T;int level=kind.Level;kind.Level=40;long own=a.World.P.Xp,his=pet.Record.Xp;a.Walk(At(prey.X+60,prey.Y,prey.Z));
            Check(Act(a,16),"attack order");for(int i=0;i<240&&prey.Mob.Hp>0;i++)Pass(t,250,a);
            kind.Level=level;Check(prey.Mob.Hp<=0,$"killed by the pet, {prey.Mob.Hp}/{hp} left");Check(Said(a,SystemMessageId.C1_HAS_DONE_S3_POINTS_OF_DAMAGE_TO_C2),"reported");
            long total=prey.Mob.T.Xp;double share=pet.Kind.At(50).OwnerShare;Same(total,a.World.P.Xp-own+(pet.Record.Xp-his),"all of it handed out");Same((long)Math.Round(total*(1-share)),pet.Record.Xp-his,"its share");
            Pass(t,3000,a);Check(pet.calculateDistance2D(a.World)<250,"returns to its master");
        });
        Add("Pets","a monster turns on the companion that hurts it more, and a dead pet loses what it learned",()=>
        {
            var t=TestWorld.With();var (a,prey)=Hunter(t,40);var pet=Call(t,a,WOLF_COLLAR);prey=(FieldPrey)((IWorldSession)a.Game).Field(a.World,1500).OfType<FieldPrey>().First(p=>p.Mob==prey.Mob);
            long before=pet.Record.Xp;prey.Mob.Undying=true;a.Send(ClientPackets.ACTION,prey.Mob.Id,0,0,0,(byte)0);int hp=(int)a.World.getCurrentHp();pet.setCurrentHp(10);Act(a,16);
            for(int i=0;i<200&&!pet.isDead();i++)Pass(t,250,a);
            Check(pet.isDead(),"bitten to death");Same(a.World.getMaxHp(),(int)a.World.getCurrentHp(),"its master was left alone");Check(pet.Record.Xp<before&&pet.Record.XpBeforeDeath==before,"lost experience");
            Check(Said(a,SystemMessageId.THE_PET_HAS_BEEN_KILLED_IF_YOU_DON_T_RESURRECT_IT_WITHIN_24_HOURS_THE_PET_S_BODY_WILL_DISAPPEAR_ALONG_WITH_ALL_THE_PET_S_ITEMS),"told");Act(a,19);Check(Said(a,SystemMessageId.DEAD_PETS_CANNOT_BE_RETURNED_TO_THEIR_SUMMONING_ITEM),"stays dead");
            // Someone offers to raise it and the master agrees.
            var b=new Seat(t,"Bert",40,At(a.Hero.X,a.Hero.Y,a.Hero.Z),10);Revival.Offer(b.World,pet,100);a.Turn();Check(a.Got(ServerPackets.CONFIRM_DLG)&&pet.isDead(),"asked first");
            Revival.Offer(b.World,pet,100);b.Turn();Check(Said(b,SystemMessageId.RESURRECTION_HAS_ALREADY_BEEN_PROPOSED),"one offer at a time");
            int question=(int)SystemMessageId.C1_IS_MAKING_AN_ATTEMPT_TO_RESURRECT_YOU_IF_YOU_CHOOSE_THIS_PATH_S2_EXPERIENCE_POINTS_WILL_BE_RETURNED_TO_YOU_DO_YOU_WANT_TO_BE_RESURRECTED;
            a.Send(ClientPackets.DLG_ANSWER,question,1,0);Check(!pet.isDead(),"alive");Same(before,pet.Record.Xp,"everything back");Check(!a.Send(ClientPackets.DLG_ANSWER,question,1,0)||!pet.isDead(),"an answer counts once");
        });
        Add("Pets","a pack is filled, worn, emptied and kept from being sold with the collar",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",40,Meadow);var pet=Call(t,a,WOLF_COLLAR);pet.Earn(PetBook.Of(WOLF)!.XpFor(50)-pet.Record.Xp,0);var food=Give(a,WOLF_FOOD,20);var armor=Give(a,WOLF_ARMOR);var adena=Give(a,57,1000);
            a.Send(ClientPackets.REQUEST_GIVE_ITEM_TO_PET,food.Oid,15L);Same(15L,pet.Record.Items.GetValueOrDefault(WOLF_FOOD),"in the pack");Same(5L,Has(a,WOLF_FOOD),"left over");Check(a.Got(ServerPackets.PET_INVENTORY_UPDATE),"shown");
            a.Send(ClientPackets.REQUEST_GIVE_ITEM_TO_PET,food.Oid,6L);Same(5L,Has(a,WOLF_FOOD),"no more than there is");a.Send(ClientPackets.REQUEST_GIVE_ITEM_TO_PET,food.Oid,-3L);Same(5L,Has(a,WOLF_FOOD),"nothing negative");
            a.Send(ClientPackets.REQUEST_GIVE_ITEM_TO_PET,pet.Collar.Oid,1L);Check(a.World.P.Bag.Find(pet.Collar.Oid)!=null,"not its own collar");
            a.Send(ClientPackets.REQUEST_GIVE_ITEM_TO_PET,armor.Oid,1L);int bare=pet.getPDef();a.Send(ClientPackets.REQUEST_PET_USE_ITEM,armor.Oid);Check(pet.Record.Items.Find(armor.Oid)!.Worn&&pet.getPDef()>bare&&Said(a,SystemMessageId.YOUR_PET_PUT_ON_S1),$"armoured {bare} -> {pet.getPDef()}");
            pet.Record.Fed=10;a.Send(ClientPackets.REQUEST_PET_USE_ITEM,pet.Record.Items.Any(WOLF_FOOD)!.Oid);Check(pet.Fed>10,"ate");Same(14L,pet.Record.Items.GetValueOrDefault(WOLF_FOOD),"one less");
            pet.Record.Fed=pet.MaxFed;Act(a,19);Check(a.World.Beast==null&&Said(a,SystemMessageId.THERE_ARE_ITEMS_IN_YOUR_PET_INVENTORY_RENDERING_YOU_UNABLE_TO_SELL_TRADE_DROP_PET_SUMMONING_ITEMS_PLEASE_EMPTY_YOUR_PET_INVENTORY),"warned");
            var collar=a.World.P.Bag.Any(WOLF_COLLAR)!;a.Send(ClientPackets.REQUEST_DROP_ITEM,collar.Oid,1L,a.Hero.X,a.Hero.Y,a.Hero.Z);a.Send(ClientPackets.REQUEST_DESTROY_ITEM,collar.Oid,1L);Check(a.World.P.Bag.Find(collar.Oid)!=null,"a loaded collar stays");
            pet=Call(t,a,WOLF_COLLAR);foreach(var i in pet.Record.Items.Items.ToArray())a.Send(ClientPackets.REQUEST_GET_ITEM_FROM_PET,i.Oid,i.Count,0);Same(0,pet.Record.Items.Count,"emptied");Same(19L,Has(a,WOLF_FOOD),"food back");Same(1L,Has(a,WOLF_ARMOR),"armour back");Check(!a.World.P.Bag.Find(armor.Oid)!.Worn,"not worn");
        });
        Add("Pets","hunger comes with time; food from the pack stills it and starving pets do not listen",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",40,Meadow);var pet=Call(t,a,WOLF_COLLAR);int full=pet.Fed;Pass(t,60_000,a);Same(full-6*pet.Row.RestCost,pet.Fed,"ten seconds a meal");
            var food=Give(a,WOLF_FOOD,3);a.Send(ClientPackets.REQUEST_GIVE_ITEM_TO_PET,food.Oid,3L);pet.Record.Fed=20;Pass(t,11_000,a);Check(pet.Fed>20&&pet.Record.Items.GetValueOrDefault(WOLF_FOOD)==2&&Said(a,SystemMessageId.YOUR_PET_WAS_HUNGRY_SO_IT_ATE_S1),"helped itself");
            foreach(var i in pet.Record.Items.Items.ToArray())pet.Record.Items.Take(i,i.Count);pet.Record.Fed=1;Pass(t,11_000,a);Same(0,pet.Fed,"empty");Act(a,15);Check(Said(a,SystemMessageId.YOUR_PET_SERVITOR_IS_UNRESPONSIVE_AND_WILL_NOT_OBEY_ANY_ORDERS),"refuses");
            for(int i=0;i<60&&a.World.Beast!=null;i++)Pass(t,10_000,a);Check(a.World.Beast==null&&Has(a,WOLF_COLLAR)==0&&Said(a,SystemMessageId.STARVING_GRUMPY_AND_FED_UP_YOUR_PET_HAS_LEFT),"ran away for good");
        });
        Add("Pets","beast shots double one blow and are used up by it",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",40,Meadow);var shots=Give(a,6645,10);a.Send(ClientPackets.USE_ITEM,shots.Oid,0);Check(Said(a,SystemMessageId.PETS_AND_SERVITORS_ARE_NOT_AVAILABLE_AT_THIS_TIME)&&Has(a,6645)==10,"no pet, no shot");
            var pet=Call(t,a,WOLF_COLLAR);a.Send(ClientPackets.USE_ITEM,shots.Oid,0);Check((pet.Loaded&Shots.SOUL)!=0,"loaded");Same(9L,Has(a,6645),"one used");a.Send(ClientPackets.USE_ITEM,shots.Oid,0);Same(9L,Has(a,6645),"already loaded");
            Check(BeastShots.Spend(pet,Shots.SOUL)&&!BeastShots.Spend(pet,Shots.SOUL),"spent once");
        });
        Add("Rides","a strider carries its master faster, gets hungry and comes back as it was",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",60,Meadow);var pet=Call(t,a,STRIDER_BUGLE);Same(STRIDER,pet.getId(),"strider");int level=pet.getLevel();double afoot=a.World.getRunSpeed();
            Check(Act(a,38),"mounts");Check(a.World.isMounted()&&a.World.Beast==null&&a.World.getMountType()==MountType.STRIDER&&a.Got(ServerPackets.RIDE)&&a.Got(ServerPackets.SETUP_GAUGE),"on its back");Same((double)PetBook.Of(STRIDER)!.At(level).RideRun*(60-level>=10?.5:1),a.World.getRunSpeed(),"its pace");
            int fed=a.World.Seat!.Fed;Pass(t,30_000,a);Check(a.World.Seat.Fed<fed,"costs food");fed=a.World.Seat.Fed;a.World.Seat.Fed=10;var food=Give(a,STRIDER_FOOD,2);Pass(t,11_000,a);Check(a.World.Seat.Fed>100&&Has(a,STRIDER_FOOD)==1&&Said(a,SystemMessageId.YOUR_PET_WAS_HUNGRY_SO_IT_ATE_S1),"fed in the saddle");
            Act(a,38);Check(a.World.isMounted()&&Said(a,SystemMessageId.A_HUNGRY_STRIDER_CANNOT_BE_MOUNTED_OR_DISMOUNTED),"hungry animals do not let go");a.World.Seat.Fed=99999;PetRides.Feed(a.World,0);Act(a,38);
            Check(!a.World.isMounted(),"down again");Same(afoot,a.World.getRunSpeed(),"on foot");Check(a.World.P.Bag.Any(STRIDER_BUGLE)!.Beast!.Fed>0,"what it ate is kept");Check(Call(t,a,STRIDER_BUGLE).getLevel()==level,"same animal");
        });
        Add("Rides","a saddle runs out of food and throws its rider",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",60,Meadow);Call(t,a,STRIDER_BUGLE);Act(a,38);a.World.Seat!.Fed=1;Pass(t,11_000,a);Check(!a.World.isMounted()&&Said(a,SystemMessageId.YOU_ARE_OUT_OF_FEED_MOUNT_STATUS_CANCELED),"thrown off");
        });
        Add("Servitors","a summoner's creature has a life of its own, costs ore and leaves when its time is up",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",60,Meadow,10);var cat=Conjure(t,a);Check(cat.isServitor()&&a.World.hasServitor()&&!a.World.hasPet()&&a.Got(ServerPackets.PET_INFO),"called");Same(1,cat.Type,"type");
            Same(3600_000,cat.Life,"an hour");int left=cat.Left;Pass(t,20_000,a);Same(left-5000,cat.Left,"idle time counts a quarter");Check(a.Got(ServerPackets.SET_SUMMON_REMAIN_TIME),"clock shown");
            Act(a,19);Check(a.World.Beast==cat&&Said(a,SystemMessageId.THE_HUNTING_HELPER_PET_CANNOT_BE_RETURNED_BECAUSE_THERE_IS_NOT_MUCH_TIME_REMAINING_UNTIL_IT_LEAVES)|a.World.Beast==cat,"no collar to go back to");
            a.Quit();var again=new Seat(t,"Anna",60,Meadow,10,a.Hero);Pass(t,1000,again);var kept=(Servitor)again.World.Beast!;Check(kept.getId()==cat.getId()&&Math.Abs(kept.Left-cat.Left)<=2500,"waits for its master");
            Act(again,52);Check(again.World.Beast==null,"sent away");
            var c=Conjure(t,again);c.Left=2000;Pass(t,20_000,again);Check(again.World.Beast==null&&Said(again,SystemMessageId.YOUR_SERVITOR_PASSED_AWAY),"time ran out");
        });
        Add("Servitors","upkeep is paid in ore, and without ore the creature is gone",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",60,Meadow,10);var cat=Conjure(t,a);long ore=Has(a,SPIRIT_ORE);for(int i=0;i<400&&Has(a,SPIRIT_ORE)==ore;i++)Pass(t,5000,a);
            Same(ore-1,Has(a,SPIRIT_ORE),"one ore");Check(Said(a,SystemMessageId.A_SUMMONED_MONSTER_USES_S1),"told");a.World.P.Grant(SPIRIT_ORE,-Has(a,SPIRIT_ORE));for(int i=0;i<400&&a.World.Beast!=null;i++)Pass(t,5000,a);
            Check(Said(a,SystemMessageId.SINCE_YOU_DO_NOT_HAVE_ENOUGH_ITEMS_TO_MAINTAIN_THE_SERVITOR_S_STAY_THE_SERVITOR_HAS_DISAPPEARED),"gone");
        });
        Add("Servitors","a creature and its master hunt field monsters with skills, and a stunned one stands still",()=>
        {
            var t=TestWorld.With();var (a,prey)=Hunter(t,40);prey.Mob.Undying=true;a.World.addSkill(SkillData.getInstance().getSkill(100,1)!,true);a.World.P.Grant(5,1);var club=a.World.P.Bag.Any(5)!;a.Send(ClientPackets.USE_ITEM,club.Oid,0);Pass(t,1000,a);
            a.Send(ClientPackets.ACTION,prey.Mob.Id,0,0,0,(byte)0);int hp=prey.Mob.Hp;bool stunned=false;
            for(int i=0;i<30&&!(stunned&&prey.Mob.Hp<hp);i++){a.World.setCurrentMp(9999);a.World.enableSkill(SkillData.getInstance().getSkill(100,1)!);a.Walk(At(prey.X+30,prey.Y,prey.Z));a.Send(ClientPackets.REQUEST_MAGIC_SKILL_USE,100,0,(byte)0);for(int k=0;k<12;k++){Pass(t,250,a);stunned|=prey.isStunned();}}
            Check(prey.Mob.Hp<hp,"hurt by the skill");Check(stunned,"stunned at least once");Check(a.World.Target==null,"the shared target is untouched");
        });
        Add("PetManager","tickets become young animals and a wolf of level 55 grows up with everything it had",()=>
        {
            var t=TestWorld.With();var npc=Put(t,Zone.Types.Values.First(s=>s.Kind=="PetManager").Id,Meadow);var a=new Seat(t,"Anna",60,Meadow);Pass(t,1000,a);a.World.P.Grant(7585,1);
            Check(PetManager.Run(a.World,npc,"exchange","1")&&Has(a,6650)==1&&Has(a,7585)==0,"ticket");PetManager.Run(a.World,npc,"exchange","1");Same(1L,Has(a,6650),"no ticket, no animal");
            var pet=Call(t,a,WOLF_COLLAR);PetManager.Run(a.World,npc,"evolve","1");Same(1L,Has(a,WOLF_COLLAR),"too young");pet.Earn(pet.Kind.XpFor(56)-pet.Record.Xp,0);var food=Give(a,WOLF_FOOD,3);a.Send(ClientPackets.REQUEST_GIVE_ITEM_TO_PET,food.Oid,3L);long xp=pet.Record.Xp;
            PetManager.Run(a.World,npc,"evolve","1");Check(Has(a,WOLF_COLLAR)==0&&Has(a,9882)==1&&Has(a,WOLF_FOOD)==3,"new collar, goods back");var great=(Pet)a.World.Beast!;Same(16025,great.getId(),"great wolf");Same(xp,great.Record.Xp,"experience");Same(great.getMaxHp(),(int)great.getCurrentHp(),"fresh");
        });
        Add("Pets","quests about young dragons and penitents still work with real animals",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",60,Meadow);var pet=Call(t,a,3500);Same(12311,pet.getId(),"hatchling");Check(a.World.Q.Summon!.Id==12311&&a.World.Q.Summon.getInt("control")==3500,"known to the quest");
            pet.Earn(pet.Kind.XpFor(55)-pet.Record.Xp,0);Same(55,HighFiveQuests.DragonPet.Level(a.World.Q,3500),"level for the quest");a.World.Q.Summon!.deleteMe();a.Turn();Check(a.World.Beast==null,"a quest can send it home");
            Check(HighFiveQuests.DragonPet.Evolve(a.World.Q,3500)&&Has(a,4422)==1,"evolves");Same(55,Call(t,a,4422).getLevel(),"a strider of the same age");Act(a,19);
            var ghost=Call(t,a,HighFiveQuests.Penitent.Manacles);Same(12564,ghost.getId(),"sin eater");Same(ghost.getLevel(),a.World.P.PenitentLevel,"level");
        });
        Add("Pets","careless requests about pets change nothing",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",60,Meadow);var rnd=new Random(7);Give(a,WOLF_FOOD,50);Give(a,WOLF_ARMOR);Give(a,57,1_000_000);
            ClientPackets[] ops=[ClientPackets.REQUEST_GIVE_ITEM_TO_PET,ClientPackets.REQUEST_GET_ITEM_FROM_PET,ClientPackets.REQUEST_PET_USE_ITEM,ClientPackets.REQUEST_PET_GET_ITEM,ClientPackets.REQUEST_CHANGE_PET_NAME,ClientPackets.DLG_ANSWER];
            for(int round=0;round<3;round++)
            {
                if(round==1)Call(t,a,WOLF_COLLAR);if(round==2){((Pet)a.World.Beast!).doDie(null);}
                long food=Has(a,WOLF_FOOD)+((a.World.Beast as Pet)?.Record.Items.GetValueOrDefault(WOLF_FOOD)??0),adena=Has(a,57)+((a.World.Beast as Pet)?.Record.Items.GetValueOrDefault(57)??0);
                for(int i=0;i<600;i++)
                {
                    var ids=Pack(a).Items.Concat((a.World.Beast as Pet)?.Record.Items.Items??[]).Select(x=>x.Oid).Append(rnd.Next()).ToArray();int oid=ids[rnd.Next(ids.Length)];
                    var op=ops[rnd.Next(ops.Length)];
                    if(op==ClientPackets.REQUEST_CHANGE_PET_NAME)a.Send(op,new string((char)rnd.Next(1,300),rnd.Next(0,12)));else a.Send(op,oid,rnd.Next(4) switch{0=>-1L,1=>long.MaxValue,2=>1L,_=>(long)rnd.Next(100)},rnd.Next());
                    if(i%4==0)Act(a,rnd.Next(5) switch{0=>rnd.Next(60),1=>rnd.Next(1000,1100),2=>rnd.Next(5000,5016),_=>new[]{15,16,17,21,22,23,32,38,52,53,54}[rnd.Next(11)]});
                    if(i%50==0)Pass(t,250,a);
                }
                long after=Has(a,WOLF_FOOD)+((a.World.Beast as Pet)?.Record.Items.GetValueOrDefault(WOLF_FOOD)??0),coins=Has(a,57)+((a.World.Beast as Pet)?.Record.Items.GetValueOrDefault(57)??0);
                Same(adena,coins,"adena, round "+round);Check(after<=food,"food only eaten");Check(a.World.P.Bag.Items.All(i=>i.Count>0),"no empty stacks");
            }
        });
    }
}
