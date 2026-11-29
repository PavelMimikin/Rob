using System.Diagnostics;

namespace Sentry.Internal;

[DebuggerStepThrough]
internal class SampleRandHelperAdapter : ISampleRandHelper
{
	[DebuggerStepThrough]
	public double GenerateSampleRand(string traceId)
	{
		return 0.0;
	}
}
