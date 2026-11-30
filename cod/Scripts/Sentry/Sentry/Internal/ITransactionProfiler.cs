using System.Runtime.CompilerServices;
using Sentry.Protocol.Envelopes;

namespace Sentry.Internal
{
	[NullableContext(1)]
	internal interface ITransactionProfiler
	{
		void Finish();

		ISerializable Collect(SentryTransaction transaction);
	}
}
