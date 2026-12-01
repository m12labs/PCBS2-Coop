using PCBS2Coop.Network;

/// <summary>The HUD's message queue, chip words, refusal wording and icons (0.113).</summary>
internal static class HudTests
{
    public static void Run(Checker t)
    {
        t.Section("HUD: messages");
        var q = new HudQueue();
        q.Post("One", HudKind.Info, 6, 0);
        t.Check(q.Toast(1)?.Text == "One" && q.Crosshair(1) == null, "a message shows as the toast, not under the crosshair");
        q.Post("Client is installing a part here", HudKind.Busy, HudQueue.BusySeconds, 1);
        t.Check(q.Toast(1)?.Text == "One" && q.Crosshair(1)?.Kind == HudKind.Busy, "a busy message shows under the crosshair and leaves the toast alone");
        q.Post("Client is installing a part here", HudKind.Busy, HudQueue.BusySeconds, 4);
        t.Check(q.Crosshair(7.5f) != null && q.Crosshair(8.1f) == null && q.Waiting == 0, "a repeated busy message restarts its timer and never stacks");
        q.Post("One", HudKind.Info, 6, 5.5f);
        t.Check(q.Toast(11)?.Text == "One" && q.Waiting == 0 && q.Toast(11.6f) == null, "a repeated toast restarts its timer and never stacks");

        q = new HudQueue();
        q.Post("Placing your order", HudKind.Info, 6, 0);
        q.Post("Order placed", HudKind.Done, 6, 0.4f);
        q.Post("Order placed", HudKind.Done, 6, 0.5f);
        t.Check(q.Toast(1)?.Text == "Placing your order" && q.Waiting == 1, "a second message waits; its repeat doesn't queue again");
        t.Check(q.Toast(1.6f)?.Text == "Order placed" && q.Toast(7)?.Text == "Order placed" && q.Toast(7.7f) == null, "the shown message gives way after a moment and the next gets its own full time");

        q = new HudQueue();
        q.Post("Shown", HudKind.Info, 6, 0);
        foreach (var i in Enumerable.Range(1, 5)) q.Post("Wait " + i, HudKind.Info, 6, 0);
        q.Post("It failed", HudKind.Failed, 8, 0);
        t.Check(q.Waiting == HudQueue.MaxWaiting, "the queue stays short");
        t.Check(q.Toast(1.6f)?.Text == "It failed", "a failure goes first and survives a full queue");
        t.Check(q.Toast(5)?.Text == "It failed" && q.Toast(9.7f)?.Text.StartsWith("Wait") == true, "a failure keeps its whole time");
        t.Check(q.Recent.Count == HudQueue.MaxRecent && q.Recent[^1].Text == "It failed", "the latest messages are kept, newest last");
        q.Post(" ", HudKind.Info, 6, 20); q.Post(null, HudKind.Failed, 6, 20);
        t.Check(q.Recent[^1].Text == "It failed", "an empty message is nothing");
        q.Clear();
        t.Check(q.Toast(10) == null && q.Recent.Count == 0 && q.Waiting == 0, "a new session starts empty");
        q.Post("Fade", HudKind.Info, 6, 0);
        t.Check(q.ToastAlpha(0) == 1 && q.ToastAlpha(5.7f) is > 0 and < 1 && q.ToastAlpha(7) == 0, "a message fades out at its end");

        t.Section("HUD: chip");
        HudChip Host(bool world = true, bool joined = true, GuestState g = GuestState.InWorld, bool sending = false, bool sync = false, bool oos = false) =>
            HudChip.Of(true, world, joined, g, sending, sync, oos);
        t.Check(Host() == new HudChip("Client", HudTone.Connected), "host: the client is in the world");
        t.Check(Host(world: false).Text == "Loading world" && Host(joined: false) == new HudChip("Waiting for Client", HudTone.Waiting), "host: loading, then waiting");
        t.Check(Host(g: GuestState.Loading).Text == "Client is loading" && Host(g: GuestState.Connected).Text == "Client is joining" &&
                Host(g: GuestState.Connected, sending: true).Text == "Sending world", "host: a joining client");
        t.Check(HudChip.Of(false, false, true, GuestState.InWorld, false, false, false).Text == "Host" &&
                HudChip.Of(false, false, true, GuestState.Loading, false, false, false) == new HudChip("Loading world", HudTone.Working), "client: in the world or loading it");
        t.Check(Host(oos: true) == new HudChip("Out of sync", HudTone.OutOfSync) && Host(oos: true, sync: true).Text == "Syncing", "out of sync shows until a sync runs");

        t.Section("HUD: refusals");
        (string Text, HudKind Kind) R(string why, bool host = false, string? doing = "installing a part here") => HudWording.Refusal(why, host, doing);
        t.Check(R("component edit: The other player is changing a part of that PC.") == ("Host is installing a part here", HudKind.Busy), "who is busy and with what, without the handler's name");
        t.Check(R("PC is in use or has a pending operation.", host: true, doing: "working on this PC") == ("Client is working on this PC", HudKind.Busy), "a busy PC names the other player");
        t.Check(R("PC is in use or has a pending operation.", doing: null) == ("One moment, still finishing.", HudKind.Refused), "a PC only this player holds isn't blamed on the other");
        t.Check(R("tool bench: Someone is using the delidding table.") == ("Host is using the delidding table", HudKind.Busy), "a tool table names the other player");
        t.Check(R(WorkshopWorld.Busy, host: true) == ("Client is decorating the workshop", HudKind.Busy), "decorating names the other player");
        t.Check(R("Someone is working on that job's PC: PC is in use or has a pending operation.").Text == "Someone is still working on that job's PC.", "a job's PC in use blames nobody");
        t.Check(R("The other player is working at that workstation.") == ("Host is working at this bench", HudKind.Busy), "a workstation in use");
        t.Check(R("case-panel: That panel is missing on the host's game.") == ("Still loading on the host. Try again.", HudKind.Refused), "something the host hasn't loaded");
        t.Check(R("That panel is missing on the host's game.", host: true).Text == "Still loading. Try again in a moment.", "the host isn't told about 'the host'");
        t.Check(R("The shared world isn't ready on this game yet.").Text == "Still loading. Try again in a moment.", "this game isn't ready");
        t.Check(R("Your previous change is still finishing.") == ("One moment, still finishing.", HudKind.Refused), "an earlier change is finishing");
        t.Check(R("That slot was just filled.") == ("Host just changed that", HudKind.Busy), "a change that came first");
        t.Check(R("Not connected to the host's world.") == ("Not connected.", HudKind.Failed), "not connected");
        t.Check(R("Host check failed: Object reference not set.") == ("That didn't work. Try again.", HudKind.Failed) && R("").Kind == HudKind.Failed, "internal errors stay in the log");
        t.Check(R("The host's game shows that slot filled.").Text.Contains("/sync"), "two games that differ: say how to fix it");
        t.Check(R("Unplug the cables connected to that panel first.") == ("Unplug the cables connected to that panel first.", HudKind.Refused), "advice the player can use stays");
        t.Check(R("day: put down the PC you're carrying first.").Text == "Put down the PC you're carrying first.", "a reason becomes a sentence");
        t.Check(R("Screw-held covers aren't shared in co-op yet.").Text == "Screw-held covers aren't shared in co-op yet.", "'not shared in co-op' isn't 'still loading'");
        t.Check(R("The other player is already handling that e-mail.") == ("Host is already handling that e-mail.", HudKind.Refused), "'the other player' becomes their label");
        t.Check(HudWording.Clean("The PC can't be read: bad data") == "The PC can't be read: bad data", "only a handler's name is dropped from the front");

        t.Section("HUD: who is doing what");
        var objects = new ObjectWorld(); var activity = new ActivityWorld(objects);
        t.Check(HudWording.Doing(ActorSlot.Guest, activity, null) == null, "nobody there");

        t.Section("HUD: icons");
        foreach (var icon in Enum.GetValues<HudIcon>())
        {
            var a = HudIcons.Coverage(icon, 48);
            var part = a.Sum() / a.Length;
            t.Check(a.Length == 48 * 48 && a.All(v => v is >= 0 and <= 1) && part is > 0.1f and < 0.99f, $"{icon} draws something ({part:P0})");
        }
    }
}
