using System.Globalization;
using System.Xml.Linq;
using HighFiveQuests;
using static Wire;
namespace HighFiveWorld;

/// <summary>What a form looks like and can do for one sex (Java TransformTemplate).</summary>
internal sealed class FormTemplate
{
    static readonly (int Slot,string Name)[] Slots=[(Doll.CHEST,"chest"),(Doll.LEGS,"legs"),(Doll.HEAD,"head"),(Doll.FEET,"feet"),(Doll.GLOVES,"gloves"),(Doll.UNDER,"underwear"),(Doll.CLOAK,"cloak"),
        (Doll.REAR,"rear"),(Doll.LEAR,"lear"),(Doll.RFINGER,"rfinger"),(Doll.LFINGER,"lfinger"),(Doll.NECK,"neck")];
    readonly Dictionary<string,string> fields;
    readonly Dictionary<int,double> levelMods=[];
    internal readonly Dictionary<int,int> Defence=[];
    internal readonly double Radius,Height;
    internal readonly SkillHolder[] Skills;
    internal readonly (SkillHolder Skill,int MinLevel)[] Later;
    internal readonly int[] Actions;
    internal FormTemplate(XElement e,Dictionary<string,string> before)
    {
        // Java reads both sexes into one set of values, so the second one keeps what it does not name itself.
        foreach(var a in e.Elements("common").Elements().Attributes())before[a.Name.LocalName]=a.Value;
        fields=new(before);
        foreach(var (slot,name) in Slots)Defence[slot]=(int)Number(name);
        Radius=Number("radius");Height=Number("height");
        SkillHolder Of(XElement s)=>new((int)s.Attribute("id")!,(int)s.Attribute("level")!);
        Skills=[..e.Elements("skills").Elements("skill").Select(Of)];
        Later=[..e.Elements("additionalSkills").Elements("skill").Select(s=>(Of(s),(int)s.Attribute("minLevel")!))];
        Actions=[..e.Elements("actions").SelectMany(a=>a.Value.Split((char[]?)null,StringSplitOptions.RemoveEmptyEntries)).Select(int.Parse).Order()];
        foreach(var l in e.Elements("levels").Elements("level"))levelMods[(int)l.Attribute("val")!]=(double)l.Attribute("levelMod")!;
    }
    internal double Number(string name)=>fields.TryGetValue(name,out var v)&&double.TryParse(v,NumberStyles.Float,CultureInfo.InvariantCulture,out double n)?n:0;
    internal string AttackType=>fields.GetValueOrDefault("attackType","FIST");
    internal double? LevelMod(int level)=>levelMods.TryGetValue(level,out double m)?m:null;
    /// <summary>The form's own value of a stat. Forms with a table of levels have none: the table names other things only, and Java asks nothing but the table.</summary>
    internal double Own(string stat,int level)=>levelMods.ContainsKey(level)?0:stat switch
    {
        "pAtk"=>Number("pAtk"),"mAtk"=>Number("mAtk"),"pAtkRange"=>Number("range"),"pAtkSpd"=>Number("attackSpeed"),"critRate"=>Number("critRate"),_=>0
    };
}
/// <summary>A form a character can take (Java Transform).</summary>
internal sealed class Transform
{
    readonly FormTemplate? male,female;
    internal readonly int Id,Display;
    internal readonly string Kind;
    internal readonly bool CanSwim,CanAttack;
    internal readonly string? Name,Title;
    internal Transform(XElement e)
    {
        Id=(int)e.Attribute("id")!;Display=(int?)e.Attribute("displayId")??Id;Kind=(string?)e.Attribute("type")??"COMBAT";
        CanSwim=(string?)e.Attribute("can_swim")=="1";CanAttack=((string?)e.Attribute("normal_attackable")??"1")=="1";
        Name=(string?)e.Attribute("setName");Title=(string?)e.Attribute("setTitle");
        Dictionary<string,string> fields=[];
        foreach(var sex in e.Elements())
            if(sex.Name.LocalName.Equals("Male",StringComparison.OrdinalIgnoreCase))male=new(sex,fields);
            else if(sex.Name.LocalName.Equals("Female",StringComparison.OrdinalIgnoreCase))female=new(sex,fields);
    }
    public int getId()=>Id;
    /// <summary>A stance changes what one can do but not how one looks, and does not count as being transformed.</summary>
    internal bool isStance()=>Kind=="MODE_CHANGE";
    public bool isFlying()=>Kind=="FLYING";
    public bool isRiding()=>Kind=="RIDING_MODE";
    public bool isCursed()=>Kind=="CURSED";
    internal bool UsesWeapon=>Kind is "COMBAT" or "MODE_CHANGE";
    internal FormTemplate? Of(bool isFemale)=>isFemale?female:male;
    /// <summary>The skills of the form at a level, each at the highest rank it comes with.</summary>
    internal SortedDictionary<int,int> SkillsAt(bool isFemale,int level)
    {
        SortedDictionary<int,int> all=[];
        if(Of(isFemale) is {} t)
            foreach(var s in t.Skills.Concat(t.Later.Where(s=>level>=s.MinLevel).Select(s=>s.Skill)))
                if(s.Level>all.GetValueOrDefault(s.Id))all[s.Id]=s.Level;
        return all;
    }
}
/// <summary>The forms in Data/transformations.</summary>
internal static class TransformData
{
    static readonly Table<Dictionary<int,Transform>> all=new(()=>Directory.EnumerateFiles(Path.Combine(AppContext.BaseDirectory,"Data","transformations"),"*.xml").Order(StringComparer.Ordinal)
        .SelectMany(f=>XDocument.Load(f).Root!.Elements("transform")).Select(e=>new Transform(e)).ToDictionary(t=>t.Id));
    internal static IReadOnlyDictionary<int,Transform> All=>all.Value;
    internal static Transform? Of(int id)=>id==0?null:all.Value.GetValueOrDefault(id);
}
/// <summary>Taking a form and leaving it again.</summary>
internal sealed partial class Player
{
    const int GRACIA_MAX_X=-166168;
    static readonly int[] actionsOnTransform=[1,2,3,4,5,6,7,8,9,11,15,16,17,18,19,21,22,23,32,36,39,40,41,42,43,44,45,46,47,48,50,52,53,54,55,56,57,63,64,65,70,1000,1001,..Enumerable.Range(1003,82),..Enumerable.Range(1089,10)];
    /// <summary>The form the client was last told of, with its skills at the level they were counted for.</summary>
    Transform? shape;
    int shapeLevel;
    bool shaped;
    /// <summary>Half the height of an untransformed body.</summary>
    const double BODY=23;
    public override double getCollisionRadius()=>Template is {Radius:>0} t?t.Radius:8;
    public override double getCollisionHeight()=>Template is {Height:>0} t?t.Height:BODY;
    readonly Dictionary<int,Skill> formSkills=[];
    Skill[] formPassives=[];
    /// <summary>The form or stance at work.</summary>
    public Transform? getTransformation()=>P.Shape;
    internal FormTemplate? Template=>P.Shape?.Of(P.Female);
    public bool isTransformed()=>Q.isTransformed();
    public bool isInStance()=>P.Shape?.isStance()==true;
    public int getTransformationId()=>Q.getTransformationId();
    internal int FormDisplay=>isTransformed()?P.Shape?.Display??P.CurrentForm:0;
    internal string ShownName=>P.Shape?.Name??getName();
    internal string ShownTitle=>P.Shape?.Title??P.Title;
    internal bool hasTransformSkill(int id)=>formSkills.ContainsKey(id);
    /// <summary>Whether the form lets its bearer use this skill at all.</summary>
    internal bool FormAllows(int skill)=>P.Shape is not {UsesWeapon:false}||hasTransformSkill(skill);
    internal bool FormActs(int action)=>!isTransformed()||Array.BinarySearch(actionsOnTransform,action)>=0;
    public override Skill? getKnownSkill(int id)=>base.getKnownSkill(id)??formSkills.GetValueOrDefault(id);
    public override ICollection<Skill> getAllSkills()=>formPassives.Length==0?base.getAllSkills():[..base.getAllSkills().Where(s=>formPassives.All(f=>f.getId()!=s.getId())),..formPassives];
    public bool transform(int id,int seconds=-1)
    {
        if(TransformData.Of(id) is not {} form||form.isFlying()&&X>GRACIA_MAX_X||form.isRiding()&&!FeatureConfig.ALLOW_MOUNTS_DURING_SIEGE&&isInsideZone(ZoneId.SIEGE))return false;
        P.Form=id;P.FormExpiry=seconds<0?long.MaxValue:DateTimeOffset.UtcNow.ToUnixTimeSeconds()+seconds;
        SyncForm();return true;
    }
    public void untransform(){P.Form=0;P.FormExpiry=0;SyncForm();Changed();}
    /// <summary>A lasting effect that gave this form is over.</summary>
    internal void FormOver(int id){if(P.Form==id)untransform();}
    /// <summary>
    /// Brings skills, actions and size in line with the form in P, whoever changed it: a skill, a quest, the staff or time running out.
    /// </summary>
    internal void SyncForm()
    {
        var now=P.Shape;
        if(now!=null&&(!now.CanSwim&&!now.isStance()&&isInsideZone(ZoneId.WATER)||now.isRiding()&&!FeatureConfig.ALLOW_MOUNTS_DURING_SIEGE&&isInsideZone(ZoneId.SIEGE)||now.isFlying()&&X>GRACIA_MAX_X))
        {
            P.Form=0;P.FormExpiry=0;now=null;
        }
        bool first=!shaped;shaped=true;
        if(now==shape){if(now!=null&&shapeLevel!=getLevel())CountFormSkills(now);return;}
        double tall=shape?.Of(P.Female) is {Height:>0} old?old.Height:BODY;
        var left=shape;shape=now;
        Session.Halt();abortAttack();abortCast();
        CountFormSkills(now);
        if(now==null)Effects.stopEffects(AbnormalType.TRANSFORM);
        else
        {
            if(isMounted())dismount();
            Effects.Remove(b=>b.getSkill().isToggle());
        }
        // The place of a body is its middle, which lies higher in a taller one.
        double rise=(now?.Of(P.Female) is {Height:>0} t?t.Height:BODY)-tall;
        if(!first&&(int)Math.Round(rise)!=0&&Present&&!isFlying()&&left?.isFlying()!=true&&Vessel==null)Session.Shift(new(X,Y,Z+(int)Math.Round(rise),Heading));
        sendPacket(now?.Of(P.Female) is {Actions.Length:>0} acts?new ExBasicActionList(acts.Actions):ExBasicActionList.STATIC_PACKET);
        Post(CoolTime());Changed();
    }
    void CountFormSkills(Transform? form)
    {
        shapeLevel=getLevel();formSkills.Clear();
        foreach(var (id,level) in form?.SkillsAt(P.Female,shapeLevel)??[])if(SkillData.getInstance().getSkill(id,level) is {} s)formSkills[id]=s;
        // Skills to collect with stay at hand in the air.
        if(form?.isFlying()==true)
            foreach(var s in SkillTreeData.getInstance().getCollectSkillTree().Values)
                if(base.getKnownSkill(s.getSkillId()) is {} known&&!(formSkills.GetValueOrDefault(s.getSkillId())?.getLevel()>=known.getLevel()))formSkills[s.getSkillId()]=known;
        formPassives=[..formSkills.Values.Where(s=>s.isPassive())];Effects.Passives=null;Changed();
    }
    /// <summary>Skills not ready yet, for the client to grey out.</summary>
    internal byte[] CoolTime()
    {
        var resting=Resting().ToArray();
        return Packet((int)ServerPackets.SKILL_COOL_TIME,[resting.Length,..resting.SelectMany(s=>new object[]{s.Skill.getId(),s.Skill.getLevel(),s.Skill.getReuseDelay()/1000,(int)Math.Max(1,s.Left/1000)})]);
    }
}
