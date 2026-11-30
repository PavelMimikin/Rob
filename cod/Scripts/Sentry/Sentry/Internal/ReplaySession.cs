using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	internal class ReplaySession : IReplaySession
	{
		[Nullable(1)]
		public static readonly IReplaySession Instance;

		public SentryId? ActiveReplayId
		{
			get
			{
				return null;
			}
		}

		private ReplaySession()
		{
		}
	}
}
