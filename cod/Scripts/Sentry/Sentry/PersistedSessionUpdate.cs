using System;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class PersistedSessionUpdate : ISentryJsonSerializable
	{
		[CompilerGenerated]
		private readonly SessionUpdate _003CUpdate_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DateTimeOffset? _003CPauseTimestamp_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CPendingUnhandled_003Ek__BackingField;

		public SessionUpdate Update
		{
			[CompilerGenerated]
			get
			{
				return _003CUpdate_003Ek__BackingField;
			}
		}

		public DateTimeOffset? PauseTimestamp
		{
			[CompilerGenerated]
			get
			{
				return _003CPauseTimestamp_003Ek__BackingField;
			}
		}

		public bool PendingUnhandled
		{
			[CompilerGenerated]
			get
			{
				return _003CPendingUnhandled_003Ek__BackingField;
			}
		}

		public PersistedSessionUpdate(SessionUpdate update, DateTimeOffset? pauseTimestamp, bool pendingUnhandled = false)
		{
		}

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		public static PersistedSessionUpdate FromJson(JsonElement json)
		{
			return null;
		}
	}
}
