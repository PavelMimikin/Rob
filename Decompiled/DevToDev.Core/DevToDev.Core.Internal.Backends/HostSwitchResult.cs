namespace DevToDev.Core.Internal.Backends;

internal readonly struct HostSwitchResult
{
	public HostSwitchResultKind Kind { get; } = HostSwitchResultKind.Switched;

	public string FailedHost { get; } = null;

	public string CurrentHost { get; } = null;

	private HostSwitchResult(HostSwitchResultKind kind, string failedHost, string currentHost)
	{
	}

	public static HostSwitchResult Switched(string failedHost, string nextHost)
	{
		return default;
	}

	public static HostSwitchResult AlreadySwitched(string currentHost)
	{
		return default;
	}

	public static HostSwitchResult Exhausted()
	{
		return default;
	}
}
