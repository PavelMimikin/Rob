using System.Collections.Generic;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry;

public class SentryStackTrace : ISentryJsonSerializable
{
	internal IList<SentryStackFrame>? InternalFrames { get; private set; }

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

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static SentryStackTrace FromJson(JsonElement json)
	{
		return null;
	}
}
