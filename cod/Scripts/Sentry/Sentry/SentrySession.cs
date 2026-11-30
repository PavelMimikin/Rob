using System;
using System.Runtime.CompilerServices;
using Sentry.Internal;

namespace Sentry
{
	[NullableContext(2)]
	[Nullable(0)]
	public class SentrySession : ISentrySession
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

		private int _errorCount;

		private int _sequenceNumber;

		private InterlockedBoolean _isMarkedAsPendingUnhandled;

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
			get
			{
				return 0;
			}
		}

		internal bool IsMarkedAsPendingUnhandled
		{
			get
			{
				return false;
			}
		}

		internal SentrySession(SentryId id, string distinctId, DateTimeOffset startTimestamp, [Nullable(1)] string release, string environment, string ipAddress, string userAgent)
		{
		}

		public SentrySession(string distinctId, [Nullable(1)] string release, string environment)
		{
		}

		public void ReportError()
		{
		}

		internal void MarkUnhandledException()
		{
		}

		[NullableContext(1)]
		internal SessionUpdate CreateUpdate(bool isInitial, DateTimeOffset timestamp, SessionEndStatus? endStatus = null)
		{
			return null;
		}
	}
}
