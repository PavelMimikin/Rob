using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public class BaggageHeader
	{
		internal const string HttpHeaderName = "baggage";

		internal const string SentryKeyPrefix = "sentry-";

		[Nullable(new byte[] { 1, 0, 1, 1 })]
		[CompilerGenerated]
		private readonly IReadOnlyList<KeyValuePair<string, string>> _003CMembers_003Ek__BackingField;

		[Nullable(2)]
		[field: Nullable(2)]
		internal static IDiagnosticLogger Logger
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(new byte[] { 1, 0, 1, 1 })]
		internal IReadOnlyList<KeyValuePair<string, string>> Members
		{
			[CompilerGenerated]
			get
			{
				return _003CMembers_003Ek__BackingField;
			}
		}

		private BaggageHeader([Nullable(new byte[] { 1, 0, 1, 1 })] IEnumerable<KeyValuePair<string, string>> members)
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

		internal static BaggageHeader Create([Nullable(new byte[] { 1, 0, 1, 1 })] IEnumerable<KeyValuePair<string, string>> items, bool useSentryPrefix = false)
		{
			return null;
		}

		internal static BaggageHeader Merge(IEnumerable<BaggageHeader> baggageHeaders)
		{
			return null;
		}

		[NullableContext(2)]
		private static bool IsValidKey(string key)
		{
			return false;
		}
	}
}
