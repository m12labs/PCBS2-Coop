using PCBS2Coop;

/// <summary>The diagnostics zip's masking (src/PCBS2Coop.Diagnostics/Redactor.cs, compiled into this test too).</summary>
internal static class RedactorTests
{
    public static void Run(Checker t)
    {
        t.Section("Diagnostics: masking personal identifiers");
        var r = new Redactor();
        var player = Guid.Parse("1a2b3c4d-1111-2222-3333-444455556666");
        r.AddPlayer(player);
        r.Add("someuser", "user");

        var masked = r.Mask($"Joined 192.168.1.20:7777 and 192.168.1.20 again, 10.0.0.5 once; loopback 127.0.0.1 stays.");
        t.Check(!masked.Contains("192.168.1.20") && !masked.Contains("10.0.0.5"), "LAN addresses are masked");
        t.Check(masked.Contains("<ip-1>:7777 and <ip-1> again") && masked.Contains("<ip-2>"), "the same address keeps one alias, a new one gets the next");
        t.Check(masked.Contains("127.0.0.1"), "loopback stays readable");
        t.Check(r.Mask("PCBS2 Coop 0.103.0.0 loaded, Unity 6000.2.6f2") == "PCBS2 Coop 0.103.0.0 loaded, Unity 6000.2.6f2", "version numbers are not taken for addresses");
        t.Check(r.Mask("999.1.1.1") == "999.1.1.1", "numbers above 255 are not addresses");

        masked = r.Mask($"local player {player.ToString("N")[..8]}, config {player}, raw {player:N}");
        t.Check(!masked.Contains("1a2b3c4d") && masked.Split("<player-1>").Length == 4, "every written form of a known player ID gets the same alias");
        masked = r.Mask("admitted player 9f8e7d6c, player id 0badf00d");
        t.Check(masked == "admitted player <player-2>, player id <player-3>", "short player IDs in log lines are masked");
        t.Check(r.Mask("[Identity]\r\nPlayerId = 1a2b3c4d-0000-0000-0000-000000000000\r\n").Contains("PlayerId = <hidden>\r"), "the config's PlayerId value is hidden");

        masked = r.Mask("steam 76561198012345678 epic 0123456789abcdef0123456789ABCDEF");
        t.Check(masked == "steam <steam-id-1> epic <id-1>", "Steam IDs and 32-hex Epic IDs are masked");
        var sha = new string('a', 64);
        t.Check(r.Mask(sha) == sha && r.Mask("chain4B1B9C42ECBA2531") == "chain4B1B9C42ECBA2531", "longer hashes and chain hashes stay");

        masked = r.Mask(@"C:\Users\someuser\AppData\LocalLow\x and C:/Users/Other Name/Saves");
        t.Check(masked == @"C:\Users\<user>\AppData\LocalLow\x and C:/Users/<user>/Saves", "Windows user names in paths are masked");
        t.Check(r.Mask("someuser said hi; somebodyelse stays") == "<user-1> said hi; somebodyelse stays", "a known value is masked as a whole word only");
        t.Check(r.Mask("") == "" && r.Mask("nothing personal") == "nothing personal", "text without identifiers is unchanged");

        t.Section("Diagnostics: values that only look like IDs stay readable");
        var build = "0123456789abcdef0123456789abcdef";
        var run = "a4c4434584c84ee1bdf2f755b6cfdc82";
        t.Check(r.Mask($"game 0.1 ({build}), DLC []") == $"game 0.1 ({build}), DLC []", "the game build stays");
        t.Check(r.Mask($"hosting world 'A' (files 'A.binary', run {run}).") == $"hosting world 'A' (files 'A.binary', run {run}).", "a world's run ID stays");
        t.Check(r.Mask($"  at EOSSDKComponent.Awake () [0x00000] in <{build}>:0") == $"  at EOSSDKComponent.Awake () [0x00000] in <{build}>:0", "assembly IDs in stack traces stay");
        masked = r.Mask($"ProductId={build}, SandboxId={run}, DeploymentId={build} ProdUserID = fedcba9876543210fedcba9876543210");
        t.Check(masked.StartsWith($"ProductId={build}, SandboxId={run}, DeploymentId={build} ") && !masked.Contains("fedcba98"),
            "the game's Epic IDs stay while the player's Epic product user ID is masked");
        t.Check(r.Mask($"other {build}").EndsWith("<id-1>"), "the same hex value elsewhere is still masked");
        r.Keep("com.someuser.pcbs2coop");
        t.Check(r.Mask("Plugin GUID: com.someuser.pcbs2coop, user someuser") == "Plugin GUID: com.someuser.pcbs2coop, user <user-1>",
            "a kept value stays whole even where it contains a masked name");
    }
}
