using Sentry.Integrations;

namespace Sentry.Unity.Integrations;

internal sealed class TraceGenerationIntegration : ISdkIntegration
{
	private readonly ISceneManager _sceneManager;

	private readonly ISentryMonoBehaviour _sentryMonoBehaviour;

	public TraceGenerationIntegration(SentryMonoBehaviour sentryMonoBehaviour)
	{
	}

	internal TraceGenerationIntegration(ISentryMonoBehaviour sentryMonoBehaviour, ISceneManager sceneManager)
	{
	}

	public void Register(IHub hub, SentryOptions sentryOptions)
	{
	}
}
