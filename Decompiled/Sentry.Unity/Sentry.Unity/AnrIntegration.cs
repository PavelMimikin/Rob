using Sentry.Integrations;

namespace Sentry.Unity;

internal class AnrIntegration : ISdkIntegration
{
	private static readonly object Lock;

	private static AnrWatchDog? Watchdog;

	private readonly SentryMonoBehaviour _monoBehaviour;

	public AnrIntegration(SentryMonoBehaviour monoBehaviour)
	{
	}

	public void Register(IHub hub, SentryOptions sentryOptions)
	{
	}
}
