using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry.Unity.Integrations
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class UnityLogEventFactory
	{
		public static SentryEvent CreateMessageEvent(string message, string stackTrace, SentryLevel level, SentryUnityOptions options)
		{
			return null;
		}

		public static SentryEvent CreateExceptionEvent(string message, string stackTrace, bool handled, SentryUnityOptions options)
		{
			return null;
		}

		private static SentryThread CreateThreadFromStackTrace(List<SentryStackFrame> frames)
		{
			return null;
		}
	}
}
