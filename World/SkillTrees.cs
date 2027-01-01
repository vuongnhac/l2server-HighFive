using System.Xml.Linq;
using HighFiveQuests;
using static Wire;
namespace HighFiveWorld;

/// <summary>A skill someone can teach and what it takes to learn it.</summary>
internal sealed class SkillLearn
{
    readonly XElement e;
    readonly ItemHolder[] items;
    readonly SkillHolder[] before;
    readonly Race[] races;
    internal readonly (int Slot,int Level)[] SubClasses;
    internal SkillLearn(XElement e)
    {
        this.e=e;
        items=e.Elements("item").Select(i=>new ItemHolder((int)i.Attribute("id")!,(long)i.Attribute("count")!)).ToArray();
        before=e.Elements("preRequisiteSkill").Select(s=>new SkillHolder((int)s.Attribute("id")!,(int)s.Attribute("lvl")!)).ToArray();
        races=e.Elements("race").Select(r=>Enum.Parse<Race>(r.Value.Trim())).ToArray();
        SubClasses=e.Elements("subClassConditions").Select(s=>((int)s.Attribute("slot")!,(int)s.Attribute("lvl")!)).ToArray();
    }
    public string getName()=>(string?)e.Attribute("skillName")??"";
    public int getSkillId()=>(int)e.Attribute("skillId")!;
    public int getSkillLevel()=>(int)e.Attribute("skillLevel")!;
    public int getGetLevel()=>(int?)e.Attribute("getLevel")??1;
    public int getLevelUpSp()=>(int?)e.Attribute("levelUpSp")??0;
    /// <summary>Lessons of another profession cost more, most of all when a fighter learns magic or the other way round.</summary>
    internal int SpFor(Player p)=>getLevelUpSp()*(SkillLists.Lesson(p) is var job&&job==p.getPlayerClass()?1:PlayerClasses.isMage(job)!=PlayerClasses.isMage(p.getPlayerClass())?3:2);
    public bool isAutoGet()=>(bool?)e.Attribute("autoGet")??false;
    public bool isLearnedByFS()=>(bool?)e.Attribute("learnedByFS")??false;
    /// <summary>The social rank a clan member needs, null for everybody.</summary>
    internal string? getSocialClass()=>e.Element("socialClass")?.Value.Trim();
    internal bool Residential=>(bool?)e.Attribute("residenceSkill")??false;
    public bool isLearnedByNpc()=>(bool?)e.Attribute("learnedByNpc")??false;
    public List<ItemHolder> getRequiredItems()=>getSkillId()==SkillTreeData.DIVINE_INSPIRATION&&!PlayerConfig.DIVINE_SP_BOOK_NEEDED?[]:[..items];
    public List<SkillHolder> getPreReqSkills()=>[..before];
    public List<Race> getRaces()=>[..races];
}
internal sealed class SkillTreeData
{
    static readonly SkillTreeData instance=new();
    public static SkillTreeData getInstance()=>instance;
    readonly Map<int,SkillLearn> subClass=Read("subClassSkillTree"),transform=Read("transformSkillTree"),squad=Read("subPledgeSkillTree"),pledge=Read("pledgeSkillTree"),collect=Read("collectSkillTree"),fishing=Read("fishingSkillTree");
    readonly Lazy<Dictionary<int,Map<int,SkillLearn>>> classes=new(()=>new[]{"StartingClass","1stClass","2ndClass","3rdClass"}
        .SelectMany(d=>Directory.GetFiles(DataFile.At("skillTrees",d),"*.xml")).SelectMany(f=>XElement.Load(f).Elements("skillTree")).Where(t=>t.Attribute("classId")!=null)
        .GroupBy(t=>(int)t.Attribute("classId")!).ToDictionary(g=>g.Key,g=>Rows(g.First())));
    readonly Dictionary<int,Map<int,SkillLearn>> transfer=XElement.Load(DataFile.At("skillTrees","transferSkillTree.xml")).Elements("skillTree")
        .ToDictionary(t=>(int)t.Attribute("classId")!,Rows);
    /// <summary>What comes with the rank and leaves with it.</summary>
    internal static readonly SkillHolder[] Noble=Ranked("nobleSkillTree"),Hero=Ranked("heroSkillTree");
    /// <summary>Skills of heroes and nobles belong to the character, whatever its class.</summary>
    internal static bool CharacterWide(int id)=>Array.Exists(Noble,s=>s.Id==id)||Array.Exists(Hero,s=>s.Id==id);
    static SkillHolder[] Ranked(string file)=>Read(file).Values.Select(s=>new SkillHolder(s.getSkillId(),s.getSkillLevel())).ToArray();
    static Map<int,SkillLearn> Read(string file)=>Rows(XElement.Load(DataFile.At("skillTrees",file+".xml")).Element("skillTree")!);
    /// <summary>Java keys rows by a hash of skill id and level.</summary>
    static Map<int,SkillLearn> Rows(XElement tree)
    {
        var map=new Map<int,SkillLearn>();
        foreach(var s in tree.Elements("skill").Select(s=>new SkillLearn(s)))map[Key(s.getSkillId(),s.getSkillLevel())]=s;
        return map;
    }
    static int Key(int id,int level)=>id*1021+level;
    /// <summary>Whether a skill belongs to one of the groups the configuration names.</summary>
    internal bool Holds(string group,Player p,int id,int level)=>group switch
    {
        "STARTING_CLASS"=>classes.Value.GetValueOrDefault(Realm.Jobs[p.Q.InitialJob].Job)?.Values.Any(s=>s.getSkillId()==id)==true,
        "FISHING"=>fishing.ContainsKey(Key(id,level)),"NOBLE"=>Array.Exists(Noble,s=>s.Id==id),"HERO"=>Array.Exists(Hero,s=>s.Id==id),"CLAN"=>pledge.ContainsKey(Key(id,level)),"COLLECT"=>collect.ContainsKey(Key(id,level)),
        "SUBCLASS"=>subClass.ContainsKey(Key(id,level)),"SUBPLEDGE"=>squad.ContainsKey(Key(id,level)),"TRANSFORM"=>transform.ContainsKey(Key(id,level)),
        "TRANSFER"=>getTransferSkillTree(p.getPlayerClass())?.ContainsKey(Key(id,level))==true,_=>false
    };
    static bool Next(Player p,SkillLearn s)=>p.Skills.TryGetValue(s.getSkillId(),out var known)?known.getLevel()==s.getSkillLevel()-1:s.getSkillLevel()==1;
    public List<SkillLearn> getAvailableSubClassSkills(Player p)
    {
        var result=new List<SkillLearn>();
        foreach(var s in subClass.Values)
        {
            if(p.getLevel()<s.getGetLevel())continue;
            foreach(var sub in p.getSubClasses().Values)
            {
                int at=sub.getClassIndex()-1;
                if(at<0||at>=s.SubClasses.Length||s.SubClasses[at].Slot!=sub.getClassIndex()||s.SubClasses[at].Level>sub.getLevel()||!Next(p,s))continue;
                result.Add(s);break;
            }
        }
        return result;
    }
    public Map<int,SkillLearn> getTransferSkillTree(PlayerClass profession)
    {
        while(profession.level()>=3)profession=profession.getParent()!.Value;
        return transfer.GetValueOrDefault((int)profession)??[];
    }
    /// <summary>What a profession and the ones before it can learn.</summary>
    public Map<int,SkillLearn> getCompleteClassSkillTree(PlayerClass job)
    {
        var all=new Map<int,SkillLearn>();
        for(PlayerClass? c=job;c!=null;c=c.getParent())
            foreach(var (key,s) in classes.Value.GetValueOrDefault((int)c)??[])all.TryAdd(key,s);
        return all;
    }
    /// <summary>Skills a trainer offers now: the next level of each, forgotten scrolls and automatic ones left out.</summary>
    public List<SkillLearn> getAvailableSkills(Player p,PlayerClass job)=>getCompleteClassSkillTree(job).Values.Where(s=>s.isLearnedByNpc()&&p.getLevel()>=s.getGetLevel()&&Next(p,s)).ToList();
    HashSet<int>? books;
    /// <summary>The books and amulets that lessons of any profession ask for.</summary>
    internal HashSet<int> Books=>books??=classes.Value.Values.SelectMany(t=>t.Values).SelectMany(s=>s.getRequiredItems()).Select(i=>i.Id).ToHashSet();
    public Map<int,SkillLearn> getCollectSkillTree()=>collect;
    public Map<int,SkillLearn> getFishingSkillTree()=>fishing;
    public List<SkillLearn> getAvailableFishingSkills(Player p)=>fishing.Values.Where(s=>s.isLearnedByNpc()&&p.getLevel()>=s.getGetLevel()&&(s.getRaces().Count==0||s.getRaces().Contains(p.getRace()))&&Next(p,s)).ToList();
    public List<SkillLearn> getAvailableCollectSkills(Player p)=>collect.Values.Where(s=>p.getLevel()>=s.getGetLevel()&&Next(p,s)).ToList();
    public List<SkillLearn> getAvailableTransferSkills(Player p)=>getTransferSkillTree(p.getPlayerClass()).Values.Where(s=>p.getKnownSkill(s.getSkillId())==null).ToList();
    public Map<int,SkillLearn> getTransformSkillTree()=>transform;
    public List<SkillLearn> getAvailableTransformSkills(Player p)
        =>transform.Values.Where(s=>p.getLevel()>=s.getGetLevel()&&(s.getRaces().Count==0||s.getRaces().Contains(p.getRace()))&&Next(p,s)).ToList();
    public List<SkillLearn> getAvailableSubPledgeSkills(Clan clan)=>squad.Values.Where(s=>clan.Level>=s.getGetLevel()&&s.getSkillLevel()==clan.SquadSkills.GetValueOrDefault(s.getSkillId())+1).ToList();
    public List<SkillLearn> getAvailablePledgeSkills(Clan clan)=>pledge.Values.Where(s=>!s.Residential&&clan.Level>=s.getGetLevel()&&s.getSkillLevel()==clan.PledgeSkills.GetValueOrDefault(s.getSkillId())+1).ToList();
    internal SkillLearn? getPledgeSkill(int id,int level)=>pledge.GetValueOrDefault(Key(id,level));
    internal SkillLearn? getSubPledgeSkill(int id,int level)=>squad.GetValueOrDefault(Key(id,level));
    /// <summary>The best level of every clan skill the clan's level allows and it does not have yet.</summary>
    internal SkillHolder[] getMaxPledgeSkills(Clan clan,bool includeSquad)
        =>pledge.Values.Where(s=>!s.Residential).Concat(includeSquad?squad.Values:[]).Where(s=>clan.Level>=s.getGetLevel()).GroupBy(s=>s.getSkillId()).Select(g=>g.MaxBy(s=>s.getSkillLevel())!)
            .Where(s=>Math.Max(clan.PledgeSkills.GetValueOrDefault(s.getSkillId()),clan.SquadSkills.GetValueOrDefault(s.getSkillId()))<s.getSkillLevel()).Select(s=>new SkillHolder(s.getSkillId(),s.getSkillLevel())).ToArray();
    internal const int DIVINE_INSPIRATION=1405;
    /// <summary>The highest level of everything the class can know at this level (getAllAvailableSkills), without what is already known.</summary>
    internal List<Skill> getAllAvailableSkills(Player p,bool forgotten,bool auto,bool items)
    {
        var reached=new Dictionary<int,int>();
        foreach(var s in getCompleteClassSkillTree(p.getPlayerClass()).Values.Where(s=>s.getGetLevel()<=p.getLevel()).OrderBy(s=>s.getSkillLevel()))
        {
            int id=s.getSkillId();if(id==DIVINE_INSPIRATION&&auto&&!PlayerConfig.AUTO_LEARN_DIVINE_INSPIRATION&&!p.isGM())continue;
            if(!(auto&&s.isAutoGet())&&!s.isLearnedByNpc()&&!(forgotten&&s.isLearnedByFS()))continue;
            if(!items&&!s.isLearnedByFS()&&s.getRequiredItems().Count>0)continue;
            if(reached.GetValueOrDefault(id,p.getSkillLevel(id))==s.getSkillLevel()-1)reached[id]=s.getSkillLevel();
        }
        return reached.Select(r=>SkillData.getInstance().getSkill(r.Key,r.Value)).OfType<Skill>().ToList();
    }
    public int getMinLevelForNewSkill(Player p,Map<int,SkillLearn> tree)
        =>tree.Values.Where(s=>s.isLearnedByNpc()&&p.getLevel()<s.getGetLevel()).Select(s=>s.getGetLevel()).DefaultIfEmpty(0).Min();
    public SkillLearn? getSkillLearn(AcquireSkillType type,int id,int level,Player p)
    {
        var tree=type switch{AcquireSkillType.TRANSFORM=>transform,AcquireSkillType.SUBPLEDGE=>squad,AcquireSkillType.PLEDGE=>pledge,AcquireSkillType.TRANSFER=>getTransferSkillTree(p.getPlayerClass()),AcquireSkillType.SUBCLASS=>subClass,
            AcquireSkillType.CLASS=>getCompleteClassSkillTree(SkillLists.Lesson(p)),AcquireSkillType.COLLECT=>collect,AcquireSkillType.FISHING=>fishing,_=>null};
        return tree?.GetValueOrDefault(Key(id,level));
    }
}
/// <summary>The client asking for details of a skill on a trainer's list, then learning it.</summary>
internal static class RequestAcquireSkill
{
    static readonly string[] CertificateVariables=["EmergentAbility65-","EmergentAbility70-","ClassAbility75-","ClassAbility80-"];
    const int ONYX_BEAST=617;
    public static bool canTransform(Player p)=>PlayerConfig.ALLOW_TRANSFORM_WITHOUT_QUEST||p.getQuestState("Q00136_MoreThanMeetsTheEye") is {} qs&&qs.isCompleted();
    public static void showSubUnitSkillList(Player p)
    {
        var list=new AcquireSkillList(AcquireSkillType.SUBPLEDGE);
        bool any=false;
        if(p.getClan() is {} clan)
            foreach(var s in SkillTreeData.getInstance().getAvailableSubPledgeSkills(clan))
                if(SkillData.getInstance().getSkill(s.getSkillId(),s.getSkillLevel())!=null){list.addSkill(s.getSkillId(),s.getSkillLevel(),s.getSkillLevel(),s.getLevelUpSp(),0);any=true;}
        if(any)p.sendPacket(list);else p.sendPacket(SystemMessageId.THERE_ARE_NO_OTHER_SKILLS_TO_LEARN);
    }
    static bool Teaches(AcquireSkillType type)=>type is AcquireSkillType.TRANSFORM or AcquireSkillType.TRANSFER or AcquireSkillType.SUBCLASS or AcquireSkillType.SUBPLEDGE or AcquireSkillType.PLEDGE or AcquireSkillType.CLASS or AcquireSkillType.COLLECT or AcquireSkillType.FISHING;
    /// <returns>False when the shared world does not teach this kind of skill, so the session may.</returns>
    internal static bool Describe(Player p,Npc trainer,int id,int level,AcquireSkillType type)
    {
        if(!Teaches(type))return false;
        if(!trainer.canInteract(p)||SkillTreeData.getInstance().getSkillLearn(type,id,level,p) is not {} s)return true;
        if(type is AcquireSkillType.SUBPLEDGE or AcquireSkillType.PLEDGE&&!p.isClanLeader()||s.Residential)return true;
        var items=type==AcquireSkillType.PLEDGE&&!PlayerConfig.LIFE_CRYSTAL_NEEDED?[]:s.getRequiredItems();
        p.sendPacket(new RawPacket(Wired.Plain(ServerPackets.ACQUIRE_SKILL_INFO,[id,level,type==AcquireSkillType.CLASS?s.SpFor(p):s.getLevelUpSp(),(int)type,items.Count,..items.SelectMany(i=>new object[]{99,i.Id,i.Count,50})])));
        return true;
    }
    internal static bool Learn(Player p,Npc trainer,int id,int level,AcquireSkillType type)
    {
        if(!Teaches(type))return false;
        if(p.isTransformed()||p.isMounted())
        {
            p.sendPacket(SystemMessageId.YOU_CANNOT_USE_THE_SKILL_ENHANCING_FUNCTION_IN_THIS_CLASS_YOU_CAN_USE_THE_SKILL_ENHANCING_FUNCTION_UNDER_OFF_BATTLE_STATUS_AND_CANNOT_USE_THE_FUNCTION_WHILE_TRANSFORMING_BATTLING_AND_ON_BOARD);
            return true;
        }
        if(level is <1 or >1000||id<1||!trainer.canInteract(p)||SkillData.getInstance().getSkill(id,level) is not {} skill)return true;
        int known=p.getSkillLevel(id);
        if(known>0&&type is not (AcquireSkillType.TRANSFER or AcquireSkillType.SUBPLEDGE or AcquireSkillType.PLEDGE))
        {
            if(known==level)return true;
            if(known!=level-1){p.sendPacket(SystemMessageId.THE_PREVIOUS_LEVEL_SKILL_HAS_NOT_BEEN_LEARNED);return true;}
        }
        if(SkillTreeData.getInstance().getSkillLearn(type,id,level,p) is not {} s)return true;
        switch(type)
        {
            case AcquireSkillType.TRANSFORM:
                if(!canTransform(p))p.sendPacket(SystemMessageId.YOU_HAVE_NOT_COMPLETED_THE_NECESSARY_QUEST_FOR_SKILL_ACQUISITION);
                else if(Pay(p,trainer,s))Give(p,trainer,skill,type);
                break;
            case AcquireSkillType.TRANSFER:if(Pay(p,trainer,s))Give(p,trainer,skill,type);break;
            case AcquireSkillType.CLASS:
                if(!s.isLearnedByNpc()||!trainer.T.canTeach(SkillLists.Lesson(p)))break;
                if(Pay(p,trainer,s,s.SpFor(p))){Give(p,trainer,skill,type);SkillLists.Show(p,trainer);}
                break;
            case AcquireSkillType.COLLECT:if(trainer.getId()==SkillLists.TOLONIS&&Pay(p,trainer,s)){Give(p,trainer,skill,type);SkillLists.Show(p,trainer);}break;
            case AcquireSkillType.FISHING:if(trainer.T.Kind=="Fisherman"&&Pay(p,trainer,s)){Give(p,trainer,skill,type);FishingContest.Lessons(p);}break;
            case AcquireSkillType.SUBCLASS:Certificate(p,trainer,s,skill,known);break;
            case AcquireSkillType.SUBPLEDGE:Squad(p,trainer,s);break;
            case AcquireSkillType.PLEDGE:if(!s.Residential)PledgeSkills.Learn(p,s);break;
        }
        return true;
    }
    static void Certificate(Player p,Npc trainer,SkillLearn s,Skill skill,int known)
    {
        if(p.isSubClassActive()){p.sendPacket(SystemMessageId.THIS_SKILL_CANNOT_BE_LEARNED_WHILE_IN_THE_SUB_CLASS_STATE_PLEASE_TRY_AGAIN_AFTER_CHANGING_TO_THE_MAIN_CLASS);return;}
        if(known==0&&skill.getLevel()>1){p.sendPacket(SystemMessageId.THE_PREVIOUS_LEVEL_SKILL_HAS_NOT_BEEN_LEARNED);return;}
        foreach(string name in CertificateVariables)
            for(int i=1;i<=PlayerConfig.MAX_SUBCLASS;i++)
            {
                string held=p.getVariables().getString(name+i,"")!;
                if(!int.TryParse(held,out int objectId)||objectId==0||p.getInventory().getItemByObjectId(objectId) is not {} item)continue;
                if(s.getRequiredItems().All(r=>r.Id!=item.getId()))continue;
                if(Pay(p,trainer,s)){Give(p,trainer,skill,AcquireSkillType.SUBCLASS);p.getVariables().set(name+i,skill.getId()+";");}
                return;
            }
        p.sendPacket(SystemMessageId.YOU_DO_NOT_HAVE_THE_NECESSARY_MATERIALS_OR_PREREQUISITES_TO_LEARN_THIS_SKILL);
    }
    static bool Lacks(Player p,SkillLearn s)
    {
        if(s.getRequiredItems().All(i=>p.P.Bag.GetValueOrDefault(i.Id)>=i.Count))return false;
        p.sendPacket(SystemMessageId.YOU_DO_NOT_HAVE_THE_NECESSARY_MATERIALS_OR_PREREQUISITES_TO_LEARN_THIS_SKILL);return true;
    }
    static void Squad(Player p,Npc trainer,SkillLearn s)
    {
        if(!p.isClanLeader()||p.getClan() is not {} clan||clan.Fort==0&&clan.Castle==0)return;
        if(clan.SquadSkills.GetValueOrDefault(s.getSkillId())+1!=s.getSkillLevel()){p.sendPacket(SystemMessageId.THIS_SQUAD_SKILL_HAS_ALREADY_BEEN_ACQUIRED);return;}
        int cost=s.getLevelUpSp();
        if(clan.Reputation<cost){p.sendPacket(SystemMessageId.THE_ATTEMPT_TO_ACQUIRE_THE_SKILL_HAS_FAILED_BECAUSE_OF_AN_INSUFFICIENT_CLAN_REPUTATION_SCORE);return;}
        if(Lacks(p,s))return;
        foreach(var i in s.getRequiredItems())
        {
            p.destroyItemByItemId(ItemProcessType.FEE,i.Id,i.Count,trainer,false);
            p.sendPacket(new SystemMessage(SystemMessageId.S2_S1_HAS_DISAPPEARED).addItemName(i.Id).addLong(i.Count));
        }
        if(cost>0){clan.Reputation-=cost;p.sendPacket(new SystemMessage(SystemMessageId.S1_POINTS_HAVE_BEEN_DEDUCTED_FROM_THE_CLAN_S_REPUTATION_SCORE).addInt(cost));}
        PledgeSkills.Add(clan,new SkillHolder(s.getSkillId(),s.getSkillLevel()));clan.broadcastToOnlineMembers(new(clan));
        p.sendPacket(new RawPacket(Packets.AcquireSkillDone()));showSubUnitSkillList(p);
    }
    static bool Pay(Player p,Npc trainer,SkillLearn s,int? price=null)
    {
        if(s.getGetLevel()>p.getLevel()){p.sendPacket(SystemMessageId.YOU_DO_NOT_MEET_THE_SKILL_LEVEL_REQUIREMENTS);return false;}
        int sp=price??s.getLevelUpSp();
        if(sp>0&&sp>p.getSp()){p.sendPacket(SystemMessageId.YOU_DO_NOT_HAVE_ENOUGH_SP_TO_LEARN_THIS_SKILL);return false;}
        foreach(var need in s.getPreReqSkills())
            if(p.getSkillLevel(need.Id)<need.Level)
            {
                p.sendPacket(need.Id==ONYX_BEAST?SystemMessageId.YOU_MUST_LEARN_THE_ONYX_BEAST_SKILL_BEFORE_YOU_CAN_ACQUIRE_FURTHER_SKILLS:SystemMessageId.YOU_DO_NOT_HAVE_THE_NECESSARY_MATERIALS_OR_PREREQUISITES_TO_LEARN_THIS_SKILL);
                return false;
            }
        if(Lacks(p,s))return false;
        foreach(var i in s.getRequiredItems())p.destroyItemByItemId(ItemProcessType.FEE,i.Id,i.Count,trainer,true);
        if(sp>0)p.setSp(p.getSp()-sp);
        return true;
    }
    static void Give(Player p,Npc trainer,Skill skill,AcquireSkillType type)
    {
        p.sendPacket(new SystemMessage(SystemMessageId.YOU_HAVE_EARNED_S1_2).addSkillName(skill));
        p.sendPacket(new RawPacket(Packets.AcquireSkillDone()));
        p.addSkill(skill,true);
        GameWorld.Current.Events.AcquireSkill(trainer,p,skill,type);
    }
}

