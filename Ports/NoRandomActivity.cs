namespace HighFiveQuests;
internal static class NoRandomActivity
{
    internal static void OnSpawn(Mob mob)
    {
        var settings=mob.Home.Parameters;
        mob.RandomWalking=settings?.getInt("disableRandomWalk")!=1;
        mob.RandomAnimation=settings?.getInt("disableRandomAnimation")!=1;
    }
}
