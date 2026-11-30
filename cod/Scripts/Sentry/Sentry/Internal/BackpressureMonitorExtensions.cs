using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	internal static class BackpressureMonitorExtensions
	{
		[NullableContext(2)]
		internal static double GetDownsampleFactor(this BackpressureMonitor monitor)
		{
			return 0.0;
		}
	}
}
