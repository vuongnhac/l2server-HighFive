using HighFiveQuests;
using static Wire;
using static WorldPackets;
namespace HighFiveWorld;

internal abstract class ServerPacket {internal abstract byte[] Encode();}
internal class RawPacket(byte[] bytes):ServerPacket {internal override byte[] Encode()=>bytes;}
internal static class Wired
{
    internal static byte[] Plain(ServerPackets op,params object[] fields)=>Packet((int)op,fields);
    internal static int Flag(bool v)=>v?1:0;
}
internal sealed class RelationChanged(WorldObject shown,Player who,int relation,bool attackable):RawPacket(Wired.Plain(ServerPackets.RELATION_CHANGED,1,shown.ObjectId,relation,Wired.Flag(attackable),who.getKarma(),who.getPvpFlag()))
{
    public RelationChanged(Player who,int relation,bool attackable):this(who,who,relation,attackable){}
    public const int RELATION_HAS_PARTY=0x20,RELATION_CLAN_MEMBER=0x40,RELATION_LEADER=0x80,RELATION_CLAN_MATE=0x100,RELATION_INSIEGE=0x200,RELATION_ATTACKER=0x400,
        RELATION_ALLY=0x800,RELATION_ENEMY=0x1000,RELATION_MUTUAL_WAR=0x4000,RELATION_1SIDED_WAR=0x8000,RELATION_ALLY_MEMBER=0x10000,RELATION_TERRITORY_WAR=0x80000;
}
internal sealed class ExBasicActionList(int[] actions):RawPacket(Extended(ServerPackets.EX_BASIC_ACTION_LIST,actions.Length,actions))
{
    static readonly int[] All=[..Enumerable.Range(0,74),..Enumerable.Range(1000,99),..Enumerable.Range(5000,16)];
    public static readonly ExBasicActionList STATIC_PACKET=new(All);
}
internal sealed class TutorialCloseHtml():RawPacket(Wired.Plain(ServerPackets.TUTORIAL_CLOSE_HTML)){public static readonly TutorialCloseHtml STATIC_PACKET=new();}
internal sealed class ActionFailed():RawPacket(Packets.ActionFailed()){public static readonly ActionFailed STATIC_PACKET=new();}
internal sealed class MagicSkillUse(Creature from,Creature to,int skill,int level,int hit,int reuse,Location? ground=null)
    :RawPacket(Wired.Plain(ServerPackets.MAGIC_SKILL_USE,from.ObjectId,to.ObjectId,skill,level,hit,reuse,from.X,from.Y,from.Z,(short)0,(short)(ground==null?0:1),ground==null?(int[])[]:[ground.getX(),ground.getY(),ground.getZ()],to.X,to.Y,to.Z))
{
    public MagicSkillUse(Creature from,int skill,int level,int hit,int reuse):this(from,from,skill,level,hit,reuse){}
}
internal sealed class MagicSkillLaunched(Creature from,int skill,int level,IEnumerable<WorldObject> targets)
    :RawPacket(Launch(from,skill,level,targets.Select(t=>t.ObjectId).ToArray()))
{
    public MagicSkillLaunched(Creature from,int skill,int level):this(from,skill,level,[from]){}
    static byte[] Launch(Creature from,int skill,int level,int[] ids)=>Wired.Plain(ServerPackets.MAGIC_SKILL_LAUNCHED,from.ObjectId,skill,level,ids.Length,ids);
}
internal sealed class MagicSkillCanceled(int id):RawPacket(Packets.MagicSkillCanceled(id));
internal enum FlyType {THROW_UP,THROW_HORIZONTAL,DUMMY,CHARGE}
internal sealed class FlyToLocation(Creature who,int x,int y,int z,FlyType type)
    :RawPacket(Wired.Plain(ServerPackets.FLY_TO_LOCATION,who.ObjectId,x,y,z,who.X,who.Y,who.Z,(int)type));
