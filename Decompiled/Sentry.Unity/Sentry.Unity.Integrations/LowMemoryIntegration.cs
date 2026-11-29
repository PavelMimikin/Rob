using System.Collections.Generic;
using Sentry.Integrations;

namespace Sentry.Unity.Integrations;

internal class LowMemoryIntegration : ISdkIntegration
{
	private static readonly Dictionary<string, string> lowMemoryData;

	private IHub _hub;

	private IApplication _application;

	public LowMemoryIntegration(IApplication? application = null)
	{
	}

	public void Register(IHub hub, SentryOptions options)
	{
	}
}
