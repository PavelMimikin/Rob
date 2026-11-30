using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	internal interface ISampleRandHelper
	{
		double GenerateSampleRand(string traceId);
	}
}