internal sealed class ValidateLocation(Creature who):RawPacket(Wired.Plain(ServerPackets.VALIDATE_LOCATION,who.ObjectId,who.X,who.Y,who.Z,who.Heading));
/// <summary>Changes the scenery: the battlefield of Freya breaks apart.</summary>
internal sealed class ExChangeClientEffectInfo(int type,int key,int value):RawPacket(Extended(ServerPackets.EX_CHANGE_CLIENT_EFFECT_INFO,type,key,value))
{
    public static readonly ExChangeClientEffectInfo STATIC_FREYA_DEFAULT=new(0,0,1),STATIC_FREYA_DESTROYED=new(0,0,2);
}
internal sealed class SocialAction(int id,int action):RawPacket(Packets.SocialAction(id,action)){internal const int LEVEL_UP=2122;}
internal sealed class Earthquake(int x,int y,int z,int intensity,int duration):RawPacket(Packets.Earthquake(x,y,z,intensity,duration));
internal sealed class PlaySound(int kind,string file,int a,int b,int c,int d,int e):RawPacket(Packets.PlaySound(kind,file,a,b,c,d,e,0))
{
    public PlaySound(string file):this(0,file,0,0,0,0,0){}
}
internal sealed class ExStartScenePlayer(Movie movie):RawPacket(Extended(ServerPackets.EX_START_SCENE_PLAYER,(int)movie));
internal sealed class OnEventTrigger(int id,bool on):RawPacket(Wired.Plain(ServerPackets.EVENT_TRIGGER,id,on));
internal sealed class Ride(Player p):RawPacket(Wired.Plain(ServerPackets.RIDE,p.ObjectId,Wired.Flag(p.isMounted()),(int)p.getMountType(),p.getMountNpcId()+1000000,p.X,p.Y,p.Z));
internal sealed class TutorialShowQuestionMark(int id):RawPacket(Packets.TutorialShowQuestionMark(id));
internal sealed class SpecialCamera:RawPacket
{
    public SpecialCamera(Creature at,int force,int angle1,int angle2,int time,int range,int duration,int yaw,int pitch,int wide,int relative)
        :this(at,force,angle1,angle2,time,duration,range,yaw,pitch,wide,relative,0){}
    // The Java three-way overload passes its range where the duration belongs; the client sees the same bytes.
    public SpecialCamera(Creature at,int force,int angle1,int angle2,int time,int range,int duration,int yaw,int pitch,int wide,int relative,int last)
        :base(Packets.SpecialCamera(at.ObjectId,force,angle1,angle2,time,duration,yaw,pitch,wide,relative,last)){}
    public SpecialCamera(Creature at,Creature talker,int force,int angle1,int angle2,int time,int duration,int yaw,int pitch,int wide,int relative)
        :this(at,force,angle1,angle2,time,duration,0,yaw,pitch,wide,relative,0){}
}
internal sealed class StaticObjectInfo(Door d,bool targetable):RawPacket(Wired.Plain(ServerPackets.STATIC_OBJECT,d.getId(),d.ObjectId,1,Wired.Flag(d.isTargetable()||targetable),
    d.getMeshIndex(),Wired.Flag(!d.isOpen()),Wired.Flag(d.isEnemy()),(int)d.getCurrentHp(),d.getMaxHp(),Wired.Flag(d.isShowHp()),d.getDamage()));
