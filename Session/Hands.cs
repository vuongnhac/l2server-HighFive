using static Wire;
using W=HighFiveWorld;

/// <summary>Requests the server makes on behalf of a character that hunts by itself. They take the same way as those of a client.</summary>
internal sealed partial class Adventure
{
    sealed class OwnHands(Adventure of,Hero h,long now):W.IHands
    {
        public void Ask(ClientPackets op,params object[] fields)
        {
            // Without the byte that names the request, which the server has already read.
            using var r=new BinaryReader(new MemoryStream(Packet((int)op,fields)));r.ReadByte();
            of.Handle(h,op,r,now).GetAwaiter().GetResult();
        }
        public void Go(W.IPositionable to)
        {
            if(!of.Dead&&!of.Rooted&&!of.Bound)of.Click(h,to.getX(),to.getY(),to.getZ(),now);
        }
    }
    bool W.IWorldSession.Fighting=>attacking;
    void PlayAlone(Hero h,long now){if(avatar is {Hunting.On:true} own)W.AutoPlay.Think(own,new OwnHands(this,h,now));}
}
