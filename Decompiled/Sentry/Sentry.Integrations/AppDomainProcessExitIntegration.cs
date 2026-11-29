using System;
using Sentry.Internal;

namespace Sentry.Integrations;

internal class AppDomainProcessExitIntegration : ISdkIntegration, IDisposable
{
	private readonly IAppDomain _appDomain;

	private IHub? _hub;

	private SentryOptions? _options;

	public AppDomainProcessExitIntegration(IAppDomain? appDomain = null)
	{
	}

	public void Register(IHub hub, SentryOptions options)
	{
	}

	internal void HandleProcessExit(object? sender, EventArgs e)
	{
	}

	public void Dispose()
	{
	}
}
