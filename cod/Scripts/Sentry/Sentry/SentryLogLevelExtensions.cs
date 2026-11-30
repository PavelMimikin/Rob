using System;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;

namespace Sentry
{
	[NullableContext(2)]
	[Nullable(0)]
	internal static class SentryLogLevelExtensions
	{
		internal static ValueTuple<string, int?> ToSeverityTextAndOptionalSeverityNumber(this SentryLogLevel level, IDiagnosticLogger logger)
		{
			return default(ValueTuple<string, int?>);
		}

		internal static SentryLogLevel FromValue(int value, IDiagnosticLogger logger)
		{
			return (SentryLogLevel)0;
		}
	}
}
