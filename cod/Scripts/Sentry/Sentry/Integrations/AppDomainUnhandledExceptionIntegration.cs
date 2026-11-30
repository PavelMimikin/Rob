using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using Sentry.Internal;

namespace Sentry.Integrations
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class AppDomainUnhandledExceptionIntegration : ISdkIntegration
	{
		private readonly IAppDomain _appDomain;

		[Nullable(2)]
		private IHub _hub;

		[Nullable(2)]
		private SentryOptions _options;

		[NullableContext(2)]
		internal AppDomainUnhandledExceptionIntegration(IAppDomain appDomain = null)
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
}
