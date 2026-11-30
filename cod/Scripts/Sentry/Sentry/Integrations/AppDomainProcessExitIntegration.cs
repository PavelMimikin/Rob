using System;
using System.Runtime.CompilerServices;
using Sentry.Internal;

namespace Sentry.Integrations
{
	internal class AppDomainProcessExitIntegration : ISdkIntegration, IDisposable
	{
		[Nullable(1)]
		private readonly IAppDomain _appDomain;

		[Nullable(2)]
		private IHub _hub;

		[Nullable(2)]
		private SentryOptions _options;

		[NullableContext(2)]
		public AppDomainProcessExitIntegration(IAppDomain appDomain = null)
		{
		}

		[NullableContext(1)]
		public void Register(IHub hub, SentryOptions options)
		{
		}

		[NullableContext(1)]
		internal void HandleProcessExit([Nullable(2)] object sender, EventArgs e)
		{
		}

		public void Dispose()
		{
		}
	}
}
