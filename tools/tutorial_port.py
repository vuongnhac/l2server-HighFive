import re
def complete(a):
    a=a.replace('sealed class Q00255','sealed partial class Q00255')
    i=a.index('public void onEnterWorld')
    j=a.index('public override string onFirstTalk')
    a=a[:i]+'''public void onEnterWorld(Player player)=>userConnected(player);
    internal void LevelChanged(Player player,int level)=>levelUp(player,level);
    internal void Notify(Player p,int code)
    {
        if(getQuestState(p,false) is {} state&&(state.getMemoState()&code)!=0)tutorialEvent(p,code);
    }
    private void enableTutorialEvent(QuestState qs,int eventStatus)=>qs.getPlayer().Pending.Add(Wire.Packet(168,eventStatus));
    '''+a[j:]
    a=a.replace('if (!PlayerConfig.DISABLE_TUTORIAL)','').replace('setOnEnterWorld(true);','registerQuestItems(BLUE_GEMSTONE);foreach(var lesson in Lessons)registerQuestItems(lesson.Letter);')
    a=re.sub(r'if \(PlayerConfig.DISABLE_TUTORIAL\)\s*\{\s*return null;\s*\}', '',a)
    a=a.replace('catch (NumberFormatException | IndexOutOfBoundsException e)','catch (Exception e) when(e is FormatException or ArgumentException or OverflowException)')
    a=a.replace('talker.sendPacket(new TutorialShowQuestionMark(number));','talker.Pending.Add(Packets.TutorialShowQuestionMark(number));').replace('player.sendPacket(new TutorialShowHtml(content));','player.Pending.Add(Wire.Packet(166,content));').replace('player.sendPacket(TutorialCloseHtml.STATIC_PACKET);','player.Pending.Add(Wire.Packet(169));')
    a=a.replace('player.sendPacket(new PlaySound(2, voice, 0, 0, player.getX(), player.getY(), player.getZ()));','player.Sounds.Add(voice);')
    a=a.replace('Scene.Estates.getRegisteredTerritoryId(talker)','talker.P.War.Side').replace('QuestState qs = getQuestState(killer, false);','QuestState qs = getQuestState(killer, false);if(qs==null||qs.isCompleted())return;')
    a=re.sub(r'case (HUMAN|ELF|DARK_ELF|ORC|DWARF|KAMAEL):',r'case Race.\1:',a)
    a=re.sub(r'case (FIGHTER|MAGE|ELVEN_FIGHTER|ELVEN_MAGE|DARK_FIGHTER|DARK_MAGE|ORC_FIGHTER|ORC_MAGE|DWARVEN_FIGHTER|MALE_SOLDIER|FEMALE_SOLDIER|ARTISAN|ASSASSIN|CLERIC|DARK_WIZARD|ELVEN_KNIGHT|ELVEN_SCOUT|ELVEN_WIZARD|KNIGHT|ORACLE|ORC_MONK|ORC_RAIDER|ORC_SHAMAN|PALUS_KNIGHT|ROGUE|SCAVENGER|SHILLIEN_ORACLE|TROOPER|WARDER|WARRIOR|WIZARD):',r'case PlayerClass.\1:',a)
    a=a.replace('this.getClass().getSimpleName()', 'Name').replace('killer.asPlayer()', 'killer')
    a=a.replace('npc.dropItem(killer, BLUE_GEMSTONE, 1);','npc.dropItem(killer, BLUE_GEMSTONE, 1);Notify(killer,1048576);')
    a=a.replace('public void onEnterWorld(Player player)=>userConnected(player);','public void onEnterWorld(Player player){if(player.P.Stages.GetValueOrDefault(255)!=-1)userConnected(player);}')
    a=a.replace("int eventId = int.Parse(evt);\n\t\t\n\t\tif (talker.isDead())", "if(!int.TryParse(evt,out int eventId))return null;\n        if (talker.isDead())")
    return a
