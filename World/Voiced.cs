using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>Commands players type into the chat with a dot in front (handlers/chat/commands/voiced).</summary>
internal static class Voiced
{
    const int GOLD_BAR=3470;
    internal const string NO_EXP="EXPOFF";
    /// <summary>Follows a line of the general chat. False when it is ordinary talk. The line may hold a password, so nothing here writes it down.</summary>
    internal static bool Run(Player p,string line)
    {
        if(line.Length<2||line[0]!='.')return false;
        int gap=line.IndexOf(' ');string verb=(gap<0?line[1..]:line[1..gap]).ToLowerInvariant();string? rest=gap<0?null:line[(gap+1)..].Trim();
        if(rest?.Length==0)rest=null;
        switch(verb)
        {
            case "expoff" or "expon":Learning(p,verb=="expon");return true;
            case "online":
                if(!OnlineInfoConfig.ENABLE_ONLINE_COMMAND)return false;
                int count=GameWorld.Current.Everyone.Count();p.sendMessage(count>1?$"There are {count} players online!":"There is 1 player online!");return true;
            case "bank" or "deposit" or "withdraw" when BankingConfig.BANKING_SYSTEM_ENABLED:Bank(p,verb);return true;
            case "banchat" or "chatban" or "unbanchat" or "chatunban" when ChatModerationConfig.CHAT_ADMIN&&Access.May(p,verb):Moderate(p,verb,verb.StartsWith("un")||verb=="chatunban",rest);return true;
            case "changepassword" when PasswordChangeConfig.ALLOW_CHANGE_PASSWORD:Password(p,rest);return true;
            case "engage" or "divorce" or "gotolove" when WeddingConfig.ALLOW_WEDDING:Couples.Run(p,verb);return true;
            case "offline" or "offlinetrade" or "offline_trade" when OfflineTradeConfig.ENABLE_OFFLINE_COMMAND&&(OfflineTradeConfig.OFFLINE_TRADE_ENABLE||OfflineTradeConfig.OFFLINE_CRAFT_ENABLE):
                if(verb=="offline")OfflineTrade.Ask(p);return true;
            case "offlineplay" when OfflinePlayConfig.ENABLE_OFFLINE_PLAY_COMMAND:AutoPlay.AskToStay(p);return true;
            case "play" or "playskills" or "playitems" or "playpotion" when AutoPlayConfig.ENABLE_AUTO_PLAY:AutoPlay.Run(p,verb,rest);return true;
            case "sellbuff" or "sellbuffs" when SellBuffsConfig.SELLBUFF_ENABLED:SellBuffs.Menu(p);return true;
            case "premium":return Premium.Show(p);
            case "apon" or "potionon" or "apoff" or "potionoff" when AutoPotionsConfig.AUTO_POTIONS_ENABLED:Potions.Switch(p,verb is "apon" or "potionon");return true;
        }
        return false;
    }
    internal static void Entered(Player p){if(p.getVariables().getBoolean(NO_EXP))p.sendMessage("Experience gain is disabled.");}
    static void Learning(Player p,bool on)
    {
        if(p.getVariables().getBoolean(NO_EXP)!=on)return;
        if(on)p.getVariables().remove(NO_EXP);else p.getVariables().set(NO_EXP,"true");
        p.sendMessage(on?"Experience gain is enabled.":"Experience gain is disabled.");
    }

