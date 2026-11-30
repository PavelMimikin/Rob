using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public class SentryStackTrace : ISentryJsonSerializable
	{
		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		internal IList<SentryStackFrame> InternalFrames
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			private set;
		}

		public IList<SentryStackFrame> Frames
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public InstructionAddressAdjustment? AddressAdjustment { get; set; }

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		public static SentryStackTrace FromJson(JsonElement json)
		{
			return null;
		}
	}
}
