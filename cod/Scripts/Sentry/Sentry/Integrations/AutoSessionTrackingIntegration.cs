using System.Runtime.CompilerServices;

namespace Sentry.Integrations
{
	internal class AutoSessionTrackingIntegration : ISdkIntegration
	{
		[NullableContext(1)]
		public void Register(IHub hub, SentryOptions options)
		{
		}
	}
}
