using System.Diagnostics;

/// <summary>
/// Diagnostics for skill use, off unless HF_SKILL_LOG is set: "1" writes to skill-log.txt in the current folder, anything
/// else is the file to write to. Only skill requests, refusals and the kinds of packets that follow them are written; of
/// the packets nothing but the fields of the four that make up a cast.
/// </summary>
internal static class SkillLog
{
    const long Window=8000;
    static readonly object gate=new();
    static readonly string? file=Environment.GetEnvironmentVariable("HF_SKILL_LOG") switch{null or "" or "0"=>null,"1"=>Path.GetFullPath("skill-log.txt"),var path=>Path.GetFullPath(path)};
    static readonly Dictionary<int,long> started=[];
    internal static bool On=>file!=null;
    internal static string? Destination=>file;
    static void Write(int who,string text)
    {
        long since=started.TryGetValue(who,out long at)?(long)Stopwatch.GetElapsedTime(at).TotalMilliseconds:0;
        try{File.AppendAllText(file!,$"{DateTime.Now:HH:mm:ss.fff} char={who} +{since,5} ms  {text}{Environment.NewLine}");}
        catch(IOException e){Console.Error.WriteLine($"Skill log: {e.Message}");}
    }
    /// <summary>A skill request arrived. Times are counted from here.</summary>
    internal static void Asked(int who,int skill,string state)
    {
        if(!On)return;
        lock(gate){started[who]=Stopwatch.GetTimestamp();Write(who,$"REQUEST skill={skill} {state}");}
    }
    internal static void Note(int who,string text){if(On)lock(gate)if(started.ContainsKey(who))Write(who,text);}
    /// <summary>A packet was written to the connection of this character.</summary>
    internal static void Sent(int who,byte[] packet)
    {
        if(!On||packet.Length==0)return;
        lock(gate)
        {
            if(!started.TryGetValue(who,out long at)||Stopwatch.GetElapsedTime(at).TotalMilliseconds>Window)return;
            int I(int field)=>packet.Length>=5+field*4?BitConverter.ToInt32(packet,1+field*4):0;
            int op=packet[0];string more=(ServerPackets)op switch
            {
                ServerPackets.MAGIC_SKILL_USE=>$" caster={I(0)} target={I(1)} skill={I(2)} level={I(3)} hit={I(4)} reuse={I(5)} at={I(6)},{I(7)},{I(8)}",
                ServerPackets.MAGIC_SKILL_LAUNCHED=>$" caster={I(0)} skill={I(1)} level={I(2)} targets=[{string.Join(',',Enumerable.Range(4,Math.Clamp(I(3),0,20)).Select(I))}]",
                ServerPackets.SETUP_GAUGE=>$" char={I(0)} color={I(1)} time={I(2)}/{I(3)}",
                ServerPackets.MAGIC_SKILL_CANCELED=>$" caster={I(0)}",_=>""
            };
            string name=op==254&&packet.Length>2?((ServerPackets)(254|BitConverter.ToUInt16(packet,1)<<8)).ToString():((ServerPackets)op).ToString();
            Write(who,$"SENT {op} {name}{more}");
        }
    }
}
