using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Sentry.Internal
{
	[NullableContext(1)]
	internal interface IAppDomain
	{
		event UnhandledExceptionEventHandler UnhandledException;

		event EventHandler ProcessExit;

		event EventHandler<UnobservedTaskExceptionEventArgs> UnobservedTaskException;
	}
}
