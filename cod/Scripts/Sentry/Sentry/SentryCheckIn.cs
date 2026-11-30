using System;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry
{
	[NullableContext(2)]
	[Nullable(0)]
	public class SentryCheckIn : ISentryJsonSerializable
	{
		[CompilerGenerated]
		private readonly SentryId _003CId_003Ek__BackingField;

		[Nullable(1)]
		[CompilerGenerated]
		private readonly string _003CMonitorSlug_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CheckInStatus _003CStatus_003Ek__BackingField;

		public SentryId Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		[Nullable(1)]
		public string MonitorSlug
		{
			[NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return _003CMonitorSlug_003Ek__BackingField;
			}
		}

		public CheckInStatus Status
		{
			[CompilerGenerated]
			get
			{
				return _003CStatus_003Ek__BackingField;
			}
		}

		public TimeSpan? Duration { get; set; }

		public string Release { get; set; }

		public string Environment { get; set; }

		internal SentryId? TraceId { get; set; }

		internal SentryMonitorOptions MonitorOptions { get; set; }

		[NullableContext(1)]
		public SentryCheckIn(string monitorSlug, CheckInStatus status, SentryId? sentryId = null)
		{
		}

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		[NullableContext(1)]
		private static string ToSnakeCase(CheckInStatus status)
		{
			return null;
		}
	}
}
