using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[DebuggerStepThrough]
	internal class SampleRandHelperAdapter : ISampleRandHelper
	{
		[NullableContext(1)]
		[DebuggerStepThrough]
		public double GenerateSampleRand(string traceId)
		{
			return 0.0;
		}
	}
}
