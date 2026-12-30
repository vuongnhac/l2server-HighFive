using static Wire;
namespace HighFiveWorld;

internal enum CleftListType {CLOSE=-1,TOTAL=0,ADD=1,REMOVE=2,TEAM_CHANGE=3}
internal enum CleftStateType {TOTAL=0,TOWER_DESTROY=1,CAT_UPDATE=2,RESULT=3,PVP_KILL=4}
internal static class CleftTypes
{
    public static int getType(this CleftListType t)=>(int)t;
    public static int getType(this CleftStateType t)=>(int)t;
}
/// <summary>Collects the fields a packet writes one after another.</summary>
internal sealed class WriteBuffer
{
    readonly List<object> fields=[];
    ServerPackets op;
    public void writeId(ServerPackets id)=>op=id;
    public void writeInt(int v)=>fields.Add(v);
    public void writeInt(bool v)=>fields.Add(v?1:0);
    public void writeLong(long v)=>fields.Add(v);
    public void writeShort(int v)=>fields.Add((short)v);
    public void writeByte(int v)=>fields.Add((byte)v);
    public void writeByte(bool v)=>fields.Add((byte)(v?1:0));
    public void writeString(string? v)=>fields.Add(v??"");
    internal byte[] Finish()=>op.ToString().StartsWith("EX_")?WorldPackets.Extended(op,fields.ToArray()):Wired.Plain(op,fields.ToArray());
}
/// <summary>Packet whose Java writeImpl was carried over as it stands.</summary>
internal abstract class TranslatedPacket:ServerPacket
{
    protected abstract void writeImpl(WriteBuffer buffer);
    internal override byte[] Encode(){var b=new WriteBuffer();writeImpl(b);return b.Finish();}
}
