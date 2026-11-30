using System.Runtime.CompilerServices;

namespace Sentry.Integrations
{
	internal class GlobalRootScopeIntegration : ISdkIntegration
	{
		[NullableContext(1)]
		public void Register(IHub hub, SentryOptions options)
		{
		}
	}
}
