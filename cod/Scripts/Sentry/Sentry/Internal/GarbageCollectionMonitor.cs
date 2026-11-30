using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class GarbageCollectionMonitor
	{
		private const int MaxGenerationThreshold = 10;

		private const int LargeObjectHeapThreshold = 10;

		public static Task Start(Action onGarbageCollected, CancellationToken cancellationToken, [Nullable(2)] IGCImplementation gc = null)
		{
			return null;
		}

		private static void MonitorGarbageCollection(Action onGarbageCollected, CancellationToken cancellationToken, [Nullable(2)] IGCImplementation gc = null)
		{
		}
	}
}
