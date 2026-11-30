using System;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class TraceMetric : ISentryJsonSerializable
	{
		private readonly SentryMetric[] _items;

		public int Length
		{
			get
			{
				return 0;
			}
		}

		[Nullable(new byte[] { 0, 1 })]
		public ReadOnlySpan<SentryMetric> Items
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySpan<SentryMetric>);
			}
		}

		public TraceMetric(SentryMetric[] metrics)
		{
		}

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}
	}
}
