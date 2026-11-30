using System;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class StructuredLog : ISentryJsonSerializable
	{
		private readonly SentryLog[] _items;

		public int Length
		{
			get
			{
				return 0;
			}
		}

		[Nullable(new byte[] { 0, 1 })]
		public ReadOnlySpan<SentryLog> Items
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySpan<SentryLog>);
			}
		}

		public StructuredLog(SentryLog[] logs)
		{
		}

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}
	}
}
