namespace HighFiveQuests;
/// <summary>Saved state of the main class or a subclass while it is not active.</summary>
internal sealed class SubClassProgress
{
    public int Index {get;set;}
    public int ClassId {get;set;}
    public long Xp {get;set;}
    public int Sp {get;set;}
    public Dictionary<int,int> Skills {get;set;}=[];
}
internal sealed partial class Progress
{
    public int ClassIndex {get;set;}
    public SubClassProgress? MainClass {get;set;}
    public List<SubClassProgress> SubClasses {get;set;}=[];
    /// <summary>Skills taught by trainers and certificates: id to level.</summary>
    public Dictionary<int,int> Learned {get;set;}=[];
    public bool Female {get;set;}
    /// <summary>The rank among the staff, 0 for players (AccessLevels.xml).</summary>
    public int AccessLevel {get;set;}
    /// <summary>Load does not slow this character down until it leaves.</summary>
    internal bool Diet;
}
