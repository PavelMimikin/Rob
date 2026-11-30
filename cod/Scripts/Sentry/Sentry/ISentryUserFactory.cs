using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(2)]
	public interface ISentryUserFactory
	{
		SentryUser Create();
	}
}
