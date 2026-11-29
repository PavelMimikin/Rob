using System.Collections.Generic;
using Sentry.Integrations;

namespace Sentry.Unity.Integrations;

internal class LifeCycleIntegration : ISdkIntegration
{
	private static readonly Dictionary<string, string> ForegroundData;

	private static readonly Dictionary<string, string> BackgroundData;

	private IHub? _hub;

	private SentryUnityOptions _options;

	private readonly SentryMonoBehaviour _sentryMonoBehaviour;

	private readonly IApplication _application;

	public LifeCycleIntegration(SentryMonoBehaviour sentryMonoBehaviour, IApplication? application = null)
	{
	}

	public void Register(IHub hub, SentryOptions sentryOptions)
	{
	}

	private void OnQuitting()
	{
	}
}
