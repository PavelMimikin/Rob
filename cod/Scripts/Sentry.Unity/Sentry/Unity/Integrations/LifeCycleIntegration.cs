using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentry.Integrations;

namespace Sentry.Unity.Integrations
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class LifeCycleIntegration : ISdkIntegration
	{
		private static readonly Dictionary<string, string> ForegroundData;

		private static readonly Dictionary<string, string> BackgroundData;

		[Nullable(2)]
		private IHub _hub;

		private SentryUnityOptions _options;

		private readonly SentryMonoBehaviour _sentryMonoBehaviour;

		private readonly IApplication _application;

		public LifeCycleIntegration(SentryMonoBehaviour sentryMonoBehaviour, [Nullable(2)] IApplication application = null)
		{
		}

		public void Register(IHub hub, SentryOptions sentryOptions)
		{
		}

		private void OnQuitting()
		{
		}
	}
}
