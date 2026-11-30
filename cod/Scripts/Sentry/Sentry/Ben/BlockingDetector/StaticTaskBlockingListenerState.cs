using System;

namespace Sentry.Ben.BlockingDetector
{
	internal class StaticTaskBlockingListenerState : ITaskBlockingListenerState
	{
		[ThreadStatic]
		private static int SuppressionCount;

		public void Suppress()
		{
		}

		public bool IsSuppressed()
		{
			return false;
		}

		public void Restore()
		{
		}
	}
}
