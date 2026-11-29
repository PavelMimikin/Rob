using System;
using System.Runtime.ExceptionServices;
using Sentry.Internal;

namespace Sentry.Integrations;

internal class AppDomainUnhandledExceptionIntegration : ISdkIntegration
{
	private readonly IAppDomain _appDomain;

	private IHub? _hub;

	private SentryOptions? _options;

	internal AppDomainUnhandledExceptionIntegration(IAppDomain? appDomain = null)
	{
	}

	public void Register(IHub hub, SentryOptions options)
	{
	}

	[HandleProcessCorruptedStateExceptions]
	internal void Handle(object sender, UnhandledExceptionEventArgs e)
	{
	}
}
