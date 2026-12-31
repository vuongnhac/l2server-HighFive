using HighFiveQuests;
internal static class QuestArenaChecks
{
    static void Check(bool ok,string message){if(!ok)throw new InvalidDataException(message);}
    internal static void Run()
    {
        var p=new Player(new Progress{Xp=Realm.Data.ExpForLevel(81)},0,32);
        var scene=new ScriptScene{Viewer=p};
        p.Session=scene;p.Position=new(74120,-101920,-960);
        var quest=new Q00311_ExpulsionOfEvilSpirits{Scene=scene};
        quest.Initialize();
        var chief=new Npc(32655);
        Check(quest.onTalk(chief,p)=="cheiren_q0311_01.htm","Chairen level");
        quest.onEvent("cheiren_q0311_04.htm",chief,p);
        Check(p.P.Stages[311]==1,"Q311 start");
        scene.Run(5000);
        var guardian=scene.Units.Values.Single(n=>n.Id==18811);
        scene.Run(6000);
        Check(p.Destination?.X==71986&&p.isAffectedBySkill(6148),"altar kick");
        p.Destination=null;p.P.Grant(14848,1);scene.Run(9000);
        Check(p.Destination==null,"altar pendant");
        guardian.setTarget(p);guardian.Body!.Hp=1;
        quest.onAttack(guardian,p,10,false);
        Check(guardian.Body.Invulnerable&&scene.Units.Values.Any(n=>n.Id==18808),"Varangka spawn");
        var duel=new Q00230_TestOfTheSummoner{Scene=scene};
        duel.getQuestState(p,true)!.startQuest();
        Npc Spawn(int id)=>scene.Spawn(id,p.Position,false,0);
        var pet=Spawn(12564);pet.Owner=p;p.Summon=pet;
        var enemy=Spawn(27102);
        p.P.Grant(3360,1);
        duel.onAttack(enemy,p,1,true);
        Check(enemy.Rival==pet&&p.P.Bag.ContainsKey(3361),"summon challenge");
        duel.onKill(enemy,p,true);duel.onKill(enemy,p,true);
        Check(p.P.Bag.GetValueOrDefault(3364)==1,"victory crystal");
        enemy=Spawn(27102);p.P.Grant(3360,1);
        duel.onAttack(enemy,p,1,true);duel.onAttack(enemy,p,1,false);
        Check(p.P.Bag.ContainsKey(3362)&&enemy.Removed,"summoner interference");
        enemy=Spawn(27102);p.P.Grant(3360,1);duel.onAttack(enemy,p,1,true);
        Servitors.Defeat(enemy,pet);Servitors.Defeat(enemy,pet);
        Check(p.P.Bag.GetValueOrDefault(3363)==1&&!p.P.Bag.ContainsKey(3361),"defeat crystal");
        var eater=new SinEater{Scene=scene};int messages=scene.Out.Count;eater.onSpawn(pet);
        Check(scene.Out.Count==messages+1,"pet greeting");
        var night=new EilhalderVonHellmann();
        var boss=Spawn(25328);boss.Body!.Aggro=true;
        Check(night.Enabled(false,boss.Body,0),"night combat");
        boss.Body.Aggro=false;
        Check(night.Enabled(false,boss.Body,29999)&&!night.Enabled(false,boss.Body,30000),"night grace period");
        Check(DayNightSpawns.Visible(DayNightSpawns.Phase("nightTime"),true)&&!DayNightSpawns.Visible(DayNightSpawns.Phase("dayTime"),true),"day groups");
        Console.WriteLine("PASS Q311 altar, pendant, Varangka, Q230 victory, foul, defeat, pet greeting, day/night");
        var bandit=new Q00504_CompetitionForTheBanditStronghold{Scene=scene};
        var hall=scene.Estates.Hall(35).getSiege();
        var messenger=new Npc(35437);
        Check(bandit.onTalk(messenger,p)=="35437-05.htm","Q504 leader only");
        p.Guild=new Clan{Founder=p.getObjectId(),Level=4,Id=99};
        hall.RegistrationStartsUnix=(int)DateTimeOffset.UtcNow.ToUnixTimeSeconds()-10;
        hall.NextUnix=hall.RegistrationStartsUnix+600;
        hall.Attackers.UnionWith([1,2,3,4,5]);
        Check(bandit.onTalk(messenger,p)=="35437-00.htm","Q504 five challengers");
        hall.Attackers.Remove(5);
        Check(bandit.onTalk(messenger,p)=="35437-01.htm","Q504 entry");
        p.P.Grant(4332,29);
        bandit.onKill(new Npc(20570),p,true);
        Check(bandit.onTalk(messenger,p)=="35437-02.htm","no summon drop");
        p.P.Grant(4332,1);
        Check(bandit.onTalk(messenger,p)=="35437-03.htm"&&p.P.Bag[5009]==1&&!p.P.Bag.ContainsKey(4332),"Q504 payout");
        hall.NextUnix++;
        bandit.onTalk(messenger,p);
        Check(!p.P.Bag.ContainsKey(5009),"Q504 new siege");
        var trial=new Q10275_ContainingTheAttributePower{Scene=scene};
        foreach(var (npcId,weapon,stage,monster,element) in new[]{(32325,13845,2,27380,2635),(32326,13881,7,27381,2636)})
        {
            var hero=new Player(new Progress{Xp=Realm.Data.ExpForLevel(80)},0,42);
            var teacher=new Npc(npcId);
            var state=trial.getQuestState(hero,true)!;
            state.setCond(stage);
            trial.onEvent($"{npcId}-03.html",teacher,hero);
            hero.P.Wielded=weapon;
            Check(hero.TrialPower(monster)==10&&hero.P.Bag[weapon]==1,"trial weapon");
            state.setCond(stage+2);
            trial.onEvent($"{npcId}-09.html",teacher,hero);
            Check(hero.isAffectedBySkill(element)&&hero.TrialPower(monster)==30,"trial blessing");
            state.setCond(stage+4);
            Check(trial.onEvent("0",teacher,hero)==null,"ore bounds");
            trial.onEvent("1",teacher,hero);trial.onEvent("1",teacher,hero);
            Check(hero.P.Bag[10521]==2&&state.isCompleted()&&hero.P.QuestWeapon==0,"trial single payout");
        }
        Console.WriteLine("PASS Q504 eligibility, quota, payout, rollover and Q10275 Yin/Yang sword, blessing and ore reward");
        var sc=new Q00350_EnhanceYourWeapon{Scene=scene,Roll=_=>0};
        sc.Initialize();
        var guide=new Npc(30115);
        var student=new Player(new Progress{Xp=Realm.Data.ExpForLevel(80)},0,70);
        sc.onTalk(guide,student);
        foreach(var step in new[]{"04","09","10"})sc.onEvent($"30115-{step}.htm",guide,student);
        Check(student.P.Bag.ContainsKey(4629)&&!student.P.Bag.ContainsKey(4640),"one crystal");
        var mob=Spawn(20583);
        void Absorb(){sc.onSkillSee(mob,student,new(2096,1),[mob],false);sc.onKill(mob,student,false);}
        Absorb();
        Check(student.P.Bag.ContainsKey(4629),"full HP");
        mob.Body!.Hp=(int)(mob.getMaxHp()/2);
        Absorb();
        Check(student.P.Bag.ContainsKey(4630),"half HP");
        var team=new Party(student,0);
        student.Group=team;
        foreach(int dist in new[]{1500,1501}){
            var peer=new Player(new Progress(),0,dist);
            peer.P.Stages[350]=1;peer.P.Grant(4639,1);
            peer.Position=new(student.Position.X+dist,student.Position.Y,student.Position.Z);
            peer.Group=team;team.Members.Add(peer);
        }
        sc.onKill(Spawn(29022),student,false);
        Check(team.Members[1].P.Bag.ContainsKey(5577)&&team.Members[2].P.Bag.ContainsKey(4639),"party range");
        Console.WriteLine("PASS Q350 crystal choice, HP threshold, party range");
        var wings=new Q00421_LittleWingsBigAdventure{Scene=scene};
        var cronos=Spawn(30610);var mimyu=Spawn(30747);
        student.P.Grant(3500,1);student.Session=scene;
        wings.onTalk(cronos,student);
        Check(wings.onEvent("30610-05.htm",cronos,student)=="30610-06.html","young dragon");
        DragonPet.Toggle(student,scene,3500);
        Check(DragonPet.Award(student,39234462)==19617231&&DragonPet.Level(student,3500)==55,"dragon XP");
        wings.onEvent("30610-05.htm",cronos,student);
        wings.onTalk(mimyu,student);
        wings.onEvent("30747-05.html",mimyu,student);
        Check(student.P.Bag.GetValueOrDefault(4325)==4,"fairy leaves");
        for(int tree=27185;tree<=27188;tree++){
            var trunk=Spawn(tree);
            var count=student.P.Bag[4325];
            for(int hit=0;hit<5000&&student.P.Bag.GetValueOrDefault(4325)==count;hit++)
                wings.onAttack(trunk,student,1,true);
            Check(student.P.Bag.GetValueOrDefault(4325)==count-1,"tree "+tree);
        }
        wings.onTalk(mimyu,student);
        DragonPet.Toggle(student,scene,3500);
        Check(wings.onTalk(mimyu,student)=="30747-16.html"&&student.P.Bag.ContainsKey(4422)&&!student.P.Bag.ContainsKey(3500)&&DragonPet.Level(student,4422)==55,"strider evolution");
        Console.WriteLine("PASS Q421 hatchling, four trees, leaves, strider evolution");
    }
}
