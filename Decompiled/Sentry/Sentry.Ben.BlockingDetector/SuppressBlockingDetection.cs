using System;

namespace Sentry.Ben.BlockingDetector;

public class SuppressBlockingDetection : IDisposable
{
	internal readonly ITaskBlockingListenerState _listener;

	internal readonly DetectBlockingSynchronizationContext? _context;

	public SuppressBlockingDetection()
	{
	}

	internal SuppressBlockingDetection(DetectBlockingSynchronizationContext? context, ITaskBlockingListenerState listener)
	{
	}

	public void Dispose()
	{
	}
}