    // Gold bars
    static int Adena=>BankingConfig.BANKING_SYSTEM_ADENA_COUNT;
    static int Bars=>BankingConfig.BANKING_SYSTEM_GOLDBAR_COUNT;
    static string Metal=>Bars>1?"Gold Bars":"Gold Bar";
    static void Bank(Player p,string verb)
    {
        switch(verb)
        {
            case "bank":p.sendMessage($"Use .deposit to convert {Adena} Adena to {Bars} {Metal}.");p.sendMessage($"Use .withdraw to convert {Bars} {Metal} to {Adena} Adena.");return;
            case "deposit":
                long has=p.getAdena();
                if(has<Adena){p.sendMessage($"You don't have enough Adena to convert to {Metal}.");p.sendMessage($"You need {Adena} Adena but you only have {has}. You need {Adena-has} more.");return;}
                if(!p.reduceAdena(ItemProcessType.BUY,Adena,p,false))return;
                p.addItem(ItemProcessType.COMPENSATE,GOLD_BAR,Bars,p,false);p.sendMessage($"Successfully converted {Adena} Adena to {Bars} {Metal}.");return;
            default:
                long bars=p.P.Bag.GetValueOrDefault(GOLD_BAR);
                if(bars<Bars){p.sendMessage("You don't have enough Gold Bars to convert to Adena.");p.sendMessage($"You need {Bars} {Metal} but you only have {bars}. You need {Bars-bars} more.");return;}
                if(!p.destroyItemByItemId(ItemProcessType.SELL,GOLD_BAR,Bars,p,false))return;
                p.addAdena(ItemProcessType.COMPENSATE,Adena,p,false);p.sendMessage($"Successfully converted {Bars} {Metal} to {Adena} Adena.");return;
        }
    }
    /// <summary>Whoever carries too much adena gets a gold bar for a part of it (BankingAutoConvert).</summary>
    internal static void Purse(Player p)
    {
        if(!BankingConfig.BANKING_SYSTEM_AUTO_CONVERT_ENABLED||p.getAdena()<=BankingConfig.BANKING_SYSTEM_AUTO_CONVERT_ADENA_LIMIT||!p.reduceAdena(ItemProcessType.COMPENSATE,Adena,p,false))return;
        p.addItem(ItemProcessType.COMPENSATE,GOLD_BAR,Bars,p,false);p.sendMessage($"Automatically converted {Adena} Adena to {Bars} {Metal}.");
    }

