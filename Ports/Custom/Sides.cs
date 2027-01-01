using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>Jurek lets newcomers choose between the two sides.</summary>
internal sealed class FactionSystem:WorldScript
{
    const int MANAGER=500,RANGE=1500,PAUSE=10000;
    static readonly string[] calls=["Good or Evil?","Select your faction!","The choice is yours!"];
    FactionSystem()
    {
        addStartNpc(MANAGER);addTalkId(MANAGER);addFirstTalkId(MANAGER);
        if(Factions.On)addSpawn(MANAGER,FactionSystemConfig.FACTION_MANAGER_LOCATION,false,0);
        addSpawnId(MANAGER);
    }
    static string Filled(Player p,string html)=>html.Replace("%name%",p.getName()).Replace("%good%",Factions.Name(Factions.GOOD)).Replace("%evil%",Factions.Name(Factions.EVIL));
    public override void onSpawn(Npc npc)=>startScriptTimer("SPEAK",PAUSE,npc);
    public override string? onFirstTalk(Npc npc,Player player)=>Factions.On?Filled(player,getHtm(player,"manager.html")):null;
    public override string? onEvent(string @event,Npc? npc,Player? player)
    {
        if(!Factions.On)return null;
        if(@event=="SPEAK")
        {
            if(npc is not {Present:true})return null;
            npc.broadcastSay(ChatType.NPC_GENERAL,calls[Rnd.get(calls.Length)],RANGE);startScriptTimer("SPEAK",PAUSE,npc);return null;
        }
        int side=@event switch{"selectGoodFaction"=>Factions.GOOD,"selectEvilFaction"=>Factions.EVIL,_=>0};
        if(side==0||player==null||player.P.Faction==side)return null;
        if(Factions.Crowded(side))return Filled(player,getHtm(player,"onlinelimit.html")).Replace("%more%",Factions.Name(side)).Replace("%less%",Factions.Name(Factions.Other(side)));
        Factions.Join(player,side);return null;
    }
}
/// <summary>Zumzi gives gear the look of other gear its owner once had.</summary>
internal sealed class Transmog:WorldScript
{
    internal const int ZUMZI=900009;
    const int PAGE=16;
    static readonly Dictionary<string,(int Part,int Slot)> slots=new()
    {
        ["R_HAND"]=(Part.R_HAND,Doll.RHAND),["L_HAND"]=(Part.L_HAND,Doll.LHAND),["LR_HAND"]=(Part.LR_HAND,Doll.RHAND),["GLOVES"]=(Part.GLOVES,Doll.GLOVES),["CHEST"]=(Part.CHEST,Doll.CHEST),["FULL_ARMOR"]=(Part.FULL_ARMOR,Doll.CHEST),
        ["LEGS"]=(Part.LEGS,Doll.LEGS),["FEET"]=(Part.FEET,Doll.FEET),["BACK"]=(Part.BACK,Doll.CLOAK),["HAIR"]=(Part.HAIR,Doll.HAIR),["HAIR2"]=(Part.HAIR2,Doll.HAIR2),["HAIRALL"]=(Part.HAIRALL,Doll.HAIR)
    };
    Transmog(){addStartNpc(ZUMZI);addTalkId(ZUMZI);addFirstTalkId(ZUMZI);}
    public override string? onFirstTalk(Npc npc,Player player)=>"900009.html";
    public override string? onEvent(string @event,Npc? npc,Player? player)
    {
        if(!TransmogConfig.ENABLE_TRANSMOG||player==null)return null;
        if(@event=="menu")return "900009-01.html";
        var words=@event.Split('!');string verb=words[0] is "set" or "rem"?words[0]:"";if(verb!="")words=words[1..];
        if(words.Length==0||!slots.TryGetValue(words[0],out var slot))return null;
        int page=words.Length>1&&int.TryParse(words[1],out int n)?n:1;
        int[] looks=[..Wardrobe.Of(player).Where(id=>ItemData.getInstance().getTemplate(id)?.getBodyPart()==slot.Part).Order()];
        if(verb!="")
        {
            if(player.P.Bag.Worn(slot.Slot) is not {} item)player.sendMessage("No item equipped in this slot.");
            else if(verb=="rem"?item.Look>0:words.Length>2&&int.TryParse(words[2],out int wanted)&&looks.Contains(wanted))
            {
                int look=verb=="rem"?item.Look:int.Parse(words[2]),cost=verb=="rem"?TransmogConfig.TRANSMOG_REMOVE_COST:TransmogConfig.TRANSMOG_APPLY_COST;string? name=ItemData.getInstance().getTemplate(look)?.getName();
                if(cost>0&&player.getAdena()<cost)player.sendPacket(SystemMessageId.YOU_DO_NOT_HAVE_ENOUGH_ADENA);
                else
                {
                    if(cost>0)player.reduceAdena(ItemProcessType.FEE,cost,player,true);
                    item.Look=verb=="rem"?0:look;player.sendMessage(verb=="rem"?$"You have removed your {name} transmog.":$"You have set your item transmog to {name}.");player.Changed();player.broadcastUserInfo();
                }
            }
        }
        if(looks.Length==0)return "900009-02.html";
        int pages=(looks.Length+PAGE-1)/PAGE;page=Math.Clamp(page,1,pages);string html=getHtm(player,"900009-03.html");var shown=looks.Skip((page-1)*PAGE).Take(PAGE).ToArray();
        string Link(string command,string text)=>$"<a action=\"bypass Script Transmog {command}\">{text}</a>";
        for(int i=1;i<=PAGE;i++)
            html=html.Replace($"%{i}%",i>shown.Length?"":$"<center><img src=\"{NpcView.Icon("item",shown[i-1],"icon.etc_question_mark_i00")}\" width=32 height=32><br>{Link($"set!{words[0]}!{page}!{shown[i-1]}",ItemData.getInstance().getTemplate(shown[i-1])!.getName())}</center>");
        html=html.Replace("%title%",$"Transmog ({page} of {pages})").Replace("%previous%",Link($"{words[0]}!{Math.Max(1,page-1)}","Previous")).Replace("%next%",Link($"{words[0]}!{Math.Min(pages,page+1)}","Next")).Replace("%remove%",Link($"rem!{words[0]}!{page}","Remove Transmog"));
        Boards.Send(player,html);return null;
    }
}
