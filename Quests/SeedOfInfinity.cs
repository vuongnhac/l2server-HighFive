namespace HighFiveQuests;
internal sealed class SeedOfInfinity
{
    public int Stage {get;set;}=1;
    public int Progress {get;set;}
    public long OpenUntil {get;set;}
    internal Func<long> Clock=()=>DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    public int getCurrentStage()
    {
        if(Stage==3&&Clock()>=OpenUntil)Advance(4);
        return Stage;
    }
    public bool isSeedOpen()=>getCurrentStage()==3;
    internal void Advance(int stage)
    {
        Stage=stage;
        Progress=0;
        OpenUntil=stage==3?Clock()+86400:0;
    }
    public void Kill(int id)
    {
        switch(getCurrentStage())
        {
            case 1 when id==25634: if(++Progress>=HighFiveWorld.GraciaSeedsConfig.SOI_COHEMENES_KILL_COUNT)Advance(2);break;
            case 2 when id==29150: if(++Progress>=HighFiveWorld.GraciaSeedsConfig.SOI_EKIMUS_KILL_COUNT)Advance(3);break;
        }
    }
    public void HallDefended(){if(getCurrentStage()==4&&++Progress>=HighFiveWorld.GraciaSeedsConfig.HALL_OF_EROSION_DEFENCES_COUNT)Advance(5);}
}
