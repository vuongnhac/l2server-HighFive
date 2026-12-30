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
            if(beat%5==0)s.Turn();else {s.Game.Beat(s.Hero,GameWorld.Now).Wait();s.Got(ServerPackets.DIE);}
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
        Add("SkillPackets","timing follows Java: speed, the shortest casts the client can play, 400 ms between launch and effect",()=>
        {
            Skill S(int id)=>SkillData.getInstance().getSkill(id,1)!;
            /* 4000/333*333 is a hair short of 4000, in Java as well */Same((3599,3999),SkillCaster.Timing(S(1177),300,333),"Wind Strike");Same((1599,1999),SkillCaster.Timing(S(1177),300,666),"twice as fast");
            Same((150,550),SkillCaster.Timing(S(1177),300,5000),"magic floor");Same((680,1080),SkillCaster.Timing(S(3),300,333),"Power Strike");Same((100,500),SkillCaster.Timing(S(3),3000,333),"physical floor");
        });
        Add("SkillPackets","shared skills: blow, spell and buff are launched before the bar is full and work when it is",()=>
        {
            var t=TestWorld.With();var (a,prey)=Hunter(t,80);
            foreach(int id in new[]{100,1184,1068}){a.World.addSkill(SkillData.getInstance().getSkill(id,1)!,true);}
            foreach(int id in new[]{100,1184})
            {
                prey.Mob.Undying=true;prey.Mob.Hp=prey.Mob.T.Hp;a.World.setCurrentMp(9999);a.Walk(At(prey.X+30,prey.Y,prey.Z));a.Send(ClientPackets.ACTION,prey.ObjectId,0,0,0,(byte)0);
                var film=CastFilm(t,a,id,7000);int hit=Staged(film,a,id,prey.ObjectId,"skill "+id);
                var hurt=Of(film,ServerPackets.STATUS_UPDATE).First(f=>Ints(f.Body,1)[0]==prey.ObjectId);Check(hurt.At>=hit&&hurt.At<hit+50,$"skill {id} hurts at {hurt.At} of {hit}");
            }
            a.Send(ClientPackets.REQUEST_TARGET_CANCELD,(short)1);a.Packets.Clear();a.Send(ClientPackets.REQUEST_MAGIC_SKILL_USE,1068,0,(byte)0);
            Check(!a.Got(ServerPackets.MAGIC_SKILL_USE)&&a.Got(ServerPackets.ACTION_FAIL),"Might needs a target");
            a.Packets.Clear();a.Send(ClientPackets.ACTION,a.World.ObjectId,0,0,0,(byte)0);Check(a.World.Target==a.World&&a.Got(ServerPackets.MY_TARGET_SELECTED)&&!a.Got(ServerPackets.ACTION_FAIL),"picks oneself");
            a.World.setCurrentMp(9999);Staged(CastFilm(t,a,1068,7000),a,1068,a.World.ObjectId,"Might");Check(a.World.isAffectedBySkill(1068),"blessed");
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
            var film=CastFilm(t,a,1184,7000);long hit=Ints(Of(film,ServerPackets.MAGIC_SKILL_USE).Single().Body,1)[4];
            var blows=Of(film,ServerPackets.ATTACK).Where(f=>Ints(f.Body,1)[0]==a.World.ObjectId).Select(f=>f.At).ToArray();
            Check(blows.All(at=>at>=hit),"no blow during the cast: "+string.Join(',',blows)+" of "+hit);Check(blows.Length>0,"and goes on after it");
        });
        Add("SkillPackets","an idle character is not told its unchanged state again and again",()=>
        {
            var t=TestWorld.With();var (a,_)=Hunter(t,40);Film(t,a,3000);var film=Film(t,a,5000);
            Same((0,0,0),(Of(film,ServerPackets.USER_INFO).Count,Of(film,ServerPackets.ITEM_LIST).Count,Of(film,ServerPackets.QUEST_LIST).Count),"silence");
            a.Game.Actor.P.Grant(57,5);a.Game.Actor.Dirty=true;Same(1,Of(Film(t,a,500),ServerPackets.ITEM_LIST).Count,"news");
        });
    }
}
