namespace HighFiveWorld;
using System.Globalization;
using System.Numerics;
using System.Text;
using HighFiveQuests;
using M=SystemMessageId;
internal static partial class Admin
{
    /// <summary>Packets put together by hand (AdminPForge) and fights worked out in advance (AdminFightCalculator).</summary>
    static void Benches(Register On)
    {
        On("forge",null,c=>c.Show("pforge/main.htm"));
        On("forge_values","Usage: //forge_values opcode1[ opcode2[ opcode3]] ;[ format]",c=>
        {
            int stop=Array.IndexOf(c.Words,";");var codes=c.Words[1..(stop<0?c.Words.Length:stop)];
            if(codes.Length==0){c.Show("pforge/main.htm");return false;}
            if(!Codes(codes)){c.Say("Invalid op codes!");c.Show("pforge/main.htm");return false;}
            string? format=stop>0&&stop+1<c.Words.Length?c.Words[stop+1]:null;
            if(format!=null&&!Format(format)){c.Say("Format invalid!");c.Show("pforge/main.htm");return false;}
            return ForgePage(c.GM,codes,format);
        });
        On("forge_send","Usage: //forge_send sc|sb|cs opcode1[;opcode2[;opcode3]][ format value1 ... valueN]",c=>
        {
            bool Back(string? why=null){if(why!=null)c.Say(why);c.Show("pforge/main.htm");return false;}
            if(c.Count<2)return Back();
            string way=c.Arg(1)!;var codes=c.Arg(2)!.Split(';');string? format=c.Arg(3);
            if(way is not("sc" or "sb" or "cs"))return Back("Invalid method!");
            if(!Codes(codes))return Back("Invalid op codes!");
            if(format!=null&&!Format(format))return Back("Format invalid!");
            if(format!=null&&c.Count<3+format.Length)return Back("Not enough values!");
            // Java stops here, too: nobody ever wrote the way to the server.
            if(way=="cs")return Back("Not implemented yet!");
            using var bytes=new MemoryStream();using var w=new BinaryWriter(bytes,Encoding.Unicode);
            try
            {
                for(int i=0;i<codes.Length;i++)Put(w,"chd"[i],codes[i]);
                for(int i=0;i<(format?.Length??0);i++)Put(w,format![i],Meaning(c.GM,c.Words[4+i]));
            }
            catch(Exception e) when(e is FormatException or OverflowException or ArgumentException){return Back();}
            w.Flush();var packet=bytes.ToArray();
            if(way=="sc")c.GM.Post(packet);else c.GM.broadcastPacket(new RawPacket(packet));
            return ForgePage(c.GM,codes,format);
        });

        On("fight_calculator",null,c=>
        {
            int N(string key){int at=Array.IndexOf(c.Words,key);return at>0?c.Int(at+1)??0:0;}
            int lvl1=N("lvl1"),lvl2=N("lvl2"),mid1=N("mid1"),mid2=N("mid2");
            Species? one=Zone.Types.GetValueOrDefault(mid1),two=Zone.Types.GetValueOrDefault(mid2);
            bool Choice(string which,int level,bool first)=>Html(c.GM,$"<html><title>Select {which} mob to fight</title><body><table>"
                +string.Concat(Zone.Types.Values.Where(t=>t.Level==level).OrderBy(t=>t.Id).Take(CHOICES).Select(t=>$"<tr><td>{LINK}fight_calculator lvl1 {lvl1} lvl2 {lvl2} mid1 {(first?t.Id:mid1)} mid2 {(first?mid2:t.Id)}\">{t.Name}</a></td></tr>"))+"</table></body></html>");
            const string HEAD="<body><table><tr><td>First</td><td>Second</td></tr>";
            if(one!=null&&two!=null)return Html(c.GM,$"<html><title>Selected mobs to fight</title>{HEAD}<tr><td>level {lvl1}</td><td>level {lvl2}</td></tr><tr><td>id {mid1}</td><td>id {mid2}</td></tr><tr><td>{one.Name}</td><td>{two.Name}</td></tr></table><center><br><br><br>{Button("OK",$"fight_calculator_show {mid1} {mid2}",100,15)}</center></body></html>");
            if(lvl1!=0&&one==null)return Choice("first",lvl1,true);
            if(lvl2!=0&&two==null)return Choice("second",lvl2,false);
            return Html(c.GM,$"<html><title>Select mobs to fight</title>{HEAD}<tr><td><edit var=\"lvl1\" width=80></td><td><edit var=\"lvl2\" width=80></td></tr></table><center><br><br><br>{Button("OK","fight_calculator lvl1 $lvl1 lvl2 $lvl2",100,15)}</center></body></html>");
        });
        On("fight_calculator_show fcs",null,c=>
        {
            if(c.Count==0)return c.GM.getTarget() is Creature foe?Duel(c.GM,c.GM,foe,"me","target",""):c.Tell(M.INVALID_TARGET);
            if(c.Int(1) is not {} a||c.Int(2) is not {} b||Zone.Types.GetValueOrDefault(a) is not {} one||Zone.Types.GetValueOrDefault(b) is not {} two)return c.Tell(M.INVALID_TARGET);
            Npc Double(Species t){var n=new Npc(t){X=c.GM.X,Y=c.GM.Y,Z=c.GM.Z};n.setCurrentHp(n.getMaxHp());return n;}
            return Duel(c.GM,Double(one),Double(two),one.Name,two.Name,$" {a} {b}");
        });
    }
    // The client cannot take a page with more names than this.
    const int CHOICES=60;
    static bool Codes(string[] codes)
    {
        if(codes.Length is 0 or >3)return false;
        for(int i=0;i<codes.Length;i++)if(!Whole(codes[i],out var n)||n<0||n>(i==0?byte.MaxValue:i==1?ushort.MaxValue:uint.MaxValue))return false;
        return true;
    }
    static bool Format(string format)=>format.All(f=>"bxchdqfs".Contains(char.ToLowerInvariant(f)));
    /// <summary>Whole numbers as Java's decode reads them: 17, 0x11 or #11, with a sign.</summary>
    static bool Whole(string text,out long n)
    {
        bool minus=text.StartsWith('-');string rest=text.TrimStart('-','+');bool hex=rest.StartsWith("0x",StringComparison.OrdinalIgnoreCase)||rest.StartsWith('#');
        bool good=hex?long.TryParse(rest[(rest[0]=='#'?1:2)..],NumberStyles.AllowHexSpecifier,CultureInfo.InvariantCulture,out n):long.TryParse(rest,NumberStyles.None,CultureInfo.InvariantCulture,out n);
        if(minus)n=-n;return good;
    }
    static void Put(BinaryWriter w,char kind,string value)
    {
        long N()=>Whole(value,out long n)?n:throw new FormatException(value);
        switch(char.ToLowerInvariant(kind))
        {
            case 'c':w.Write(unchecked((byte)N()));break;
            case 'h':w.Write(unchecked((short)N()));break;
            case 'd':w.Write(unchecked((int)N()));break;
            case 'q':w.Write(N());break;
            case 'f':w.Write(double.Parse(value,NumberStyles.Float,CultureInfo.InvariantCulture));break;
            case 's':w.Write(Encoding.Unicode.GetBytes(value+"\0"));break;
            // The bytes of one large number, highest first.
            default:w.Write(BigInteger.Parse(value,CultureInfo.InvariantCulture).ToByteArray(isBigEndian:true));break;
        }
    }
    static string Meaning(Player p,string value)
    {
        var t=p.getTarget();
        static string I(int? n)=>(n??0).ToString(CultureInfo.InvariantCulture);
        return value switch
        {
            "$oid"=>I(p.ObjectId),"$boid"=>I(p.Vessel?.ObjectId),"$title"=>p.P.Title,"$name"=>p.getName(),"$x"=>I(p.X),"$y"=>I(p.Y),"$z"=>I(p.Z),"$heading"=>I(p.Heading),
            "$toid"=>I(t?.ObjectId),"$tboid"=>I((t as Creature)?.asPlayer()?.Vessel?.ObjectId),"$ttitle"=>t is Player o?o.P.Title:(t as Npc)?.getTitle()??"","$tname"=>t?.getName()??"",
            "$tx"=>I(t?.X),"$ty"=>I(t?.Y),"$tz"=>I(t?.Z),"$theading"=>I(t?.Heading),_=>value
        };
    }
    static bool ForgePage(Player p,string[] codes,string? format)
    {
        string line=string.Join(';',codes),fields=format??"";
        string editor=HtmCache.getInstance().getHtm(p,"data/html/admin/pforge/inc/editor.htm")??"";
        return Show(p,"pforge/values.htm",("opformat","chd"[..codes.Length]),("opcodes",line),("format",fields),
            ("editors",string.Concat(fields.Select((f,i)=>editor.Replace("%format%",f.ToString()).Replace("%editor_index%",I(i))))),
            ("send_bypass",line+(format==null?"":" "+format+string.Concat(fields.Select((_,i)=>" $v"+i)))));
        static string I(int n)=>n.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>Lets two sides strike each other ten thousand times on paper.</summary>
    static bool Duel(Player gm,Creature one,Creature two,string first,string second,string again)
    {
        const int ROUNDS=10000,PERCENT=ROUNDS/100;const long SPAN=100000;
        (int Miss,int Shield,int Critical,double Attack,double Defence,double Damage,long Blows,int Regain) Side(Creature a,Creature b)
        {
            int miss=0,shield=0,critical=0;double damage=0;
            for(int i=0;i<ROUNDS;i++)
            {
                bool missed=Combat.Misses(a,b),hard=Combat.Critical(a,b,null);int held=Combat.Shield(a,b,hard);
                if(missed)miss++;if(held>0)shield++;if(hard)critical++;
                if(!missed)damage+=Combat.Physical(a,b,null,hard,held);
            }
            double regain=a is Player p?p.HpRecovery():a.Stat("regHp")*(a is Npc{} n&&n.isRaid()?NpcConfig.RAID_HP_REGEN_MULTIPLIER:PlayerConfig.HP_REGEN_MULTIPLIER);
            return (miss/PERCENT,shield/PERCENT,critical/PERCENT,a.Stat("pAtk"),b.Stat("pDef"),damage/ROUNDS,SPAN/(long)Math.Clamp(500000.0/a.getPAtkSpd(),200,5000),(int)(regain*SPAN/3000));
        }
        // Whoever takes part would otherwise read ten thousand lines about a shield.
        var sides=new[]{one,two,gm}.Select(c=>c.asPlayer()).OfType<Player>().Distinct().Select(p=>(p,p.Q.Outbox.ToArray())).ToArray();
        var x=Side(one,two);var y=Side(two,one);
        foreach(var (p,kept) in sides){p.Q.Outbox.Clear();foreach(var packet in kept)p.Q.Outbox.Enqueue(packet);}
        int dealt1=(int)(x.Blows*x.Damage),dealt2=(int)(y.Blows*y.Damage);
        static string Row(string what,object a,object b)=>$"<tr><td>{what}</td><td>{a}</td><td>{b}</td></tr>";
        static string Falls(int most,int taken,int regain)=>taken-regain>1?$"{(int)(100.0*most/(taken-regain))} sec":"never";
        return Html(gm,$"<html><title>Selected mobs to fight</title><body><table><tr><td width=140>Parameter</td><td width=70>{first}</td><td width=70>{second}</td></tr>"
            +Row("miss",x.Miss+"%",y.Miss+"%")+Row("shld",y.Shield+"%",x.Shield+"%")+Row("crit",x.Critical+"%",y.Critical+"%")+Row("pAtk / pDef",$"{(int)x.Attack} / {(int)x.Defence}",$"{(int)y.Attack} / {(int)y.Defence}")
            +Row("made hits",x.Blows,y.Blows)+Row("dmg per hit",(int)x.Damage,(int)y.Damage)+Row("got dmg",dealt2,dealt1)+Row("got regen",x.Regain,y.Regain)+Row("had HP",one.getMaxHp(),two.getMaxHp())
            +Row("die",Falls(one.getMaxHp(),dealt2,x.Regain),Falls(two.getMaxHp(),dealt1,y.Regain))+$"</table><center><br>{Button("Retry","fight_calculator_show"+again,100,15)}</center></body></html>");
    }
}
