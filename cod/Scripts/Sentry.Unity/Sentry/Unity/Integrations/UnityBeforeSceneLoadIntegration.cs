using System.Runtime.CompilerServices;
using Sentry.Integrations;

namespace Sentry.Unity.Integrations
{
	internal sealed class UnityBeforeSceneLoadIntegration : ISdkIntegration
	{
		[Nullable(1)]
		private readonly IApplication _application;

		[NullableContext(2)]
		public UnityBeforeSceneLoadIntegration(IApplication application = null)
		{
		}

		[NullableContext(1)]
		public void Register(IHub hub, SentryOptions options)
		{
		}
	}
}
