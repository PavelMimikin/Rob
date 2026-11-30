using System;
using System.Runtime.CompilerServices;

namespace Sentry.Ben.BlockingDetector
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class BlockingMonitor : IBlockingMonitor
	{
		private readonly Func<IHub> _getHub;

		private readonly SentryOptions _options;

		internal readonly IRecursionTracker _recursionTracker;

		public BlockingMonitor(Func<IHub> getHub, SentryOptions options)
		{
		}

		internal BlockingMonitor(Func<IHub> getHub, SentryOptions options, IRecursionTracker recursionTracker)
		{
		}

		[NullableContext(2)]
		private static bool ShouldSkipFrame(string frameInfo)
		{
			return false;
		}

		public void BlockingStart(DetectionSource detectionSource)
		{
		}

		public void BlockingEnd()
		{
		}
	}
}
