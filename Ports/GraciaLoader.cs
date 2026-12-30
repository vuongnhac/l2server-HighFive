namespace HighFiveQuests;
internal abstract class AreaLoader(string name)
{
    readonly Lazy<string[]> names=new(()=>File.ReadAllLines(Path.Combine(AppContext.BaseDirectory,"Data",name+"Loader.txt")));
    internal readonly List<string> Missing=[];
    internal readonly List<string> Loaded=[];
    protected virtual bool Special(string script,ScriptScene scene)=>false;
    internal void Load(ScriptScene scene,Dictionary<string,Quest> remaining)
    {
        foreach(string script in names.Value){
            if(remaining.Remove(script,out var q)){
                q.Scene=scene;
                q.Initialize();
            }else if(!Special(script,scene)){Missing.Add(script);continue;}
            Loaded.Add(script);
        }
    }
}
internal sealed class GraciaLoader():AreaLoader("Gracia");
internal sealed partial class ScriptScene
{
    internal readonly HellboundLoader IslandScripts=new();
    internal readonly GraciaLoader GraciaScripts=new();
    internal void InitializeScripts(Quest[] scripts)
    {
        var remaining=scripts.ToDictionary(q=>q.Name);
        foreach(var q in scripts)q.Scene=this;
        IslandScripts.Load(this,remaining);GraciaScripts.Load(this,remaining);
        foreach(var q in remaining.Values)q.Initialize();
    }
}
