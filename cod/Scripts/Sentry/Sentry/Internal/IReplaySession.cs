namespace Sentry.Internal
{
	internal interface IReplaySession
	{
		SentryId? ActiveReplayId { get; }
	}
}
