using System.Collections.Generic;
using Sentry.Extensibility;

namespace Sentry.Unity.Integrations;

internal static class UnityStackTraceParser
{
	private const string AtFileMarker = " (at ";

	public static List<SentryStackFrame> Parse(string stackTrace, SentryOptions? options)
	{
		return null;
	}

	private static SentryStackFrame ParseStackFrame(string stackFrameLine, IDiagnosticLogger? logger = null)
	{
		return null;
	}

	private static (string, int) ParseFileLocation(string location)
	{
		return default;
	}

	private static SentryStackFrame CreateBasicStackFrame(string functionName)
	{
		return null;
	}

	private static string StripZeroes(string filename)
	{
		return null;
	}

	private static string TryResolveFileNameForMono(string fileName)
	{
		return null;
	}
}
