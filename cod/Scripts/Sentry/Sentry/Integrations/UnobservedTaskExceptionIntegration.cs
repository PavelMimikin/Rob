using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using Sentry.Internal;

namespace Sentry.Integrations
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class UnobservedTaskExceptionIntegration : ISdkIntegration
	{
		internal const string MechanismKey = "UnobservedTaskException";

		private readonly IAppDomain _appDomain;

		private IHub _hub;

		[NullableContext(2)]
		internal UnobservedTaskExceptionIntegration(IAppDomain appDomain = null)
		{
		}

		public void Register(IHub hub, SentryOptions _)
		{
		}

		[HandleProcessCorruptedStateExceptions]
		internal void Handle([Nullable(2)] object sender, UnobservedTaskExceptionEventArgs e)
		{
		}
	}
}
