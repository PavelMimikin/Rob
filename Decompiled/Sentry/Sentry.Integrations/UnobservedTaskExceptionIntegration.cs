using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using Sentry.Internal;

namespace Sentry.Integrations;

internal class UnobservedTaskExceptionIntegration : ISdkIntegration
{
	internal const string MechanismKey = "UnobservedTaskException";

	private readonly IAppDomain _appDomain;

	private IHub _hub;

	internal UnobservedTaskExceptionIntegration(IAppDomain? appDomain = null)
	{
	}

	public void Register(IHub hub, SentryOptions _)
	{
	}

	[HandleProcessCorruptedStateExceptions]
	internal void Handle(object? sender, UnobservedTaskExceptionEventArgs e)
	{
	}
}
