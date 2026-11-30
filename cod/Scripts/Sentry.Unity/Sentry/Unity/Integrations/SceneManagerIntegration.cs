using System.Runtime.CompilerServices;
using Sentry.Integrations;

namespace Sentry.Unity.Integrations
{
	[NullableContext(1)]
	[Nullable(0)]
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
}
