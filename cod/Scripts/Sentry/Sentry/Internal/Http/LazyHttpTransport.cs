using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Extensibility;
using Sentry.Protocol.Envelopes;

namespace Sentry.Internal.Http
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class LazyHttpTransport : ITransport
	{
		private readonly Lazy<HttpTransport> _httpTransport;

		public LazyHttpTransport(SentryOptions options, [Nullable(2)] BackpressureMonitor backpressureMonitor)
		{
		}

		public Task SendEnvelopeAsync(Envelope envelope, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}
	}
}
