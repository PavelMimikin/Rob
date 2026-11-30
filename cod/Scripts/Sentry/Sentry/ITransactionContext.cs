using System.Runtime.CompilerServices;
using Sentry.Protocol;

namespace Sentry
{
	[NullableContext(1)]
	public interface ITransactionContext : ITraceContext
	{
		string Name { get; }

		bool? IsParentSampled { get; }

		TransactionNameSource NameSource { get; }
	}
}
