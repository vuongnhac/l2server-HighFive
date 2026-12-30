using HighFiveQuests;
internal sealed class EilhalderVonHellmann
{
    internal const int ObjectId=0x2effffff;
    long retry;
    internal bool Enabled(bool night,Mob? current,long now)
    {
        if(night){retry=0;return true;}
        if(current==null||current.Hp<=0)return false;
        if(now<retry)return true;
        if(!current.Aggro)return false;
        retry=now+30000;
        return true;
    }
    internal IEnumerable<Spawn> Near(Hero h,bool enabled)
    {
        if(enabled&&Math.Abs(h.Z+3003)<600&&double.Hypot(h.X-59090,h.Y+42188)<1800)
            yield return new(ObjectId,Zone.Types[25328],59090,-42188,-3003,0,int.MaxValue);
    }
}
