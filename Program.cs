using System.Text.Json;
if(args is ["game-test"]){await GameplayChecks.Run();return;}
if(args is ["world-overlap"]){WorldChecks.Overlap();return;}
if(args is ["world-fuzz",var shard,var shards]){Environment.ExitCode=WorldFuzz.Run(int.Parse(shard),int.Parse(shards),true)==0?0:1;return;}
if(args is ["world-test",var only]){Environment.ExitCode=WorldPortChecks.Run(0,1,only)==0?0:1;return;}
if(args is ["world-test",var share,var shares]){Environment.ExitCode=WorldPortChecks.Run(int.Parse(share),int.Parse(shares))==0?0:1;return;}
if(args is ["world-smoke"]){WorldChecks.Smoke();return;}
if(args is ["catalog"]){Console.WriteLine($"{Zone.Types.Count} templates, {Zone.Count} spawns including {Zone.MinionCount} minions, {Zone.GroupCount} active groups, {Zone.Skipped} skipped, {HighFiveQuests.Quest.All.Length} quests");return;}
if(args is ["integration-host",var folder])
{
    var testRealm=new Realm(folder);
    Adventure.Instant=Environment.GetEnvironmentVariable("HF_WALK")!="1";
    var testPassword=Console.ReadLine() ?? "";
    if (!File.Exists(Path.Combine(folder,"accounts.json")) && (!testRealm.Add("tester",testPassword)||!testRealm.Add("second",testPassword)||!testRealm.Add("thirdx",testPassword)||!testRealm.Add("fourth",testPassword)))
        throw new InvalidDataException("Missing test password");
    using var cancel=new CancellationTokenSource();
    var running=new Server(testRealm,0,0).Run(cancel.Token);
    await Console.In.ReadLineAsync();
    cancel.Cancel();
    await running;
    return;
}
if(args.Length==0)
{
    Console.WriteLine("High Five local server | 1. Create account  2. Start  3. Run checks  4. Change password  0. Exit");
    switch(Console.ReadLine())
    {
        case "1":args=["account"];break;
        case "2":args=["serve"];break;
        case "3":args=["test"];break;
        case "4":args=["password"];break;
        default:return;
    }
}
if(args is ["account"] or ["password"])
{
    Console.Write("Account name (3-14 letters, digits or underscore): ");
    args=[args[0],Console.ReadLine()??""];
}
if(args is ["serve"] or ["account",_] or ["password",_] or ["gm",_,_])
{
    var dataDir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"MobiusHighFiveLocal");
    Directory.CreateDirectory(dataDir);
    FileStream dataLock;
    try {dataLock=File.Open(Path.Combine(dataDir,"server.lock"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);}
    catch(IOException)
    {
        Console.Error.WriteLine("Data folder locked. Stop the running server before editing accounts.");
        Environment.ExitCode=1;
        return;
    }
    using var lease=dataLock;
    var realm=new Realm(dataDir);
    Console.WriteLine($"Data {dataDir}");
    if(args.Length==3)
    {
        // The first member of the staff cannot be named inside the game.
        bool named=int.TryParse(args[2],out int rank)&&realm.Promote(args[1],rank);
        Console.WriteLine(named?$"{args[1]} now has access level {rank}.":"No such character or access level. Levels are listed in Data/world/config/AccessLevels.xml.");
        Environment.ExitCode=named?0:1;return;
    }
    if(args.Length==2)
    {
        static string Ask(string prompt)
        {
            Console.Write(prompt);
            if(Console.IsInputRedirected)return Console.ReadLine()??"";
            string typed="";
            while(true)
            {
                var k=Console.ReadKey(true);
                if(k.Key==ConsoleKey.Enter)return typed;
                if(k.Key==ConsoleKey.Backspace){if(typed.Length>0)typed=typed[..^1];}
                else if(!char.IsControl(k.KeyChar))typed+=k.KeyChar;
            }
        }
        bool change=args[0]=="password";
        if(change&&!realm.HasAccount(args[1])){Console.WriteLine("No such account.");Environment.ExitCode=1;return;}
        string password=Ask("New password (8-16 printable ASCII characters, no spaces): ");
        if(change)
        {
            // Nothing typed is shown, so a slip would lock the owner out.
            if(Ask("\nType it again: ")!=password){Console.WriteLine("\nThe two passwords differ. Nothing was changed.");Environment.ExitCode=1;return;}
            string? backup=realm.ChangePassword(args[1],password);
            Console.WriteLine(backup==null?"\nInvalid password. Nothing was changed.":$"\nPassword changed. Previous file kept as {backup}");
            Environment.ExitCode=backup==null?1:0;
            return;
        }
        bool ok=realm.Add(args[1],password);
        Console.WriteLine(ok?"\nCreated":"\nInvalid credentials or duplicate name.");
        Environment.ExitCode=ok?0:1;
        return;
    }
    if(SkillLog.On)Console.WriteLine($"Skill log {SkillLog.Destination}");
    using var shutdown=new CancellationTokenSource();
    Console.CancelKeyPress+=(_,e)=>{e.Cancel=true;shutdown.Cancel();};
    Console.WriteLine("Use Ctrl+C to stop. This server accepts local connections only.");
    try { await new Server(realm).Run(shutdown.Token); }
    catch(System.Net.Sockets.SocketException ex)
    {
        Console.Error.WriteLine($"Cannot listen on 2106 or 7777 ({ex.SocketErrorCode}).");
        Environment.ExitCode=1;
    }
    return;
}
var path = PlayerData.Folder;
var data = new PlayerData(path);
if (args is ["test"])
{
    int tests = 0;
    void Check(bool ok, string label)
    {
        if (!ok) throw new InvalidDataException(label);
        tests++;
    }
    Check(data.MaxLevel == 85 && data.MaxPetLevel == 85, "cap");
    Check(data.ExpForLevel(86) == 16890558728L, "64 bit");
    Check(data.PercentLost(2) == 9.875 && data.KarmaModifier(90) == 35.25374225, "loss");
    Check(data.Classes[2].Parent == 1 && data.Gear(0).First() == new Equipment(2369,1,true), "fighter");
    Check(data.ShortcutDefinitions(10).Count() > data.ShortcutDefinitions(0).Count(), "shortcuts");
    for (int i=1; i<=85; i++)
    {
        Check(data.LevelForExp(data.ExpForLevel(i)) == i, $"level {i}");
        Check(data.LevelForExp(data.ExpForLevel(i+1)-1) == i, $"end {i}");
    }
    var capped = new PlayerData(path, 40);
    Check(capped.MaxLevel == 40 && capped.MaxPetLevel == 41 && capped.ExpForLevel(85)==data.ExpForLevel(41),"custom cap");
    Check(Convert.ToHexString(Packets.Revive(0x12345678)) == "0178563412", "revive");
    Check(Network.CanDispatch([1],State.IN_GAME) && !Network.CanDispatch([1],State.CONNECTED),"attack");
    Check(!Network.CanDispatch([0xD0,0], State.IN_GAME),"truncated");
    Check(Network.CanDispatch([0xD0,0x96,0], State.CONNECTED),"extended");
    foreach (var packet in Enum.GetValues<ServerPackets>())
    {
        using var ms = new MemoryStream();
        using var writer = new BinaryWriter(ms);
        writer.WriteId(packet);
        int id = (int)packet;
        Check(ms.Length == (id > 255 ? 3 : 1) && ms.ToArray().SequenceEqual(BitConverter.GetBytes(id).Take((int)ms.Length)),packet.ToString());
    }
    foreach (var method in typeof(Packets).GetMethods(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public))
    {
        var input = method.GetParameters().Select(p => p.ParameterType == typeof(string) ? "Test" : Activator.CreateInstance(p.ParameterType)).ToArray();
        Check(method.Invoke(null,input) is byte[] {Length: >0},method.Name);
    }
    foreach (var type in new[]{typeof(SystemMessageId),typeof(NpcStringId)})
    {
        var messages = JsonSerializer.Deserialize<Dictionary<int,string>>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Data","messages",type.Name+".json")))!;
        foreach(int id in Enum.GetValues(type)) Check(messages.ContainsKey(id),$"{type} {id}");
    }
    Check(Incoming.Decode(Convert.FromHexString("0178563412010000000200000003000000FF"), State.IN_GAME) is Incoming.AttackRequest(0x12345678,1,2,3,-1), "attack fields");
    Check(Convert.ToHexString(Packets.AskJoinAlly(1,"Đ"))=="BB0100000010010000","utf16");
    try { Incoming.Decode([1,2],State.IN_GAME); throw new Exception("truncation"); } catch (EndOfStreamException) { tests++; }
    var decoded = new HashSet<Type>();
    foreach (int opcode in Enumerable.Range(0,512))
    {
        byte[] bytes = new byte[2048];
        bytes[0] = opcode < 256 ? (byte)opcode : (byte)0xd0;
        if (opcode >= 256) bytes[1] = (byte)opcode;
        foreach (var state in Enum.GetValues<State>())
        {
            if (!Network.CanDispatch(bytes, state)) continue;
            try { decoded.Add(Incoming.Decode(bytes, state).GetType()); } catch (NotSupportedException) {}
            break;
        }
    }
    Check(decoded.Count == typeof(Incoming).GetNestedTypes().Length, $"decoders {decoded.Count}");
    Console.WriteLine($"PASS {tests} checks");
    return;
}
int classId = args.Length > 0 ? int.Parse(args[0]) : 0;
long xp = args.Length > 1 ? long.Parse(args[1]) : 0;
if (!data.Classes.TryGetValue(classId,out var info) || xp < 0)
{
    Console.Error.WriteLine("Expected a valid class ID and nonnegative XP.");
    Environment.ExitCode = 1;
    return;
}
int level = data.LevelForExp(xp);
Console.WriteLine(JsonSerializer.Serialize(new { Class=info, XP=xp, Level=level,
    NextLevelXP=level<data.MaxLevel ? data.ExpForLevel(level+1) : (long?)null,
    LossPercent=data.PercentLost(level), Karma=data.KarmaModifier(level),
    Equipment=data.Gear(classId), ShortcutDefinitions=data.ShortcutDefinitions(classId)
}, new JsonSerializerOptions { WriteIndented=true }));
