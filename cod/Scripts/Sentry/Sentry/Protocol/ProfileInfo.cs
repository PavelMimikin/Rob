using System;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol
{
	[NullableContext(2)]
	[Nullable(0)]
	internal sealed class ProfileInfo : ISentryJsonSerializable
	{
		[Nullable(1)]
		private readonly SentryContexts _contexts;

		public SentryId EventId { get; private set; }

		[Nullable(1)]
		[field: Nullable(1)]
		public DebugMeta DebugMeta
		{
			[NullableContext(1)]
			get;
			[NullableContext(1)]
			set;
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
		[field: Nullable(1)]
		public SampleProfile Profile
		{
			[NullableContext(1)]
			get;
			[NullableContext(1)]
			set;
		}

		public DateTimeOffset StartTimestamp { get; set; }

		public string Environment { get; set; }

		public string Platform { get; set; }

		public string Release { get; set; }

		public SentryTransaction Transaction { get; set; }

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}
	}
}
