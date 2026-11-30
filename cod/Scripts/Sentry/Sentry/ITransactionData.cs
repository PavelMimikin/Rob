using System.Runtime.CompilerServices;
using Sentry.Protocol;

namespace Sentry
{
	public interface ITransactionData : ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike
	{
		[Nullable(2)]
		string Platform
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}
	}
}
