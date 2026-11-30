using System.Runtime.CompilerServices;

namespace Sentry.Internal.OpenTelemetry
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class OtelStatusTags
	{
		public const string UnsetStatusCodeTagValue = "UNSET";

		public const string OkStatusCodeTagValue = "OK";

		public const string ErrorStatusCodeTagValue = "ERROR";
	}
}
