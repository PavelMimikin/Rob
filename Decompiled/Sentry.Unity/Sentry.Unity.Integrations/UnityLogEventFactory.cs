using System.Collections.Generic;

namespace Sentry.Unity.Integrations;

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
