using System.Runtime.CompilerServices;
using Sentry.Extensibility;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class SdkComposer
	{
		private readonly SentryOptions _options;

		[Nullable(2)]
		private readonly BackpressureMonitor _backpressureMonitor;

		public SdkComposer(SentryOptions options, [Nullable(2)] BackpressureMonitor backpressureMonitor)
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
}
