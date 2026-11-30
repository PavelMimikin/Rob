using System.Runtime.CompilerServices;

namespace Sentry.Internal.OpenTelemetry
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class OtelSpanAttributeConstants
	{
		public const string StatusCodeKey = "otel.status_code";

		public const string StatusDescriptionKey = "otel.status_description";

		public const string DatabaseStatementTypeKey = "db.statement_type";
	}
}
