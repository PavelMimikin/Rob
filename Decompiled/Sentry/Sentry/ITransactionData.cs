using Sentry.Protocol;

namespace Sentry;

public interface ITransactionData : ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike
{
	string? Platform { get; set; }
}
