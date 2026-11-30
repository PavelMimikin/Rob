using System.Runtime.CompilerServices;
using System.Threading;

namespace Sentry.Internal
{
	[NullableContext(1)]
	internal interface ITransactionProfilerFactory
	{
		ITransactionProfiler Start(ITransactionTracer transaction, CancellationToken cancellationToken);
	}
}
