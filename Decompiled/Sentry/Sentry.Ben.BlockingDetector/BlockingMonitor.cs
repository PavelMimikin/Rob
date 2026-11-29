using System;

namespace Sentry.Ben.BlockingDetector;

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

	private static bool ShouldSkipFrame(string? frameInfo)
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
