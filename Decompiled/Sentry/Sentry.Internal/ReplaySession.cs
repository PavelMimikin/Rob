namespace Sentry.Internal;

internal class ReplaySession : IReplaySession
{
	public static readonly IReplaySession Instance;

	public SentryId? ActiveReplayId => null;

	private ReplaySession()
	{
	}
}
