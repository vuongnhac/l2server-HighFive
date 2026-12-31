using System.Globalization;
using System.Text;
using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>Java library behaviour the ported scripts rely on. Collections tolerate duplicate puts and missing keys.</summary>
internal static class Java
{
    /// <summary>Iterates a snapshot: scripts may change a collection while visiting it, as concurrent Java collections allow.</summary>
    public static T[] Each<T>(IEnumerable<T>? source)=>source?.ToArray()??[];
    public static readonly WorldLog LOGGER=new();
    public const int MaxInt=int.MaxValue;
    /// <summary>A whole number as Java makes it: what is too large ends at the limit. A cast in .NET 8 would turn it negative.</summary>
    public static int Int(double v)=>double.IsNaN(v)?0:v>=int.MaxValue?int.MaxValue:v<=int.MinValue?int.MinValue:(int)v;

    public static bool add<T>(this ICollection<T> c,T item){if(c is ISet<T> s)return s.Add(item);c.Add(item);return true;}
    public static void add<T>(this List<T> c,int index,T item)=>c.Insert(index,item);
    public static bool addAll<T>(this ICollection<T> c,IEnumerable<T> more){foreach(var x in more.ToArray())c.Add(x);return true;}
    public static T get<T>(this List<T> c,int index)=>c[index];
    public static T set<T>(this List<T> c,int index,T value){var old=c[index];c[index]=value;return old;}
    public static int indexOf<T>(this List<T> c,T item)=>c.IndexOf(item);
    public static int[] clone(this int[] items)=>(int[])items.Clone();
    public static string getMessage(this Exception e)=>e.Message;
    public static string getName(this Type t)=>t.FullName??t.Name;
    public static string name<T>(this T value) where T:struct,Enum=>value.ToString();
    public static int size<T>(this ICollection<T> c)=>c.Count;
    public static bool isEmpty<T>(this ICollection<T> c)=>c.Count==0;
    public static void clear<T>(this ICollection<T> c)=>c.Clear();
    public static bool contains<T>(this ICollection<T> c,T item)=>c.Contains(item);
    public static bool remove<T>(this ISet<T> c,T item)=>c.Remove(item);
    /// <summary>List.remove(int) removes by index in Java.</summary>
    public static T remove<T>(this List<T> c,int index){var old=c[index];c.RemoveAt(index);return old;}
    public static bool remove<T>(this List<T> c,T item) where T:class=>c.Remove(item);
    public static bool removeAll<T>(this ICollection<T> c,IEnumerable<T> items){bool any=false;foreach(var x in items.ToArray())any|=c.Remove(x);return any;}
    public static bool removeIf<T>(this ICollection<T> c,Func<T,bool> test){bool any=false;foreach(var x in c.Where(test).ToArray())any|=c.Remove(x);return any;}
    public static void forEach<T>(this IEnumerable<T> c,Action<T> visit){foreach(var x in c.ToArray())visit(x);}
    public static Iterator<T> iterator<T>(this ICollection<T> c)=>new(c);
    public static IEnumerable<T> stream<T>(this IEnumerable<T> c)=>c.ToArray();
    public static IEnumerable<T> filter<T>(this IEnumerable<T> c,Func<T,bool> test)=>c.Where(test);
    public static bool noneMatch<T>(this IEnumerable<T> c,Func<T,bool> test)=>!c.Any(test);
    public static bool anyMatch<T>(this IEnumerable<T> c,Func<T,bool> test)=>c.Any(test);
    public static List<T> toList<T>(this IEnumerable<T> c)=>c.ToList();
    public static Optional<T> findAny<T>(this IEnumerable<T> c) where T:class=>new(c.FirstOrDefault());
    public static Optional<T> findFirst<T>(this IEnumerable<T> c) where T:class=>new(c.FirstOrDefault());

    public static V? put<K,V>(this Dictionary<K,V> m,K key,V value) where K:notnull{m.TryGetValue(key,out var old);m[key]=value;return old;}
    public static V? putIfAbsent<K,V>(this Dictionary<K,V> m,K key,V value) where K:notnull{if(m.TryGetValue(key,out var old))return old;m[key]=value;return default;}
    public static bool containsKey<K,V>(this Dictionary<K,V> m,K key) where K:notnull=>m.ContainsKey(key);
    public static bool containsValue<K,V>(this Dictionary<K,V> m,V value) where K:notnull=>m.ContainsValue(value);
    public static V getOrDefault<K,V>(this Dictionary<K,V> m,K key,V fallback) where K:notnull=>m.TryGetValue(key,out var v)?v:fallback;
    public static V? remove<K,V>(this Dictionary<K,V> m,K key) where K:notnull{m.Remove(key,out var old);return old;}
    public static Set<K> keySet<K,V>(this Dictionary<K,V> m) where K:notnull=>new(m.Keys);
    public static ICollection<V> values<K,V>(this Dictionary<K,V> m) where K:notnull=>m.Values;
    public static List<Entry<K,V>> entrySet<K,V>(this Dictionary<K,V> m) where K:notnull=>m.Select(p=>new Entry<K,V>(p.Key,p.Value)).ToList();
    public static V computeIfAbsent<K,V>(this Dictionary<K,V> m,K key,Func<K,V> make) where K:notnull
    {
        if(!m.TryGetValue(key,out var v))m[key]=v=make(key);
        return v;
    }

