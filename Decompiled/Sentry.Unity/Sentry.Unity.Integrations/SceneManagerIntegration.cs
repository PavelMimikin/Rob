using Sentry.Integrations;

namespace Sentry.Unity.Integrations;

internal class SceneManagerIntegration : ISdkIntegration
{
	private readonly ISceneManager _sceneManager;

	public SceneManagerIntegration()
	{
	}

	internal SceneManagerIntegration(ISceneManager sceneManager)
	{
	}

	public void Register(IHub hub, SentryOptions options)
	{
	}
}
