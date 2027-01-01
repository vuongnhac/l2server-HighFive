using HighFiveWorld;
using HighFiveQuests;
using System.Text;
using System.Text.Json;
using Npc=HighFiveWorld.Npc;
using Location=HighFiveWorld.Location;
using Player=HighFiveWorld.Player;

/// <summary>Items, trade, mail and the other requests of the client, sent as packets by connected characters.</summary>
internal static partial class WorldPortChecks
{
    static readonly Location Giran=new(83400,147943,-3404),Market=new(81700,148100,-3464);
    static HighFiveQuests.Bag Pack(Seat s)=>s.World.P.Bag;
    static long Has(Seat s,int id)=>Pack(s).GetValueOrDefault(id);
    static HighFiveQuests.ItemStack Give(Seat s,int id,long n=1){s.World.P.Grant(id,n);return Pack(s).Items.Last(i=>i.Id==id);}
    static void UseIt(Seat s,HighFiveQuests.ItemStack i)=>s.Send(ClientPackets.USE_ITEM,i.Oid,0);
    static bool Said(Seat s,SystemMessageId id)=>s.Packets.Any(p=>p[0]==(byte)ServerPackets.SYSTEM_MESSAGE&&BitConverter.ToInt32(p,1)==(int)id);
    static bool Heard(Seat s,string text)=>s.Packets.Any(p=>p[0]==(byte)ServerPackets.SAY2&&Encoding.Unicode.GetString(p,1,(p.Length-1)&~1).Contains(text));
    /// <summary>Everything of one kind that exists in these places, to prove that nothing is copied or lost.</summary>
    static long Total(int id,params HighFiveQuests.Bag[] all)=>all.Sum(b=>b.GetValueOrDefault(id));
    static void Pass(TestWorld t,long ms,params Seat[] all){t.Run(ms);foreach(var s in all)s.Turn();}
    static Seat[] Two(TestWorld t,int level=80,int job=0,Location? at=null){var a=new Seat(t,"Anna",level,at??Giran,job);var b=new Seat(t,"Bert",level,at??Giran,job);Pass(t,1000,a,b);return [a,b];}
    static byte[] Row(params object[] o){var m=new MemoryStream();var w=new BinaryWriter(m);foreach(var x in o)if(x is int i)w.Write(i);else w.Write((long)x);return m.ToArray();}

