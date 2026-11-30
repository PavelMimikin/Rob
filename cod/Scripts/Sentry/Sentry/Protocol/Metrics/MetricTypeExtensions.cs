using System.Runtime.CompilerServices;

namespace Sentry.Protocol.Metrics
{
	internal static class MetricTypeExtensions
	{
		[NullableContext(1)]
		internal static string ToStatsdType(this MetricType type)
		{
			return null;
		}
	}
}