    static void Moderate(Player p,string verb,bool lift,string? rest)
    {
        if(rest==null){Access.Note(p,lift?"Usage: .unbanchat name":"Usage: .banchat name [minutes]");return;}
        var words=rest.Split(' ',StringSplitOptions.RemoveEmptyEntries);
        bool known=GameWorld.Current.Realm?.Everyone.Any(h=>h.Name.Equals(words[0],StringComparison.OrdinalIgnoreCase))==true||World.getPlayer(words[0])!=null;
        if(!known){Access.Note(p,"Player not found!");return;}
        if(World.getPlayer(words[0]) is not {} to||!to.isOnline()){Access.Note(p,"Player not online!");return;}
        string key=to.ObjectId.ToString();
        if(lift)
        {
            if(Penalties.Find(key,PenaltyAffect.CHARACTER,PenaltyType.CHAT_BAN) is not {} ban){Access.Note(p,"Player is not chat banned!");return;}
            Penalties.Stop(ban);Access.Note(p,$"Player {to.getName()} chat unbanned.");to.sendMessage("Chat unbanned by moderator "+p.getName());return;
        }
        if(Penalties.Has(to,PenaltyType.CHAT_BAN)){Access.Note(p,"Player is already punished!");return;}
        if(to==p){Access.Note(p,"You can't ban yourself!");return;}
        if(to.isGM()){Access.Note(p,"You can't ban a GM!");return;}
        if(Access.May(to,verb)){Access.Note(p,"You can't ban moderator!");return;}
        int minutes=words.Length>1&&int.TryParse(words[1],out int m)&&m>0?m:0;
        Penalties.Start(new(){Key=key,Affect=PenaltyAffect.CHARACTER,Type=PenaltyType.CHAT_BAN,Expires=minutes==0?0:GameWorld.Millis+minutes*60_000L,Reason="Chat banned by moderator",By=p.getName()});
        Access.Note(p,$"Player {to.getName()} chat banned {(minutes>0?$"for {minutes} minutes":"forever")}.");to.sendMessage("Chat banned by moderator "+p.getName());
    }
    static void Password(Player p,string? rest)
    {
        if(rest==null){p.sendPacket(new NpcHtmlMessage(0,HtmCache.getInstance().getHtm(p,"data/html/mods/ChangePassword.htm")??""));return;}
        var words=rest.Split(' ',StringSplitOptions.RemoveEmptyEntries);
        if(words.Length<3){p.sendMessage("Invalid password data! You have to fill all boxes.");return;}
        if(words[1]!=words[2]){p.sendMessage("The new password doesn't match with the repeated one!");return;}
        if(words[1].Length is <8 or >16||words[1].Any(c=>c is <'!' or >'~')){p.sendMessage("The new password must have 8 to 16 characters!");return;}
        // One try every few seconds: the line must not serve to guess the old password.
        if(GameWorld.Now<p.PasswordAgain){p.sendMessage("Please wait a moment before you try again.");return;}
        p.PasswordAgain=GameWorld.Now+3000;
        var realm=GameWorld.Current.Realm;
        if(realm==null||Penalties.Account(p.ObjectId) is not {} account||!realm.Verify(account,words[0])){p.sendMessage("The typed current password doesn't match with your current one.");return;}
        p.sendMessage(realm.ChangePassword(account,words[1])!=null?"You have successfully changed your password!":"The password change was unsuccessful!");
    }
}
/// <summary>Potions somebody drinks without being told to, as long as it lives (AutoPotionTaskManager).</summary>
internal static class Potions
{
    internal static void Switch(Player p,bool on)
    {
        if(p.getLevel()<AutoPotionsConfig.AUTO_POTION_MIN_LEVEL){p.sendMessage($"You need to be at least {AutoPotionsConfig.AUTO_POTION_MIN_LEVEL} to use auto potions.");return;}
        Stop(p);if(on)Begin(p);
        p.sendMessage(on?"Auto potions is enabled.":"Auto potions is disabled.");
    }
    internal static void Begin(Player p){Stop(p);p.Sips=ThreadPool.scheduleAtFixedRate(()=>Sip(p),1000,1000);}
    internal static void Stop(Player p){p.Sips?.cancel(false);p.Sips=null;}
    static void Sip(Player p)
    {
        if(p.isDead()||!p.isOnline()||!AutoPotionsConfig.AUTO_POTIONS_IN_OLYMPIAD&&p.isInOlympiadMode()){Stop(p);return;}
        bool any=false;
        void Try(bool on,int[] kinds,double has,double most,int limit,string what,bool rests=false)
        {
            if(!on||kinds.Select(id=>p.P.Bag.Any(id)).FirstOrDefault(i=>i!=null) is not {} potion)return;
            any=true;
            if(has/Math.Max(1,most)*100<limit&&!rests&&ItemDesk.Use(p,potion,false))p.sendMessage($"Auto potion: Restored {what}.");
        }
        Try(AutoPotionsConfig.AUTO_HP_ENABLED,AutoPotionsConfig.AUTO_HP_ITEM_IDS,p.getCurrentHp(),p.getMaxHp(),AutoPotionsConfig.AUTO_HP_PERCENTAGE,"HP",p.Effects.getBuffInfoByAbnormalType(AbnormalType.HP_RECOVER)!=null);
        Try(AutoPotionsConfig.AUTO_CP_ENABLED,AutoPotionsConfig.AUTO_CP_ITEM_IDS,p.getCurrentCp(),p.getMaxCp(),AutoPotionsConfig.AUTO_CP_PERCENTAGE,"CP");
        Try(AutoPotionsConfig.AUTO_MP_ENABLED,AutoPotionsConfig.AUTO_MP_ITEM_IDS,p.getCurrentMp(),p.getMaxMp(),AutoPotionsConfig.AUTO_MP_PERCENTAGE,"MP");
        if(!any)p.sendMessage("Auto potion: You are out of potions!");
    }
}