internal sealed class DoorStatusUpdate(Door d):RawPacket(Wired.Plain(ServerPackets.DOOR_STATUS_UPDATE,d.ObjectId,Wired.Flag(!d.isOpen()),d.getDamage(),Wired.Flag(d.isEnemy()),d.getId(),(int)d.getCurrentHp(),d.getMaxHp()));
internal sealed class SystemMessage(SystemMessageId id):ServerPacket
{
    readonly List<object> fields=[];
    int count;
    public SystemMessageId getId()=>id;
    SystemMessage Add(int type,params object[] values){fields.Add(type);fields.AddRange(values);count++;return this;}
    public SystemMessage addString(string v)=>Add(0,v);
    public SystemMessage addInt(int v)=>Add(1,v);
    public SystemMessage addNpcName(int npc)=>Add(2,1000000+npc);
    public SystemMessage addNpcName(Npc npc)=>addNpcName(npc.getId());
    public SystemMessage addItemName(int item)=>Add(3,item);
    public SystemMessage addItemName(Item item)=>addItemName(item.getId());
    public SystemMessage addSkillName(int skill,int level=1)=>Add(4,skill,level);
    public SystemMessage addSkillName(Skill skill)=>addSkillName(skill.getId(),skill.getLevel());
    public SystemMessage addCastleId(int v)=>Add(5,v);
    public SystemMessage addLong(long v)=>Add(6,v);
    public SystemMessage addZoneName(int x,int y,int z)=>Add(7,x,y,z);
    /// <summary>An attribute, 0-5 for fire, water, wind, earth, holy and dark.</summary>
    public SystemMessage addElemental(int v)=>Add(9,v);
    public SystemMessage addInstanceName(int v)=>Add(10,v);
    /// <summary>A line of the client's own system strings.</summary>
    public SystemMessage addSystemString(int v)=>Add(13,v);
    public SystemMessage addPcName(Player p)=>Add(12,p.getName());
    internal override byte[] Encode()=>Wired.Plain(ServerPackets.SYSTEM_MESSAGE,[(int)id,count,..fields]);
    /// <summary>The same text as a question with a yes and a no button.</summary>
    internal byte[] Question(int time,int requester)=>Wired.Plain(ServerPackets.CONFIRM_DLG,[(int)id,count,..fields,time,requester]);
}
/// <summary>Speech that shows the name of the speaker.</summary>
internal sealed class CreatureSay(Creature from,ChatType channel,string name,object text):ServerPacket
{
    public CreatureSay(Creature from,ChatType channel,NpcStringId text):this(from,channel,from.getName(),text){}
    readonly List<string> parameters=[];
    public void addStringParameter(string v)=>parameters.Add(v);
    internal override byte[] Encode()=>text is NpcStringId id
        ?Wired.Plain(ServerPackets.SAY2,[from.ObjectId,(int)channel,name,(int)id,..parameters])
        :Wired.Plain(ServerPackets.SAY2,from.ObjectId,(int)channel,name,-1,text.ToString()!);
}
internal sealed class NpcSay(int from,ChatType channel,int npcId,object text):ServerPacket
{
    public NpcSay(Npc npc,ChatType channel,object text):this(npc.ObjectId,channel,npc.getDisplayId(),text){}
    readonly List<string> parameters=[];
    readonly int type=npcId+1000000;
    public NpcSay addStringParameter(string v){parameters.Add(v);return this;}
    public NpcSay addStringParameters(params string[] v){parameters.AddRange(v.Where(s=>!string.IsNullOrEmpty(s)));return this;}
    internal override byte[] Encode()=>text is NpcStringId id
        ?Wired.Plain(ServerPackets.NPC_SAY,[from,(int)channel,type,(int)id,..parameters])
        :Wired.Plain(ServerPackets.NPC_SAY,from,(int)channel,type,-1,text.ToString()!);
}
internal sealed class ExShowScreenMessage:ServerPacket
{
    public const int TOP_LEFT=1,TOP_CENTER=2,TOP_RIGHT=3,MIDDLE_LEFT=4,MIDDLE_CENTER=5,MIDDLE_RIGHT=6,BOTTOM_CENTER=7,BOTTOM_RIGHT=8;
    readonly int type=2,message=-1,position=TOP_CENTER,first,size,color,second,time,line=-1;
    readonly bool effect,fade;
    readonly string? text;
    readonly List<string> parameters=[];
    public ExShowScreenMessage(string text,int time){this.text=text;this.time=time;}
    public ExShowScreenMessage(string text,int position,int time){this.text=text;this.position=position;this.time=time;}
    public ExShowScreenMessage(NpcStringId id,int position,int time,params string[] values){line=(int)id;this.position=position;this.time=time;parameters.AddRange(values);}
    public ExShowScreenMessage(NpcStringId id,int position,int time,bool effect,params string[] values):this(id,position,time,values)=>this.effect=effect;
    public ExShowScreenMessage(SystemMessageId id,int position,int time,params string[] values){message=(int)id;this.position=position;this.time=time;parameters.AddRange(values);}
    public ExShowScreenMessage(int type,int message,int position,int first,int size,int color,int second,bool effect,int time,bool fade,string? text,NpcStringId? id,string? value)
    {
        this.type=type;this.message=message;this.position=position;this.first=first;this.size=size;this.color=color;this.second=second;this.effect=effect;this.time=time;this.fade=fade;this.text=text;
        line=id is {} v?(int)v:-1;if(value!=null)parameters.Add(value);
    }
    public ExShowScreenMessage addStringParameter(params string[] values){parameters.AddRange(values);return this;}
    internal override byte[] Encode()
    {
        object[] tail=line==-1?[text??""]:[..parameters];
        return Extended(ServerPackets.EX_SHOW_SCREEN_MESSAGE,[type,message,position,first,size,color,second,Wired.Flag(effect),time,Wired.Flag(fade),line,..tail]);
    }
}
internal sealed class ExSendUIEvent(Player p,bool hide,bool countUp,int from,int to,int line,params string[] values):RawPacket(Extended(ServerPackets.EX_SEND_UI_EVENT,
    [p.ObjectId,Wired.Flag(hide),0,0,countUp?"1":"0",(from/60).ToString(),(from%60).ToString(),(to/60).ToString(),(to%60).ToString(),line,..values]))
{
    public ExSendUIEvent(Player p,bool hide,bool countUp,int from,int to,string text):this(p,hide,countUp,from,to,-1,text){}
    public ExSendUIEvent(Player p,bool hide,bool countUp,int from,int to,NpcStringId line,params string[] values):this(p,hide,countUp,from,to,(int)line,values){}
}
/// <summary>A dialog window. The session registers its links before sending it.</summary>
internal sealed class NpcHtmlMessage(int npc=0,string html="",int item=0):ServerPacket
{
    internal int Item=>item;
    internal int Npc=>npc;
    internal string Html=html;
    public void setHtml(string v)=>Html=v;
    public bool setFile(Player? p,string path)
    {
        if(HtmCache.getInstance().getHtm(p,path) is {} text){Html=text;return true;}
        Html="<html><body>My Text is missing:<br>"+path+"</body></html>";return false;
    }
    public void replace(string key,string value)=>Html=Html.Replace(key,value);
    public void replace(string key,object value)=>Html=Html.Replace(key,JString.valueOf(value));
    public string getHtml()=>Html;
    internal override byte[] Encode()=>Wired.Plain(ServerPackets.NPC_HTML_MESSAGE,npc,Html,item);
}
internal sealed class ExCubeGameTeamList(List<Player> red,List<Player> blue,int room):RawPacket(Extended(ServerPackets.EX_BLOCK_UP_SET_LIST,
    [0,room-1,-1,blue.Count,..blue.SelectMany(p=>new object[]{p.ObjectId,p.getName()}),red.Count,..red.SelectMany(p=>new object[]{p.ObjectId,p.getName()})]));
