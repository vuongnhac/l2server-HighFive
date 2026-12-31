using HighFiveWorld;

internal static partial class WorldPortChecks
{
    /// <summary>Lets time pass in the beats of the server and notes when each packet reached the client, counted from now.</summary>
    static List<(long At,byte[] Body)> Film(TestWorld t,Seat s,long ms)
    {
        var film=new List<(long,byte[])>();long from=GameWorld.Now;
        void Take(){foreach(var p in s.Packets)film.Add((GameWorld.Now-from,p));s.Packets.Clear();}
        Take();
        for(int beat=1;beat*50<=ms;beat++)
        {
            t.W.Activate();if(beat%5==0)t.W.Tick(from+beat*50);else t.W.Due(from+beat*50);
            if(beat%5==0)s.Turn();else {s.Got(ServerPackets.DIE);s.Game.Beat(s.Hero,GameWorld.Now).Wait();s.Got(ServerPackets.DIE);}
            Take();
        }
        return film;
    }
    static List<(long At,byte[] Body)> CastFilm(TestWorld t,Seat s,int skill,long ms)
    {
        s.Turn();s.Packets.Clear();s.Send(ClientPackets.REQUEST_MAGIC_SKILL_USE,skill,0,(byte)0);return Film(t,s,ms);
    }
    static List<(long At,byte[] Body)> Of(List<(long At,byte[] Body)> film,ServerPackets op)=>[..film.Where(f=>f.Body[0]==(byte)op)];
    /// <summary>72 and 107 at once with the same time, 84 exactly 400 ms before that time is over.</summary>
    static int Staged(List<(long At,byte[] Body)> film,Seat s,int skill,int target,string what)
    {
        var use=Of(film,ServerPackets.MAGIC_SKILL_USE);var gauge=Of(film,ServerPackets.SETUP_GAUGE);var launch=Of(film,ServerPackets.MAGIC_SKILL_LAUNCHED);
        Same((1,1,1),(use.Count,gauge.Count,launch.Count),what+": one of each");
        var u=Ints(use[0].Body,1);int hit=u[4];
        Same((s.World.ObjectId,target,skill,0L),(u[0],u[1],u[2],use[0].At),what+": cast begins");Check(Ints(gauge[0].Body,1).SequenceEqual([s.World.ObjectId,0,hit,hit]),what+": cast bar");
        Check(film.IndexOf(use[0])<film.IndexOf(gauge[0]),what+": bar after the cast");
        var l=Ints(launch[0].Body,1);Same((s.World.ObjectId,skill,1,target),(l[0],l[1],l[3],l[4]),what+": launch");
        Check(launch[0].At>=hit-400&&launch[0].At<hit-400+50,$"{what}: launched after {launch[0].At} of {hit} ms");
        Check(!film.Take(film.IndexOf(launch[0])).Any(f=>f.Body[0] is 0 or 8 or 51 or 73&&Ints(f.Body,1)[0] is var who&&(who==target||who==s.World.ObjectId)&&(f.Body[0]!=51||who==s.World.ObjectId)),what+": nothing cuts the cast short");
        return hit;
    }
    static void Casts()
    {
        Add("FieldFights","a distant enemy is run to and struck on arrival, and another step calls it off",()=>
        {
            var t=TestWorld.With();var (first,prey)=Hunter(t,40);first.Quit();prey.Mob.Undying=true;
            var a=new Seat(t,"Mina",40,At(prey.X+600,prey.Y,prey.Z));a.Turn();a.Send(ClientPackets.ACTION,prey.ObjectId,0,0,0,(byte)0);var mob=((IWorldSession)a.Game).Prey() as FieldPrey;mob!.Mob.Undying=true;
            a.Packets.Clear();a.Send(ClientPackets.ATTACK,prey.ObjectId,0,0,0,(byte)0);Check(a.Got(ServerPackets.MOVE_TO_PAWN)&&!a.Got(ServerPackets.ACTION_FAIL)&&!a.Got(ServerPackets.ATTACK),"runs first");
            var blows=Of(Film(t,a,8000),ServerPackets.ATTACK).Where(f=>Ints(f.Body,1)[0]==a.World.ObjectId).ToArray();double way=(600-55-mob.Mob.T.Radius)*1000/a.World.getRunSpeed();
            Check(blows.Length>0&&blows[0].At>=way-60&&blows[0].At<way+160,$"first blow at {(blows.Length>0?blows[0].At:-1)}, way takes {way}");
            a.Walk(At(prey.X+600,prey.Y,prey.Z));a.Game.Stop();a.Send(ClientPackets.ATTACK,prey.ObjectId,0,0,0,(byte)0);a.Game.Stop();Check(!Of(Film(t,a,5000),ServerPackets.ATTACK).Any(f=>Ints(f.Body,1)[0]==a.World.ObjectId),"called off");
        });
        Add("FieldFights","a walking character is where the client shows it, and a blow hurts in the middle of the swing",()=>
        {
            var t=TestWorld.With();var (first,prey)=Hunter(t,40);first.Quit();var a=new Seat(t,"Mina",40,At(prey.X+900,prey.Y,prey.Z));a.Turn();
            int x=a.Hero.X;a.Game.Walk(a.Hero,x-800,a.Hero.Y,a.Hero.Z,GameWorld.Now);Film(t,a,2000);double gone=x-a.Hero.X,due=2*a.World.getRunSpeed();
            Check(Math.Abs(gone-due)<due*.06,$"gone {gone} of {due}");Film(t,a,8000);Same(x-800,a.Hero.X,"at the end");
            a.Send(ClientPackets.ACTION,prey.ObjectId,0,0,0,(byte)0);var mob=(((IWorldSession)a.Game).Prey() as FieldPrey)!.Mob;mob.Undying=true;a.Packets.Clear();a.Send(ClientPackets.ATTACK,prey.ObjectId,0,0,0,(byte)0);
            var film=Film(t,a,4000);var hit=Of(film,ServerPackets.ATTACK).First(f=>Ints(f.Body,1)[0]==a.World.ObjectId);var hurt=Of(film,ServerPackets.STATUS_UPDATE).First(f=>film.IndexOf(f)>film.IndexOf(hit)&&Ints(f.Body,1)[0]==prey.ObjectId);
            Check(hurt.At-hit.At>=150,$"struck at {hit.At}, hurts at {hurt.At}");
        });
        Add("FieldFights","the client is told to stop before an item is taken, however short the way, and is free again",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Mina",40,Meadow);a.Turn();var p=a.World;
            foreach(var (away,up) in new[]{(5,0),(5,107),(38,107),(300,107)})
            {
                int from=p.X,z=p.Z;var coins=new DroppedItem(p,1,At(p.X+away,p.Y,p.Z+up),57,10);a.Turn();a.Packets.Clear();bool distant=p.calculateDistance2D(coins)>36;
                a.Send(ClientPackets.ACTION,coins.ObjectId,0,0,0,(byte)0);var film=Film(t,a,5000).Select(f=>f.Body).ToList();
                int stop=film.FindIndex(b=>b[0]==(byte)ServerPackets.STOP_MOVE),got=film.FindIndex(b=>b[0]==(byte)ServerPackets.GET_ITEM),free=film.FindLastIndex(b=>b[0]==(byte)ServerPackets.ACTION_FAIL);
                Check(stop>=0&&stop<got&&got<free,$"{away} away: stop {stop}, item {got}, free {free}");int run=film.FindIndex(b=>b[0]==(byte)ServerPackets.MOVE_TO_LOCATION);Check(run<stop&&(run>=0)==distant,"the run comes first");Check(!film.Any(b=>b[0]==(byte)ServerPackets.MOVE_TO_PAWN),"the client cannot run after an item by itself");
                Same(z,Ints(film[stop],1)[3],"stays on the ground");Check(!coins.Present,"taken");
            }
        });
        Add("FieldFights","haste reaches the client as Java tells it, and makes blows, steps and reuse faster",()=>
        {
            var t=TestWorld.With();var (first,prey)=Hunter(t,40);first.Quit();prey.Mob.Undying=true;var a=new Seat(t,"Mina",40,At(prey.X+40,prey.Y,prey.Z));a.Turn();
            // Bare running and walking speed, and how many times faster the client moves and strikes.
            (int Run,int Walk,double Move,double Attack) Told()
            {
                var b=WorldPackets.Info(a.Hero,seen:a.World);var mark=new byte[24];mark[0]=mark[4]=50;int at=b.AsSpan().IndexOf(mark);
                return (BitConverter.ToInt32(b,at-8),BitConverter.ToInt32(b,at-4),BitConverter.ToDouble(b,at+24),BitConverter.ToDouble(b,at+32));
            }
            int Blows(){a.Send(ClientPackets.ACTION,prey.ObjectId,0,0,0,(byte)0);(((IWorldSession)a.Game).Prey() as FieldPrey)!.Mob.Undying=true;a.Send(ClientPackets.ATTACK,prey.ObjectId,0,0,0,(byte)0);int n=Of(Film(t,a,6000),ServerPackets.ATTACK).Count(f=>Ints(f.Body,1)[0]==a.World.ObjectId);a.Game.Stop();Film(t,a,3000);return n;}
            var before=Told();double run=a.World.getRunSpeed(),walk=a.World.getWalkSpeed();int speed=a.World.getPAtkSpd(),slow=Blows();
            Check(Math.Abs(before.Run*before.Move-run)<.01,"the client runs as fast as the server");Check(Math.Abs(before.Attack-1.1*speed/300)<.01,$"swings at {before.Attack}");
            // Only the staff may go beyond the caps of the settings.
            a.World.P.AccessLevel=100;
            SkillData.getInstance().getSkill(7029,4)!.applyEffects(a.World,a.World);var after=Told();
            Same((before.Run,before.Walk),(after.Run,after.Walk),"bare speeds stay");Check(Math.Abs(after.Move/before.Move-5)<.01&&Math.Abs(after.Attack/before.Attack-5)<.03,$"five times as fast: {after}");
            Check(Math.Abs(after.Run*after.Move-a.World.getRunSpeed())<.01&&Math.Abs(a.World.getWalkSpeed()-5*walk)<.01,"walking too");
            int quick=Blows(),due=6000*a.World.getPAtkSpd()/500000;Check(quick>=due-2&&quick<=due+1&&quick>=slow*4,$"{quick} blows instead of {slow}, {due} due");
        });
        Add("FieldFights","a skill out of reach is cast after running to the target",()=>
        {
            foreach(int id in new[]{1177,1184})
            {
                var t=TestWorld.With();var (first,prey)=Hunter(t,40);first.Quit();var a=new Seat(t,"Mina",40,At(prey.X+1200,prey.Y,prey.Z),10);a.Turn();
                if(id==1184)a.World.addSkill(SkillData.getInstance().getSkill(id,1)!,true);a.World.setCurrentMp(9999);
                a.Send(ClientPackets.ACTION,prey.ObjectId,0,0,0,(byte)0);(((IWorldSession)a.Game).Prey() as FieldPrey)!.Mob.Undying=true;
                var film=CastFilm(t,a,id,14000);var use=Of(film,ServerPackets.MAGIC_SKILL_USE);Check(Of(film,ServerPackets.MOVE_TO_PAWN).Count>0,$"{id} runs");
                Check(use.Count==1&&use[0].At>1000,$"{id} cast after the run: "+string.Join(',',use.Select(u=>u.At)));Check(Of(film,ServerPackets.MAGIC_SKILL_LAUNCHED).Count==1,$"{id} launched");
            }
        });
        Add("FieldFights","loot falls to the ground, herbs work when picked up and never reach the bag",()=>
        {
            var t=TestWorld.With();var (a,_)=Hunter(t,40);var p=a.World;
            DroppedItem Fall(int item,long n,int away){var d=new DroppedItem(p,1,At(p.X+away,p.Y,p.Z),item,n);return d;}
            long gold=p.P.Bag.GetValueOrDefault(57);a.Packets.Clear();var coins=Fall(57,70,0);Check(a.Got(ServerPackets.DROP_ITEM),"seen falling");Same(gold,p.P.Bag.GetValueOrDefault(57),"not in the bag yet");
            a.Send(ClientPackets.ACTION,coins.ObjectId,0,0,0,(byte)0);Film(t,a,1500);Same(gold+70,p.P.Bag.GetValueOrDefault(57),"picked up");
            p.setCurrentHp(10);var herb=Fall(8600,1,0);a.Send(ClientPackets.ACTION,herb.ObjectId,0,0,0,(byte)0);Film(t,a,3000);Check(p.getCurrentHp()>10||p.isAffectedBySkill(2278),"herb heals");Same(0L,p.P.Bag.GetValueOrDefault(8600),"no herb in the bag");
            var far=Fall(57,5,600);a.Packets.Clear();a.Send(ClientPackets.ACTION,far.ObjectId,0,0,0,(byte)0);Check(a.Got(ServerPackets.MOVE_TO_LOCATION)&&far.Present,"runs to it");Film(t,a,8000);Check(!far.Present,"and takes it");Same(gold+75,p.P.Bag.GetValueOrDefault(57),"all of it");
        });
        Add("SkillPackets","timing follows Java: speed, the shortest casts the client can play, 400 ms between launch and effect",()=>
        {
            Skill S(int id)=>SkillData.getInstance().getSkill(id,1)!;
            /* 4000/333*333 is a hair short of 4000, in Java as well */Same((3599,3999),SkillCaster.Timing(S(1177),300,333),"Wind Strike");Same((1599,1999),SkillCaster.Timing(S(1177),300,666),"twice as fast");
            Same((150,550),SkillCaster.Timing(S(1177),300,5000),"magic floor");Same((680,1080),SkillCaster.Timing(S(3),300,333),"Power Strike");Same((100,500),SkillCaster.Timing(S(3),3000,333),"physical floor");
        });
        Add("SkillPackets","shared skills: blow, spell and buff are launched before the bar is full and work when it is",()=>
        {
            var t=TestWorld.With();var (a,prey)=Hunter(t,80);
            a.World.P.Bag.Wear(a.World.P.Bag.Add(4,1));/* a stunning blow needs a weapon in hand */foreach(int id in new[]{100,1184,1068}){a.World.addSkill(SkillData.getInstance().getSkill(id,1)!,true);}
            foreach(int id in new[]{100,1184})
            {
                a.Send(ClientPackets.REQUEST_TARGET_CANCELD,(short)1);prey.Mob.Undying=true;prey.Mob.Hp=prey.Mob.T.Hp;a.World.setCurrentMp(9999);a.Walk(At(prey.X+30,prey.Y,prey.Z));a.Send(ClientPackets.ACTION,prey.ObjectId,0,0,0,(byte)0);
                var film=CastFilm(t,a,id,7000);/* a blow of the prey may break the cast */for(int i=0;i<20&&Of(film,ServerPackets.MAGIC_SKILL_CANCELED).Count>0;i++)film=CastFilm(t,a,id,7000);
                int hit=Staged(film,a,id,prey.ObjectId,"skill "+id);
                var hurt=Of(film,ServerPackets.STATUS_UPDATE).First(f=>Ints(f.Body,1)[0]==prey.ObjectId);Check(hurt.At>=hit&&hurt.At<hit+50,$"skill {id} hurts at {hurt.At} of {hit}");
            }
            a.Send(ClientPackets.REQUEST_TARGET_CANCELD,(short)1);a.Packets.Clear();a.Send(ClientPackets.REQUEST_MAGIC_SKILL_USE,1068,0,(byte)0);
            Check(!a.Got(ServerPackets.MAGIC_SKILL_USE)&&a.Got(ServerPackets.ACTION_FAIL),"Might needs a target");
            a.Packets.Clear();a.Send(ClientPackets.ACTION,a.World.ObjectId,0,0,0,(byte)0);Check(a.World.Target==a.World&&a.Got(ServerPackets.MY_TARGET_SELECTED)&&!a.Got(ServerPackets.ACTION_FAIL),"picks oneself");
            a.World.setCurrentMp(9999);var might=CastFilm(t,a,1068,7000);for(int i=0;i<20&&Of(might,ServerPackets.MAGIC_SKILL_CANCELED).Count>0;i++)might=CastFilm(t,a,1068,7000);Staged(might,a,1068,a.World.ObjectId,"Might");Check(a.World.isAffectedBySkill(1068),"blessed");
        });
        Add("SkillPackets","skills of the session's own flow go through the same phases",()=>
        {
            foreach(int id in new[]{3,254,1177,1216})
            {
                var t=TestWorld.With();var (first,prey)=Hunter(t,40);first.Quit();int job=id switch{254=>53,1177 or 1216=>10,_=>0};
                var a=new Seat(t,"Mina",40,At(prey.X+30,prey.Y,prey.Z),job);a.World.P.PowerStrike=id==3;a.Turn();
                a.Send(ClientPackets.ACTION,prey.ObjectId,0,0,0,(byte)0);int mp=(int)a.World.getCurrentMp();
                var target=((IWorldSession)a.Game).Prey() as FieldPrey;Check(target!=null,"picked");int full=target!.Mob.Hp;
                var film=CastFilm(t,a,id,6500);int hit=Staged(film,a,id,id==1216?a.World.ObjectId:prey.ObjectId,"own skill "+id);
                Check(hit>=500&&(id is not (1177 or 1216)||hit>=550),"long enough to be played");
                if(id is 3 or 1177){var hurt=Of(film,ServerPackets.STATUS_UPDATE).First(f=>Ints(f.Body,1)[0]==prey.ObjectId);Check(hurt.At>=hit&&hurt.At<hit+50&&target.Mob.Hp<full,$"hurts at {hurt.At} of {hit}");}
                if(id==254)Check(target.Mob.Spoiler!=0,"spoiled");
            }
        });
        Add("SkillPackets","an own cast blocks steps and blows, can be broken off before the launch and not after",()=>
        {
            var t=TestWorld.With();var (first,prey)=Hunter(t,40);first.Quit();var a=new Seat(t,"Mina",40,At(prey.X+30,prey.Y,prey.Z),10);a.Turn();
            void Aim()=>a.Send(ClientPackets.ACTION,prey.ObjectId,0,0,0,(byte)0);
            Aim();a.Send(ClientPackets.REQUEST_MAGIC_SKILL_USE,1177,0,(byte)0);Check(a.Game.Bound,"stands still");a.Packets.Clear();
            a.Send(ClientPackets.REQUEST_TARGET_CANCELD,(short)0);Check(a.Got(ServerPackets.MAGIC_SKILL_CANCELED)&&!a.Game.Bound,"broken off");Check(Of(Film(t,a,6000),ServerPackets.MAGIC_SKILL_LAUNCHED).Count==0,"never launched");
            Aim();a.Send(ClientPackets.REQUEST_MAGIC_SKILL_USE,1177,0,(byte)0);int hit=Ints(a.Packets.Last(p=>p[0]==(byte)ServerPackets.MAGIC_SKILL_USE),1)[4];Film(t,a,hit/50*50-200);
            a.Packets.Clear();a.Send(ClientPackets.REQUEST_TARGET_CANCELD,(short)0);Check(!a.Got(ServerPackets.MAGIC_SKILL_CANCELED),"too late");
            var end=Film(t,a,500);Check(Of(end,ServerPackets.STATUS_UPDATE).Any(f=>Ints(f.Body,1)[0]==prey.ObjectId),"works all the same");
        });
        Add("SkillPackets","an automatic attack pauses while a skill is cast on a field monster",()=>
        {
            var t=TestWorld.With();var (a,prey)=Hunter(t,40);prey.Mob.Undying=true;a.World.addSkill(SkillData.getInstance().getSkill(1184,1)!,true);a.World.setCurrentMp(9999);
            a.Walk(At(prey.X+30,prey.Y,prey.Z));a.Send(ClientPackets.ACTION,prey.ObjectId,0,0,0,(byte)0);a.Send(ClientPackets.ATTACK,prey.ObjectId,0,0,0,(byte)0);
            Check(Of(Film(t,a,4000),ServerPackets.ATTACK).Any(f=>Ints(f.Body,1)[0]==a.World.ObjectId),"fights");
            // A blow of the prey may break the cast, which is a matter of chance and not what is looked at here.
            var film=CastFilm(t,a,1184,7000);for(int i=0;i<20&&Of(film,ServerPackets.MAGIC_SKILL_CANCELED).Count>0;i++)film=CastFilm(t,a,1184,7000);
            long hit=Ints(Of(film,ServerPackets.MAGIC_SKILL_USE).Single().Body,1)[4];
            var blows=Of(film,ServerPackets.ATTACK).Where(f=>Ints(f.Body,1)[0]==a.World.ObjectId).Select(f=>f.At).ToArray();
            Check(blows.All(at=>at>=hit),"no blow during the cast: "+string.Join(',',blows)+" of "+hit);Check(blows.Length>0,"and goes on after it");
        });
        Add("SkillPackets","an idle character is not told its unchanged state again and again",()=>
        {
            var t=TestWorld.With();var (a,_)=Hunter(t,40);Film(t,a,3000);var film=Film(t,a,5000);
            Same((0,0,0),(Of(film,ServerPackets.USER_INFO).Count,Of(film,ServerPackets.ITEM_LIST).Count+Of(film,ServerPackets.INVENTORY_UPDATE).Count,Of(film,ServerPackets.QUEST_LIST).Count),"silence");
            a.Game.Actor.P.Grant(57,5);a.Game.Actor.Dirty=true;Same(1,Of(Film(t,a,500),ServerPackets.INVENTORY_UPDATE).Count,"news");
        });
    }
}
