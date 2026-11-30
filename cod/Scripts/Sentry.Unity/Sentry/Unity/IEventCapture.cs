using System.Runtime.CompilerServices;

namespace Sentry.Unity
{
	[NullableContext(1)]
	internal interface IEventCapture
	{
		SentryId Capture(SentryEvent sentryEvent);
	}
}
