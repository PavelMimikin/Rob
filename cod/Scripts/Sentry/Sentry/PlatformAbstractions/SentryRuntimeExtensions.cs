using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Sentry.PlatformAbstractions
{
	[NullableContext(1)]
	[Nullable(0)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class SentryRuntimeExtensions
	{
		public static bool IsNetFx(this SentryRuntime runtime)
		{
			return false;
		}

		public static bool IsNetCore(this SentryRuntime runtime)
		{
			return false;
		}

		public static bool IsMono(this SentryRuntime runtime)
		{
			return false;
		}

		internal static bool IsBrowserWasm(this SentryRuntime runtime)
		{
			return false;
		}

		private static bool StartsWith([Nullable(2)] this SentryRuntime runtime, string runtimeName)
		{
			return false;
		}
	}
}
