namespace STS2Mobile.Platform;

/// <summary>Allows the phone's DNS and socket checks to resolve one bridge during its WSS handshake.</summary>
public sealed class SteamBridgeAccess : IDisposable
{
    // Mono can check the DNS result on a different thread from the game.
    private static SteamBridgeAccess? _connecting;
    private readonly string _host;

    private SteamBridgeAccess(string host) => _host = host;

    public static IDisposable Begin(string host)
    {
        if (ModLaunchSettings.Enabled)
            throw new InvalidOperationException("Turn mods off and restart before using Steam Bridge.");
        if (!HostNames.IsPlainDnsName(host))
            throw new ArgumentException("Enter a valid bridge host.", nameof(host));
        var access = new SteamBridgeAccess(host);
        if (Interlocked.CompareExchange(ref _connecting, access, null) != null)
            throw new InvalidOperationException("A bridge connection is already starting.");
        return access;
    }

    public static bool IsApprovedHost(string host) =>
        !ModLaunchSettings.Enabled && Volatile.Read(ref _connecting) is { } access &&
        access._host.Equals(host, StringComparison.OrdinalIgnoreCase);

    public void Dispose() => Interlocked.CompareExchange(ref _connecting, null, this);
}
