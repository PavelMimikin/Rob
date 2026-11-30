using System;

namespace Sentry.Internal
{
	internal class SystemGCImplementation : IGCImplementation
	{
		public long TotalAvailableMemoryBytes
		{
			get
			{
				return 0L;
			}
		}

		public void RegisterForFullGCNotification(int maxGenerationThreshold, int largeObjectHeapThreshold)
		{
		}

		public GCNotificationStatus WaitForFullGCComplete(TimeSpan timeout)
		{
			return GCNotificationStatus.Succeeded;
		}

		public void CancelFullGCNotification()
		{
		}
	}
}
