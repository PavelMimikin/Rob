using System;
using System.Threading;
using System.Threading.Tasks;

namespace Sentry.Internal;

internal sealed class GarbageCollectionMonitor
{
	private const int MaxGenerationThreshold = 10;

	private const int LargeObjectHeapThreshold = 10;

	public static Task Start(Action onGarbageCollected, CancellationToken cancellationToken, IGCImplementation? gc = null)
	{
		return null;
	}

	private static void MonitorGarbageCollection(Action onGarbageCollected, CancellationToken cancellationToken, IGCImplementation? gc = null)
	{
	}
}
