using System.Collections.Generic;
using Sentry.Extensibility;

namespace Sentry;

public class BaggageHeader
{
	internal const string HttpHeaderName = "baggage";

	internal const string SentryKeyPrefix = "sentry-";

	internal static IDiagnosticLogger? Logger { get; set; }

	internal IReadOnlyList<KeyValuePair<string, string>> Members { get; }

	private BaggageHeader(IEnumerable<KeyValuePair<string, string>> members)
	{
	}

	internal Dictionary<string, string> GetSentryMembers()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	internal static BaggageHeader TryParse(string baggage, bool onlySentry = false)
	{
		return null;
	}

	internal static BaggageHeader Create(IEnumerable<KeyValuePair<string, string>> items, bool useSentryPrefix = false)
	{
		return null;
	}

	internal static BaggageHeader Merge(IEnumerable<BaggageHeader> baggageHeaders)
	{
		return null;
	}

	private static bool IsValidKey(string? key)
	{
		return false;
	}
}
