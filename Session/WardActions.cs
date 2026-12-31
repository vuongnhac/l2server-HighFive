using HighFiveQuests;
using static Wire;
internal sealed partial class Adventure
{
    (int Skill,Mob? Aim,long Due,Location Start)? transport;
    async Task OutpostCast(Hero h,int id,long now)
    {
        bool build=id==844;
        int time=id==847?180000:4000;
        var aim=build?null:target;
        if(player.P.War.Side is <81 or >89||scene.World!=null||Dead||now<cast||
           (build?(!player.isClanLeader()||player.P.Bag.GetValueOrDefault(2132)<120):
           (aim==null||aim.T.Id!=36590||aim.Hp<=0||aim.Distance(h)>(id==845?100:85)))||
           id==847&&!scene.Estates.Battle.HasFlag(player)){
            await send([31]);return;
        }
        Stop();transport=(id,aim,now+time,player.Position);cast=now+time;
        await send(Packet(72,h.Id,aim?.Id??h.Id,id,1,time,1000,h.X,h.Y,h.Z,0,aim?.X??h.X,aim?.Y??h.Y,aim?.Z??h.Z));
    }
    async Task FinishOutpostCast(Hero h,long now)
    {
        if(transport is not {} action)return;
        if(Dead||action.Start!=player.Position||scene.World!=null||player.P.War.Side is <81 or >89){
            transport=null;cast=now;await send([31]);return;
        }
        if(now<action.Due)return;
        transport=null;
        if(action.Skill==844&&player.isClanLeader()&&player.P.Bag.GetValueOrDefault(2132)>=120){
            var post=scene.Spawn(36590,player.Position,false,0);
            if(scene.Estates.Battle.Build(player,post))player.P.Grant(2132,-120);
            else post.deleteMe();
        }
        else if(action.Aim is {} m&&nearby.GetValueOrDefault(m.Id)==m&&m.Hp>0)SkillSeen(m,action.Skill,1);
        await FlushScene();await Update(h,h.Level);
    }
}
