using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Sentry.Protocol.Envelopes;

namespace Sentry.Extensibility
{
	[NullableContext(1)]
	public interface IBackgroundWorker
	{
		int QueuedItems { get; }

		bool EnqueueEnvelope(Envelope envelope);

		Task FlushAsync(TimeSpan timeout);
	}
}
