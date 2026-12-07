using PCBS2Coop.Network;

internal static class FreebuildToolTests
{
    public static void Run(Checker t)
    {
        t.Section("Free Build tool switches");
        var link = new FakeLink();
        var host = new HashSet<string> { "AutoBuild" };
        var guest = new HashSet<string> { "AutoBuild" };
        var busy = false;
        var projections = 0;
        string? Check(ActorSlot actor, string tool) => tool is not ("AutoBuild" or "QuickCable") ? "Unknown Free Build tool." :
            busy ? "Finish the current PC edit first." : null;
        FreebuildToolWorld Handler(HashSet<string> tools) => new(Check, (tool, active) =>
        {
            projections++;
            if (active) tools.Add(tool); else tools.Remove(tool);
        });
        link.Host.Register(CommandTypes.FreebuildTool, Handler(host));
        link.Guest.Register(CommandTypes.FreebuildTool, Handler(guest));
        link.Host.BeginGeneration("Free Build tools");
        link.Join();

        link.Guest.Submit(CommandTypes.FreebuildTool, FreebuildToolWorld.Set("AutoBuild", false), out _);
        var request = link.ToHost[0];
        link.Flush(); FakeLink.Deliver(link.Host, request); link.Flush();
        t.Check(!host.Contains("AutoBuild") && !guest.Contains("AutoBuild") && projections == 2 && link.InStep,
            "a guest turns off Auto-Screw on both games and a duplicate request does not apply it twice");

        busy = true;
        link.Guest.Submit(CommandTypes.FreebuildTool, FreebuildToolWorld.Set("AutoBuild", true), out _);
        link.Flush();
        t.Check(link.GuestRejected.Last().Text.Contains("current PC edit") && !host.Contains("AutoBuild"),
            "a tool switch waits while a native edit is using the shared inventory");
        busy = false;

        link.Guest.Submit(CommandTypes.FreebuildTool, FreebuildToolWorld.Set("GPU_NVIDIA_11", true), out _);
        link.Flush();
        t.Check(link.GuestRejected.Last().Text.Contains("Unknown Free Build tool") && !host.Contains("GPU_NVIDIA_11"),
            "the tool menu command cannot add a regular part to inventory");

        link.MarkSnapshot();
        link.Host.Submit(CommandTypes.FreebuildTool, FreebuildToolWorld.Set("QuickCable", true), out _);
        link.Flush();
        t.Check(!guest.Contains("QuickCable") && link.Guest.Adopt(out _) && guest.Contains("QuickCable") && link.InStep,
            "a tool switch after the snapshot mark follows the native inventory when the guest is admitted");
    }
}
