using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	internal static class SampleRandHelper
	{
		[NullableContext(1)]
		internal static double GenerateSampleRand(string traceId)
		{
			return 0.0;
		}

		internal static bool IsSampled(double sampleRand, double rate)
		{
			return false;
		}
	}
}
