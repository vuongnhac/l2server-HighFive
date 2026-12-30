namespace HighFiveQuests;
internal sealed class Orfen : RaidEncounter
{
    static readonly Location[] field=[new(55024,17368,-5412),new(53504,21248,-5486),new(53248,24576,-5262)];
    bool retreat;
    long next;
    public Orfen():base(29014,new(43728,17220,-4342),48,20)
    {
        addSkillSeeId(29014);addAttackId(29016,29018);
    }
    protected override Location Choose()=>field[getRandom(10) switch {<4=>0,<7=>1,_=>2}];
    protected override void Spawned(Npc n)
    {
        retreat=LocationUtil.Distance(nest,n.getLocation(),true)<200;
        for(int i=0;i<4;i++)
        {
            var m=addMinion(n,29016);
            m.teleToLocation(n.getX()+(i<2?100:-100),n.getY()+(i%2==0?100:-100),n.getZ());
            followers.Add(m);
        }
    }
    protected override void Update(Npc n)
    {
        if(Scene.Now<next)return;
        next=Scene.Now+10000;
        if(retreat&&n.getCurrentHpPercent()>95||!RaidRooms.Room12013.Contains(n.getLocation()))
        {
            if(n.getCurrentHpPercent()>95)retreat=false;
            n.clearAggroList();n.teleToLocation(retreat?nest:field[getRandom(3)]);
        }
        foreach(var m in followers)
            if(LocationUtil.Distance(m.getLocation(),n.getLocation(),false)>3000)
            {m.clearAggroList();m.teleToLocation(n.getLocation());}
    }
    static void Pull(Npc n,Player p)
    {
        p.teleToLocation(n.getLocation());n.setTarget(p);n.doCast(new Skill(4063,1));
    }
    public override void onSkillSee(Npc n,Player p,Skill s,List<object> targets,bool summon)
    {
        if(n==boss&&!n.isDead()&&getRandom(5)==0&&LocationUtil.Distance(n.getLocation(),p.Position,false)<=1000)Pull(n,p);
    }
    public override void onAttack(Npc n,Player p,int damage,bool summon,Skill? skill)
    {
        if(n.isDead())return;
        if(n==boss)
        {
            if(!retreat&&n.getCurrentHpPercent()<50)
            {retreat=true;n.clearAggroList();n.teleToLocation(nest);}
            else if(LocationUtil.Distance(n.getLocation(),p.Position,false) is >300 and <=1000&&getRandom(10)==0)Pull(n,p);
            Save(n);
        }
        else if(n.getId()==29018&&n.getCurrentHpPercent()<50&&!n.isCastingNow())
        {n.setTarget(n);n.doCast(new Skill(4516,1));}
    }
}
