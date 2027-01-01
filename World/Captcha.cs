using HighFiveQuests;
using static Wire;
namespace HighFiveWorld;

/// <summary>Who kills very many monsters has to type letters from a picture now and then (CaptchaManager). Off unless Captcha.ini allows it.</summary>
internal sealed class Captcha
{
    /// <summary>What a character is asked at the moment.</summary>
    sealed class Trial(string code,int picture)
    {
        internal readonly string Code=code;
        internal readonly int Picture=picture;
        internal bool Opened;
        internal int Mistakes;
    }
    sealed class Record
    {
        internal int Kills,Jailed;
        internal long LastKill,LastJail;
        internal Trial? Trial;
    }
    const string VERB="report_",LETTERS="ABCDEFGHKLMPRSTUWXYZ";
    const int LENGTH=5,WINDOW=3,LONGEST_JAIL=24*60,DAY=86_400_000,FIRST_PICTURE=19000,LAST_PICTURE=25000,SERVER=1;
    enum Penalty {TELEPORT,KICK,JAIL,BAN}
    readonly Dictionary<int,Record> records=[];
    int picture=FIRST_PICTURE;
    static Captcha Here=>GameWorld.Current.Service<Captcha>();
    static Record Of(Player p){var all=Here.records;return all.TryGetValue(p.ObjectId,out var r)?r:all[p.ObjectId]=new();}
    /// <summary>The letters a character has to type, if it is being asked.</summary>
    internal static string? Code(Player p)=>Here.records.GetValueOrDefault(p.ObjectId)?.Trial?.Code;

    internal static void Killed(Player p,Npc prey)
    {
        if(!CaptchaConfig.ENABLE_CAPTCHA||!prey.isMonster()||p.Hunting.On)return;
        var r=Of(p);if(r.Trial!=null)return;
        long now=GameWorld.Now;
        if(CaptchaConfig.KILL_COUNTER_RESET){if(now-r.LastKill>CaptchaConfig.KILL_COUNTER_RESET_TIME)r.Kills=0;r.LastKill=now;}
        if(++r.Kills<=CaptchaConfig.KILL_COUNTER+Rnd.get(Math.Max(1,CaptchaConfig.KILL_COUNTER_RANDOMIZATION)))return;
        r.Kills=0;Ask(p,r);
    }
    static void Ask(Player p,Record r)
    {
        var here=Here;if(++here.picture>LAST_PICTURE)here.picture=FIRST_PICTURE;
        var trial=r.Trial=new(string.Concat(Enumerable.Range(0,LENGTH).Select(_=>LETTERS[Rnd.get(LETTERS.Length)])),here.picture);
        Draw(p,trial);Count(p.ObjectId,r,trial,CaptchaConfig.VALIDATION_TIME);
    }
    static void Draw(Player p,Trial trial){var art=CaptchaPicture.Draw(trial.Code);p.Post(Packet((int)ServerPackets.PLEDGE_CREST,trial.Picture,art.Length,art));}
    /// <summary>Once a second until the time is up. Whoever left the game is not asked any further.</summary>
    static void Count(int id,Record r,Trial trial,int left)
    {
        if(r.Trial!=trial)return;
        if(People.Playing(id) is not {} p){r.Trial=null;return;}
        if(left<=0){Fail(p,r);return;}
        if(!trial.Opened&&left%WINDOW==0)Warn(p);
        if(left is 300 or 240 or 180 or 120 or 60)p.sendMessage($"{left/60} minute(s) to enter the code.");
        else if(left is 30 or 10 or <=5)p.sendMessage($"{left} second(s) to enter the code!");
        ThreadPool.schedule(()=>Count(id,r,trial,left-1),1000);
    }
    internal static bool Knows(string command)=>command.StartsWith(VERB,StringComparison.Ordinal);
    internal static bool Run(Player p,string command)
    {
        var r=Of(p);if(r.Trial is not {} trial)return false;
        string typed=command[VERB.Length..].Trim();
        if(typed=="continue"){trial.Opened=true;Window(p,trial);return true;}
        if(typed.Equals(trial.Code,StringComparison.OrdinalIgnoreCase)){r.Trial=null;p.sendMessage("Congratulations, code matches!");p.sendPacket(new PlaySound("ItemSound3.sys_sow_success"));return true;}
        if(++trial.Mistakes>=CaptchaConfig.CAPTCHA_ATTEMPTS){Fail(p,r);return true;}
        p.sendMessage($"Incorrect code. You have {CaptchaConfig.CAPTCHA_ATTEMPTS-trial.Mistakes} more attempt(s) left.");
        Window(p,trial);p.sendPacket(new PlaySound("ItemSound2.broken_key"));return true;
    }
    static void Fail(Player p,Record r)
    {
        r.Trial=null;var how=(Penalty)CaptchaConfig.PUNISHMENT;string done;
        switch(how)
        {
            case Penalty.KICK:done="kicked";Access.Kick(p);break;
            case Penalty.JAIL:done="jailed";Lock(p,r,PenaltyType.JAIL);p.sendPacket(new PlaySound("EtcSound.elcroki_song_full"));break;
            case Penalty.BAN:done="banned";Lock(p,r,PenaltyType.BAN);break;
            default:done="teleported";p.teleToLocation(TeleportWhereType.TOWN);Punished(p);p.sendPacket(new PlaySound("ItemSound.quest_giveup"));break;
        }
        foreach(var g in GameWorld.Current.Everyone.Where(g=>g.isGM()))g.Post(Packet((int)ServerPackets.SAY2,0,9,"Punishment",-1,$"{p.getName()} has been {done}."));
        Java.LOGGER.info($"{p.getName()} [{p.ObjectId}] failed the captcha: {done}");
        if(how!=Penalty.KICK)p.sendMessage("Unfortunately, code doesn't match.");
    }
    static void Lock(Player p,Record r,PenaltyType type)
    {
        long now=GameWorld.Millis,minutes=type==PenaltyType.BAN?0:CaptchaConfig.JAIL_TIME;
        if(type==PenaltyType.JAIL&&CaptchaConfig.DOUBLE_JAIL_TIME)
        {
            if(now-r.LastJail>=DAY)r.Jailed=0;
            minutes=Math.Min(minutes<<Math.Min(r.Jailed++,20),LONGEST_JAIL);
            ThreadPool.schedule(()=>p.sendMessage("Warning: Your next jail time will be increased."),2000);
        }
        r.LastJail=now;
        Penalties.Start(new(){Key=p.ObjectId.ToString(),Affect=PenaltyAffect.CHARACTER,Type=type,Expires=minutes==0?0:now+minutes*60000,Reason="Bot Protection",By="System"});
    }

