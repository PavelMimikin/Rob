using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry.Protocol
{
	internal sealed class SampleProfile : ISentryJsonSerializable
	{
		public class Sample : ISentryJsonSerializable
		{
			public ulong Timestamp;

			public int ThreadId;

			public int StackId;

			[NullableContext(1)]
			public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
			{
			}
		}

		[Nullable(new byte[] { 0, 1 })]
		internal GrowableArray<Sample> Samples;

		[Nullable(new byte[] { 0, 1 })]
		internal GrowableArray<SentryStackFrame> Frames;

		internal GrowableArray<GrowableArray<int>> Stacks;

		[Nullable(1)]
		internal List<SentryThread> Threads;

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}
	}
}