/// <summary>The skill window of trainers (Folk.showSkillList).</summary>
internal static class SkillLists
{
    internal const int TOLONIS=32611;
    /// <summary>The profession whose skills are being taught: another one than its own only where the settings allow it.</summary>
    internal static PlayerClass Lesson(Player p)=>PlayerConfig.ALT_GAME_SKILL_LEARN&&p.Lessons is {} other?other:p.getPlayerClass();
    /// <summary>The professions a trainer knows, for those who may learn from any.</summary>
    internal static void Choose(Player p,Npc npc)
    {
        p.Lessons=null;var own=p.getPlayerClass();var taught=npc.T.Pupils.Select(c=>(PlayerClass)c).ToArray();
        bool Before(PlayerClass c){for(PlayerClass? k=own;k!=null;k=PlayerClasses.getParent(k.Value))if(k==c)return true;return false;}
        var b=new System.Text.StringBuilder("<html><body><center>Skill learning:</center><br>");
        if(!taught.Any(Before))b.Append($"Skills of your class are the easiest to learn.<br>Skills of another class of your race are a little harder.<br>Skills for classes of another race are extremely difficult.<br>But the hardest of all to learn are the {(PlayerClasses.isMage(own)?"fighter":"mage")} skills!<br>");
        int count=0;
        for(PlayerClass? at=own;count==0&&at!=null;at=PlayerClasses.getParent(at.Value))
            foreach(var c in taught.Where(c=>PlayerClasses.level(c)<=PlayerClasses.level(at.Value)&&SkillTreeData.getInstance().getAvailableSkills(p,c).Count>0))
            {
                b.Append($"<a action=\"bypass -h npc_{npc.ObjectId}_SkillList {(int)c}\">Learn {c}'s class Skills</a><br>\n");count++;
            }
        if(taught.Length==0)b.Append("No Skills.<br>");
        p.sendPacket(new NpcHtmlMessage(npc.ObjectId,b+"</body></html>"));p.sendPacket(ActionFailed.STATIC_PACKET);
    }
    internal static void Show(Player p,Npc npc)
    {
        var data=SkillTreeData.getInstance();
        bool collector=npc.getId()==TOLONIS;var job=Lesson(p);
        if(!collector&&!npc.T.canTeach(job)){npc.showNoTeachHtml(p);return;}
        var rows=collector?data.getAvailableCollectSkills(p):data.getAvailableSkills(p,job);
        var list=new AcquireSkillList(collector?AcquireSkillType.COLLECT:AcquireSkillType.CLASS);bool any=false;
        foreach(var s in rows)
            if(SkillData.getInstance().getSkill(s.getSkillId(),s.getSkillLevel())!=null)
            {
                list.addSkill(s.getSkillId(),s.getSkillLevel(),s.getSkillLevel(),collector?0:s.SpFor(p),collector?1:0);any=true;
            }
        if(any){p.sendPacket(list);return;}
        int next=data.getMinLevelForNewSkill(p,collector?data.getCollectSkillTree():data.getCompleteClassSkillTree(job));
        p.sendPacket(next>0?new SystemMessage(SystemMessageId.YOU_DO_NOT_HAVE_ANY_FURTHER_SKILLS_TO_LEARN_COME_BACK_WHEN_YOU_HAVE_REACHED_LEVEL_S1).addInt(next):new SystemMessage(SystemMessageId.THERE_ARE_NO_OTHER_SKILLS_TO_LEARN));
    }
}
/// <summary>Links every town NPC understands (handlers/bypass/npc). Script links are resolved by the session.</summary>
internal static class NpcLinks
{
    internal static bool Run(Player p,Npc npc,string command)
    {
        string verb=command.Split(' ')[0].ToLowerInvariant(),rest=command[Math.Min(command.Length,verb.Length)..].Trim();
        if(npc.T.Kind==SchemeBuffer.KIND&&SchemeBuffer.Run(p,npc,command))return true;
        if(Stewards.Run(p,npc,command))return true;
        switch(verb)
        {
            case "chat":
                int page=int.TryParse(rest,out int v)&&v>=0?v:0;
                var first=page==0?GameWorld.Current.Events.For(Hook.FIRST_TALK,npc.getId()).FirstOrDefault():null;
                if(first!=null)first.notifyFirstTalk(npc,p);else npc.showChatWindow(p,page);
                return true;
            case "link":
                if(rest.Length==0||rest.Contains("..")||!rest.EndsWith(".htm")&&!rest.EndsWith(".html"))return false;
                if(rest.StartsWith("teleporter/")&&npc.T.Kind!="Teleporter")return false;
                npc.showChatWindow(p,"data/html/"+rest);return true;
            case "multisell" or "exc_multisell" when int.TryParse(rest,out int shop):
                MultisellData.getInstance().separateAndSend(shop,p,npc,verb=="exc_multisell");return true;
            case "buy" when int.TryParse(rest,out int list):npc.showBuyWindow(p,list);return true;
            case "rentpet":return PetStable.Run(p,npc,rest);
            case "skilllist":
                if(!PlayerConfig.ALT_GAME_SKILL_LEARN||npc.getId()==SkillLists.TOLONIS)SkillLists.Show(p,npc);
                else if(!int.TryParse(rest,out int job))SkillLists.Choose(p,npc);
                else if(Enum.IsDefined((PlayerClass)job)){p.Lessons=(PlayerClass)job;SkillLists.Show(p,npc);}
                return true;
            case "fishskilllist" or "fishingchampionship" or "fishingreward":return FishingContest.Link(p,npc,verb);
            case "itemauction":return ItemAuctions.Own.Link(p,npc,rest);
            case "supportmagic" or "supportmagicservitor":return Novices.Bless(p,npc,verb=="supportmagicservitor");
            case "giveblessing":return Novices.Protect(p,npc);
            case "questlist" when npc.T.Kind=="Adventurer":p.Post(WorldPackets.Extended(ServerPackets.EX_SHOW_QUEST_INFO));return true;
            case "receivepremium":return Extras.Parcels(p);
            case "teleport":
                var f=rest.Split(' ');
                if(f.Length==0||TeleporterData.getInstance().getHolder(npc.getId(),f[0]) is not {} places)return false;
                if(f.Length>1&&int.TryParse(f[1],out int to))places.doTeleport(p,npc,to);else places.showTeleportList(p,npc);
                return true;
            case "shownoblesselect" when npc.T.Kind=="Teleporter":npc.showChatWindow(p,"data/html/teleporter/"+(p.isNoble()?"nobles_select":"not_nobles")+".htm");return true;
            case "showteleports" when npc.T.Kind=="Teleporter":TeleporterData.getInstance().getHolder(npc.getId(),rest.Length==0?"NORMAL":rest.Split(' ')[0])?.showTeleportList(p,npc);return true;
            case "territorystatus":Territory(p,npc);return true;
            case "withdrawp" or "withdrawc" when Depot.Choose(p,npc,verb=="withdrawc"):return true;
            case "withdrawp" or "depositp" or "withdrawc" or "depositc" or "package_withdraw" or "package_deposit":return Depot.Link(p,npc,verb);
            case "withdrawsortedp":return Depot.Sorted(p,npc,false,rest);
            case "withdrawsortedc":return Depot.Sorted(p,npc,true,rest);
            case "sell":p.Counter=(npc,0);p.Post(ItemDesk.SellWindow(p,false));return true;
            case "wear" when int.TryParse(rest,out int look):ItemDesk.TryOnWindow(p,npc,look);return true;
            case "buyshadowitem":npc.showChatWindow(p,"data/html/common/shadow_item"+(p.getLevel()<40?"-lowlevel":p.getLevel()<46?"_d":p.getLevel()<52?"_c":"_b")+".htm");return true;
            case "augment":
                p.Post(WorldPackets.Extended(rest.StartsWith('2')?ServerPackets.EX_SHOW_VARIATION_CANCEL_WINDOW:ServerPackets.EX_SHOW_VARIATION_MAKE_WINDOW));return true;
            case "exchange" or "evolve" or "restore" when npc.T.Kind=="PetManager":return PetManager.Run(p,npc,verb,rest);
            case "observe" or "observesiege" or "observeoracle":return Audience.Tower(p,npc,verb,rest);
            case "observation" when npc.T.Kind=="BroadcastingTower"&&int.TryParse(rest,out int view)&&view>=0:npc.showChatWindow(p,Audience.TowerPage(npc,view));return true;
            case "olympiaddesc" or "olympiadnoble" or "olybuff" or "olympiad" or "watchmatch":return OlympiadManager.Link(p,npc,verb,rest);
            case "sevensigns" or "sevensignsdesc":return Priests.Run(p,npc,verb,rest);
            case "necro" or "cata" or "exit" or "goto" when npc.T.Kind=="DungeonGatekeeper":return Priests.Gate(p,npc,verb,rest);
            case "enterrift" or "changeriftroom" or "exitrift":return Rift.Run(p,npc,verb,rest);
            case "festival" or "festivaldesc":return Festival.Run(p,npc,verb,rest);
            case "register" or "seelist" or "cancel" or "teleporttofi" or "teletoarena" or "telefromarena" when npc.T.Kind is "KrateisCubeManager" or "KrateisMatchManager":return CubeHall.Own.Link(p,npc,verb,rest);
            case "register" or "cancel" or "bestteam" or "listteams" or "coliseum" when npc.T.Kind is "UCManager" or "UCHelper":return Coliseum.Own.Link(p,npc,verb,rest);
            case "loto":return Lottery.Own.Link(p,npc,rest);
            case "buyticket" or "showodds" or "showinfo" or "showtickets" or "showticket" or "calculatewin" or "viewhistory" when npc.T.Kind=="RaceManager":return MonsterRace.Own.Link(p,npc,verb,rest);
            case "findpvp":return PvpFinder.Run(p,npc);
            case "releaseattribute":return Attributes.CancelWindow(p);
        }
        return false;
    }
    static void Territory(Player p,Npc npc)
    {
        var castle=npc.getCastle();var html=new NpcHtmlMessage(npc.ObjectId);
        if(ClanTable.getInstance().getClan(castle.getOwnerId()) is {} clan)
        {
            html.setFile(p,"data/html/territorystatus.htm");html.replace("%clanname%",clan.Name);html.replace("%clanleadername%",clan.getLeaderName());
        }
        else html.setFile(p,"data/html/territorynoclan.htm");
        html.replace("%castlename%",castle.getName());html.replace("%taxpercent%",castle.getTaxPercent());html.replace("%objectId%",npc.ObjectId);
        html.replace("%territory%",castle.getResidenceId()>6?"The Kingdom of Elmore":"The Kingdom of Aden");p.sendPacket(html);
    }
}
