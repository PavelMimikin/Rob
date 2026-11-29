using System.Collections.Generic;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry.Protocol;

internal sealed class SampleProfile : ISentryJsonSerializable
{
	public class Sample : ISentryJsonSerializable
	{
		public ulong Timestamp;

		public int ThreadId;

		public int StackId;

		public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
		{
		}
	}

	internal GrowableArray<Sample> Samples;

	internal GrowableArray<SentryStackFrame> Frames;

	internal GrowableArray<GrowableArray<int>> Stacks;

	internal List<SentryThread> Threads;

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}
}
