namespace PCBS2Coop.Network;

public sealed class EosCredentials
{
    public string ProductId { get; init; } = "";
    public string SandboxId { get; init; } = "";
    public string DeploymentId { get; init; } = "";
    public string ClientId { get; init; } = "";
    public string ClientSecret { get; init; } = "";
    public bool EnableEpicFriends { get; init; }

    public bool Complete => !string.IsNullOrWhiteSpace(ProductId) && !string.IsNullOrWhiteSpace(SandboxId) &&
        !string.IsNullOrWhiteSpace(DeploymentId) && !string.IsNullOrWhiteSpace(ClientId) && !string.IsNullOrWhiteSpace(ClientSecret);
}

/// <summary>EOS owns lobby lookup and peer connectivity. Callbacks run from Poll on the caller's thread.</summary>
public interface IEosService : IDisposable
{
    bool Busy { get; }
    string? JoinCode { get; }
    event Action<string>? Failed;
    event Action<string>? InviteAccepted;
    void Poll();
    void BeginHost(Action<ISessionTransport?, string?> completed);
    void BeginJoin(string code, Action<ISessionTransport?, string?> completed);
    void SetHostReady(bool ready);
    void ShowFriends(Action<string?> completed);
    void Cancel();
}
