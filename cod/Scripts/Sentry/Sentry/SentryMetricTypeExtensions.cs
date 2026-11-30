using System.Runtime.CompilerServices;
using Sentry.Extensibility;

namespace Sentry
{
	internal static class SentryMetricTypeExtensions
	{
		[NullableContext(1)]
		internal static string ToProtocolString(this SentryMetricType type, [Nullable(2)] IDiagnosticLogger logger)
		{
			return null;
		}
	}
}
