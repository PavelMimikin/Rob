using System.Text.RegularExpressions;

namespace Sentry.PlatformAbstractions;

internal static class RuntimeInfo
{
	private static readonly Regex RuntimeParseRegex;

	internal static SentryRuntime GetRuntime()
	{
		return null;
	}

	internal static SentryRuntime WithAdditionalProperties(this SentryRuntime runtime)
	{
		return null;
	}

	internal static SentryRuntime? Parse(string? rawRuntimeDescription, string? name = null)
	{
		return null;
	}

	private static string GetNetCoreVersion(SentryRuntime runtime)
	{
		return null;
	}

	private static SentryRuntime? GetFromRuntimeInformation()
	{
		return null;
	}

	private static SentryRuntime? GetFromMonoRuntime()
	{
		return null;
	}

	private static SentryRuntime GetFromEnvironmentVariable()
	{
		return null;
	}
}
