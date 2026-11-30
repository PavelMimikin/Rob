using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class ClientReport : ISentryJsonSerializable
	{
		[CompilerGenerated]
		private readonly DateTimeOffset _003CTimestamp_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<DiscardReasonWithCategory, int> _003CDiscardedEvents_003Ek__BackingField;

		public DateTimeOffset Timestamp
		{
			[CompilerGenerated]
			get
			{
				return _003CTimestamp_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<DiscardReasonWithCategory, int> DiscardedEvents
		{
			[CompilerGenerated]
			get
			{
				return _003CDiscardedEvents_003Ek__BackingField;
			}
		}

		public ClientReport(DateTimeOffset timestamp, IReadOnlyDictionary<DiscardReasonWithCategory, int> discardedEvents)
		{
		}

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		public static ClientReport FromJson(JsonElement json)
		{
			return null;
		}
	}
}
