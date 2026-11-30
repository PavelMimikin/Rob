using System;

namespace Sentry.Internal
{
	internal interface IGCImplementation
	{
		long TotalAvailableMemoryBytes { get; }

		void RegisterForFullGCNotification(int maxGenerationThreshold, int largeObjectHeapThreshold);

		GCNotificationStatus WaitForFullGCComplete(TimeSpan timeout);

		void CancelFullGCNotification();
	}
}
