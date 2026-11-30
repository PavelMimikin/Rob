using System.Runtime.CompilerServices;
using Sentry.Integrations;

namespace Sentry.Unity
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class AnrIntegration : ISdkIntegration
	{
		private static readonly object Lock;

		[Nullable(2)]
		private static AnrWatchDog Watchdog;

		private readonly SentryMonoBehaviour _monoBehaviour;

		public AnrIntegration(SentryMonoBehaviour monoBehaviour)
		{
		}

		public void Register(IHub hub, SentryOptions sentryOptions)
		{
		}
	}
}
