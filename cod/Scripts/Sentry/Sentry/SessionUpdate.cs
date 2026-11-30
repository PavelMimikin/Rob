using System;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry
{
	[NullableContext(2)]
	[Nullable(0)]
	public class SessionUpdate : ISentrySession, ISentryJsonSerializable
	{
		[CompilerGenerated]
		private readonly SentryId _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CDistinctId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DateTimeOffset _003CStartTimestamp_003Ek__BackingField;

		[Nullable(1)]
		[CompilerGenerated]
		private readonly string _003CRelease_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CEnvironment_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CIpAddress_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CUserAgent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CErrorCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsInitial_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DateTimeOffset _003CTimestamp_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSequenceNumber_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SessionEndStatus? _003CEndStatus_003Ek__BackingField;

		public SentryId Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public string DistinctId
		{
			[CompilerGenerated]
			get
			{
				return _003CDistinctId_003Ek__BackingField;
			}
		}

		public DateTimeOffset StartTimestamp
		{
			[CompilerGenerated]
			get
			{
				return _003CStartTimestamp_003Ek__BackingField;
			}
		}

		[Nullable(1)]
		public string Release
		{
			[NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return _003CRelease_003Ek__BackingField;
			}
		}

		public string Environment
		{
			[CompilerGenerated]
			get
			{
				return _003CEnvironment_003Ek__BackingField;
			}
		}

		public string IpAddress
		{
			[CompilerGenerated]
			get
			{
				return _003CIpAddress_003Ek__BackingField;
			}
		}

		public string UserAgent
		{
			[CompilerGenerated]
			get
			{
				return _003CUserAgent_003Ek__BackingField;
			}
		}

		public int ErrorCount
		{
			[CompilerGenerated]
			get
			{
				return _003CErrorCount_003Ek__BackingField;
			}
		}

		public bool IsInitial
		{
			[CompilerGenerated]
			get
			{
				return _003CIsInitial_003Ek__BackingField;
			}
		}

		public DateTimeOffset Timestamp
		{
			[CompilerGenerated]
			get
			{
				return _003CTimestamp_003Ek__BackingField;
			}
		}

		public int SequenceNumber
		{
			[CompilerGenerated]
			get
			{
				return _003CSequenceNumber_003Ek__BackingField;
			}
		}

		public TimeSpan Duration
		{
			get
			{
				return default(TimeSpan);
			}
		}

		public SessionEndStatus? EndStatus
		{
			[CompilerGenerated]
			get
			{
				return _003CEndStatus_003Ek__BackingField;
			}
		}

		public SessionUpdate(SentryId id, string distinctId, DateTimeOffset startTimestamp, [Nullable(1)] string release, string environment, string ipAddress, string userAgent, int errorCount, bool isInitial, DateTimeOffset timestamp, int sequenceNumber, SessionEndStatus? endStatus)
		{
		}

		[NullableContext(1)]
		public SessionUpdate(ISentrySession session, bool isInitial, DateTimeOffset timestamp, int sequenceNumber, SessionEndStatus? endStatus)
		{
		}

		[NullableContext(1)]
		public SessionUpdate(SessionUpdate sessionUpdate, bool isInitial, SessionEndStatus? endStatus)
		{
		}

		[NullableContext(1)]
		public SessionUpdate(SessionUpdate sessionUpdate, bool isInitial)
		{
		}

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		[NullableContext(1)]
		public static SessionUpdate FromJson(JsonElement json)
		{
			return null;
		}
	}
}
