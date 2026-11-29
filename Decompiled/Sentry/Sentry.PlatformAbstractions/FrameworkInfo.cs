using System.Collections.Generic;

namespace Sentry.PlatformAbstractions;

public static class FrameworkInfo
{
	public static IReadOnlyDictionary<int, string> NetFxReleaseVersionMap { get; }

	public static FrameworkInstallation? GetLatest(int clr)
	{
		return null;
	}

	public static IEnumerable<FrameworkInstallation> GetInstallations()
	{
		return null;
	}
}
