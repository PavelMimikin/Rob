namespace Sentry.Internal;

internal class InstallationIdHelper
{
	private readonly object _installationIdLock;

	private string? _installationId;

	public InstallationIdHelper(SentryOptions options)
	{
	}

	public string? TryGetInstallationId()
	{
		return null;
	}

	private string? TryGetPersistentInstallationId()
	{
		return null;
	}

	private string? TryGetHardwareInstallationId()
	{
		return null;
	}

	internal static string GetMachineNameInstallationId()
	{
		return null;
	}
}
