using System.Xml.Linq;
using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>Takes the purple name back from those who pass for players, once they have left players alone for a while.</summary>
internal sealed class PvpFlaggingStopTask:WorldScript
{
    const int WATCH=5000,BLINKS=20000;
    PvpFlaggingStopTask(){}
    public override string? onEvent(string @event,Npc? npc,Player? player)
    {
        if(npc==null)return null;
        if(npc.isDead())
        {
            foreach(string name in new[]{"FLAG_CHECK","FINISH_FLAG","REMOVE_FLAG"})cancelScriptTimer(name,npc);
            return null;
        }
        switch(@event)
        {
            case "FLAG_CHECK":
                if(npc.getTarget() is not Creature foe||!foe.isPlayable()&&foe is not Npc{T.Look:not null})return null;
                npc.setScriptValue(1);
                cancelScriptTimer("FINISH_FLAG",npc);cancelScriptTimer("REMOVE_FLAG",npc);
                startScriptTimer("FINISH_FLAG",PvpConfig.PVP_NORMAL_TIME-BLINKS,npc);startScriptTimer("FLAG_CHECK",WATCH,npc);
                break;
            case "FINISH_FLAG" when npc.isScriptValue(1):
                npc.setScriptValue(2);npc.broadcastInfo();startScriptTimer("REMOVE_FLAG",BLINKS,npc);
                break;
            case "REMOVE_FLAG" when npc.isScriptValue(2):
                npc.setScriptValue(0);npc.broadcastInfo();
                break;
        }
        return null;
    }
}
/// <summary>People who walk, stand and trade in the town of Gludio without anyone playing them.</summary>
internal sealed class GludioFakePlayers:WorldScript
{
    const string PREFIX="FPC_Gludio_",RIDES="Strider",ACCOMPANIED="Follower";
    const int FOLLOW_DISTANCE=40,RESPAWN_DELAY=300;
    static readonly Location[] standing=
    [
        new(-14480,123219,-3151,10294),new(-14451,123236,-3151,36899),new(-14172,121720,-3015,14461),new(-14179,121811,-3015,49467),
        new(-14234,121755,-3015,59844),new(-14983,122086,-3102,33380),new(-15036,122133,-3109,36285)
    ];
    static readonly (Location At,string Sign)[] shops=
    [
        (new(-14146,124098,-3145,31855),"WTS spoil mats, cheap!"),(new(-14140,124024,-3145,31613),"Selling all crystals, fast trade"),(new(-14759,123163,-3144,945),"WTS soulshots, best price")
    ];
    readonly Dictionary<int,string> walkers=[];
    GludioFakePlayers()
    {
        if(!FakePlayersConfig.FAKE_PLAYERS_ENABLED)return;
        foreach(var route in WalkingManager.getInstance().Learn(XElement.Load(Path.Combine(DataFile.At("world","scripts"),"custom","FakePlayers","GludioRoutes.xml")).Elements("route")))
        {
            if(!route.Name.StartsWith(PREFIX,StringComparison.Ordinal))continue;
            var first=route.Nodes[0];
            int id=RandomFakePlayerGenerator.Make(route.Name.Contains(RIDES));
            if(route.Name.Contains(ACCOMPANIED))route.Followers.Add(new(route.Name+"_follower",route.Nodes,true,"",0,0){FollowerId=RandomFakePlayerGenerator.Make(),LeaderId=id,Distance=FOLLOW_DISTANCE,Position=FollowPosition.RIGHT});
            walkers[id]=route.Name;addSpawnId(id);
            Returning(addSpawn(id,first.X,first.Y,first.Z,0));
        }
        foreach(var at in standing)Returning(addSpawn(RandomFakePlayerGenerator.Make(),at));
        foreach(var (at,sign) in shops)Returning(addSpawn(RandomFakePlayerGenerator.Shopkeeper(sign),at));
    }
    /// <summary>They come back some minutes after a death, as a player would.</summary>
    static void Returning(Npc? n)
    {
        if(n?.getSpawn() is not {} spawn)return;
        spawn.setAmount(1);spawn.setRespawnDelay(RESPAWN_DELAY);spawn.startRespawn();
    }
    public override void onSpawn(Npc npc){if(walkers.TryGetValue(npc.getId(),out var route))WalkingManager.getInstance().startMoving(npc,route);}
}
/// <summary>Makes up somebody who could be a player: a class, a level, clothes and skills that go with them, and a name.</summary>
internal static class RandomFakePlayerGenerator
{
    static readonly int[] striders=[12527,12528];
    const int STRIDER=1,STRIDER_WALK=80,STRIDER_RUN=170,FACES=3,HAIR_STYLES=5,HAIR_COLORS=4;
    static int next=Fakes.FIRST_RANDOM;
    static readonly Lazy<PlayerClass[]> eligible=new(()=>[..PlayerClasses.values().Where(c=>Enum.IsDefined(c.getRace())&&Vitals.Known((int)c))]);
    static T Any<T>(IReadOnlyList<T> of)=>of[Rnd.get(of.Count)];
    static int Level=>Rnd.get(1,Highest);
    static int Highest=>Realm.Data.MaxLevel;
    internal static int Make(bool mounted=false)=>Make(Any(eligible.Value),Level,mounted);
    /// <summary>A dwarf who sits behind a sign.</summary>
    internal static int Shopkeeper(string sign)=>Make(Any(eligible.Value.Where(c=>c.getRace()==Race.DWARF).ToArray()),Level,false,sign);
    internal static string Grade(int level)=>level switch{<20=>"NONE",<40=>"D",<52=>"C",<61=>"B",<76=>"A",_=>"S"};
    internal static int Make(PlayerClass job,int level,bool mounted=false,string? sign=null)
    {
        level=Math.Min(level,Highest);
        bool mage=job.isMage(),female=Rnd.nextBoolean();var race=job.getRace();
        var root=job;while(root.getParent() is {} up)root=up;
        var body=Realm.Jobs[(int)root];var bare=body.Static;int id=next++;
        double Sum(string of)=>bare.Element(of)!.Elements().Sum(e=>(double)e);
        var look=new XElement("fakePlayer",new XAttribute("classId",(int)job),new XAttribute("face",Rnd.get(FACES)),new XAttribute("hair",Rnd.get(HAIR_STYLES)),new XAttribute("hairColor",Rnd.get(HAIR_COLORS)));
        if(mounted){look.SetAttributeValue("mountType",STRIDER);look.SetAttributeValue("mountNpcId",Any(striders));}
        if(sign!=null){look.SetAttributeValue("sitting",true);look.SetAttributeValue("privateStoreType",Stall.SELL);look.SetAttributeValue("privateStoreMessage",sign);}
        ItemTemplate? weapon=null;
        foreach(int worn in RandomEquipmentGenerator.Make(Grade(level),job))
        {
            var t=ItemData.getInstance().getTemplate(worn)!;
            if(t.isWeapon())weapon=t;
            string? place=t.isWeapon()?"equipRHand":t.GearType=="SHIELD"?"equipLHand":t.getBodyPart() switch{Part.HEAD=>"equipHead",Part.CHEST or Part.FULL_ARMOR=>"equipChest",Part.LEGS=>"equipLegs",Part.GLOVES=>"equipGloves",Part.FEET=>"equipFeet",_=>null};
            if(place!=null)look.SetAttributeValue(place,worn);
        }
        string mind=weapon==null?mage?"MAGE":"FIGHTER":weapon.GearType is "BOW" or "CROSSBOW"?"ARCHER":weapon.MagicWeapon?"MAGE":"FIGHTER";
        var known=SkillTreeData.getInstance().getCompleteClassSkillTree(job).Values.Where(s=>s.getGetLevel()<=level).GroupBy(s=>s.getSkillId()).Select(g=>(Id:g.Key,Level:g.Max(s=>s.getSkillLevel()))).Where(s=>SkillData.getInstance().getSkill(s.Id,s.Level)!=null);
        var size=bare.Element(female?"collisionFemale":"collisionMale")!;
        Zone.Add(new(new XElement("npc",new XAttribute("id",id),new XAttribute("level",level),new XAttribute("type","Monster"),new XAttribute("name",RandomNameGenerator.Make(race,mage,female)),
            new XElement("race",race.ToString()),new XElement("sex",female?"FEMALE":"MALE"),
            new XElement("stats",new XAttribute("str",body.Stat("STR")),new XAttribute("int",body.Stat("INT")),new XAttribute("dex",body.Stat("DEX")),new XAttribute("wit",body.Stat("WIT")),new XAttribute("con",body.Stat("CON")),new XAttribute("men",body.Stat("MEN")),
                new XElement("vitals",new XAttribute("hp",Vitals.Of((int)job,"hp",level)),new XAttribute("hpRegen",Vitals.Of((int)job,"hpRegen",level)),new XAttribute("mp",Vitals.Of((int)job,"mp",level)),new XAttribute("mpRegen",Vitals.Of((int)job,"mpRegen",level))),
                new XElement("attack",new XAttribute("physical",body.Stat("PAtk")),new XAttribute("magical",body.Stat("MAtk")),new XAttribute("critical",body.Stat("CritRate")),new XAttribute("attackSpeed",body.Stat("PAtkSpd")),
                    new XAttribute("type",weapon?.GearType??"FIST"),new XAttribute("range",(int)(weapon?.Stat("pAtkRange",40)??40))),
                new XElement("defence",new XAttribute("physical",Sum("basePDef")),new XAttribute("magical",Sum("baseMDef"))),
                new XElement("speed",new XElement("walk",new XAttribute("ground",mounted?STRIDER_WALK:50)),new XElement("run",new XAttribute("ground",mounted?STRIDER_RUN:120)))),
            new XElement("status",new XAttribute("talkable",false),new XAttribute("randomWalk",false)),
            look,new XElement("ai",new XAttribute("type",mind)),
            new XElement("skillList",known.Select(s=>new XElement("skill",new XAttribute("id",s.Id),new XAttribute("level",s.Level)))),
            new XElement("collision",new XElement("radius",new XAttribute("normal",(double)size.Element("radius")!)),new XElement("height",new XAttribute("normal",(double)size.Element("height")!))))));
        return id;
    }
}
/// <summary>Clothes and arms of one grade that go together.</summary>
internal static class RandomEquipmentGenerator
{
    static readonly int[] parts=[Doll.HEAD,Doll.CHEST,Doll.LEGS,Doll.GLOVES,Doll.FEET];
    static readonly HashSet<int> banned=[8190,8689,..Enumerable.Range(1295,38),410,427,430,431,444,448,450,454,458,459];
    static bool Kamael(string type)=>type is "RAPIER" or "ANCIENTSWORD" or "CROSSBOW";
    static bool Offered(ItemTemplate t)=>!banned.Contains(t.Id)&&!t.getName().Contains("pet",StringComparison.OrdinalIgnoreCase)&&!t.getName().Contains("monster",StringComparison.OrdinalIgnoreCase);
    static readonly Lazy<ILookup<(string Grade,string Type,int Slot),int>> clothes=new(()=>ItemData.All.Where(t=>t.isArmor()&&Offered(t)&&(t.GearType=="SHIELD"||t.GearType is "MAGIC" or "LIGHT" or "HEAVY"&&parts.Contains(Place(t))))
        .ToLookup(t=>(t.getCrystalType(),t.GearType,t.GearType=="SHIELD"?Doll.LHAND:Place(t)),t=>t.Id));
    /// <summary>By grade and kind: for casters, for fighters, or for the Kamael alone.</summary>
    static readonly Lazy<ILookup<(string Grade,string Kind),int>> arms=new(()=>ItemData.All.Where(t=>t.isWeapon()&&Offered(t)&&t.Equipable).ToLookup(t=>(t.getCrystalType(),Kamael(t.GearType)?"KAMAEL":t.MagicWeapon?"MAGE":"FIGHTER"),t=>t.Id));
    static int Place(ItemTemplate t)=>t.getBodyPart() is Part.HEAD or Part.CHEST or Part.FULL_ARMOR or Part.LEGS or Part.GLOVES or Part.FEET?Part.Slot(t.getBodyPart()):-1;
    static int Any(IEnumerable<int> of)=>of.ToArray() is {Length:>0} all?all[Rnd.get(all.Length)]:0;
    static ItemTemplate? T(int id)=>ItemData.getInstance().getTemplate(id);
    internal static List<int> Make(string grade,PlayerClass job)
    {
        bool kamael=job.getRace()==Race.KAMAEL;
        int weapon=kamael?Any(arms.Value[(grade,"KAMAEL")]):0;
        if(weapon==0)weapon=Any(arms.Value[(grade,job.isMage()?"MAGE":"FIGHTER")]);
        // The Kamael wear leather only, casters robes, and the rest what suits the weapon.
        string type=kamael?"LIGHT":job.isMage()||T(weapon)?.MagicWeapon==true?"MAGIC":T(weapon)?.GearType is "DAGGER" or "DUALDAGGER" or "BOW" or "CROSSBOW" or "RAPIER"?"LIGHT":"HEAVY";
        var worn=Dress(grade,type);
        if(worn.Count==0&&type!="MAGIC"&&!kamael)worn=Dress(grade,type=="LIGHT"?"HEAVY":"LIGHT");
        if(weapon==0)return worn;
        worn.Add(weapon);
        if(T(weapon) is {GearType:"SWORD"} blade&&blade.getBodyPart()==Part.R_HAND)
        {
            var shields=clothes.Value[(grade,"SHIELD",Doll.LHAND)];
            var set=worn.Select(GearData.SetWith).FirstOrDefault(s=>s!=null);
            int shield=set==null?0:shields.FirstOrDefault(set.Shield.Contains);
            if(shield==0)shield=Any(shields);
            if(shield!=0)worn.Add(shield);
        }
        return worn;
    }
    static List<int> Dress(string grade,string type)
    {
        int[] Pool(int slot)=>[..clothes.Value[(grade,type,slot)]];
        var worn=new Dictionary<int,int>();
        int chest=0;GearData.Set? set=null;var chests=Pool(Doll.CHEST);var legs=Pool(Doll.LEGS);
        // A chest that covers the legs, or whose set does, so that top and bottom match; any other after some tries.
        for(int i=0;i<12&&chests.Length>0;i++)
        {
            int one=chests[Rnd.get(chests.Length)];
            if(chest==0)chest=one;
            if(T(one)!.getBodyPart()==Part.FULL_ARMOR){chest=one;break;}
            if(GearData.SetWith(one) is {} whole&&legs.Any(whole.Legs.Contains)){chest=one;set=whole;break;}
        }
        bool covered=chest!=0&&T(chest)!.getBodyPart()==Part.FULL_ARMOR;
        if(chest!=0)
        {
            worn[Doll.CHEST]=chest;
            if((set??GearData.SetWith(chest)) is {} own)foreach(var (slot,fits) in own.Parts)
                if(!(slot==Doll.LEGS&&covered)&&Pool(slot).FirstOrDefault(fits.Contains) is >0 and var piece)worn[slot]=piece;
        }
        foreach(int slot in parts)if(!worn.ContainsKey(slot)&&!(slot==Doll.LEGS&&covered)&&Any(Pool(slot)) is >0 and var piece)worn[slot]=piece;
        return [..worn.Values];
    }
}
/// <summary>Names that sound like the people and the trade, each given once.</summary>
internal static class RandomNameGenerator
{
    static readonly Dictionary<Race,string[]> starts=new()
    {
        [Race.HUMAN]=["Al","Bran","Cor","Dun","El","Gar","Hal","Mar","Ric","Ser","Ton","Wil"],[Race.ELF]=["Ael","Cael","Elu","Fael","Gal","Ith","Lae","Mith","Syl","Thal","Vaen"],
        [Race.DARK_ELF]=["Dro","Kar","Mor","Nyx","Sha","Vel","Xar","Zeph","Grim","Nok"],[Race.ORC]=["Bruk","Dro","Gor","Grok","Krul","Mog","Nar","Rok","Thok","Ugra","Zug"],
        [Race.DWARF]=["Bal","Dor","Dur","Gim","Grom","Kaz","Mor","Nal","Thra","Bof"],[Race.KAMAEL]=["Ash","Cyr","Dae","Kal","Ryu","Sae","Tae","Vin","Zar","Kyo"]
    };
    static readonly string[] mage=["a","e","ith","yr","ael","wyn","ora","une","is","el"],fighter=["ar","or","gan","dric","mund","gar","ric","don","vak","bek"],
        female=["a","ia","wen","elle","ara","yn","is","na","lith","ea"],male=["us","or","an","ric","dor","in","ok","ar","gar","th"];
    static readonly HashSet<string> given=[];
    internal static string Make(Race race,bool caster,bool woman)
    {
        static string Any(string[] of)=>of[Rnd.get(of.Length)];
        string name="";
        for(int i=0;i<100;i++)if(given.Add(name=Any(starts[race])+Any(caster?mage:fighter)+Any(woman?female:male)))return name;
        for(int n=2;;n++)if(given.Add(name+n))return name+n;
    }
}
