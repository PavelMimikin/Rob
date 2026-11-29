using Sentry.Extensibility;

namespace Sentry.Internal;

internal class SdkComposer
{
	private readonly SentryOptions _options;

	private readonly BackpressureMonitor? _backpressureMonitor;

	public SdkComposer(SentryOptions options, BackpressureMonitor? backpressureMonitor)
	{
	}

	private ITransport CreateTransport()
	{
		return null;
	}

	public IBackgroundWorker CreateBackgroundWorker()
	{
		return null;
	}
}
