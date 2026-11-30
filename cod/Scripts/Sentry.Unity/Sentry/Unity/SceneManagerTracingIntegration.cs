using System.Runtime.CompilerServices;
using Sentry.Integrations;

namespace Sentry.Unity
{
	internal class SceneManagerTracingIntegration : ISdkIntegration
	{
		[NullableContext(1)]
		public void Register(IHub hub, SentryOptions sentryOptions)
		{
		}
	}
}
