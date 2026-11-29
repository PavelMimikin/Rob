using System.Diagnostics.CodeAnalysis;
using Sentry.Extensibility;

namespace Sentry.Internal;

internal static class AotHelper
{
	internal const string AvoidAtRuntime = "Non-trimmable code is avoided at runtime";

	internal static bool IsTrimmed { get; }

	static AotHelper()
	{
	}

	[UnconditionalSuppressMessage("Trimming", "IL2026: RequiresUnreferencedCode", Justification = "Non-trimmable code is avoided at runtime")]
	internal static bool CheckIsTrimmed(IDiagnosticLogger? logger = null)
	{
		return false;
	}

	private static bool TryGetBoolean(string key, out bool value)
	{
		value = default;
		return false;
	}
}
