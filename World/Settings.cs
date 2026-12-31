using System.Globalization;
using System.Reflection;
namespace HighFiveWorld;
/// <summary>
/// Fills the configuration classes from the .ini files under Data/world/config/ini. keys.tsv, made from the Java sources, says which key belongs to which field.
/// A field keeps the value written in the code only when neither the file nor the table knows it.
/// </summary>
internal static class Settings
{
    internal sealed record Key(string Type,string Field,string Kind,string File,string Name,string Default,double Scale);
    static readonly string folder=Path.Combine(AppContext.BaseDirectory,"Data","world","config");
    static readonly Lazy<Key[]> keys=new(()=>[..File.ReadLines(Path.Combine(folder,"keys.tsv")).Where(l=>l.Length>0).Select(l=>l.Split('\t')).Select(c=>new Key(c[0],c[1],c[2],c[3],c[4],c[5],double.Parse(c[6],CultureInfo.InvariantCulture)))]);
    static readonly Dictionary<string,Dictionary<string,string>> files=[];
    internal static IReadOnlyList<Key> Keys=>keys.Value;
    /// <summary>Reads the format of java.util.Properties: comments, "key = value" or "key : value", and lines continued with a backslash.</summary>
    internal static Dictionary<string,string> Parse(IEnumerable<string> lines)
    {
        var found=new Dictionary<string,string>();string? open=null;
        foreach(var raw in lines)
        {
            var line=raw.TrimStart(' ','\t','\f','\uFEFF');
            if(open==null&&(line.Length==0||line[0] is '#' or '!'))continue;
            var slashes=0;while(slashes<line.Length&&line[^(slashes+1)]=='\\')slashes++;
            if(slashes%2==1){open+=line[..^1];continue;}
            line=open+line;open=null;
            var cut=0;while(cut<line.Length&&line[cut] is not('=' or ':' or ' ' or '\t'))cut++;
            var key=line[..cut];while(cut<line.Length&&line[cut] is ' ' or '\t')cut++;
            if(cut<line.Length&&line[cut] is '=' or ':')cut++;
            while(cut<line.Length&&line[cut] is ' ' or '\t')cut++;
            found[key]=line[cut..].Replace("\\\\","\\").Replace("\\n","\n");
        }
        return found;
    }
    static Dictionary<string,string> Read(string file)
    {
        lock(files)
        {
            if(files.TryGetValue(file,out var known))return known;
            var path=Path.Combine(folder,"ini",file);
            if(!File.Exists(path)){Console.Error.WriteLine($"Configuration file not found: {path}. The defaults are used.");return files[file]=[];}
            return files[file]=Parse(File.ReadLines(path));
        }
    }
    /// <summary>The text of a key, or the fallback when the file does not have it.</summary>
    internal static string Text(string file,string key,string fallback)=>Read(file).GetValueOrDefault(key,fallback);
    internal static int[] Numbers(string file,string key,string fallback)
    {
        int[]? Try(string text)
        {
            var parts=text.Split([',',';'],StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries);var list=new int[parts.Length];
            for(var i=0;i<parts.Length;i++)if(!int.TryParse(parts[i],CultureInfo.InvariantCulture,out list[i])){Bad(file,key,text);return null;}
            return list;
        }
        return Try(Text(file,key,fallback))??Try(fallback)??[];
    }
    /// <summary>A list such as "57,1;6656,2".</summary>
    internal static Dictionary<int,double> Pairs(string file,string key,string fallback)
    {
        var found=new Dictionary<int,double>();
        foreach(var part in Text(file,key,fallback).Split(';',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries))
        {
            var pair=part.Split(',');
            if(pair.Length==2&&int.TryParse(pair[0],CultureInfo.InvariantCulture,out var id)&&double.TryParse(pair[1],CultureInfo.InvariantCulture,out var value))found[id]=value;
            else Bad(file,key,part);
        }
        return found;
    }
    static void Bad(string file,string key,string value)=>Console.Error.WriteLine($"Configuration {file}: \"{value}\" is not a valid value for {key}. The default is used.");
    /// <summary>Called by the static constructor of every configuration class.</summary>
    internal static void Fill(Type type)=>Fill(type,Read);
    /// <summary>Reads the files again. A class that makes more of them than single values has a method Read for it.</summary>
    internal static void Reload()
    {
        lock(files)files.Clear();
        foreach(string name in Keys.Select(k=>k.Type).Distinct())
        {
            if(typeof(Settings).Assembly.GetType("HighFiveWorld."+name) is not {} type)continue;
            if(type.GetMethod("Read",BindingFlags.Static|BindingFlags.NonPublic,[]) is {} read)read.Invoke(null,null);else Fill(type);
        }
    }
    internal static void Fill(Type type,Func<string,Dictionary<string,string>> read)
    {
        foreach(var key in Keys.Where(k=>k.Type==type.Name))
            if(type.GetField(key.Field,BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic) is {IsLiteral:false,IsInitOnly:false} field)
            {
                var text=read(key.File).GetValueOrDefault(key.Name,key.Default);
                if(Value(field.FieldType,key,text) is {} value)field.SetValue(null,value);
                else
                {
                    Bad(key.File,key.Name,text);
                    if(Value(field.FieldType,key,key.Default) is {} safe)field.SetValue(null,safe);
                }
            }
    }
    static object? Value(Type type,Key key,string text)
    {
        if(type==typeof(string))return text;
        if(type==typeof(bool))return text.Trim().Equals("true",StringComparison.OrdinalIgnoreCase);
        if(key.Kind is "Float" or "Double")
        {
            if(!double.TryParse(text.Trim().TrimEnd('f','F','d','D'),NumberStyles.Float,CultureInfo.InvariantCulture,out var real))return null;
            real*=key.Scale;return type==typeof(float)?(float)real:type==typeof(double)?real:type==typeof(int)?(int)real:(long)real;
        }
        if(!long.TryParse(text.Trim(),NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out var whole)||key.Kind=="Int"&&whole is <int.MinValue or >int.MaxValue||key.Kind=="Byte"&&whole is <-128 or >127)return null;
        whole=(long)(whole*key.Scale);
        return type==typeof(int)?(int)whole:type==typeof(long)?whole:type==typeof(double)?(double)whole:type==typeof(float)?(object)(float)whole:null;
    }
}
