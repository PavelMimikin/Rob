using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Protocol;

namespace Sentry
{
	[NullableContext(2)]
	[Nullable(0)]
	[DebuggerDisplay("{GetType().Name,nq}: {EventId,nq}")]
	public sealed class SentryEvent : IEventLike, IHasTags, IHasExtra, ISentryJsonSerializable
	{
		[NullableContext(0)]
		internal enum ExceptionType
		{
			None = 0,
			Handled = 1,
			UnhandledTerminal = 2,
			UnhandledNonTerminal = 3
		}

		[Nullable(new byte[] { 2, 1, 1 })]
		private IDictionary<string, string> _modules;

		[CompilerGenerated]
		private readonly Exception _003CException_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SentryId _003CEventId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DateTimeOffset _003CTimestamp_003Ek__BackingField;

		private DebugMeta _debugMeta;

		private SentryRequest _request;

		[Nullable(1)]
		private readonly SentryContexts _contexts;

		private SentryUser _user;

		[Nullable(new byte[] { 2, 1 })]
		private IReadOnlyList<string> _fingerprint;

		[Nullable(new byte[] { 2, 1 })]
		private List<Breadcrumb> _breadcrumbs;

		[Nullable(new byte[] { 2, 1, 2 })]
		private Dictionary<string, object> _extra;

		[Nullable(new byte[] { 2, 1, 1 })]
		private Dictionary<string, string> _tags;

		internal bool IsCaptured { get; set; }

		public Exception Exception
		{
			[CompilerGenerated]
			get
			{
				return _003CException_003Ek__BackingField;
			}
		}

		public SentryId EventId
		{
			[CompilerGenerated]
			get
			{
				return _003CEventId_003Ek__BackingField;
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

		public SentryMessage Message { get; set; }

		public string Logger { get; set; }

		public string Platform { get; set; }

		public string ServerName { get; set; }

		public string Release { get; set; }

		public string Distribution { get; set; }

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		internal SentryValues<SentryException> SentryExceptionValues
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		[Nullable(new byte[] { 2, 1 })]
		public IEnumerable<SentryException> SentryExceptions
		{
			get
			{
				return null;
			}
			[param: Nullable(new byte[] { 2, 1 })]
			set
			{
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		private SentryValues<SentryThread> SentryThreadValues
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		[Nullable(new byte[] { 2, 1 })]
		public IEnumerable<SentryThread> SentryThreads
		{
			get
			{
				return null;
			}
			[param: Nullable(new byte[] { 2, 1 })]
			set
			{
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		public List<DebugImage> DebugImages
		{
			get
			{
				return null;
			}
			[param: Nullable(new byte[] { 2, 1 })]
			set
			{
			}
		}

		[Nullable(1)]
		public IDictionary<string, string> Modules
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		public SentryLevel? Level { get; set; }

		public string TransactionName { get; set; }

		[Nullable(1)]
		public SentryRequest Request
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
			[NullableContext(1)]
			set
			{
			}
		}

		[Nullable(1)]
		public SentryContexts Contexts
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
			[NullableContext(1)]
			set
			{
			}
		}

		[Nullable(1)]
		public SentryUser User
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
			[NullableContext(1)]
			set
			{
			}
		}

		public string Environment { get; set; }

		[Nullable(1)]
		[field: Nullable(1)]
		public SdkVersion Sdk
		{
			[NullableContext(1)]
			get;
			[NullableContext(1)]
			internal set;
		}

		[Nullable(1)]
		public IReadOnlyList<string> Fingerprint
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
			[NullableContext(1)]
			set
			{
			}
		}

		[Nullable(1)]
		public IReadOnlyCollection<Breadcrumb> Breadcrumbs
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 1, 2 })]
		public IReadOnlyDictionary<string, object> Extra
		{
			get
			{
				return null;
			}
		}

		[Nullable(1)]
		public IReadOnlyDictionary<string, string> Tags
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		internal DynamicSamplingContext DynamicSamplingContext { get; set; }

		internal ExceptionType GetExceptionType()
		{
			return ExceptionType.None;
		}

		private bool HasException()
		{
			return false;
		}

		private bool HasUnhandledException()
		{
			return false;
		}

		private bool HasUnhandledNonTerminalException()
		{
			return false;
		}

		public SentryEvent()
		{
		}

		public SentryEvent(Exception exception)
		{
		}

		internal SentryEvent(Exception exception = null, DateTimeOffset? timestamp = null, SentryId eventId = default(SentryId))
		{
		}

		[NullableContext(1)]
		public void AddBreadcrumb(Breadcrumb breadcrumb)
		{
		}

		[NullableContext(1)]
		public void SetExtra(string key, [Nullable(2)] object value)
		{
		}

		[NullableContext(1)]
		public void SetTag(string key, string value)
		{
		}

		[NullableContext(1)]
		public void UnsetTag(string key)
		{
		}

		internal void Redact()
		{
		}

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		[NullableContext(1)]
		public static SentryEvent FromJson(JsonElement json)
		{
			return null;
		}

		private static SentryLevel? SafeLevelFromJson(JsonElement json)
		{
			return null;
		}

		[NullableContext(1)]
		internal static SentryEvent FromJson(JsonElement json, [Nullable(2)] Exception exception)
		{
			return null;
		}
	}
}
