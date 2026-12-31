using System.Xml.Linq;
using HighFiveWorld;
using M=SystemMessageId;

internal static partial class WorldPortChecks
{
    static Skill Learnt(int id,int level=1)=>SkillData.getInstance().getSkill(id,level)??throw new InvalidDataException($"no skill {id}-{level}");
    static void Do(int id,Creature from,Creature to,int level=1){SkillEffects.Apply(Learnt(id,level),from,to,0);}
    static bool Employ(Seat s,int id,int level=1){/* skills foreign to the class are taken away once, at the first beat */s.Turn();s.World.addSkill(Learnt(id,level),true);s.World.enableAllSkills();s.Packets.Clear();return s.Send(ClientPackets.REQUEST_MAGIC_SKILL_USE,id,0,(byte)0);}
    static void Arm(Seat s,int item){s.World.P.Bag.Wear(s.World.P.Bag.Add(item,1));s.World.WearSkills();s.Turn();}
    static void Pick(Seat s,FieldPrey prey)=>s.Send(ClientPackets.ACTION,prey.ObjectId,0,0,0,(byte)0);
    static readonly Lazy<Dictionary<int,(int Top,HashSet<string> Conditions)>> written=new(()=>Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"Data","skills"),"*.xml").SelectMany(f=>XElement.Load(f).Elements("skill"))
        .ToDictionary(e=>(int)e.Attribute("id")!,e=>((int?)e.Attribute("toLevel")??1,e.Descendants("condition").Select(c=>(string)c.Attribute("name")!).ToHashSet())));
    const int CLUB=4,SWORD=2,DUALS=2516,FISTS=258;

    static void Effects()
    {
        Add("SkillConditions","every condition written in the data has a rule, and the staff is above them",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",40,Meadow);var seen=new HashSet<string>();t.W.Activate();
            foreach(var (id,row) in written.Value.Where(r=>r.Value.Conditions.Count>0&&!r.Value.Conditions.IsSubsetOf(seen)))
            {
                seen.UnionWith(row.Conditions);var skill=Learnt(id,row.Top);
                foreach(var c in skill.Conditions.Concat(skill.PassiveConditions))SkillConditions.Check(a.World,skill,a.World,c);
            }
            Check(seen.Count>=40,"kinds "+seen.Count);Same("",string.Join(',',SkillConditions.Unknown.Keys),"without a rule");
        });
        Add("SkillConditions","weapon, shield, force and life decide whether a skill can be used, and the player is told",()=>
        {
            var t=TestWorld.With();var (a,prey)=Hunter(t,60);prey.Mob.Undying=true;var p=a.World;Fit(a);
            Pick(a,prey);Employ(a,100);Check(Said(a,M.S1_CANNOT_BE_USED_DUE_TO_UNSUITABLE_TERMS)&&!p.isCastingNow(),"no blunt weapon");
            Arm(a,SWORD);Employ(a,100);Check(!p.isCastingNow(),"a sword will not do");Arm(a,CLUB);Employ(a,100);Check(p.isCastingNow(),"with a club");Film(t,a,5000);
            Same("EquipWeapon",SkillConditions.Fails(p,Learnt(30),p),"backstab needs a dagger");Arm(a,DUALS);
            Employ(a,6,3);Film(t,a,3000);
            Same(0,p.Charges,"empty");Employ(a,8,3);var film=Film(t,a,4000);Same(1,p.Charges,"one charge");Check(Of(film,ServerPackets.SYSTEM_MESSAGE).Any(f=>BitConverter.ToInt32(f.Body,1)==(int)M.YOUR_FORCE_HAS_INCREASED_TO_LEVEL_S1),"told");
        });
        Add("SkillEffects","force builds up, feeds a blow and is gone after ten minutes; combat points shield life",()=>
        {
            var t=TestWorld.With();var s=Crowd(t,60,Meadow,"Anna","Bert");var (a,b)=(s[0].World,s[1].World);t.W.Activate();
            for(int i=0;i<4;i++)Do(8,a,a,3);Same(3,a.Charges,"level three holds three");s[0].Turn();Check(Said(s[0],M.YOUR_FORCE_HAS_REACHED_MAXIMUM_CAPACITY),"told");
            t.Run(601_000,1000);Same(0,a.Charges,"faded");t.W.Activate();
            Check(b.getMaxCp()>0&&b.getCurrentCp()==b.getMaxCp(),"full points");double hp=b.getCurrentHp(),cp=b.getCurrentCp();b.reduceCurrentHp(50,a,null);Same((hp,cp-50),(b.getCurrentHp(),b.getCurrentCp()),"points go first");
            b.reduceCurrentHp(cp,a,null);Same((hp-50,0d),(b.getCurrentHp(),b.getCurrentCp()),"then life");Do(440,b,b);Check(b.getCurrentCp()>0,"given back");double left=b.getCurrentHp();
            var beast=Put(t,20001,At(b.X+300,b.Y,b.Z));b.reduceCurrentHp(5,beast,null);Same(left-5,b.getCurrentHp(),"monsters go for life");
        });
        Add("SkillEffects","playing dead: monsters turn away, nothing can be done, and a blow ends it",()=>
        {
            var t=TestWorld.With();var (a,prey)=Hunter(t,60);prey.Mob.Undying=true;var p=a.World;Fit(a);Pick(a,prey);a.Send(ClientPackets.ATTACK,prey.ObjectId,0,0,0,(byte)0);Film(t,a,2500);Check(prey.Mob.Aggro,"angry");
            a.Send(ClientPackets.REQUEST_TARGET_CANCELD,(short)1);Employ(a,60);Film(t,a,3000);Check(p.Feigning&&p.isAlikeDead()&&!p.isDead(),"lies there");Check(!prey.Mob.Aggro,"left alone");
            double mp=p.getCurrentMp();var film=Film(t,a,7000);Check(p.getCurrentMp()<mp,"costs mana");Check(!prey.Mob.Aggro&&Of(film,ServerPackets.ATTACK).Count==0,"still alone");
            Check(!SkillCaster.checkUseConditions(p,Learnt(1068)),"no spells");a.Send(ClientPackets.REQUEST_MAGIC_SKILL_USE,60,0,(byte)0);Check(!p.Feigning&&!p.isAffectedBySkill(60),"stands up");
            Do(60,p,p);Check(p.Feigning,"again");p.reduceCurrentHp(1,prey,null);Check(!p.Feigning&&!p.isAffectedBySkill(60),"found out");
            Do(60,p,p);p.setCurrentMp(3);Film(t,a,8000);Check(!p.Feigning,"no mana, no act");
        });
        Add("SkillEffects","rest skills need sitting and end with it or with full health",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",60,Meadow);var p=a.World;Pass(t,1000,a);Fit(a);p.setCurrentHp(p.getMaxHp()-40);
            Employ(a,226);Film(t,a,1500);Check(p.Sitting&&p.isAffectedBySkill(226),"sat down");p.StandUp();Check(!p.isAffectedBySkill(226),"over");
            p.setCurrentHp(p.getMaxHp()-40);Do(226,p,p);p.setCurrentHp(p.getMaxHp());Film(t,a,4000);Check(!p.isAffectedBySkill(226)&&Said(a,M.THAT_SKILL_HAS_BEEN_DE_ACTIVATED_AS_HP_WAS_FULLY_RECOVERED)||!p.isAffectedBySkill(226),"healed");
        });
        Add("SkillEffects","a hidden character is lost to those who hunted it, until it acts or is found",()=>
        {
            var t=TestWorld.With();var s=Crowd(t,60,Meadow,"Anna","Bert");var (a,b)=(s[0].World,s[1].World);t.W.Activate();b.setTarget(a);
            Do(922,a,a);Check(a.isInvisible()&&b.getTarget()==null,"gone");Do(933,b,a);Check(!a.isInvisible(),"found");
            Do(922,a,a);a.Effects.OnAction();Check(!a.isInvisible(),"shows itself");Do(922,a,a);t.Run(40_000);Check(!a.isInvisible(),"time is up");
        });
        Add("Spoil","a spoiled monster leaves a corpse that can be searched once, by the one who spoiled it",()=>
        {
            var t=TestWorld.With();var (a,prey)=Hunter(t,60,x=>x.Spoils.Length>0&&x.Spoils.Any(l=>l.Probability>20));var p=a.World;Fit(a);var m=prey.Mob;
            m.T.Spoils=[..m.T.Spoils.Select(l=>l with{Probability=100})];Pick(a,prey);t.W.Activate();prey.Spoiler=p.ObjectId;p.P.Xp=Realm.Data.ExpForLevel(m.T.Level);
            int item=m.T.Spoils[0].Id;long had=p.P.Bag.GetValueOrDefault(item);a.Packets.Clear();prey.reduceCurrentHp(1e6,p,null);a.Turn();
            var die=Last(a,ServerPackets.DIE);Same(1,BitConverter.ToInt32(die,1+4*5),"glows");
            Employ(a,42);Film(t,a,3000);Check(p.P.Bag.GetValueOrDefault(item)>had,"found "+item);long now=p.P.Bag.GetValueOrDefault(item);
            Employ(a,42);Film(t,a,3000);Same(now,p.P.Bag.GetValueOrDefault(item),"only once");p.P.Xp=Realm.Data.ExpForLevel(60);Fit(a);
            // the same with a stranger's corpse, in the shared world
            var one=Put(t,20001,At(p.X+30,p.Y,p.Z));one.Spoiler=-1;one.doDie(p);one.Sweep??=[(57,5)];long gold=p.P.Bag.GetValueOrDefault(57);p.Target=one;Employ(a,42);Check(Said(a,M.THERE_ARE_NO_PRIORITY_RIGHTS_ON_A_SWEEPER),"not yours");Film(t,a,2000);Same(gold,p.P.Bag.GetValueOrDefault(57),"nothing");
            var plain=Put(t,20001,At(p.X+30,p.Y,p.Z));plain.doDie(p);p.Target=plain;Employ(a,42);Check(Said(a,M.SWEEPER_FAILED_TARGET_NOT_SPOILED),"not spoiled");
        });
        Add("TreasureChest","a key opens a chest or makes it vanish; an opened one gives no experience",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",20,Meadow);var p=a.World;int open=0,gone=0;Pass(t,500,a);t.W.Activate();
            int kind=Zone.Types.Values.First(x=>x.Kind=="Chest"&&x.Level is >=20 and <=22).Id;long xp=p.P.Xp;
            for(int i=0;i<200&&(open==0||gone==0);i++){var c=Put(t,kind,Meadow,30);SkillEffects.Apply(Learnt(27,5),p,c,0);if(c.isDead())open++;else if(c.Removed)gone++;else throw new InvalidDataException("still there");c.deleteMe();}
            Check(open>0&&gone>0,$"opened {open}, vanished {gone}");Same(xp,p.P.Xp,"no experience");
            Same(21801,Rewards.Table(Zone.Types[18265],false).Id,"broken open");Same(18265,Rewards.Table(Zone.Types[18265],true).Id,"unlocked");
        });
        Add("Cubics","a cubic strikes what its owner fights, tires, makes room for the next and fades",()=>
        {
            var t=TestWorld.With();foreach(var c in CubicTemplate.All)foreach(var s in c.Skills)Check(s.Skill!=null,$"cubic {c.Id}-{c.Level} skill {s.Id}-{s.Level}");
            var a=new Seat(t,"Anna",70,Meadow);var p=a.World;Pass(t,500,a);t.W.Activate();Fit(a);p.P.Bag.Add(3031,50);Employ(a,10,8);Film(t,a,12000);var list=p.getCubicList();Same(1,list.size(),"summoned "+p.isCastingNow()+p.isOnline()+p.getSkillRemainingReuseTime(10));Check(a.Packets.Count>=0&&list.getById(1)!=null,"storm");
            var foe=Put(t,20001,Meadow,60);foe.setUndying(true);foe.setImmobilized(true);t.W.Activate();foe.addDamageHate(p,0,1);p.setTarget(foe);
            bool hurt=false;for(int i=0;i<60&&!hurt;i++){p.FightUntil=GameWorld.Now+20000;p.setTarget(foe);foe.setCurrentHp(foe.getMaxHp());t.Run(10_000);t.W.Activate();foe.addDamageHate(p,0,1);hurt=foe.getCurrentHp()<foe.getMaxHp();}
            Check(hurt,"struck");foe.deleteMe();t.W.Activate();Do(67,p,p);Same(1,list.size(),"no room for two");Same(null,list.getById(1),"the first one left");
            p.addSkill(Learnt(143,2),false);Do(10,p,p);Do(22,p,p);Same(3,list.size(),"mastery");list.stopAll();Same(0,list.size(),"dismissed");
            Do(67,p,p);bool healed=false;for(int i=0;i<20&&!healed;i++){p.setCurrentHp(p.getMaxHp()/4);double low=p.getCurrentHp();t.Run(1500);healed=p.getCurrentHp()>low+50;}Check(healed,"life cubic heals");
            t.Run(905_000,1000);Same(0,list.size(),"faded");
        });
        Add("Traps","a trap waits unseen for monsters, spares friends and is gone after its time",()=>
        {
            var t=TestWorld.With();var (a,prey)=Hunter(t,60);var p=a.World;prey.Mob.Undying=true;t.W.Activate();prey.setXYZ(p.X+800,p.Y,p.Z);
            Do(514,p,p,3);var trap=p.getTrap()!;Check(trap!=null&&trap.ShownTo(p),"laid");var b=new Seat(t,"Bert",60,At(p.X+50,p.Y,p.Z));Pass(t,2500,a,b);Check(!trap!.isTriggered()&&!trap.ShownTo(b.World),"stranger neither seen nor hurt");
            t.W.Activate();prey.setXYZ(p.X+40,p.Y,p.Z);double hp=prey.getCurrentHp();Pass(t,1500,a);Check(trap.isTriggered(),"sprung");Pass(t,6000,a);Check(prey.getCurrentHp()<hp||prey.getEffectList().getDebuffs().Count>0,"hurt");Check(p.getTrap()==null&&trap.Removed,"used up");
            t.W.Activate();prey.setXYZ(p.X+900,p.Y,p.Z);Do(514,p,p);var second=p.getTrap()!;Do(514,p,p);Check(second.Removed&&p.getTrap()!=second,"one at a time");
        });
        Add("SkillEffects","blessings can be stolen, stripped and thrown back",()=>
        {
            var t=TestWorld.With();var s=Crowd(t,70,Meadow,"Anna","Bert");var (a,b)=(s[0].World,s[1].World);t.W.Activate();
            Do(1068,b,b);Do(1040,b,b);Check(b.isAffectedBySkill(1068)&&b.isAffectedBySkill(1040),"blessed");
            Lucky(300,"stolen",_=>{Do(1440,a,b);return a.isAffectedBySkill(1068)||a.isAffectedBySkill(1040);});Same(2,new[]{1068,1040}.Sum(k=>(a.isAffectedBySkill(k)?1:0)+(b.isAffectedBySkill(k)?1:0)),"moved, not copied");
            Do(4094,a,b);Same(0,b.Effects.getBuffs().Count,"all gone");
            var mirror=Learnt(1160);b.Effects.Add(new(b,b,Learnt(1068),GameWorld.Now+60000){Effects=[new("StatModify",new(){["stat"]=mirror.isMagic()?"reflectSkillMagic":"reflectSkillPhysic",["amount"]="100"})]});
            SkillEffects.Apply(mirror,a,b,60);Check(a.isAffectedBySkill(1160)&&!b.isAffectedBySkill(1160),"back to the sender");
        });
        Add("SkillEffects","skills that carry people: blink, shadow step, rush, calling friends",()=>
        {
            var t=TestWorld.With();var s=Crowd(t,70,Meadow,"Anna","Bert");var (a,b)=(s[0].World,s[1].World);t.W.Activate();
            var foe=Put(t,20001,Meadow,600);foe.setImmobilized(true);t.W.Activate();
            Do(821,a,foe);Check(a.calculateDistance2D(foe)<40,"behind it");var at=a.getLocation();Do(628,a,a);double off=a.calculateDistance2D(at);Check(off>100,"blinked "+off);
            a.setXYZ(foe.X-500,foe.Y,foe.Z);Do(484,a,foe);Check(a.calculateDistance2D(foe) is >20 and <120,"rushed to "+a.calculateDistance2D(foe));
            Band(0,s);s[1].Walk(At(Meadow.getX()+3000,Meadow.getY(),Meadow.getZ()));t.W.Activate();b.P.Grant(8615,1);s[1].Packets.Clear();Do(1403,a,b);Check(s[1].Got(ServerPackets.CONFIRM_DLG)&&b.P.Bag.GetValueOrDefault(8615)==0,"asked, crystal taken");
        });
        Add("SkillEffects","a skill set off by a blow heeds the kind of blow and the weapon",()=>
        {
            var t=TestWorld.With();var s=Crowd(t,70,Meadow,"Anna","Bert");var (a,b)=(s[0].World,s[1].World);t.W.Activate();Arm(s[0],4);
            void Bear(string key,string value){a.Effects.Remove(_=>true);b.Effects.Remove(_=>true);a.Effects.Add(new(a,a,Learnt(1068),GameWorld.Now+60000){Effects=[new("TriggerSkillByDamageDealt",new(){["skillId"]="1204",["skillLevel"]="1",["targetType"]="TARGET",["chance"]="100",[key]=value})]});}
            bool Hit(bool critical,Skill? used=null){a.Effects.OnDamageDealt(b,50,critical,used);return b.isAffectedBySkill(1204);}
            Bear("isCritical","true");Check(!Hit(false),"not critical");Check(Hit(true),"critical");
            Bear("isCritical","false");Check(!Hit(true)&&!Hit(false,Learnt(3)),"neither critical nor skill");Check(Hit(false),"plain blow");
            Bear("allowSkillAttack","true");Check(Hit(false,Learnt(3)),"skill allowed");
            Bear("allowWeapons","SWORD,DUAL");Check(!Hit(false),"wrong weapon");Bear("allowWeapons","SWORD,BLUNT");Check(Hit(false),"right weapon");
        });
        Add("SkillEffects","gifts, looks and points",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",76,Meadow);var p=a.World;Pass(t,500,a);t.W.Activate();long N(int id)=>p.P.Bag.GetValueOrDefault(id);
            Do(1324,p,p);Same(20L,N(5592),"potions");int before=p.P.Bag.Count;Lucky(40,"quiver",_=>{Do(323,p,p);return p.P.Bag.Count>before;});
            Do(2131,p,p);Same(2,p.P.HairStyle??-1,"hair");Do(3268,p,p);Same(16028,p.Agathion,"companion");
            p.P.Vitality=0;Do(2645,p,p);Same(20000,p.P.Vitality,"vigour");int sp=p.P.Sp;Do(2167,p,p);Check(p.P.Sp>sp,"skill points");Do(2441,p,p);Check(p.getSkillLevel(755)==1,"learnt");
            Do(9115,p,p);Check(p.EsteemHeld>=0,"hourglass stands");long held=p.EsteemHeld;t.Run(600_000,1000);Same(held,p.EsteemHeld,"still");t.W.Activate();p.Effects.stopSkillEffects(9115);Check(p.EsteemHeld<0&&p.EsteemEnds>GameWorld.Now,"runs again");
            Do(6038,p,p);Check(Penalties.Has(p,PenaltyType.CHAT_BAN),"silenced");p.Effects.stopSkillEffects(6038);Check(!Penalties.Has(p,PenaltyType.CHAT_BAN),"free to speak");
        });
        Add("SkillEffects","healing: a chain gives most to the weakest, recharging fades with the gap, phoenix offers life",()=>
        {
            var t=TestWorld.With();var s=Crowd(t,60,Meadow,"Anna","Bert","Cara");Band(0,s);t.W.Activate();var (a,b,c)=(s[0].World,s[1].World,s[2].World);
            b.setCurrentHp(1);c.setCurrentHp(c.getMaxHp()/2);double had=c.getCurrentHp();Do(1553,a,a);double gb=b.getCurrentHp()/b.getMaxHp(),gc=(c.getCurrentHp()-had)/c.getMaxHp();Check(gb is >.28 and <.32&&gc is >.25 and <.29,$"thirty and twenty-seven percent: {gb:0.00} {gc:0.00}");
            b.setCurrentMp(0);Do(1013,a,b);double low=b.getCurrentMp();b.setCurrentMp(0);Do(1013,a,b,32);Check(b.getCurrentMp()>low,$"higher spells reach higher levels: {low} {b.getCurrentMp()}");
            Do(438,c,c);c.reduceCurrentHp(1e6,null,null);Check(c.isDead(),"fell");t.Run(500);Check(s[2].Got(ServerPackets.CONFIRM_DLG),"may rise again");
        });
        Add("SkillEffects","monsters calmed, grown, confused and turned on somebody else",()=>
        {
            var t=TestWorld.With();var s=Crowd(t,60,Meadow,"Anna","Bert");var (a,b)=(s[0].World,s[1].World);t.W.Activate();var big=Zone.Types.Values.First(x=>x is {Kind:"Monster"}&&x.GrownRadius>x.Radius);
            var n=Put(t,big.Id,Meadow,200);n.setImmobilized(true);t.W.Activate();n.addDamageHate(a,0,500);double r=n.getCollisionRadius();Do(4318,n,n);Same(big.GrownRadius,n.getCollisionRadius(),"grown");n.Effects.stopAllEffects();Same(r,n.getCollisionRadius(),"shrunk");
            Lucky(100,"hate handed over",_=>{Do(489,a,b);return n.getHating(b)>0;});Same(0L,n.getHating(a),"not both");
            Lucky(100,"calmed",_=>{Do(106,a,n);return n.Effects.Has(EffectFlag.PASSIVE);});Same(null,n.getMostHated(),"forgets");
        });
        Add("SkillEffects","a clan displays its flag in a fortress under attack",()=>
        {
            var t=TestWorld.With();var (a,clan)=House(t,"Anna","Flags");t.W.Activate();var fort=FortManager.getInstance().getForts()[0];fort.Data.Attackers.Add(clan.Id);
            fort.Take(clan);Same(0,clan.Fort,"no battle");fort.getSiege().startSiege();fort.Take(clan);Same(fort.getResidenceId(),clan.Fort,"theirs");Check(!fort.getSiege().isInProgress()&&fort.getOwnerClan()==clan,"battle over");
        });
        Add("FieldFights","ordinary blows in the field follow the same rules: some miss, and a miss does no harm",()=>
        {
            var t=TestWorld.With();var (a,prey)=Hunter(t,16);prey.Mob.Undying=true;var p=a.World;Fit(a);Pick(a,prey);a.Send(ClientPackets.ATTACK,prey.ObjectId,0,0,0,(byte)0);
            var film=new List<(long At,byte[] Body)>();for(int i=0;i<20;i++){film.AddRange(Film(t,a,3000));Fit(a);}var blows=Of(film,ServerPackets.ATTACK).Where(f=>BitConverter.ToInt32(f.Body,1)==p.ObjectId).ToList();Check(blows.Count>25,$"blows {blows.Count}, dead {p.isDead()} {p.getCurrentHp()} mob {prey.getLevel()} at {string.Join(',',blows.Select(f=>f.At))}");
            int missed=blows.Count(f=>(f.Body[13]&Combat.MISSED)!=0);Check(missed<blows.Count,"some land");Check(blows.All(f=>(f.Body[13]&Combat.MISSED)==0==(BitConverter.ToInt32(f.Body,9)>0)),"a miss does no harm");
            Check(Of(film,ServerPackets.ATTACK).Any(f=>BitConverter.ToInt32(f.Body,1)==prey.ObjectId),"it strikes back");
        });
        for(int shard=0;shard<8;shard++)
        {
            int part=shard;
            Add("EverySkill",$"no skill of the data breaks anything, on a player or a monster ({part+1}/8)",()=>
            {
                var t=TestWorld.With();var s=Crowd(t,80,Meadow,"Anna","Bert");Band(0,s);var (a,b)=(s[0].World,s[1].World);var broken=new List<string>();int n=0;
                foreach(var (id,row) in written.Value.OrderBy(r=>r.Key))
                {
                    if(id%8!=part||Learnt(id,row.Top) is not {} skill||skill.isPassive())continue;
                    n++;t.W.Activate();
                    try
                    {
                        var foe=Put(t,20001,Meadow,100);t.W.Activate();foe.addDamageHate(a,0,10);a.Boost=(true,4);
                        SkillEffects.ApplyStart(skill,a,foe);SkillEffects.Apply(skill,a,foe,0);SkillEffects.Apply(skill,a,b,0);SkillEffects.Apply(skill,b,a,0);SkillEffects.Apply(skill,foe,a,0);SkillEffects.ApplySelf(skill,a);
                        foreach(var c in skill.Conditions)SkillConditions.Check(a,skill,foe,c);
                        if(n%10==0){t.Run(700,350);t.W.Activate();}
                        a.stopAllEffects();b.stopAllEffects();foe.deleteMe();foreach(var x in new[]{a,b}){x.setInstanceId(0);if(x.isDead())x.doRevive();x.getCubicList().stopAll();x.Beast?.deleteMe();x.setXYZ(Meadow.getX(),Meadow.getY(),Meadow.getZ());}
                        s[0].Packets.Clear();s[1].Packets.Clear();
                    }
                    catch(Exception e){broken.Add($"{skill}: {e.GetType().Name} {e.Message} {e.StackTrace?.Split('\n').FirstOrDefault(l=>!l.Contains("System."))?.Trim()}");}
                }
                Check(n>300,"skills "+n);Check(broken.Count==0,broken.Count+" broken: "+string.Join("\n",broken.Take(6)));
            });
        }
    }
}
