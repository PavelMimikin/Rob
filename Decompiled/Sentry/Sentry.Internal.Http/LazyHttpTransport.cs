using System;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Extensibility;
using Sentry.Protocol.Envelopes;

namespace Sentry.Internal.Http;

internal class LazyHttpTransport : ITransport
{
	private readonly Lazy<HttpTransport> _httpTransport;

	public LazyHttpTransport(SentryOptions options, BackpressureMonitor? backpressureMonitor)
	{
	}

	public Task SendEnvelopeAsync(Envelope envelope, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}
}