    public static bool equals(this object a,object? b)=>a.Equals(b);
    public static bool isEmpty(this string s)=>s.Length==0;
    public static int length(this string s)=>s.Length;
    public static char charAt(this string s,int i)=>s[i];
    public static string trim(this string s)=>s.Trim();
    public static bool contains(this string s,string part)=>s.Contains(part,StringComparison.Ordinal);
    public static bool startsWith(this string s,string part)=>s.StartsWith(part,StringComparison.Ordinal);
    public static bool endsWith(this string s,string part)=>s.EndsWith(part,StringComparison.Ordinal);
    public static int indexOf(this string s,string part,int from=0)=>s.IndexOf(part,from,StringComparison.Ordinal);
    public static int indexOf(this string s,char part,int from=0)=>s.IndexOf(part,from);
    public static string substring(this string s,int from)=>s[from..];
    public static string substring(this string s,int from,int to)=>s[from..to];
    public static string replace(this string s,string from,string to)=>s.Replace(from,to,StringComparison.Ordinal);
    public static string[] split(this string s,string separator)
    {
        // Java drops trailing empty fields.
        var parts=System.Text.RegularExpressions.Regex.Split(s,separator).ToList();
        while(parts.Count>1&&parts[^1].Length==0)parts.RemoveAt(parts.Count-1);
        return parts.ToArray();
    }
    public static StringBuilder append(this StringBuilder b,object? value)=>b.Append(JString.valueOf(value));
    public static StringBuilder deleteCharAt(this StringBuilder b,int at)=>b.Remove(at,1);
    public static int length(this StringBuilder b)=>b.Length;
}
internal sealed record Entry<K,V>(K Key,V Value)
{
    public K getKey()=>Key;
    public V getValue()=>Value;
}
/// <summary>Map.get with Java's null result: nullable for value types, null for references.</summary>
internal static class MapReferences
{
    public static V? get<K,V>(this Dictionary<K,V> m,K? key) where K:notnull where V:class=>key!=null&&m.TryGetValue(key,out var v)?v:null;
}
internal static class MapValues
{
    public static V? get<K,V>(this Dictionary<K,V> m,K? key) where K:notnull where V:struct=>key!=null&&m.TryGetValue(key,out var v)?v:null;
}
internal class Map<K,V>:Dictionary<K,V> where K:notnull
{
    public Map(){}
    public Map(int capacity):base(capacity){}
    public Map(Type enumKeys){}
    public Map(IDictionary<K,V> source):base(source){}
}
internal class Set<T>:HashSet<T>
{
    public Set(){}
    public Set(int capacity):base(capacity){}
    public Set(IEnumerable<T> source):base(source){}
}
internal sealed class Optional<T>(T? value) where T:class
{
    public T? orElse(T? fallback)=>value??fallback;
    public bool isPresent()=>value!=null;
    public T get()=>value??throw new InvalidOperationException("No value present");
}
internal sealed class Iterator<T>(ICollection<T> source)
{
    readonly T[] items=source.ToArray();
    int at;
    public bool hasNext()=>at<items.Length;
    public T next()=>items[at++];
    public void remove()=>source.Remove(items[at-1]);
}
internal static class ListOf {public static List<T> of<T>(params T[] items)=>[..items];}
internal static class SetOf
{
    public static Set<T> of<T>(params T[] items)=>new(items);
    public static Set<T> copyOf<T>(IEnumerable<T> items)=>new(items);
}
internal static class JConcurrent {public static JKeySet newKeySet()=>new();}
/// <summary>Untyped result of ConcurrentHashMap.newKeySet(); the declaration supplies the element type.</summary>
internal sealed class JKeySet;
internal static class NpcStrings
{
    /// <summary>How many names or numbers the client puts into this line.</summary>
    public static int getParamCount(this NpcStringId id)=>id.ToString().Split('_').Where(p=>p.Length==2&&p[0]=='S'&&char.IsAsciiDigit(p[1])).Distinct().Count();
}
internal static class Collections
{
    public static List<T> emptyList<T>()=>[];
    public static void shuffle<T>(List<T> list){for(int i=list.Count-1;i>0;i--){int j=Rnd.get(i+1);(list[i],list[j])=(list[j],list[i]);}}
}
internal static class Arrays
{
    public static List<T> asList<T>(params T[] items)=>[..items];
    public static int binarySearch(int[] sorted,int value)=>Array.BinarySearch(sorted,value);
    public static IEnumerable<T> stream<T>(T[] items)=>items;
}
internal static class ArrayUtil
{
    public static bool contains(int[] items,int value)=>Array.IndexOf(items,value)>=0;
    public static bool contains<T>(T[] items,T value)=>Array.IndexOf(items,value)>=0;
}
internal static class JInteger
{
    public const int MAX_VALUE=int.MaxValue,MIN_VALUE=int.MinValue;
    public static int parseInt(string s)=>int.Parse(s,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture);
    public static int valueOf(int i)=>i;
    public static int valueOf(string s)=>parseInt(s);
    public static string toString(int i)=>i.ToString(CultureInfo.InvariantCulture);
}
internal static class JLong
{
    public const long MAX_VALUE=long.MaxValue;
    public static long parseLong(string s)=>long.Parse(s,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture);
    public static string toString(long i)=>i.ToString(CultureInfo.InvariantCulture);
}
internal static class JCharacter
{
    public static int getNumericValue(char c)=>char.IsAsciiDigit(c)?c-'0':char.IsAsciiLetter(c)?char.ToLowerInvariant(c)-'a'+10:-1;
}
internal static class JBoolean
{
    public static readonly bool TRUE=true,FALSE=false;
    public static bool parseBoolean(string? s)=>string.Equals(s,"true",StringComparison.OrdinalIgnoreCase);
}
internal static class JString
{
    public static string valueOf(object? value)=>value switch
    {
        null=>"null",string s=>s,bool b=>b?"true":"false",
        double d=>d==Math.Floor(d)&&Math.Abs(d)<1e7?d.ToString("0.0",CultureInfo.InvariantCulture):d.ToString("R",CultureInfo.InvariantCulture),
        IFormattable f=>f.ToString(null,CultureInfo.InvariantCulture),_=>value.ToString()??"null"
    };
}
internal static class JMath
{
    public const double PI=Math.PI;
    public static int abs(int v)=>Math.Abs(v);
    public static long abs(long v)=>Math.Abs(v);
    public static double abs(double v)=>Math.Abs(v);
    public static double cos(double v)=>Math.Cos(v);
    public static double sin(double v)=>Math.Sin(v);
    public static double sqrt(double v)=>Math.Sqrt(v);
    public static double pow(double a,double b)=>Math.Pow(a,b);
    public static double hypot(double a,double b)=>double.Hypot(a,b);
    public static double toRadians(double v)=>v/180*Math.PI;
    public static int max(int a,int b)=>Math.Max(a,b);
    public static long max(long a,long b)=>Math.Max(a,b);
    public static double max(double a,double b)=>Math.Max(a,b);
    public static int min(int a,int b)=>Math.Min(a,b);
    public static long min(long a,long b)=>Math.Min(a,b);
    public static double min(double a,double b)=>Math.Min(a,b);
    public static long round(double v)=>(long)Math.Floor(v+.5);
}
internal static class MathUtil
{
    public static double min(double a,double b,params double[] more)=>more.Append(a).Append(b).Min();
    public static int min(int a,int b,params int[] more)=>more.Append(a).Append(b).Min();
    public static int getIndexOfMaxValue(params int[] values)=>Array.IndexOf(values,values.Max());
    public static int getIndexOfMinValue(params int[] values)=>Array.IndexOf(values,values.Min());
}
internal static class JSystem {public static long currentTimeMillis()=>GameWorld.Millis;}
internal static class Rnd
{
    public static int get(int n)=>n<=0?0:Random.Shared.Next(n);
    public static int get(int min,int max)=>max<=min?min:(int)Random.Shared.NextInt64(min,(long)max+1);
    public static double nextDouble()=>Random.Shared.NextDouble();
    public static bool nextBoolean()=>Random.Shared.Next(2)==0;
}
internal sealed class AtomicInteger(int start=0)
{
    int value=start;
    public int get()=>value;
    public void set(int v)=>value=v;
    public int incrementAndGet()=>++value;
    public int decrementAndGet()=>--value;
    public int getAndIncrement()=>value++;
}
internal sealed class StringTokenizer(string text,string separators=" \t\n\r\f")
{
    readonly Queue<string> tokens=new(text.Split(separators.ToCharArray(),StringSplitOptions.RemoveEmptyEntries));
    public bool hasMoreTokens()=>tokens.Count>0;
    public string nextToken()=>tokens.Dequeue();
    public int countTokens()=>tokens.Count;
}
/// <summary>Java enum with constructor arguments.</summary>
internal abstract class JEnum<T> where T:JEnum<T>
{
    public string Name {get;init;}="";
    public int Order {get;init;}
    public string name()=>Name;
    public int ordinal()=>Order;
    public override string ToString()=>Name;
    public static T[] values()=>typeof(T).GetFields(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static)
        .Where(f=>f.FieldType==typeof(T)).Select(f=>(T)f.GetValue(null)!).OrderBy(v=>v.Order).ToArray();
}
/// <summary>java.util.Calendar over the realm clock.</summary>
internal sealed class Calendar
{
    public const int YEAR=1,MONTH=2,DATE=5,DAY_OF_MONTH=5,DAY_OF_WEEK=7,HOUR=10,HOUR_OF_DAY=11,MINUTE=12,SECOND=13,MILLISECOND=14;
    public const int SUNDAY=1,MONDAY=2,TUESDAY=3,WEDNESDAY=4,THURSDAY=5,FRIDAY=6,SATURDAY=7;
    DateTime at=DateTimeOffset.FromUnixTimeMilliseconds(GameWorld.Millis).LocalDateTime;
    public static Calendar getInstance()=>new();
    public long getTimeInMillis()=>new DateTimeOffset(at).ToUnixTimeMilliseconds();
    public void setTimeInMillis(long ms)=>at=DateTimeOffset.FromUnixTimeMilliseconds(ms).LocalDateTime;
    public DateTime getTime()=>at;
    public int get(int field)=>field switch
    {
        YEAR=>at.Year,MONTH=>at.Month-1,DAY_OF_MONTH=>at.Day,DAY_OF_WEEK=>(int)at.DayOfWeek+1,HOUR=>at.Hour%12,
        HOUR_OF_DAY=>at.Hour,MINUTE=>at.Minute,SECOND=>at.Second,MILLISECOND=>at.Millisecond,_=>throw new ArgumentOutOfRangeException(nameof(field))
    };
    public void set(int field,int value)=>add(field,value-get(field));
    public void add(int field,int amount)=>at=field switch
    {
        YEAR=>at.AddYears(amount),MONTH=>at.AddMonths(amount),DAY_OF_MONTH or DAY_OF_WEEK=>at.AddDays(amount),
        HOUR or HOUR_OF_DAY=>at.AddHours(amount),MINUTE=>at.AddMinutes(amount),SECOND=>at.AddSeconds(amount),
        MILLISECOND=>at.AddMilliseconds(amount),_=>throw new ArgumentOutOfRangeException(nameof(field))
    };
    /// <summary>Changes one field and leaves the larger ones alone.</summary>
    public void roll(int field,bool up)
    {
        if(field!=DATE)throw new ArgumentOutOfRangeException(nameof(field));
        int days=DateTime.DaysInMonth(at.Year,at.Month);at=at.AddDays((at.Day-1+(up?1:days-1))%days-(at.Day-1));
    }
    public bool after(Calendar other)=>at>other.at;
    public bool before(Calendar other)=>at<other.at;
}
internal static class TimeUtil
{
    public static string getDateTimeString(long ms)=>DateTimeOffset.FromUnixTimeMilliseconds(ms).LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss",CultureInfo.InvariantCulture);
    public static string getDateTimeString(DateTime at)=>at.ToString("yyyy-MM-dd HH:mm:ss",CultureInfo.InvariantCulture);
}
internal static class FormatUtil {public static string formatAdena(long amount)=>amount.ToString("#,0",CultureInfo.InvariantCulture);}
internal sealed class WorldLog
{
    public static readonly Queue<string> Recent=[];
    public static bool Echo=Environment.GetEnvironmentVariable("HF_WORLD_LOG")=="1";
    static void Write(string kind,string text)
    {
        if(Recent.Count>=400)Recent.Dequeue();
        Recent.Enqueue(kind+" "+text);
        if(Echo||kind=="ERROR")Console.Error.WriteLine($"[world] {kind} {text}");
    }
    public void info(string text)=>Write("INFO",text);
    public void warning(string text)=>Write("WARN",text);
    public void severe(string text)=>Write("ERROR",text);
    public void log(object level,string text,Exception e)=>Write("ERROR",text+" "+e);
}
internal static class Level {public const string WARNING="WARNING",SEVERE="SEVERE",INFO="INFO";}
