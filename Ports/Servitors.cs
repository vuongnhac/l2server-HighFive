namespace HighFiveQuests;
internal static class Servitors
{
    static readonly int[] Starts=[3360,3370,3380,3365,3375,3385];
    internal static void Defeat(Npc attacker,Npc target)
    {
        if(attacker.Id is <27102 or >27107||target.Owner is not {} master||master.Summon!=target||
            attacker.calculateDistance3D(target)>1500||master.P.Stages.GetValueOrDefault(230)<=0)return;
        int start=Starts[attacker.Id-27102];
        if(master.P.Bag.GetValueOrDefault(start+1)<=0)return;
        master.P.Grant(start+3,1);
        master.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
        master.P.Bag.Remove(start+1);master.P.Bag.Remove(start);
    }
}
