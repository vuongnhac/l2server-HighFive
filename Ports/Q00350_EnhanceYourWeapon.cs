using System.Xml.Linq;
namespace HighFiveQuests;

internal sealed class Q00350_EnhanceYourWeapon : Quest
{
    internal record Crystal(int Id,int Level,int Next);
    internal record Rule(int Chance,bool NeedsSkill,string Scope);
    static readonly XElement root=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","LevelUpCrystalData.xml"));
    internal static readonly Dictionary<int,Crystal> Crystals=root.Element("crystal")!.Elements("item")
        .Select(x=>new Crystal((int)x.Attribute("itemId")!,(int)x.Attribute("level")!,(int)x.Attribute("leveledItemId")!)).ToDictionary(c=>c.Id);
    static readonly Dictionary<int,Dictionary<int,Rule>> rules=[];
    static Q00350_EnhanceYourWeapon()
    {
        foreach(var mob in root.Element("npc")!.Elements("item"))
        {
            int id=(int)mob.Attribute("npcId")!;
            if(!rules.TryGetValue(id,out var table))rules[id]=table=[];
            foreach(var d in mob.Elements("detail"))
            {
                var rule=new Rule((int)Math.Min(100,((int?)d.Attribute("chance")??5)*HighFiveWorld.PlayerConfig.SOUL_CRYSTAL_CHANCE_MULTIPLIER),(bool?)d.Attribute("skill")??false,(string?)d.Attribute("absorbType")??"LAST_HIT");
                var levels=d.Attribute("maxLevel") is {} max?Enumerable.Range(0,(int)max+1):d.Attribute("levelList")!.Value.Split(',').Select(int.Parse);
                foreach(int level in levels)table[level]=rule;
            }
        }
    }
    public Q00350_EnhanceYourWeapon()
    {
        Id=350;addStartNpc(30115,30856,30194);addTalkId(30115,30856,30194);
        var ids=rules.Keys.ToArray();addSkillSeeId(ids);addKillId(ids);
    }
    static bool HasBasic(Player p)=>p.P.Bag.Keys.Any(id=>id is >=4629 and <=4664);
    public override string onTalk(Npc npc,Player p)
    {
        var state=getQuestState(p,true)!;
        return npc.Id+(state.isCreated()?(p.getLevel()<40?"-lvl.htm":"-01.htm"):HasBasic(p)?"-03.htm":"-21.htm");
    }
    public override string? onEvent(string evt,Npc npc,Player p)
    {
        var state=getQuestState(p,false);
        if(state==null||!Starts.Contains(npc.Id))return null;
        if(evt=="exit.htm")
        {
            for(int i=4629;i<=4664;i++)takeItems(p,i,-1);
            state.exitQuest(true,true);
            return getHtm(p,evt).Replace("%npcname%",npc.getName());
        }
        if(!evt.StartsWith(npc.Id+"-")||p.getLevel()<40)return null;
        if(evt.EndsWith("-04.htm"))state.startQuest();
        else if(state.isStarted()&&!HasBasic(p))
        {
            int id=evt[6..] switch{"09.htm"=>4629,"10.htm"=>4640,"11.htm"=>4651,_=>0};
            if(id!=0){giveItems(p,id,1);p.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");}
        }
        return evt;
    }
    public override void onSkillSee(Npc npc,Player p,Skill skill,List<object> targets,bool summon)
    {
        if(skill.Id==2096&&targets.Contains(npc)&&!p.isDead()&&npc.isAttackable()&&!npc.isDead()&&rules.ContainsKey(npc.Id))
            npc.set("absorb/"+p.getObjectId(),npc.getCurrentHp());
    }
    internal Func<int,int> Roll=getRandom;
    public override void onKill(Npc npc,Player killer,bool summon)
    {
        if(!rules.TryGetValue(npc.Id,out var table)||!npc.isAttackable())return;
        var key="absorb/"+killer.getObjectId();
        bool valid=npc.Vars.TryGetValue(key,out var hp)&&Convert.ToDouble(hp)<=npc.getMaxHp()/2d;
        foreach(var k in npc.Vars.Keys.Where(k=>k.StartsWith("absorb/")).ToArray())npc.remove(k);
        var party=table.Values.Any(r=>r.Scope!="LAST_HIT")?killer.Group?.getMembers()??[killer]:[killer];
        Dictionary<Player,Crystal> candidates=[];
        int max=0;
        foreach(var member in party)
        {
            if(member.getInstanceId()!=killer.getInstanceId()||LocationUtil.Distance(killer.Position,member.Position,true)>1500||
                getQuestState(member,false)?.isStarted()!=true)continue;
            var ids=member.P.Bag.Keys.Where(Crystals.ContainsKey).Take(2).ToArray();
            if(ids.Length!=1)continue;
            var crystal=Crystals[ids[0]];
            candidates[member]=crystal;
            if(table.ContainsKey(crystal.Level))max=Math.Max(max,crystal.Level);
        }
        if(candidates.Count==0||!table.TryGetValue(max,out var rule)||rule.NeedsSkill&&!valid)return;
        void Award(Player member)
        {
            if(!candidates.TryGetValue(member,out var c))return;
            if(!table.TryGetValue(c.Level,out var info)){member.sendPacket(SystemMessageId.THE_SOUL_CRYSTAL_IS_REFUSING_TO_ABSORB_THE_SOUL);return;}
            if(Roll(100)>info.Chance){member.sendPacket(SystemMessageId.THE_SOUL_CRYSTAL_WAS_NOT_ABLE_TO_ABSORB_THE_SOUL);return;}
            takeItems(member,c.Id,1);giveItems(member,c.Next,1);
            member.sendPacket(SystemMessageId.THE_SOUL_CRYSTAL_SUCCEEDED_IN_ABSORBING_A_SOUL);
        }
        switch(rule.Scope)
        {
            case "LAST_HIT":Award(killer);break;
            case "FULL_PARTY":foreach(var p in party)Award(p);break;
            case "PARTY_ONE_RANDOM":Award(party[Roll(party.Count)]);break;
            case "PARTY_RANDOM":
                var remaining=party.ToList();
                while(remaining.Count>0&&Roll(100)<33)
                {
                    int i=Roll(remaining.Count);Award(remaining[i]);remaining.RemoveAt(i);
                }
                break;
        }
    }
}
