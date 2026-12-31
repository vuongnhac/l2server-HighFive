using System.Globalization;
using System.Xml.Linq;
namespace HighFiveWorld;

/// <summary>String-keyed parameters holding numbers, text, skills or live objects, like the Java StatSet.</summary>
internal sealed class StatSet
{
    readonly Dictionary<string,object> values=[];
    public static readonly StatSet EMPTY=new();
    public StatSet(){}
    public StatSet(StatSet source)=>values=new(source.values);
    public static StatSet Parse(XElement? parameters)
    {
        var set=new StatSet();
        foreach(var e in parameters?.Elements()??[])
        {
            string? name=(string?)e.Attribute("name");
            if(name==null)continue;
            if(e.Name=="param")set.values[name]=(string?)e.Attribute("value")??"";
            else if(e.Name=="skill")set.values[name]=new SkillHolder((int)e.Attribute("id")!,(int?)e.Attribute("level")??1);
            else if(e.Name=="location")set.values[name]=new Location((int)e.Attribute("x")!,(int)e.Attribute("y")!,(int)e.Attribute("z")!,(int?)e.Attribute("heading")??0);
            else if(e.Name=="minions")set.values[name]=e.Elements("npc").Select(n=>MinionHolder.Parse(n)).ToList();
        }
        return set;
    }
    /// <summary>Java durations such as "5sec", "10min" or "3hour" in milliseconds.</summary>
    internal static long Duration(string? text)
    {
        if(string.IsNullOrEmpty(text))return 0;
        var digits=new string(text.TakeWhile(char.IsAsciiDigit).ToArray());
        long n=digits.Length==0?0:long.Parse(digits,CultureInfo.InvariantCulture);
        string unit=text[digits.Length..].Trim().ToLowerInvariant();
        if(unit.StartsWith("ms")||unit.StartsWith("milli"))return n;
        if(unit.StartsWith("min"))return n*60000;
        if(unit.StartsWith('h'))return n*3600000;
        if(unit.StartsWith('d'))return n*86400000;
        if(unit.StartsWith('w'))return n*604800000;
        return n*1000;
    }
    public bool isEmpty()=>values.Count==0;
    public bool contains(string key)=>values.ContainsKey(key);
    public Dictionary<string,object> getSet()=>values;
    /// <summary>A bare object is a collection whose type got lost in translation: nothing could ever read it back.</summary>
    public StatSet set(string key,object value){if(value.GetType()==typeof(object)||value is JKeySet)throw new ArgumentException(key+" has no type");values[key]=value;return this;}
    public void remove(string key)=>values.Remove(key);
    public void merge(StatSet other){foreach(var (k,v) in other.values)values[k]=v;}
    object Need(string key)=>values.TryGetValue(key,out var v)?v:throw new ArgumentException("Missing parameter "+key);
    static double Number(object v)=>v switch
    {
        string s=>bool.TryParse(s,out bool b)?(b?1:0):double.Parse(s,CultureInfo.InvariantCulture),
        bool b=>b?1:0,_=>Convert.ToDouble(v,CultureInfo.InvariantCulture)
    };
    static long Whole(object v)=>v switch{long l=>l,int i=>i,string s when long.TryParse(s,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out long n)=>n,_=>(long)Number(v)};
    public int getInt(string key)=>(int)Whole(Need(key));
    public int getInt(string key,int fallback)=>values.TryGetValue(key,out var v)?(int)Whole(v):fallback;
    public long getLong(string key)=>Whole(Need(key));
    public long getLong(string key,long fallback)=>values.TryGetValue(key,out var v)?Whole(v):fallback;
    public double getDouble(string key)=>Number(Need(key));
    public double getDouble(string key,double fallback)=>values.TryGetValue(key,out var v)?Number(v):fallback;
    public bool getBoolean(string key)=>Number(Need(key))!=0;
    public bool getBoolean(string key,bool fallback)=>values.TryGetValue(key,out var v)?Number(v)!=0:fallback;
    public string getString(string key)=>JString.valueOf(Need(key));
    public string getString(string key,string? fallback)=>values.TryGetValue(key,out var v)?JString.valueOf(v):fallback!;
    public T? getObject<T>(string key) where T:class=>values.GetValueOrDefault(key) as T;
    public List<T> getList<T>(string key)=>values.GetValueOrDefault(key) as List<T>??null!;
    /// <summary>The Java call names the element class; every list of units holds NPCs here.</summary>
    public List<T> getList<T>(string key,Kind kind)=>getList<T>(key);
    public Map<Npc,V> getMap<V>(string key)=>values.GetValueOrDefault(key) as Map<Npc,V>??null!;
    public SkillHolder? getSkillHolder(string key)=>getObject<SkillHolder>(key);
    public Location? getLocation(string key)=>getObject<Location>(key);
    public List<MinionHolder> getMinionList(string key)=>getObject<List<MinionHolder>>(key)??[];
}
internal sealed record MinionHolder(int Id,int Count,int Max,long RespawnTime,int WeightPoint)
{
    internal static MinionHolder Parse(XElement n)=>new((int)n.Attribute("id")!,(int?)n.Attribute("count")??1,(int?)n.Attribute("max")??0,StatSet.Duration((string?)n.Attribute("respawnTime")),(int?)n.Attribute("weightPoint")??0);
    public int getId()=>Id;
    public int getCount()=>Max>Count?Rnd.get(Count,Max):Count;
    public long getRespawnTime()=>RespawnTime;
    public int getWeightPoint()=>WeightPoint;
}
/// <summary>Per-object variables. Unlike template parameters these are never shared.</summary>
internal sealed class NpcVariables
{
    readonly StatSet set_=new();
    internal void Clear()=>set_.getSet().Clear();
    public bool hasVariable(string key)=>set_.contains(key);
    public void set(string key,object value)=>set_.set(key,value);
    public void remove(string key)=>set_.remove(key);
    public int getInt(string key,int fallback=0)=>set_.getInt(key,fallback);
    public long getLong(string key,long fallback=0)=>set_.getLong(key,fallback);
    public double getDouble(string key,double fallback=0)=>set_.getDouble(key,fallback);
    public bool getBoolean(string key,bool fallback=false)=>set_.getBoolean(key,fallback);
    public string getString(string key,string? fallback="")=>set_.getString(key,fallback);
    public T? getObject<T>(string key) where T:class=>set_.getObject<T>(key);
}