    static void Items()
    {
        Add("ItemWear","wearing changes strength, two enchanted copies stay apart, saving and loading keeps them",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Giran);Pass(t,500,a);foreach(var i in Pack(a).Wearing.ToArray())ItemDesk.TakeOff(a.World,i.Slot,false);
            double bare=a.World.getPAtk();var one=Give(a,6364);var two=Give(a,6364);Check(one!=two&&one.Oid!=two.Oid,"two objects");
            one.Enchant=12;two.Enchant=3;UseIt(a,two);Check(two.Worn,"worn");double weak=a.World.getPAtk();Check(weak>bare,"weapon counts");
            UseIt(a,one);Check(one.Worn&&!two.Worn,"swapped");Check(a.World.getPAtk()>weak,"+12 beats +3");
            string text=JsonSerializer.Serialize(a.Hero.Progress);var back=JsonSerializer.Deserialize<HighFiveQuests.Progress>(text)!;
            Same(2,back.Bag.Items.Count(i=>i.Id==6364),"copies after loading");Same(12,back.Bag.Find(one.Oid)!.Enchant,"enchant kept");Check(back.Bag.Find(one.Oid)!.Worn,"still worn");
            a.Send(ClientPackets.REQUEST_UN_EQUIP_ITEM,ItemData.getInstance().getTemplate(6364)!.getBodyPart());Check(!one.Worn,"taken off");Same(bare,(double)a.World.getPAtk(),"strength back");
            var low=new Seat(t,"Lowe",10,Giran);Pass(t,500,low);var big=Give(low,6364);double before=low.World.getPAtk();UseIt(low,big);
            Check(low.World.getPAtk()<bare+one.T!.Stat("pAtk",0)*3,"a weapon above one's grade is penalised");
        });
        Add("ItemWear","old saves with plain counts still open",()=>
        {
            var old=JsonSerializer.Deserialize<HighFiveQuests.Bag>("{\"57\":1234,\"1835\":10}")!;Same(1234L,old[57],"adena");Same(10L,old[1835],"shots");
            Check(old.Items.All(i=>i.Oid>0)&&old.Items.Select(i=>i.Oid).Distinct().Count()==2,"own object ids");
        });
        Add("ItemShots","a soulshot glows before the swing or after it, never during it, and a miss keeps it",()=>
        {
            foreach(bool field in new[]{false,true})
            {
                var t=TestWorld.With();Seat a;int on;
                if(field){var (s,prey)=Hunter(t,80);a=s;on=prey.ObjectId;prey.Mob.Undying=true;prey.Mob.Hp=prey.Mob.T.Hp;a.Walk(At(prey.X+30,prey.Y,prey.Z));}
                else{a=new Seat(t,"Anna",80,Field);var foe=Put(t,25750,Field,40);Pass(t,1000,a);on=foe.ObjectId;}
                var w=Give(a,6364);UseIt(a,w);Give(a,1467,5000);a.SendEx(ExClientPackets.REQUEST_AUTO_SOULSHOT,1467,1);
                int glow=ItemData.getInstance().getTemplate(1467)!.Skills[0].Id;a.Turn();a.Packets.Clear();
                a.Send(ClientPackets.ACTION,on,0,0,0,(byte)0);a.Send(ClientPackets.ATTACK,on,0,0,0,(byte)0);
                var film=Film(t,a,9000);int swing=(int)(500000/a.World.getPAtkSpd());
                var blows=Of(film,ServerPackets.ATTACK).Where(f=>BitConverter.ToInt32(f.Body,1)==a.World.ObjectId).ToArray();
                var glows=Of(film,ServerPackets.MAGIC_SKILL_USE).Where(f=>Ints(f.Body,1)[2]==glow).ToArray();
                Check(blows.Length>4&&glows.Length>2,$"field {field}: {blows.Length} blows, {glows.Length} glows");
                foreach(var g in glows)
                {
                    int at=film.IndexOf(g);var last=film.Take(at).LastOrDefault(f=>blows.Contains(f));
                    Check(last.Body==null||g.At-last.At>=swing-60,$"field {field}: glow {g.At-last.At} ms into a swing of {swing}");
                }
                // One load for every blow that hit with a shot, none for those that missed.
                int spent=blows.Count(b=>(b.Body[13]&16)!=0);Check(blows.All(b=>(b.Body[13]&16)!=0||(b.Body[13]&0x80)!=0),$"field {field}: every hit is loaded");
                Check(Math.Abs(glows.Length-spent)<=1,$"field {field}: {glows.Length} loads for {spent} shots");
            }
        });
        Add("ItemShots","a blow hurts when the weapon arrives, as Java times it, and two weapons strike twice",()=>
        {
            // One hand, two hands, crossbow with bolts, dual swords.
            foreach(var (weapon,ammunition,parts) in new[]{(2,0,new[]{.644}),(6370,0,[.735]),(9390,9637,[.95]),(6580,0,[.2726,.6])})/* the parts Java gives; two weapons may be seen later */
            foreach(bool field in new[]{false,true})
            {
                var t=TestWorld.With();Seat a;Npc foe;
                if(field){var (s,prey)=Hunter(t,80);a=s;foe=prey;prey.Mob.Undying=true;prey.Mob.Hp=prey.Mob.T.Hp;a.Walk(At(prey.X+30,prey.Y,prey.Z));}
                else{a=new Seat(t,"Anna",80,Field);foe=Put(t,25750,Field,40);Pass(t,1000,a);}
                var w=Give(a,weapon);a.World.P.Bag.Wear(w);if(ammunition>0)Give(a,ammunition,500);a.Turn();
                int span=(int)Math.Clamp(500000.0/a.World.getPAtkSpd(),200,5000),pause=Shots.Pause(a.World);a.Packets.Clear();
                a.Send(ClientPackets.ACTION,foe.ObjectId,0,0,0,(byte)0);a.Send(ClientPackets.ATTACK,foe.ObjectId,0,0,0,(byte)0);
                bool tried=false;
                for(int round=0;round<12&&!tried;round++)
                {
                    foe.setCurrentHp(foe.getMaxHp());a.World.setCurrentHp(a.World.getMaxHp());a.World.setCurrentMp(a.World.getMaxMp());
                    var film=Film(t,a,Math.Max(span,pause)*2+200);var blows=Of(film,ServerPackets.ATTACK).Where(f=>BitConverter.ToInt32(f.Body,1)==a.World.ObjectId).ToArray();
                    if(blows.Length==0)continue;
                    var b=blows[0];Same(parts.Length-1,(int)BitConverter.ToInt16(b.Body,26),$"{weapon}: further hits");
                    if(blows.Length>1)Check(Math.Abs(blows[1].At-b.At-Math.Max(span,pause))<=110,$"{weapon}: next after {blows[1].At-b.At} of {Math.Max(span,pause)}");
                    if((b.Body[13]&0x80)!=0||parts.Length>1&&(b.Body[36]&0x80)!=0)continue;
                    // Only updates in which life went down: the creature also recovers.
                    int life=foe.getMaxHp();
                    var hurt=film.Where(f=>
                    {
                        if(f.Body[0]!=(byte)ServerPackets.STATUS_UPDATE||BitConverter.ToInt32(f.Body,1)!=foe.ObjectId)return false;
                        for(int at=9;at+8<=f.Body.Length;at+=8)if(BitConverter.ToInt32(f.Body,at)==9){int now=BitConverter.ToInt32(f.Body,at+4);bool less=now<life;life=now;return less&&f.At>=b.At;}
                        return false;
                    }).Take(parts.Length).ToArray();
                    if(hurt.Length<parts.Length)continue;
                    for(int i=0;i<parts.Length;i++){double due=parts.Length>1?Math.Max(span*parts[i],span*(i==0?.42:.55)+120):span*parts[i],came=hurt[i].At-b.At;Check(came>=due-55&&came<=due+110,$"{weapon} field {field}: hurts after {came}, due {due:F0} of {span}; blow at {b.At}, life {string.Join(" ",film.Where(f=>f.Body[0]==(byte)ServerPackets.STATUS_UPDATE&&BitConverter.ToInt32(f.Body,1)==foe.ObjectId).Select(f=>$"{f.At}:{BitConverter.ToInt32(f.Body,13)}"))}");}
                    tried=true;
                }
                Check(tried,$"{weapon} field {field}: a hit was seen");
            }
        });
        Add("ItemShots","however fast the archer, nothing is hurt before the bolt has got there",()=>
        {
            foreach(int haste in new[]{0,4})
            {
                var t=TestWorld.With();var a=new Seat(t,"Anna",80,Field);var foe=Put(t,25750,Field,700);foe.setImmobilized(true);Pass(t,1000,a);
                var w=Give(a,9390);a.World.P.Bag.Wear(w);Give(a,9637,500);if(haste>0)SkillData.getInstance().getSkill(7029,haste)!.applyEffects(a.World,a.World);a.Turn();
                double speed=a.World.getPAtkSpd();Check(haste==0?speed<700:speed>1000,"speed "+speed);
                // The client: 46 frames at 30, sped up by 1.1 x speed / 300, released at .598 or .63; then the bolt gathers pace from 1500 by 3000.
                double release=46/30.0/(1.1*speed/300)*.63,flight=0,way=0,pace=1500;while(way<700-foe.getCollisionRadius()){flight+=.001;way+=pace*.001;pace+=3;}
                double arrives=(release+flight)*1000;int hits=0;
                a.Send(ClientPackets.ACTION,foe.ObjectId,0,0,0,(byte)0);a.Packets.Clear();a.Send(ClientPackets.ATTACK,foe.ObjectId,0,0,0,(byte)0);
                for(int round=0;round<20&&hits==0;round++)
                {
                    foe.setCurrentHp(foe.getMaxHp());a.World.setCurrentHp(a.World.getMaxHp());a.World.setCurrentMp(a.World.getMaxMp());
                    // One blow at a time, or its wound could be taken for that of another.
                    var film=Film(t,a,300);var shot=Of(film,ServerPackets.ATTACK).Where(f=>BitConverter.ToInt32(f.Body,1)==a.World.ObjectId).ToArray();
                    if(shot.Length==0)continue;a.Send(ClientPackets.REQUEST_TARGET_CANCELD,(short)1);
                    film.AddRange(Film(t,a,3000).Select(f=>(f.At+300,f.Body)));int life=foe.getMaxHp();
                    foreach(var f in film.Where(f=>f.Body[0]==(byte)ServerPackets.STATUS_UPDATE&&BitConverter.ToInt32(f.Body,1)==foe.ObjectId))
                    {
                        int now=BitConverter.ToInt32(f.Body,13);if(now>=life){life=now;continue;}
                        double after=f.At-shot[0].At;Check(after>=arrives&&after<=Math.Max(arrives+320,500000/speed+110),$"haste {haste}: hurt after {after}, the bolt arrives after {arrives:F0}");hits++;break;
                    }
                    a.Send(ClientPackets.ACTION,foe.ObjectId,0,0,0,(byte)0);a.Packets.Clear();a.Send(ClientPackets.ATTACK,foe.ObjectId,0,0,0,(byte)0);
                }
                Check(hits>0,"a bolt hit at haste "+haste);
            }
        });
        Add("ItemWindow","a change tells the client about that item alone, and cells last through a restart",()=>
        {
            const int QUEST_THING=1081;var t=TestWorld.With();var s=Two(t,80,0,new Location(20000,140000,-3000));var a=s[0];var pile=Give(a,1835,100);var sword=Give(a,2);var quest=Give(a,QUEST_THING,3);
            a.World.Changed();Pass(t,500,a);a.Packets.Clear();
            (int Change,int Oid,int Id,int Place,long Count)[] News()
            {
                Pass(t,500,a);Check(!a.Got(ServerPackets.ITEM_LIST),"no full list, it would rearrange the window");
                var all=a.Packets.Where(p=>p[0]==(byte)ServerPackets.INVENTORY_UPDATE).SelectMany(p=>
                {
                    int n=BitConverter.ToInt16(p,1),size=(p.Length-3)/Math.Max(1,n);Same(70,size,"entry length");
                    return Enumerable.Range(0,n).Select(i=>3+i*size).Select(o=>((int)BitConverter.ToInt16(p,o),BitConverter.ToInt32(p,o+2),BitConverter.ToInt32(p,o+6),BitConverter.ToInt32(p,o+10),BitConverter.ToInt64(p,o+14)));
                }).ToArray();
                a.Packets.Clear();return all;
            }
            void Drop(ItemStack i,long n)=>a.Send(ClientPackets.REQUEST_DROP_ITEM,i.Oid,n,a.World.X,a.World.Y,a.World.Z);
            a.SendEx(ExClientPackets.REQUEST_SAVE_INVENTORY_ORDER,2,sword.Oid,7,pile.Oid,12);Same(0,News().Length,"the client knows where it put them");
            Drop(pile,40);Check(News().SequenceEqual([(2,pile.Oid,1835,12,60L)]),"part of a pile, in its cell");
            Drop(sword,1);Check(News() is [(3,var gone,2,_,1L)]&&gone==sword.Oid,"whole item");
            a.World.P.Bag.Take(quest,1);a.World.Changed();Check(News() is [(2,var q,_,_,2L)]&&q==quest.Oid,"quest item");
            var fresh=Give(a,1);a.World.Changed();Check(News() is [(1,var came,1,0,1L)]&&came==fresh.Oid,"new item");
            a.World.Changed();Same(0,News().Length,"nothing new");
            var saved=JsonSerializer.Deserialize<HighFiveQuests.Bag>(JsonSerializer.Serialize(a.World.P.Bag))!;Same(12,saved.Find(pile.Oid)!.Place,"kept");
            a.Game.ShowItems(a.Hero).Wait();a.Turn();Check(a.Got(ServerPackets.ITEM_LIST),"full list when asked");
        });
        Add("ItemDrop","drop, pick up, destroy, crystallize and refusal of what is not one's own",()=>
        {
            var t=TestWorld.With();var s=Two(t,80,0,new Location(20000,140000,-3000));var (a,b)=(s[0],s[1]);var pile=Give(a,1835,100);
            a.Send(ClientPackets.REQUEST_DROP_ITEM,pile.Oid,40L,a.World.X,a.World.Y,a.World.Z);Same(60L,Has(a,1835),"left");
            var loot=t.W.Objects.Values.OfType<DroppedItem>().Single(d=>d.getId()==1835);Pass(t,1000,a,b);
            b.Send(ClientPackets.ACTION,loot.ObjectId,0,0,0,0);b.Send(ClientPackets.ACTION,loot.ObjectId,0,0,0,0);Same(100L,Has(a,1835)+Has(b,1835),"nothing gained or lost");Same(40L,Has(b,1835),"picked up once");
            b.Send(ClientPackets.REQUEST_DESTROY_ITEM,pile.Oid,10L);Same(60L,Has(a,1835),"not someone else's");
            a.Send(ClientPackets.REQUEST_DESTROY_ITEM,pile.Oid,-5L);a.Send(ClientPackets.REQUEST_DROP_ITEM,pile.Oid,61L,a.World.X,a.World.Y,a.World.Z);Same(60L,Has(a,1835),"odd amounts");a.Send(ClientPackets.REQUEST_DESTROY_ITEM,pile.Oid,10L);Same(50L,Has(a,1835),"destroyed");
            var w=Give(a,6364);a.Send(ClientPackets.REQUEST_CRYSTALLIZE_ITEM,w.Oid,1L);Same(1L,Has(a,6364),"needs the skill");
            a.World.addSkill(SkillData.getInstance().getSkill(248,5)!,true);a.Send(ClientPackets.REQUEST_CRYSTALLIZE_ITEM,w.Oid,1L);Same(0L,Has(a,6364),"broken up");Same((long)w.T!.Crystals,Has(a,1462),"S crystals");
        });
        Add("ItemShots","soulshots double a blow, are used one load per blow and reload by themselves",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Field);var foe=Put(t,25750,Field,40);Pass(t,1000,a);
            var w=Give(a,6364);UseIt(a,w);var shot=Give(a,1467,20);int need=w.T!.Field("soulshots");
            UseIt(a,shot);Check((w.Shots&Shots.SOUL)!=0,"loaded");Same(20L-need,Has(a,1467),"paid for");UseIt(a,shot);Same(20L-need,Has(a,1467),"no second load");
            double Blow(bool soul){a.World.Boost=(soul,1);double sum=0;for(int i=0;i<400;i++)sum+=Combat.Physical(a.World,foe,null,false);a.World.Boost=(false,1);return sum;}
            Check(Blow(true)/Blow(false) is >1.9 and <2.1,"twice as strong");
            var wrong=Give(a,1463,5);w.Shots=0;UseIt(a,wrong);Same(5L,Has(a,1463),"wrong grade");
            a.SendEx(ExClientPackets.REQUEST_AUTO_SOULSHOT,1467,1);Check(a.World.Desk.AutoShots.Contains(1467)&&(w.Shots&1)!=0,"automatic");long left=Has(a,1467);
            foe.setCurrentHp(foe.getMaxHp());a.Send(ClientPackets.ATTACK,foe.ObjectId,0,0,0,(byte)0);Check(a.Packets.Any(p=>p[0]==51&&(p[13]&(16|Combat.MISSED))!=0),"blow glows unless it misses");Pass(t,3000,a);Check(Has(a,1467)<left,"reloaded");
            for(int i=0;i<200&&Has(a,1467)>0;i++){foe.setCurrentHp(foe.getMaxHp());a.World.setCurrentHp(a.World.getMaxHp());Pass(t,500,a);a.Send(ClientPackets.ATTACK,foe.ObjectId,0,0,0,(byte)0);}
            Same(0L,Has(a,1467),"all used");for(int i=0;i<6;i++)Pass(t,1000,a);Check(!a.World.Desk.AutoShots.Contains(1467),"switched off when empty");
        });
        Add("ItemShots","blessed spiritshots make spells and heals stronger and are spent",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Magda",80,Field,10);var foe=Put(t,20432,Field,100);Pass(t,1000,a);
            var w=Give(a,6366);UseIt(a,w);Check(w.Worn,"staff");var shot=Give(a,3952,20);UseIt(a,shot);Check((w.Shots&Shots.BLESSED)!=0,"loaded");
            var bolt=SkillData.getInstance().getSkill(1177,1)!;double Hit(int k){a.World.Boost=(false,k);double v=Combat.Magical(a.World,foe,bolt,false);a.World.Boost=(false,1);return v;}
            /* now and then a spell is resisted */double Full(int k)=>Enumerable.Range(0,20).Max(_=>Hit(k));Tuned(typeof(PlayerConfig),"Player.ini",()=>Check(Math.Abs(Full(4)/Full(1)-2)<.01,"square root of four"),("RandomizeMagicalSkillDamage","False"));
            Shots.Empowered(a.World,bolt,()=>Same(4,a.World.Boost.Spirit,"charge at work"));Same(0,w.Shots&Shots.BLESSED,"spent");Same(1,a.World.Boost.Spirit,"over");
        });
        Add("ItemShots","old spells of a high caster land unless they are measured by their own level",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Magda",85,Field,10);var foe=Put(t,21278,Field,100);Pass(t,1000,a);var bolt=SkillData.getInstance().getSkill(1172,8)!;
            int Landed()=>Enumerable.Range(0,100).Count(_=>Combat.Magical(a.World,foe,bolt,false)>1);
            bool was=PlayerConfig.CALCULATE_MAGIC_SUCCESS_BY_SKILL_MAGIC_LEVEL;
            try
            {
                PlayerConfig.CALCULATE_MAGIC_SUCCESS_BY_SKILL_MAGIC_LEVEL=true;Same(0,Landed(),"as in Java by default");
                PlayerConfig.CALCULATE_MAGIC_SUCCESS_BY_SKILL_MAGIC_LEVEL=false;Check(Landed()>90,"lands");
            }
            finally{PlayerConfig.CALCULATE_MAGIC_SUCCESS_BY_SKILL_MAGIC_LEVEL=was;}
        });
        Add("ItemBow","a bow shoots far, uses arrows and mana, and stays silent without them",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Archie",80,Field);var foe=Put(t,20432,Field,400);Pass(t,1000,a);
            a.Send(ClientPackets.ATTACK,foe.ObjectId,0,0,0,(byte)0);Check(!a.Got(ServerPackets.ATTACK),"bare hands do not reach");
            var bow=Give(a,14);UseIt(a,bow);Check(bow.Worn,"bow in hand");a.Packets.Clear();a.Send(ClientPackets.ATTACK,foe.ObjectId,0,0,0,(byte)0);Check(!a.Got(ServerPackets.ATTACK)&&Said(a,SystemMessageId.YOU_HAVE_RUN_OUT_OF_ARROWS),"no arrows");
            Give(a,17,3);double mp=a.World.getCurrentMp();a.Send(ClientPackets.ATTACK,foe.ObjectId,0,0,0,(byte)0);Check(a.Got(ServerPackets.ATTACK),"shoots");Same(2L,Has(a,17),"one arrow");Check(a.World.getCurrentMp()<mp,"mana");
        });
        Add("ItemEnchant","scroll window, waiting time, one scroll per try, broken items become crystals",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Giran);Pass(t,500,a);var w=Give(a,6364);var scroll=Give(a,959,200);
            void Try(HighFiveQuests.ItemStack with,HighFiveQuests.ItemStack on,long wait=2500){UseIt(a,with);a.SendEx(ExClientPackets.REQUEST_EX_TRY_TO_PUT_ENCHANT_TARGET_ITEM,on.Oid);Pass(t,wait,a);a.Send(ClientPackets.REQUEST_ENCHANT_ITEM,on.Oid);}
            Try(scroll,w,250);Same(200L,Has(a,959),"too quick, nothing used");Same(0,w.Enchant,"unchanged");
            for(int i=1;i<=3;i++){Try(scroll,w);Same(i,w.Enchant,"safe step");}Same(197L,Has(a,959),"one scroll each");
            a.Send(ClientPackets.REQUEST_ENCHANT_ITEM,w.Oid);Same(3,w.Enchant,"no repeat without a scroll");
            var armor=Give(a,6373);Try(scroll,armor);Same(0,armor.Enchant,"weapon scroll on armor");Same(197L,Has(a,959),"not used");
            w.Enchant=15;for(int i=0;i<150&&Has(a,6364)>0;i++){if(w.Enchant>15)w.Enchant=15;Try(scroll,w);}Same(0L,Has(a,6364),"breaks in the end");Check(Has(a,1462)>0,"crystals");
            var safe=Give(a,6364);safe.Enchant=15;var blessed=Give(a,6577,100);for(int i=0;i<100&&safe.Enchant>0;i++){if(safe.Enchant>15)safe.Enchant=15;Try(blessed,safe);}Same(0,safe.Enchant,"blessed failure resets");Same(1L,Has(a,6364),"kept");
        });
        Add("ItemAttribute","stones add fire to weapons and resistance to armor, removal costs adena",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Giran);Pass(t,500,a);var w=Give(a,6364);var armor=Give(a,6373);var stone=Give(a,9546,300);
            void Try(HighFiveQuests.ItemStack on){UseIt(a,stone);a.SendEx(ExClientPackets.REQUEST_EX_ENCHANT_ITEM_ATTRIBUTE,on.Oid);}
            for(int i=0;i<100&&w.Element<0;i++)Try(w);Same(0,w.Element,"fire");Same(20,w.Power,"first step");
            int was=w.Power;for(int i=0;i<100&&w.Power==was;i++)Try(w);Same(25,w.Power,"next step");
            for(int i=0;i<100&&armor.Guard==null;i++)Try(armor);Same(6,armor.Guard![1],"guards against water");
            var ice=Give(a,9547,50);UseIt(a,ice);long n=Has(a,9547);a.SendEx(ExClientPackets.REQUEST_EX_ENCHANT_ITEM_ATTRIBUTE,w.Oid);Same(n,Has(a,9547),"second element refused");
            a.SendEx(ExClientPackets.REQUEST_EX_REMOVE_ITEM_ATTRIBUTE,w.Oid,0);Same(0,w.Element,"no money, stays");Give(a,57,50000);a.SendEx(ExClientPackets.REQUEST_EX_REMOVE_ITEM_ATTRIBUTE,w.Oid,0);Same(-1,w.Element,"gone");Same(0L,Has(a,57),"paid");
        });
        Add("ItemAugment","life stone and gems are used up, the option stays with the weapon, removal costs adena",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Giran);Pass(t,500,a);var w=Give(a,6364);var stone=Give(a,8732,2);var gem=Give(a,2131,100);long need=Augmenting.Gems("S",Augmenting.Stone(8732)!.Value.Grade);
            a.SendEx(ExClientPackets.REQUEST_CONFIRM_TARGET_ITEM,w.Oid);Check(a.GotEx(ServerPackets.EX_PUT_ITEM_RESULT_FOR_VARIATION_MAKE),"item accepted");
            a.SendEx(ExClientPackets.REQUEST_REFINE,w.Oid,stone.Oid,gem.Oid,need-1);Same(0,w.Augment,"wrong amount");Same(100L,Has(a,2131),"gems kept");
            a.SendEx(ExClientPackets.REQUEST_REFINE,w.Oid,stone.Oid,gem.Oid,need);Check(w.Augment!=0,"augmented");Same(100L-need,Has(a,2131),"gems");Same(1L,Has(a,8732),"one stone");
            a.SendEx(ExClientPackets.REQUEST_REFINE,w.Oid,stone.Oid,gem.Oid,need);Same(1L,Has(a,8732),"only once");Check(!ItemDesk.Tradeable(w),"cannot be traded");
            UseIt(a,w);Check(w.Worn,"worn");Give(a,57,480000);a.SendEx(ExClientPackets.REQUEST_REFINE_CANCEL,w.Oid);Same(0,w.Augment,"removed");Same(0L,Has(a,57),"fee");
        });
        Add("ItemDepot","warehouse through the keeper's page: fee, limits, fetching back, distance",()=>
        {
            var t=TestWorld.With();var n=Put(t,30005,Giran);var a=new Seat(t,"Anna",40,Giran);Pass(t,1000,a);var shots=Give(a,1835,100);Give(a,57,1000);
            a.Send(ClientPackets.SEND_WARE_HOUSE_DEPOSIT_LIST,1,shots.Oid,50L);Same(100L,Has(a,1835),"window is not open");
            a.Send(ClientPackets.ACTION,n.ObjectId,0,0,0,(byte)0);a.Send(ClientPackets.ACTION,n.ObjectId,0,0,0,(byte)0);a.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,$"npc_{n.ObjectId}_Chat 1");Check(a.Page().Contains("DepositP"),"keeper's page: "+a.Page());
            a.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,$"npc_{n.ObjectId}_DepositP");Check(a.Got(ServerPackets.WAREHOUSE_DEPOSIT_LIST),"window");
            a.Send(ClientPackets.SEND_WARE_HOUSE_DEPOSIT_LIST,1,shots.Oid,60L);Same(40L,Has(a,1835),"stored");Same(970L,Has(a,57),"fee");var stored=a.World.P.Warehouse.Any(1835)!;Same(60L,stored.Count,"in store");
            a.Send(ClientPackets.SEND_WARE_HOUSE_DEPOSIT_LIST,2,shots.Oid,30L,shots.Oid,30L);Same(100L,Total(1835,Pack(a),a.World.P.Warehouse),"twice the same pile");
            a.Send(ClientPackets.REQUEST_BYPASS_TO_SERVER,$"npc_{n.ObjectId}_WithdrawP");a.Send(ClientPackets.SEND_WARE_HOUSE_WITH_DRAW_LIST,2,stored.Oid,60L,stored.Oid,60L);Same(100L,Total(1835,Pack(a),a.World.P.Warehouse),"no copies");
            a.Send(ClientPackets.SEND_WARE_HOUSE_WITH_DRAW_LIST,1,a.World.P.Warehouse.Any(1835)!.Oid,60L);Same(100L,Has(a,1835),"back");
            a.Walk(new Location(Giran.getX()+2000,Giran.getY(),Giran.getZ()));Pass(t,500,a);a.Send(ClientPackets.SEND_WARE_HOUSE_DEPOSIT_LIST,1,Pack(a).Any(1835)!.Oid,10L);Same(100L,Has(a,1835),"too far away");
        });
        Add("ItemDepot","clan warehouse belongs to the clan and only its leader takes things out",()=>
        {
            var t=TestWorld.With();var n=Put(t,30005,Giran);var s=Two(t);var (a,b)=(s[0],s[1]);Check(t.W.Clans.Create(a.World.Q,"Traders"),"clan");a.World.Q.Guild!.Level=3;
            var shots=Give(a,1835,100);Give(a,57,1000);a.World.Folk=n;Check(Depot.Link(a.World,n,"depositc"),"open");a.Send(ClientPackets.SEND_WARE_HOUSE_DEPOSIT_LIST,1,shots.Oid,100L);Same(100L,a.World.Q.Guild.Vault[1835],"in the vault");
            b.World.Folk=n;Depot.Link(b.World,n,"withdrawc");Check(b.World.Desk.Depot==null,"strangers see nothing");b.World.Desk.Depot=a.World.Desk.Depot;b.Send(ClientPackets.SEND_WARE_HOUSE_WITH_DRAW_LIST,1,a.World.Q.Guild.Vault.Any(1835)!.Oid,1L);Same(0L,Has(b,1835),"nor take");
            a.Send(ClientPackets.SEND_WARE_HOUSE_WITH_DRAW_LIST,1,a.World.Q.Guild.Vault.Any(1835)!.Oid,100L);Same(100L,Has(a,1835),"leader does");
        });
        Add("ItemTrade","two agree and swap; dropped, stolen or doubled goods stop it",()=>
        {
            var t=TestWorld.With();var s=Two(t);var (a,b)=(s[0],s[1]);var shots=Give(a,1835,100);Give(b,57,5000);
            void Meet(){a.Send(ClientPackets.TRADE_REQUEST,b.World.ObjectId);b.Send(ClientPackets.ANSWER_TRADE_REQUEST,1);}
            a.Send(ClientPackets.ADD_TRADE_ITEM,1,shots.Oid,10L);Check(!a.Got(ServerPackets.TRADE_OWN_ADD),"no trade yet");
            Meet();Check(a.Got(ServerPackets.TRADE_START)&&b.Got(ServerPackets.TRADE_START),"both windows");
            a.Send(ClientPackets.ADD_TRADE_ITEM,1,shots.Oid,60L);a.Send(ClientPackets.ADD_TRADE_ITEM,1,shots.Oid,60L);b.Send(ClientPackets.ADD_TRADE_ITEM,1,Pack(b).Any(57)!.Oid,3000L);
            a.Send(ClientPackets.TRADE_DONE,1);Same(100L,Has(a,1835),"waits for the other");b.Send(ClientPackets.TRADE_DONE,1);
            Same(40L,Has(a,1835),"gave");Same(60L,Has(b,1835),"got");Same(3000L,Has(a,57),"paid");Same(2000L,Has(b,57),"rest");
            a.Send(ClientPackets.TRADE_DONE,1);b.Send(ClientPackets.TRADE_DONE,1);Same(100L,Total(1835,Pack(a),Pack(b)),"over is over");
            Meet();a.Send(ClientPackets.ADD_TRADE_ITEM,1,shots.Oid,40L);b.Send(ClientPackets.TRADE_DONE,1);a.Send(ClientPackets.REQUEST_DESTROY_ITEM,shots.Oid,30L);Same(40L,Has(a,1835),"no destroying during a trade");
            Pack(a).Take(shots,30);a.Send(ClientPackets.TRADE_DONE,1);Same(10L,Has(a,1835),"kept the rest");Same(60L,Has(b,1835),"what is gone cannot be given");Check(Barter.Of(a.World)==null&&Barter.Of(b.World)==null,"closed");
            Meet();a.Quit();Check(Barter.Of(b.World)==null,"leaving ends it");
        });
        Add("ItemStore","private store sells at its price, sold out closes, cheating prices refused",()=>
        {
            var t=TestWorld.With();var s=Two(t,80,0,Market);var (a,b)=(s[0],s[1]);var shots=Give(a,1835,100);Give(b,57,1000);
            Check(Stores.Setup(a.World,true,false),"setup");a.Send(ClientPackets.SET_PRIVATE_STORE_LIST_SELL,0,1,shots.Oid,50L,10L);Same(Stall.SELL,a.World.Stall?.Type??0,"open");Check(a.World.Sitting,"sits");
            b.Packets.Clear();b.Send(ClientPackets.ACTION,a.World.ObjectId,0,0,0,(byte)0);b.Send(ClientPackets.ACTION,a.World.ObjectId,0,0,0,(byte)0);Check(b.Got(ServerPackets.PRIVATE_STORE_SELL_LIST),"list");
            b.Send(ClientPackets.REQUEST_PRIVATE_STORE_BUY,a.World.ObjectId,1,shots.Oid,10L,1L);Same(0L,Has(b,1835),"own price refused");
            b.Send(ClientPackets.REQUEST_PRIVATE_STORE_BUY,a.World.ObjectId,1,shots.Oid,20L,10L);Same(20L,Has(b,1835),"bought");Same(800L,Has(b,57),"paid");Same(200L,Has(a,57),"earned");Same(80L,Has(a,1835),"left");
            b.Send(ClientPackets.REQUEST_PRIVATE_STORE_BUY,a.World.ObjectId,1,shots.Oid,30L,10L);Same(50L,Has(b,1835),"rest");Check(a.World.Stall==null,"sold out");Same(1000L,Total(57,Pack(a),Pack(b)),"money");
        });
        Add("ItemStore","buying store pays for what visitors bring",()=>
        {
            var t=TestWorld.With();var s=Two(t,80,0,Market);var (a,b)=(s[0],s[1]);Give(a,1835);Give(a,57,1000);var goods=Give(b,1835,30);
            Check(Stores.Setup(a.World,false,false),"setup");Stores.SetBuy(a.World,[(1835,25,20)]);Same(Stall.BUY,a.World.Stall?.Type??0,"open");
            Stores.Sell(b.World,a.World.ObjectId,[(goods.Oid,1835,25,20)]);Same(5L,Has(b,1835),"sold");Same(500L,Has(b,57),"paid");Same(500L,Has(a,57),"spent");Same(26L,Has(a,1835),"received");
        });
        Add("ItemShop","selling to a merchant and buying it back",()=>
        {
            var t=TestWorld.With();var n=Put(t,30001,Giran);var a=new Seat(t,"Anna",40,Giran);Pass(t,1000,a);var w=Give(a,1);
            a.World.Folk=n;NpcLinks.Run(a.World,n,"Buy 3000100");a.Send(ClientPackets.REQUEST_SELL_ITEM,3000100,1,w.Oid,1,1L);Same(0L,Has(a,1),"sold");long got=Has(a,57);Same(w.T!.getReferencePrice()/2L,got,"half price");
            a.SendEx(ExClientPackets.REQUEST_REFUND_ITEM,3000100,1,0);Same(1L,Has(a,1),"back");Same(0L,Has(a,57),"returned");
            a.SendEx(ExClientPackets.REQUEST_REFUND_ITEM,3000100,1,0);Same(1L,Has(a,1),"only once");
        });
        Add("ItemCraft","recipe book, materials, mana; a workshop works for others",()=>
        {
            var t=TestWorld.With();var s=Two(t,80,53,Market);var (a,b)=(s[0],s[1]);var r=Crafting.Find(1)!;var scroll=Give(a,r.ScrollId);UseIt(a,scroll);Check(!a.World.P.Recipes.Contains(1),"needs the skill");
            a.World.addSkill(SkillData.getInstance().getSkill(r.Dwarven?172:1320,9)!,true);UseIt(a,scroll);Check(a.World.P.Recipes.Contains(1),"learned");Same(0L,Has(a,r.ScrollId),"scroll used");
            a.Send(ClientPackets.REQUEST_RECIPE_ITEM_MAKE_SELF,1);Same(0L,Has(a,r.Makes.Id),"no materials");
            foreach(var n in r.Needs)Give(a,n.Id,n.Count*2);a.World.setCurrentMp(a.World.getMaxMp());double mp=a.World.getCurrentMp();a.Send(ClientPackets.REQUEST_RECIPE_ITEM_MAKE_SELF,1);Pass(t,5000,a);
            foreach(var n in r.Needs)Same(n.Count,Has(a,n.Id),"materials");Check(r.Chance<100||Has(a,r.Makes.Id)==r.Makes.Count,"made");Check(a.World.getCurrentMp()<mp||r.Mp==0,"mana");
            if(!r.Dwarven)return;foreach(var n in r.Needs)Give(b,n.Id,n.Count);Give(b,57,1000);a.World.setCurrentMp(a.World.getMaxMp());
            Check(Stores.CraftSetup(a.World,true),"workshop");a.Send(ClientPackets.REQUEST_RECIPE_SHOP_LIST_SET,1,1,300L);Same(Stall.CRAFT,a.World.Stall?.Type??0,"open");
            b.Send(ClientPackets.ACTION,a.World.ObjectId,0,0,0,(byte)0);b.Send(ClientPackets.ACTION,a.World.ObjectId,0,0,0,(byte)0);b.Send(ClientPackets.REQUEST_RECIPE_SHOP_MAKE_INFO,a.World.ObjectId,1);
            b.Send(ClientPackets.REQUEST_RECIPE_SHOP_MAKE_ITEM,a.World.ObjectId,1,0L);Pass(t,5000,a,b);foreach(var n in r.Needs)Same(0L,Has(b,n.Id),"visitor's materials");Same(700L,Has(b,57),"wage");Same(300L,Has(a,57),"earned");
        });
        Add("ItemMail","letter with goods and price, refusal, expiry to the warehouse, save and load",()=>
        {
            var t=TestWorld.With();var s=Two(t);var (a,b)=(s[0],s[1]);var shots=Give(a,1835,100);Give(a,57,100000);Give(b,57,5000);
            void Post(long n,long price){a.SendEx(ExClientPackets.REQUEST_SEND_POST,"Bert",price>0?1:0,"Hello","Take these",1,shots.Oid,n,price);}
            Post(30,2000);Same(70L,Has(a,1835),"gone from the bag");Check(b.GotEx(ServerPackets.EX_NOTICE_POST_ARRIVED),"bell");Post(10,0);Same(70L,Has(a,1835),"one letter a minute");
            var l=t.W.Save.Mail.Single();var copy=JsonSerializer.Deserialize<WorldSave>(JsonSerializer.Serialize(t.W.Save))!;Same(30L,copy.Mail.Single().Goods[1835],"survives a restart");
            b.SendEx(ExClientPackets.REQUEST_RECEIVED_POST,l.Id);long fee=100000-Has(a,57);b.SendEx(ExClientPackets.REQUEST_POST_ATTACHMENT,l.Id);Same(30L,Has(b,1835),"taken");Same(3000L,Has(b,57),"price");Same(100000-fee+2000,Has(a,57),"earned");
            b.SendEx(ExClientPackets.REQUEST_POST_ATTACHMENT,l.Id);Same(30L,Has(b,1835),"only once");
            Pass(t,61000,a,b);Post(20,0);l=t.W.Save.Mail.Last();b.SendEx(ExClientPackets.REQUEST_REJECT_POST_ATTACHMENT,l.Id);var back=t.W.Save.Mail.Last();Same(20L,back.Goods[1835],"returned");a.SendEx(ExClientPackets.REQUEST_POST_ATTACHMENT,back.Id);Same(70L,Has(a,1835),"sender has them again");
            Pass(t,61000,a,b);Post(20,0);l=t.W.Save.Mail.Last();a.SendEx(ExClientPackets.REQUEST_CANCEL_SENT_POST,l.Id);Same(70L,Has(a,1835),"cancelled");
            Pass(t,61000,a,b);Post(20,0);l=t.W.Save.Mail.Last();l.Expires=GameWorld.Millis-1;Pass(t,11000,a,b);Same(20L,a.World.P.Warehouse[1835],"expired");Same(100L,Total(1835,Pack(a),Pack(b),a.World.P.Warehouse),"nothing copied");
        });
        Add("Social","chat channels, whispers, blocking, friends",()=>
        {
            var t=TestWorld.With();var s=Two(t);var (a,b)=(s[0],s[1]);var c=new Seat(t,"Cora",80,new Location(Giran.getX()+5000,Giran.getY(),Giran.getZ()));Pass(t,500,a,b,c);
            a.Send(ClientPackets.SAY2,"near talk",0);b.Turn();c.Turn();Check(Heard(a,"near talk")&&Heard(b,"near talk")&&!Heard(c,"near talk"),"only nearby");
            a.Send(ClientPackets.SAY2,"psst",2,"Cora");b.Turn();c.Turn();Check(Heard(c,"psst")&&!Heard(b,"psst"),"whisper");
            c.Send(ClientPackets.REQUEST_BLOCK,0,"Anna");Check(c.World.P.Blocked.Contains(a.World.ObjectId),"ignored");a.Send(ClientPackets.SAY2,"again",2,"Cora");c.Turn();Check(!Heard(c,"again"),"not heard");
            c.Send(ClientPackets.REQUEST_BLOCK,1,"Anna");a.Send(ClientPackets.REQUEST_FRIEND_INVITE,"Bert");b.Send(ClientPackets.REQUEST_ANSWER_FRIEND_INVITE,1);Check(a.World.P.Friends.Contains(b.World.ObjectId)&&b.World.P.Friends.Contains(a.World.ObjectId),"friends");
            a.Send(ClientPackets.REQUEST_SEND_FRIEND_MSG,"hi friend","Bert");b.Turn();Check(b.Got(ServerPackets.L2_FRIEND_SAY),"friend line");
            b.Send(ClientPackets.REQUEST_FRIEND_DEL,"Anna");Check(a.World.P.Friends.Count==0&&b.World.P.Friends.Count==0,"ended for both");
        });
        Add("Social","macros, key bar, sitting, dice and bookmarks",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Giran);Pass(t,500,a);
            a.Send(ClientPackets.REQUEST_MAKE_MACRO,0,"Pull","","P",(byte)1,(byte)1,(byte)1,(byte)3,0,(byte)0,"/sit");var m=a.World.P.Macros.Single();Same("/sit",m.Steps.Single().Text,"macro");
            a.Send(ClientPackets.REQUEST_SHORT_CUT_REG,4,5,m.Id,0,1);Check(a.World.P.Keys(a.World.Q.InitialJob).Any(k=>k.Slot==5&&k.Id==m.Id),"on the bar");
            a.Send(ClientPackets.REQUEST_DELETE_MACRO,m.Id);Check(a.World.P.Macros.Count==0&&!a.World.P.Keys(a.World.Q.InitialJob).Any(k=>k.Slot==5),"both gone");
            a.Send(ClientPackets.REQUEST_ACTION_USE,0,0,(byte)0);Check(a.World.Sitting,"sits");Pass(t,3000,a);a.Send(ClientPackets.REQUEST_ACTION_USE,0,0,(byte)0);Pass(t,3000,a);Check(!a.World.Sitting,"stands");
            var dice=Give(a,4625);UseIt(a,dice);Check(a.Got(ServerPackets.DICE),"rolled");
            a.World.P.BookmarkSlots=3;Give(a,20033);a.SendEx(ExClientPackets.EX_BOOKMARK_PACKET,1,"Home",1,"HM");Same("Home",a.World.P.Bookmarks.Single().Name,"remembered");
        });
        Add("Henna","a symbol costs ink and adena, changes the body and can be washed off",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",45,Giran);a.World.P.Profession=1;Pass(t,500,a);int job=a.World.Q.getClassId();
            var dye=HighFiveQuests.Trade.AllDyes.First(d=>d.Jobs.Contains(job));Give(a,57,10_000_000);Give(a,dye.Item,dye.WearCount);a.Send(ClientPackets.REQUEST_HENNA_EQUIP,dye.Id);Same((long)dye.WearCount,Has(a,dye.Item),"nobody to draw it");
            var artist=Put(t,31046,Giran);Pass(t,500,a);a.World.Folk=artist;a.Send(ClientPackets.REQUEST_HENNA_ITEM_LIST,0);Check(a.Got(ServerPackets.HENNA_EQUIP_LIST),"list");
            a.Send(ClientPackets.REQUEST_HENNA_EQUIP,dye.Id);Same(0L,Has(a,dye.Item),"ink");Check(a.World.P.Symbols[job].Contains(dye.Id),"drawn");long left=Has(a,57);Check(left<10_000_000,"fee");
            a.Send(ClientPackets.REQUEST_HENNA_EQUIP,dye.Id);Same(1,a.World.P.Symbols[job].Count,"no ink, no symbol");
            a.Send(ClientPackets.REQUEST_HENNA_REMOVE,dye.Id);Same(0,a.World.P.Symbols[job].Count,"washed off");Check(Has(a,dye.Item)>0,"part of the ink comes back");
        });
        Add("ItemUse","boxes give their contents once, dead hands use nothing, reuse times hold",()=>
        {
            var t=TestWorld.With();var a=new Seat(t,"Anna",80,Giran);Pass(t,500,a);
            var box=ItemData.getInstance().getTemplate(10408);var b=Give(a,10408);int kinds=Pack(a).Count;UseIt(a,b);Same(0L,Has(a,10408),"opened");
            var potion=Give(a,1060,5);a.World.setCurrentHp(100);UseIt(a,potion);Same(4L,Has(a,1060),"drunk");UseIt(a,potion);Same(4L,Has(a,1060),"not at once");
            Pass(t,20000,a);a.World.doDie(null);a.Turn();UseIt(a,potion);Same(4L,Has(a,1060),"not when dead");
        });
        Add("TownServices","merchants, warehouses, gatekeepers and trainers stand in the shared world with their own page",()=>
        {
            // Whoever has no page of their own must be answered by a script.
            var t=new TestWorld();var all=t.W.Objects.Values.OfType<Npc>().Where(n=>n.Present).ToArray();var missing=new List<string>();
            foreach(string kind in new[]{"Merchant","Warehouse","Teleporter","Trainer","Fisherman"})
            {
                var some=all.Where(n=>n.T.Kind==kind).ToArray();Check(some.Length>10,kind+": "+some.Length);
                missing.AddRange(some.DistinctBy(n=>n.getId()).Where(n=>!Quest.All.Concat(NpcScript.Dialogs).Any(q=>q.First.Contains(n.getId())||q.Greets.Contains(n.getId()))&&!t.W.Events.Any(Hook.FIRST_TALK,n.getId())&&!HtmCache.getInstance().contains(NpcDialogs.PathFor(n,0))).Select(n=>kind+" "+n.getId()));
            }
            Check(missing.Count==0,"no page for "+string.Join(", ",missing.Take(20)));Check(Henna.Artists.All(id=>all.Any(n=>n.getId()==id)),"symbol makers");
        });
        for(int part=0;part<4;part++)
        {
            int seed=1000+part;
            Add("PacketStorm","random requests never break the session, copy items or make adena, seed "+seed,()=>Tuned(typeof(PrivateStoreRangeConfig),"Custom/PrivateStoreRange.ini",()=>Storm(seed),("ShopMinRangeFromPlayer","0"),("ShopMinRangeFromNpc","0")));
        }
    }
    /// <summary>Two characters send every item, trade and mail request with values that are often almost right.</summary>
    static void Storm(int seed)
    {
        var t=TestWorld.With();var rng=new Random(seed);var at=new Location(81700,148100,-3464);var keeper=Put(t,30005,at);var s=Two(t,80,0,at);
        int[] rare=[6364,6373,1835,1467,959,9546,8732,2131,17,14,20033,1060];
        foreach(var x in s){foreach(int id in rare)Give(x,id,ItemData.getInstance().getTemplate(id)!.isStackable()?50:2);Give(x,57,1_000_000);x.World.Folk=keeper;}
        ClientPackets[] plain=[ClientPackets.USE_ITEM,ClientPackets.REQUEST_UN_EQUIP_ITEM,ClientPackets.REQUEST_ENCHANT_ITEM,ClientPackets.REQUEST_SELL_ITEM,ClientPackets.SEND_WARE_HOUSE_DEPOSIT_LIST,ClientPackets.SEND_WARE_HOUSE_WITH_DRAW_LIST,
            ClientPackets.TRADE_REQUEST,ClientPackets.ANSWER_TRADE_REQUEST,ClientPackets.ADD_TRADE_ITEM,ClientPackets.TRADE_DONE,ClientPackets.REQUEST_PRIVATE_STORE_MANAGE_BUY,ClientPackets.SET_PRIVATE_STORE_LIST_SELL,ClientPackets.SET_PRIVATE_STORE_LIST_BUY,
            ClientPackets.REQUEST_PRIVATE_STORE_BUY,ClientPackets.REQUEST_PRIVATE_STORE_SELL,ClientPackets.REQUEST_PRIVATE_STORE_QUIT_SELL,ClientPackets.REQUEST_RECIPE_BOOK_OPEN,ClientPackets.REQUEST_RECIPE_ITEM_MAKE_SELF,ClientPackets.REQUEST_RECIPE_SHOP_LIST_SET,
            ClientPackets.REQUEST_RECIPE_SHOP_MAKE_ITEM,ClientPackets.REQUEST_HENNA_EQUIP,ClientPackets.REQUEST_HENNA_REMOVE,ClientPackets.REQUEST_SHORT_CUT_REG,ClientPackets.REQUEST_SHORT_CUT_DEL,ClientPackets.REQUEST_MAKE_MACRO,ClientPackets.REQUEST_ACTION_USE,
            ClientPackets.SAY2,ClientPackets.REQUEST_BLOCK,ClientPackets.REQUEST_FRIEND_INVITE,ClientPackets.REQUEST_ANSWER_FRIEND_INVITE,ClientPackets.ACTION,ClientPackets.BYPASS_USER_CMD,ClientPackets.REQUEST_QUEST_ABORT,ClientPackets.REQUEST_LINK_HTML,ClientPackets.REQUEST_PACKAGE_SEND];
        ExClientPackets[] extra=[ExClientPackets.REQUEST_EX_TRY_TO_PUT_ENCHANT_TARGET_ITEM,ExClientPackets.REQUEST_EX_TRY_TO_PUT_ENCHANT_SUPPORT_ITEM,ExClientPackets.REQUEST_EX_CANCEL_ENCHANT_ITEM,ExClientPackets.REQUEST_EX_ENCHANT_ITEM_ATTRIBUTE,ExClientPackets.REQUEST_EX_REMOVE_ITEM_ATTRIBUTE,
            ExClientPackets.REQUEST_REFINE,ExClientPackets.REQUEST_REFINE_CANCEL,ExClientPackets.REQUEST_AUTO_SOULSHOT,ExClientPackets.REQUEST_REFUND_ITEM,ExClientPackets.REQUEST_SAVE_INVENTORY_ORDER,ExClientPackets.EX_BOOKMARK_PACKET,ExClientPackets.REQUEST_SEND_POST,
            ExClientPackets.REQUEST_POST_ATTACHMENT,ExClientPackets.REQUEST_REJECT_POST_ATTACHMENT,ExClientPackets.REQUEST_CANCEL_SENT_POST,ExClientPackets.REQUEST_RECEIVED_POST_LIST,ExClientPackets.REQUEST_DISPEL,ExClientPackets.REQUEST_CHANGE_PARTY_LEADER,ExClientPackets.ANSWER_COUPLE_ACTION];
        IEnumerable<HighFiveQuests.Bag> Places()=>s.SelectMany(x=>new[]{Pack(x),x.World.P.Warehouse,x.World.P.Freight,x.World.Desk.Refund}).Concat(t.W.Save.Mail.Select(l=>l.Goods));
        long Count(int id)=>Places().Sum(b=>b.GetValueOrDefault(id))+t.W.Objects.Values.OfType<DroppedItem>().Where(d=>d.getId()==id).Sum(d=>d.getCount());
        var most=rare.Append(57).ToDictionary(id=>id,Count);
        int answered=0;var plans=new Queue<Action>();var done=new Dictionary<string,int>();void Mark(string what,bool ok){if(ok)done[what]=done.GetValueOrDefault(what)+1;}
        // Whole deals played in the right order, with random requests in between trying to pull the goods away.
        void Plan()
        {
            foreach(var x in s){t.W.Activate();Barter.Cancel(x.World);Stores.Close(x.World);x.World.StandUp();x.World.Desk.EndEnchant();x.World.P.BlockAll=false;x.World.P.Blocked.Clear();}
            Pass(t,3000,s);var me=s[rng.Next(2)];var you=s[0]==me?s[1]:s[0];HighFiveQuests.ItemStack Mine(Seat x)=>Pack(x).Items[rng.Next(Pack(x).Items.Count)];long Part(HighFiveQuests.ItemStack i)=>rng.Next(5)==0?i.Count:rng.NextInt64(1,i.Count+2);
            switch(rng.Next(6))
            {
                case 0:
                    plans.Enqueue(()=>me.Send(ClientPackets.TRADE_REQUEST,you.World.ObjectId));plans.Enqueue(()=>you.Send(ClientPackets.ANSWER_TRADE_REQUEST,1));
                    for(int k=0;k<4;k++){var x=k%2==0?me:you;plans.Enqueue(()=>{var i=Mine(x);x.Send(ClientPackets.ADD_TRADE_ITEM,1,i.Oid,Part(i));});}
                    plans.Enqueue(()=>me.Send(ClientPackets.TRADE_DONE,1));plans.Enqueue(()=>{you.Packets.Clear();you.Send(ClientPackets.TRADE_DONE,1);Mark("trade",Said(you,SystemMessageId.YOUR_TRADE_WAS_SUCCESSFUL));});break;
                case 1:
                    plans.Enqueue(()=>{t.W.Activate();Depot.Link(me.World,keeper,"depositp");});
                    plans.Enqueue(()=>{int n=me.World.P.Warehouse.Items.Count;var i=Mine(me);var j=Mine(me);me.Send(ClientPackets.SEND_WARE_HOUSE_DEPOSIT_LIST,2,i.Oid,Part(i),j.Oid,Part(j));Mark("deposit",me.World.P.Warehouse.Items.Count>n);});break;
                case 2:
                    plans.Enqueue(()=>{t.W.Activate();Depot.Link(me.World,keeper,"withdrawp");});
                    plans.Enqueue(()=>{if(me.World.P.Warehouse.Items.ToArray() is not {Length:>0} all)return;var i=all[rng.Next(all.Length)];long n=me.World.P.Warehouse[i.Id];me.Send(ClientPackets.SEND_WARE_HOUSE_WITH_DRAW_LIST,1,i.Oid,Part(i));Mark("withdraw",me.World.P.Warehouse.GetValueOrDefault(i.Id)<n);});break;
                case 3:
                    plans.Enqueue(()=>{Pass(t,61000,s);var i=Mine(me);int n=t.W.Save.Mail.Count;me.SendEx(ExClientPackets.REQUEST_SEND_POST,you==s[1]?"Bert":"Anna",0,"s","t",1,i.Oid,Part(i),0L);Mark("mail",t.W.Save.Mail.Count>n);});
                    plans.Enqueue(()=>{if(t.W.Save.Mail.Where(l=>l.Loaded).ToArray() is not {Length:>0} all)return;var l=all[rng.Next(all.Length)];
                        me.SendEx(ExClientPackets.REQUEST_CANCEL_SENT_POST,l.Id);you.SendEx(rng.Next(3)==0?ExClientPackets.REQUEST_REJECT_POST_ATTACHMENT:ExClientPackets.REQUEST_POST_ATTACHMENT,l.Id);Mark("parcel",!l.Loaded);});break;
                case 4:
                    plans.Enqueue(()=>{t.W.Activate();Stores.Setup(me.World,true,false);var i=Mine(me);long price=rng.Next(1,50),n=Part(i);me.Send(ClientPackets.SET_PRIVATE_STORE_LIST_SELL,0,1,i.Oid,n,price);
                        plans.Enqueue(()=>{long had=Has(you,i.Id);you.Send(ClientPackets.REQUEST_PRIVATE_STORE_BUY,me.World.ObjectId,1,i.Oid,n,price);Mark("store",Has(you,i.Id)>had);});});break;
                case 5:
                    plans.Enqueue(()=>{if(Pack(me).Any(959) is {} scroll)UseIt(me,scroll);});var weapon=Pack(me).Any(6364);if(weapon==null)break;
                    plans.Enqueue(()=>me.SendEx(ExClientPackets.REQUEST_EX_TRY_TO_PUT_ENCHANT_TARGET_ITEM,weapon.Oid));plans.Enqueue(()=>{Pass(t,2500,s);int was=weapon.Enchant;me.Send(ClientPackets.REQUEST_ENCHANT_ITEM,weapon.Oid);Mark("enchant",weapon.Enchant!=was||Pack(me).Find(weapon.Oid)==null);});break;
            }
        }
        for(int i=0;i<6000;i++)
        {
            var who=s[rng.Next(2)];int[] oids=[..Pack(who).Items.Select(x=>x.Oid),..who.World.P.Warehouse.Items.Select(x=>x.Oid),s[0].World.ObjectId,s[1].World.ObjectId,..t.W.Save.Mail.Select(l=>l.Id)];
            int Number()=>rng.Next(10) switch{<5=>oids[rng.Next(oids.Length)],5=>1,6=>rng.Next(-2,5),7=>rare[rng.Next(rare.Length)],8=>rng.Next(int.MinValue,int.MaxValue),_=>0};
            long Amount()=>rng.Next(6) switch{0=>-1,1=>long.MaxValue,2=>0,_=>rng.Next(1,60)};
            object Any()=>rng.Next(12) switch{<6=>Number(),<9=>Amount(),9=>(byte)rng.Next(256),10=>new[]{"Anna","Bert","x",""}[rng.Next(4)],_=>"text "+rng.Next()};
            bool ex=rng.Next(3)==0;object[] body;var op=plain[rng.Next(plain.Length)];var xop=extra[rng.Next(extra.Length)];
            if(rng.Next(4)==0)body=[..Enumerable.Range(0,rng.Next(12)).Select(_=>Any())];
            else if(ex)body=xop==ExClientPackets.REQUEST_SEND_POST?[rng.Next(2)==0?"Bert":"Anna",rng.Next(2),"s","t",1,Number(),Amount(),Amount()]:xop==ExClientPackets.EX_BOOKMARK_PACKET?[rng.Next(6),Number(),"a",1,"b"]:[..Enumerable.Range(0,4).Select(_=>(object)Number()),Amount()];
            else body=op switch
            {
                ClientPackets.SEND_WARE_HOUSE_DEPOSIT_LIST or ClientPackets.SEND_WARE_HOUSE_WITH_DRAW_LIST or ClientPackets.REQUEST_RECIPE_SHOP_LIST_SET=>[2,Number(),Amount(),Number(),Amount()],
                ClientPackets.REQUEST_PACKAGE_SEND=>[Number(),1,Number(),Amount()],ClientPackets.ADD_TRADE_ITEM=>[1,Number(),Amount()],ClientPackets.REQUEST_SELL_ITEM=>[0,1,Number(),Number(),Amount()],
                ClientPackets.SET_PRIVATE_STORE_LIST_SELL=>[0,1,Number(),Amount(),Amount()],ClientPackets.REQUEST_PRIVATE_STORE_BUY=>[s[rng.Next(2)].World.ObjectId,1,Number(),Amount(),Amount()],
                ClientPackets.SAY2=>["hello",rng.Next(20),"Anna"],ClientPackets.TRADE_REQUEST=>[s[rng.Next(2)].World.ObjectId],ClientPackets.ANSWER_TRADE_REQUEST or ClientPackets.TRADE_DONE=>[rng.Next(3)==0?0:1],
                _=>[..Enumerable.Range(0,6).Select(_=>(object)Number())]
            };
            if(rng.Next(12)==0){t.W.Activate();Depot.Link(who.World,keeper,rng.Next(2)==0?"withdrawp":"depositp");}
            bool planned=rng.Next(6)!=0;if(planned&&plans.Count==0)Plan();
            try{if(planned){if(plans.TryDequeue(out var next))next();}else if(ex?who.SendEx(xop,body):who.Send(op,body))answered++;}
            catch(Exception e) when((e is AggregateException{InnerException:{} x}?x:e) is EndOfStreamException or InvalidDataException){}
            catch(Exception e){throw new InvalidDataException($"step {i} {(ex?xop.ToString():op.ToString())}: {e}");}
            if(i%10==0){foreach(var x in s)if(x.World.isDead())x.World.doRevive();Pass(t,rng.Next(3)==0?2500:250,s);foreach(var x in s)x.Packets.Clear();}
            foreach(var (id,limit) in most)
            {
                long now=Count(id);Check(Places().All(b=>b.Items.All(x=>x.Count>0)),$"empty pile after step {i} {op}/{xop}");
                // Merchants pay for what is sold, and only that; shots and scrolls may be used up but never appear.
                Check(now<=limit,$"step {i} {(ex?xop.ToString():op.ToString())}: item {id} rose from {limit} to {now}");
            }
            var all=Places().SelectMany(b=>b.Items).Select(x=>x.Oid).ToArray();Check(all.Distinct().Count()==all.Length,$"one object in two places after step {i} {(ex?xop.ToString():op.ToString())}");
        }
        Check(answered>300,"only "+answered+" answered");foreach(string deal in new[]{"trade","deposit","withdraw","mail","parcel","store","enchant"})Check(done.GetValueOrDefault(deal)>=5,$"{deal} succeeded {done.GetValueOrDefault(deal)} times");
    }
}
