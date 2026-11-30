using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentry.Integrations;

namespace Sentry.Unity.Integrations
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class LowMemoryIntegration : ISdkIntegration
	{
		private static readonly Dictionary<string, string> lowMemoryData;

		private IHub _hub;

		private IApplication _application;

		[NullableContext(2)]
		public LowMemoryIntegration(IApplication application = null)
		{
		}

		public void Register(IHub hub, SentryOptions options)
		{
		}
	}
}
