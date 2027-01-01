using HighFiveQuests;
using static Wire;
namespace HighFiveWorld;

/// <summary>Looks a character has collected: every weapon and piece of armour it ever received (Transmog.ini). Off as shipped.</summary>
internal sealed class Wardrobe
{
    int version=-1;
    HashSet<int>? seen;
    static Dictionary<string,HashSet<int>> All=>GameWorld.Current.Save.Looks;
    static string Owner(Player p)=>TransmogConfig.TRANSMOG_SHARE_ACCOUNT?"@"+(Penalties.Account(p.ObjectId)??p.getName()).ToLowerInvariant():p.ObjectId.ToString();
    internal static IEnumerable<int> Of(Player p)=>All.GetValueOrDefault(Owner(p))??[];
    static bool Counts(ItemTemplate t)=>(t.isWeapon()||t.isArmor())&&!t.ForNpc&&t.getBodyPart() is >=Part.R_HAND and <=Part.HAIRALL&&!TransmogConfig.TRANSMOG_BANNED_ITEM_IDS.Contains(t.Id);
    /// <summary>Looks at what came into the bag since the last time. What was there on entering is not new.</summary>
    internal static void Watch(Player p)
    {
        if(!TransmogConfig.ENABLE_TRANSMOG)return;
        var w=p.Wardrobe;var bag=p.P.Bag;if(w.version==bag.Version)return;
        w.version=bag.Version;var now=bag.Items.Select(i=>i.Oid).ToHashSet();var before=w.seen;w.seen=now;if(before==null)return;
        foreach(var i in bag.Items)
        {
            if(before.Contains(i.Oid)||i.T is not {} t||!Counts(t))continue;
            string owner=Owner(p);if(!All.TryGetValue(owner,out var looks))All[owner]=looks=[];
            if(!looks.Add(t.Id))continue;
            GameWorld.Current.SaveRequested=true;p.Post(Packet((int)ServerPackets.SAY2,0,2,"[Transmog]",-1,t.getName()+" has been added to your appearance collection."));
        }
    }
    /// <summary>What an item looks like on its bearer.</summary>
    internal static int Shown(ItemStack i)=>i.Look>0&&TransmogConfig.ENABLE_TRANSMOG&&i.T?.Equipable==true?i.Look:i.Id;
}
