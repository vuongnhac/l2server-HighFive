namespace HighFiveQuests;
internal sealed partial class FeedableBeasts:NpcScript
{
    sealed record Growth(int Stage,int Chance,int[][] Next);
    static readonly int[] Tamed=[16013,16014,16015,16016,16017,16018,16020,16022,16024];
    public FeedableBeasts()
    {
        var ids=Choices.Keys.Select(k=>k.Item1).Concat(Tamed).Distinct().ToArray();
        addSkillSeeId(ids);addKillId(ids);
    }
    static void Say(Npc npc,Player p,NpcStringId line)
    {
        var packet=new NpcSay(npc,ChatType.GENERAL,line);
        if(line.ToString().Contains("S1"))packet.addStringParameter(p.getName());
        npc.broadcastPacket(packet);
    }
    public override void onSkillSee(Npc npc,Player caster,Skill skill,List<object> targets,bool isSummon)
    {
        if(npc.isDead()||!targets.Contains(npc)||skill.Id is not (2188 or 2189))return;
        Scene.Out.Add(Packets.SocialAction(npc.getObjectId(),2));
        if(Tamed.Contains(npc.Id))
        {
            if(npc.Owner==caster&&npc.getInt("feed")==skill.Id)
            {
                npc.set("lastFood",Scene.Now);
                Say(npc,caster,Lines[getRandom(3,Lines.Length-1)][0]);
            }
            return;
        }
        if(!Choices.TryGetValue((npc.Id,skill.Id+4455),out var row))return;
        if(getRandom(20)==0)Say(npc,caster,getRandomEntry(Lines[row.Stage]));
        if(getRandom(100)>=row.Chance)return;
        bool tame=row.Stage==2&&getRandom(2)==0;
        var next=row.Stage!=2?getRandomEntry(row.Next[0]):tame?
            row.Next[1][caster.isInCategory("MAGE_GROUP")?1:0]:row.Next[0][getRandom(5)==0?1:0];
        Grow(npc,caster,next,skill.Id);
    }
    internal void Grow(Npc old,Player player,int id,int food)
    {
        var pet=addSpawn(id,old);
        if(pet.Removed)return;
        old.deleteMe();
        pet.setRunning();
        if(Tamed.Contains(id))
        {
            foreach(var other in Scene.Units.Values.Where(n=>n.Owner==player&&Tamed.Contains(n.Id)))other.deleteMe();
            pet.Owner=player;
            pet.set("feed",food);
            pet.getAI().setIntentionFollow(player);
            Q00020_BringUpWithLove.checkJewelOfInnocence(player);
            Q00655_AGrandPlanForTamingWildBeasts.checkCrystalofPurity(player);
            if(getRandom(20)==0)Say(pet,player,(NpcStringId)getRandom(2024,2029));
        }
        else
        {
            pet.addDamageHate(player,0,99999);
            if(Mad.ContainsKey(id))startScriptTimer("polymorph Mad Cow",10000,pet,player);
        }
    }
    public override void onTimerEvent(string evt,Npc npc,Player player)
    {
        if(evt=="polymorph Mad Cow"&&!npc.isDead()&&Mad.TryGetValue(npc.Id,out int id))Grow(npc,player,id,0);
    }
}
