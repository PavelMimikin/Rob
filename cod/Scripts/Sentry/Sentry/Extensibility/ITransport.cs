using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Protocol.Envelopes;

namespace Sentry.Extensibility
{
	[NullableContext(1)]
	public interface ITransport
	{
		Task SendEnvelopeAsync(Envelope envelope, CancellationToken cancellationToken = default(CancellationToken));
	}
}
