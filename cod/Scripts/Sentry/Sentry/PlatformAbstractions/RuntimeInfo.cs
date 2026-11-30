using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace Sentry.PlatformAbstractions
{
	[NullableContext(1)]
	[Nullable(0)]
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

		[NullableContext(2)]
		internal static SentryRuntime Parse(string rawRuntimeDescription, string name = null)
		{
			return null;
		}

		private static string GetNetCoreVersion(SentryRuntime runtime)
		{
			return null;
		}

		[NullableContext(2)]
		private static SentryRuntime GetFromRuntimeInformation()
		{
			return null;
		}

		[NullableContext(2)]
		private static SentryRuntime GetFromMonoRuntime()
		{
			return null;
		}

		private static SentryRuntime GetFromEnvironmentVariable()
		{
			return null;
		}
	}
}