internal sealed class ExCubeGameAddPlayer(Player p,bool red):RawPacket(Extended(ServerPackets.EX_BLOCK_UP_SET_LIST,1,-1,Wired.Flag(red),p.ObjectId,p.getName()));
internal sealed class ExCubeGameRemovePlayer(Player p,bool red):RawPacket(Extended(ServerPackets.EX_BLOCK_UP_SET_LIST,2,-1,Wired.Flag(red),p.ObjectId));
internal sealed class ExCubeGameChangeTeam(Player p,bool fromRed):RawPacket(Extended(ServerPackets.EX_BLOCK_UP_SET_LIST,5,p.ObjectId,Wired.Flag(fromRed),Wired.Flag(!fromRed)));
internal sealed class ExCubeGameExtendedChangePoints(int left,int blue,int red,bool isRed,Player p,int points):RawPacket(Extended(ServerPackets.EX_BLOCK_UP_SET_STATE,0,left,blue,red,Wired.Flag(isRed),p.ObjectId,points));
internal sealed class ExCubeGameEnd(bool red):RawPacket(Extended(ServerPackets.EX_BLOCK_UP_SET_STATE,1,Wired.Flag(red)));
internal sealed class ExCubeGameChangePoints(int left,int blue,int red):RawPacket(Packets.ExCubeGameChangePoints(left,blue,red));
internal sealed class ExCubeGameChangeTimeToStart(int seconds):RawPacket(Packets.ExCubeGameChangeTimeToStart(seconds));
internal sealed class ExCubeGameRequestReady():RawPacket(Packets.ExCubeGameRequestReady());
internal sealed class ExCubeGameCloseUI():RawPacket(Packets.ExCubeGameCloseUI());
internal enum AcquireSkillType {CLASS,FISHING,PLEDGE,SUBPLEDGE,TRANSFORM,TRANSFER,SUBCLASS,COLLECT}
internal sealed class AcquireSkillList(AcquireSkillType type):ServerPacket
{
    readonly List<int> rows=[];
    int count;
    public void addSkill(int id,int next,int max,int sp,int requirements){rows.AddRange(type==AcquireSkillType.SUBPLEDGE?[id,next,max,sp,requirements,0]:[id,next,max,sp,requirements]);count++;}
    internal override byte[] Encode()=>rows.Count==0?Packets.AcquireSkillDone():Wired.Plain(ServerPackets.ACQUIRE_SKILL_LIST,(int)type,count,rows.ToArray());
}
internal sealed class ExShowDominionRegistry(int castle,Player p):RawPacket(Build(castle,p))
{
    static byte[] Build(int castle,Player p)
    {
        var war=TerritoryWarManager.getInstance();
        var clans=war.getRegisteredClans(castle);var people=war.getRegisteredMercenaries(castle);
        var owner=war.getTerritory(castle)?.getOwnerClan();
        var all=war.getAllTerritories();
        return Extended(ServerPackets.EX_SHOW_DOMINION_REGISTRY,[80+castle,owner?.getName()??"No Owner",owner?.getLeaderName()??"No Owner",owner==null?"No Ally":owner.AllianceName??"",
            clans.Count,people.Count,(int)(war.getTWStartTimeInMillis()/1000),(int)(GameWorld.Millis/1000),Wired.Flag(p.getClan() is {} c&&clans.Contains(c.Id)),Wired.Flag(people.Contains(p.ObjectId)),1,
            all.Count,..all.SelectMany(t=>new object[]{t.getTerritoryId(),t.getOwnedWardIds().Count,t.getOwnedWardIds().ToArray()})]);
    }
}
