using HighFiveQuests;
using static Wire;
using W=HighFiveWorld;

/// <summary>
/// What everybody else sees of a monster a quest has called up in the open field. It has an id of its own, because every
/// session counts its monsters from the same number. Whatever happens to it happens to the monster behind it.
/// </summary>
internal sealed class Mirage:FieldPrey
{
    readonly Adventure home;
    readonly W.Player owner;
    internal Mirage(Mob mob,Adventure home,W.Player owner):base(mob,home,owner){this.home=home;this.owner=owner;ObjectId=W.GameWorld.Current.NextId();Present=false;}
    internal override bool Thinks=>false;
    internal override bool ShownTo(W.Player p)=>p!=owner;
    internal override IEnumerable<byte[]> Appearance(W.Player viewer){yield return Named(Mob.Info(),1,ObjectId);}
    internal static byte[] Named(byte[] packet,int at,int id){var copy=(byte[])packet.Clone();BitConverter.TryWriteBytes(copy.AsSpan(at),id);return copy;}
    /// <summary>What it does itself goes to the onlookers under its own id and to the owner under the id the owner knows.</summary>
    public override void broadcastPacket(W.ServerPacket packet)
    {
        var bytes=packet.Encode();
        if(bytes.Length<5||BitConverter.ToInt32(bytes,1)!=ObjectId){base.broadcastPacket(packet);return;}
        W.GameWorld.Current.Broadcast(this,bytes);owner.Post(Named(bytes,1,Mob.Id));
    }
    public override void broadcastPacket(W.ServerPacket packet,int radius)=>broadcastPacket(packet);
    public override void addDamageHate(W.Creature? who,long damage,long threat){if(who!=null&&damage+threat>0)home.Annoy(Mob,who,damage+threat*(getLevel()+7)/100);}
    public override long getHating(W.Creature? who)=>who==null?0:Mob.Strangers.GetValueOrDefault(who);
    public override void stopHating(W.Creature? who){if(who!=null)Mob.Strangers.Remove(who);}
    public override void clearAggroList(){if(Mob!=null)Mob.Strangers.Clear();}
}

internal sealed partial class Adventure
{
    readonly Dictionary<int,Mirage> mirages=[];
    static bool Calls(Mob m)=>m.Id>=0x40000000&&m.T.Kind is not ("Pet" or "Servitor");
    /// <summary>Keeps the likenesses of this character's quest monsters in the shared world up to date.</summary>
    void Reflect()
    {
        if(avatar is not {} me)return;
        var world=shared!;
        foreach(var (id,image) in mirages.ToArray())
        {
            var m=image.Mob;
            if(me.InstanceId==0&&image.T==m.T&&(m.Hp>0?nearby.GetValueOrDefault(id)==m:CorpseLeft(m)>0))
            {
                int x=image.X,y=image.Y;image.Sync(me);if((x,y)!=(image.X,image.Y))world.Moved(image);
                continue;
            }
            Fade(id,image);
        }
        if(me.InstanceId!=0)return;
        foreach(var m in nearby.Values.ToArray())if(m.Hp>0&&Calls(m)&&!mirages.ContainsKey(m.Id))
        {
            var image=mirages[m.Id]=new(m,this,me);world.Add(image);
        }
    }
    void Fade(int id,Mirage image){mirages.Remove(id);image.Effects.stopAllEffects();shared!.Remove(image);shared.Forget(image);}
    void FadeAll(){foreach(var (id,image) in mirages.ToArray())Fade(id,image);}
    /// <summary>Movement, blows and wounds of a quest monster are shown to the onlookers as well.</summary>
    void Relay(byte[] packet)
    {
        if(mirages.Count==0||packet.Length<5||packet[0] is not (0 or 24 or 37 or 38 or 39 or 47 or 51 or 71 or 72 or 84))return;
        int who=BitConverter.ToInt32(packet,1);
        if(who==self.Id){if(packet[0] is 51 or 72&&Struck(packet)!=null)shared!.Broadcast(avatar!,packet);return;}
        if(mirages.TryGetValue(who,out var image))shared!.Broadcast(image,Mirage.Named(packet,1,image.ObjectId));
    }
    /// <summary>A blow or spell of this character as others see it: at the likeness they know.</summary>
    byte[] W.IWorldSession.Abroad(byte[] packet)
    {
        if(Struck(packet) is not {} image)return packet;
        var changed=Mirage.Named(packet,5,image.ObjectId);
        // Every further blow of one attack names its target again.
        if(packet[0]==51)for(int i=0,more=BitConverter.ToInt16(packet,26);i<more;i++)BitConverter.TryWriteBytes(changed.AsSpan(28+9*i),image.ObjectId);
        return changed;
    }
    Mirage? Struck(byte[] packet)=>mirages.Count>0&&packet.Length>=9&&packet[0] is 35 or 51 or 72?mirages.GetValueOrDefault(BitConverter.ToInt32(packet,5)):null;
    /// <summary>Somebody else has angered a monster of this character's quest.</summary>
    internal void Annoy(Mob m,W.Creature who,long harm)
    {
        if(m.Hp<=0||!m.T.Hostile||m.CoreDisabled)return;
        m.Strangers[who]=m.Strangers.GetValueOrDefault(who)+Math.Max(1,harm);
        if(m.Aggro)return;
        m.Aggro=true;m.Next=scene.Now+700;send(Packet(37,m.Id)).GetAwaiter().GetResult();
    }
    /// <summary>Whom a monster fights rather than the character it came for: whoever did it more harm.</summary>
    W.Creature? Rival(Mob m)
    {
        W.Creature? most=m.CompanionHarm>m.OwnHarm&&avatar?.Beast is {Present:true} s&&!s.isDead()&&s.InstanceId==avatar.InstanceId?s:null;
        long worst=most==null?m.OwnHarm:m.CompanionHarm;
        foreach(var (who,harm) in m.Strangers.ToArray())
            if(!who.Present||who.isDead()||who.InstanceId!=avatar?.InstanceId||who.asPlayer()?.Leaving==true)m.Strangers.Remove(who);
            else if(harm>worst){most=who;worst=harm;}
        return most;
    }
}
