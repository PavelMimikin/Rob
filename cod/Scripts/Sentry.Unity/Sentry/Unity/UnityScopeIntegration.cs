using System.Runtime.CompilerServices;
using Sentry.Integrations;
using Sentry.Unity.Integrations;

namespace Sentry.Unity
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class UnityScopeIntegration : ISdkIntegration
	{
		private readonly IApplication _application;

		public UnityScopeIntegration(IApplication application)
		{
		}

		public void Register(IHub hub, SentryOptions options)
		{
		}
	}
}
