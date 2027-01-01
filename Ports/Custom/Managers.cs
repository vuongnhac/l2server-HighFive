using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>Jeadin takes a level away for two Gold Einhasad.</summary>
internal sealed class DelevelManager:WorldScript
{
    DelevelManager(){int id=DelevelManagerConfig.DELEVEL_MANAGER_NPCID;addStartNpc(id);addTalkId(id);addFirstTalkId(id);}
    public override string? onFirstTalk(Npc npc,Player player)=>"1002000.htm";
    public override string? onEvent(string @event,Npc? npc,Player? player)
    {
        if(!DelevelManagerConfig.DELEVEL_MANAGER_ENABLED||player==null)return null;
        if(@event!="delevel")return null;
        int level=player.getLevel(),item=DelevelManagerConfig.DELEVEL_MANAGER_ITEMID,count=DelevelManagerConfig.DELEVEL_MANAGER_ITEMCOUNT;
        if(level<=DelevelManagerConfig.DELEVEL_MANAGER_MINIMUM_DELEVEL)return "1002000-2.htm";
        if(getQuestItemsCount(player,item)<count)return "1002000-1.htm";
        takeItems(player,item,count);
        // Down to where the level below begins.
        player.Forfeit(player.getExp()-Realm.Data.ExpForLevel(level-1));player.broadcastUserInfo();
        return "1002000.htm";
    }
}
/// <summary>Makes nobles without the long quests.</summary>
internal sealed class NoblessMaster:WorldScript
{
    const int TIARA=7694;
    NoblessMaster(){int id=NoblessMasterConfig.NOBLESS_MASTER_NPCID;addStartNpc(id);addTalkId(id);addFirstTalkId(id);}
    public override string? onFirstTalk(Npc npc,Player player)=>"1003000.htm";
    public override string? onEvent(string @event,Npc? npc,Player? player)
    {
        if(!NoblessMasterConfig.NOBLESS_MASTER_ENABLED||player==null||@event!="noblesse")return null;
        if(player.isNoble())return "1003000-3.htm";
        if(player.getLevel()<NoblessMasterConfig.NOBLESS_MASTER_LEVEL_REQUIREMENT)return "1003000-2.htm";
        int item=NoblessMasterConfig.NOBLESS_MASTER_ITEM_ID;long count=NoblessMasterConfig.NOBLESS_MASTER_ITEM_COUNT;
        if(count>0)
        {
            if(getQuestItemsCount(player,item)<count)
            {
                player.sendPacket(new SystemMessage(SystemMessageId.S2_UNIT_S_OF_THE_ITEM_S1_IS_ARE_REQUIRED).addItemName(item).addLong(count));
                return "1003000-4.htm";
            }
            takeItems(player,item,count);
        }
        if(NoblessMasterConfig.NOBLESS_MASTER_REWARD_TIARA)giveItems(player,TIARA,1);
        player.setNoble(true);playSound(player,QuestSound.ITEMSOUND_QUEST_FINISH);
        return "1003000-1.htm";
    }
}
/// <summary>Adventurers' guildsmen mark on the map where a raid boss lives.</summary>
internal sealed class RaidbossInfo:WorldScript
{
    static readonly int[] guides=[..Enumerable.Range(31729,20),31750,31751,31752,..Enumerable.Range(31755,87),..Enumerable.Range(32337,4)];
    RaidbossInfo(){addStartNpc(guides);addTalkId(guides);}
    public override string? onTalk(Npc npc,Player talker)=>"info.htm";
    public override string? onEvent(string @event,Npc? npc,Player? player)
    {
        if(player==null||!int.TryParse(@event,out int boss))return @event;
        if(Zone.FindSpawn(boss) is {} at)addRadar(player,at.X,at.Y,at.Z);
        return null;
    }
}
