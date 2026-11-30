using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;

namespace Sentry.Unity.Integrations
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class UnityStackTraceParser
	{
		private const string AtFileMarker = " (at ";

		public static List<SentryStackFrame> Parse(string stackTrace, [Nullable(2)] SentryOptions options)
		{
			return null;
		}

		private static SentryStackFrame ParseStackFrame(string stackFrameLine, [Nullable(2)] IDiagnosticLogger logger = null)
		{
			return null;
		}

		private static ValueTuple<string, int> ParseFileLocation(string location)
		{
			return default(ValueTuple<string, int>);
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
}