    // Windows
    static void Show(Player p,string body)=>p.sendPacket(new NpcHtmlMessage(1,"<html><title>Bot Protection</title><body><center><br><br><img src=\"L2UI_CH3.herotower_deco\" width=\"256\" height=\"32\">"+body+"</center></body></html>"));
    static string Push(string text,string command)=>$"<button value=\"{text}\" action=\"bypass {command}\" width=\"100\" height=\"27\" back=\"L2UI_CT1.Button_DF_Down\" fore=\"L2UI_CT1.Button_DF\">";
    static void Warn(Player p)=>Show(p,"<br><br><font color=\"a2a0a2\">If such window appears it means server suspect,<br1>that you may using cheating software.</font><br><br><font color=\"b09979\">If given answer results are incorrect or no action is made character will be punished instantly.</font><br><br>"+Push("CONTINUE","report_continue"));
    static void Window(Player p,Trial trial)
    {
        Show(p,"<br><br><font color=\"a2a0a2\">in order to prove you are a human being<br1>you've to</font> <font color=\"b09979\">enter the code from picture:</font>"
            +$"<br><br><img src=\"Crest.crest_{SERVER}_{trial.Picture}\" width=256 height=64><br><br><br><edit var=\"answer\" width=110><br>"+Push("Confirm","-h report_ $answer")+"<br>");
        p.sendPacket(new PlaySound("SkillSound5.horror_01"));
    }
    static void Punished(Player p)=>Show(p,"<br><br><font color=\"a2a0a2\">If such window appears, it means character haven't passed through prevention system.</font><br><br><font color=\"b09979\">In such case character get moved to nearest town.</font>");
}
/// <summary>Letters as a picture the client can show: 256 by 64, compressed as DXT1.</summary>
internal static class CaptchaPicture
{
    internal const int WIDTH=256,HEIGHT=64;
    const int SCALE=5,CIRCLES=8;
    static readonly (int R,int G,int B) paper=(30,31,31),noise=(73,100,151),ink=(38,213,30);
    /// <summary>Seven rows of five dots each.</summary>
    static readonly Dictionary<char,byte[]> shapes=new()
    {
        ['A']=[14,17,17,31,17,17,17],['B']=[30,17,17,30,17,17,30],['C']=[14,17,16,16,16,17,14],['D']=[30,17,17,17,17,17,30],['E']=[31,16,16,30,16,16,31],['F']=[31,16,16,30,16,16,16],['G']=[14,17,16,23,17,17,14],
        ['H']=[17,17,17,31,17,17,17],['K']=[17,18,20,24,20,18,17],['L']=[16,16,16,16,16,16,31],['M']=[17,27,21,21,17,17,17],['P']=[30,17,17,30,16,16,16],['R']=[30,17,17,30,20,18,17],['S']=[15,16,16,14,1,1,30],
        ['T']=[31,4,4,4,4,4,4],['U']=[17,17,17,17,17,17,14],['W']=[17,17,17,21,21,27,17],['X']=[17,17,10,4,10,17,17],['Y']=[17,17,10,4,4,4,4],['Z']=[31,1,2,4,8,16,31]
    };
    internal static byte[] Draw(string code)
    {
        var art=new (int R,int G,int B)[WIDTH*HEIGHT];Array.Fill(art,paper);
        for(int i=0;i<CIRCLES;i++)
        {
            int cx=Rnd.get(WIDTH),cy=Rnd.get(HEIGHT),radius=Rnd.get(8,30);
            for(int a=0;a<360;a++)
            {
                int x=cx+(int)(radius*Math.Cos(a*Math.PI/180)),y=cy+(int)(radius*Math.Sin(a*Math.PI/180));
                if(x is >=0 and <WIDTH&&y is >=0 and <HEIGHT)art[y*WIDTH+x]=noise;
            }
        }
        for(int i=0;i<code.Length;i++)
        {
            double angle=(Rnd.get(701)-350)/1000.0,cos=Math.Cos(angle),sin=Math.Sin(angle);int cx=24+i*52,cy=HEIGHT/2;var shape=shapes[code[i]];
            for(int y=-24;y<=24;y++)for(int x=-24;x<=24;x++)
            {
                int column=(int)Math.Floor((x*cos+y*sin)/SCALE+2.5),row=(int)Math.Floor((y*cos-x*sin)/SCALE+3.5);
                if(column is >=0 and <5&&row is >=0 and <7&&(shape[row]>>(4-column)&1)!=0&&cx+x is >=0 and <WIDTH)art[(cy+y)*WIDTH+cx+x]=ink;
            }
        }
        return Pack(art);
    }
    static byte[] Pack((int R,int G,int B)[] art)
    {
        var all=new MemoryStream();var w=new BinaryWriter(all);
        w.Write("DDS "u8);foreach(int v in new[]{124,0xa1007,HEIGHT,WIDTH,WIDTH*HEIGHT/2,0,0})w.Write(v);
        w.Write(new byte[44]);w.Write(32);w.Write(4);w.Write("DXT1"u8);w.Write(new byte[20]);w.Write(4096);w.Write(new byte[16]);
        var dots=new (int R,int G,int B)[16];
        for(int top=0;top<HEIGHT;top+=4)for(int left=0;left<WIDTH;left+=4)
        {
            for(int i=0;i<16;i++){var (r,g,b)=art[(top+i/4)*WIDTH+left+i%4];dots[i]=(r>>3,g>>2,b>>3);}
            Block(w,dots);
        }
        return all.ToArray();
    }
    static int Short((int R,int G,int B) c)=>c.R<<11|c.G<<5|c.B;
    static int Apart((int R,int G,int B) a,(int R,int G,int B) b)=>(a.R-b.R)*(a.R-b.R)+(a.G-b.G)*(a.G-b.G)+(a.B-b.B)*(a.B-b.B);
    /// <summary>Two colours far apart, and for every dot which of them or of two steps between it is nearest to.</summary>
    static void Block(BinaryWriter w,(int R,int G,int B)[] dots)
    {
        var (one,two)=(dots[0],dots[0]);int most=-1;
        for(int i=0;i<15;i++)for(int j=i+1;j<16;j++)if(Apart(dots[i],dots[j]) is var far&&far>most){most=far;(one,two)=(dots[i],dots[j]);}
        if(Short(one)<Short(two))(one,two)=(two,one);
        w.Write((ushort)Short(one));w.Write((ushort)Short(two));
        uint mask=0;
        if(one!=two)
        {
            var steps=new[]{one,two,((2*one.R+two.R+1)/3,(2*one.G+two.G+1)/3,(2*one.B+two.B+1)/3),((one.R+2*two.R+1)/3,(one.G+2*two.G+1)/3,(one.B+2*two.B+1)/3)};
            for(int i=0;i<16;i++){int best=0;for(int s=1;s<4;s++)if(Apart(dots[i],steps[s])<Apart(dots[i],steps[best]))best=s;mask|=(uint)best<<i*2;}
        }
        w.Write(mask);
    }
}
