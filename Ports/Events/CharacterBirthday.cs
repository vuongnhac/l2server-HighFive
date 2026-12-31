using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>Gifts on the birthday of a character, and Alegria whom the gatekeepers call to exchange the hat.</summary>
internal sealed class CharacterBirthday:WorldScript
{
    const int ALEGRIA=32600,EVENT_HAT=10250,BIRTHDAY_HAT=21594,MOST=3,FROM_ALEGRIA=3;
    const long DAY=86400000;
    static readonly int[] gatekeepers=[30006,30059,30080,30134,30146,30177,30233,30256,30320,30540,30576,30836,30848,30878,30899,31275,31320,31964,32163];
    int called;
    public CharacterBirthday(){addStartNpc(ALEGRIA);addStartNpc(gatekeepers);addTalkId(ALEGRIA);addTalkId(gatekeepers);}
    void Leave(Npc? n,Player? to){if(n==null||n.isDead()||!n.Present)return;n.doDie(to);called--;}
    public override string? onEvent(string @event,Npc? npc,Player? player)
    {
        if(!@event.equalsIgnoreCase("change")||player==null)return @event;
        if(!hasQuestItems(player,EVENT_HAT))return "32600-nohat.htm";
        takeItems(player,EVENT_HAT,1);giveItems(player,BIRTHDAY_HAT,1);Leave(npc,player);return null;
    }
    public override void onTimerEvent(string @event,Npc? npc,Player? player){if(@event=="despawn_npc")Leave(npc,player);}
    public override string? onTalk(Npc npc,Player player)
    {
        if(called>=MOST)return "busy.htm";
        if(npc.calculateDistance3D(player)<=10)return "tooclose.htm";
        var alegria=addSpawn(ALEGRIA,player.getX()+10,player.getY()+10,player.getZ()+20,0,false,0,true);if(alegria==null)return null;
        startScriptTimer("despawn_npc",180000,alegria,player);called++;return null;
    }
    /// <summary>Letters to everyone whose birthday came in the last day.</summary>
    internal static int Congratulate()
    {
        DateTime Local(long ms)=>DateTimeOffset.FromUnixTimeMilliseconds(ms).LocalDateTime;
        long now=GameWorld.Millis;var today=Local(now);int sent=0;
        var all=World.getPlayers().Select(p=>(Id:p.ObjectId,Name:p.getName(),p.P.BornAt)).Concat(GameWorld.Current.Realm?.Everyone.Select(h=>(h.Id,h.Name,h.Progress.BornAt))??[]).DistinctBy(h=>h.Id).ToArray();
        foreach(var (id,name,at) in all)
        {
            if(at==0)continue;
            var born=Local(at);int age=today.Year-born.Year;if(age<=0)continue;
            var day=born.AddYears(age);if(day>today||day<Local(now-DAY))continue;
            string text=Settings.Text("General.ini","AltBirthdayMailText","Happy Birthday!").Replace("\\n","\n").Replace("$c1",name).Replace("$s1",age.ToString());
            Mail.Gift(FROM_ALEGRIA,id,GeneralConfig.ALT_BIRTHDAY_MAIL_SUBJECT,text,GeneralConfig.ALT_BIRTHDAY_GIFT,1);sent++;
        }
        if(sent>0)GameWorld.Current.SaveRequested=true;
        return sent;
    }
}
