using Sentry.Integrations;

namespace Sentry.Unity.Integrations;

internal sealed class UnityBeforeSceneLoadIntegration : ISdkIntegration
{
	private readonly IApplication _application;

	public UnityBeforeSceneLoadIntegration(IApplication? application = null)
	{
	}

	public void Register(IHub hub, SentryOptions options)
	{
	}
}
