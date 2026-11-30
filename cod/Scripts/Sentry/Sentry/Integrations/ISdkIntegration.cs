using System.Runtime.CompilerServices;

namespace Sentry.Integrations
{
	[NullableContext(1)]
	public interface ISdkIntegration
	{
		void Register(IHub hub, SentryOptions options);
	}
}
