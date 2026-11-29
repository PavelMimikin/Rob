using System.Diagnostics;

namespace Sentry.Protocol;

[DebuggerDisplay("\\{ Value = {Value}, Type = {Type} \\}")]
internal readonly struct SentryAttribute
{
	public object? Value { get; } = null;

	public string? Type { get; } = null;

	internal static SentryAttribute CreateString(object value)
	{
		return default;
	}

	internal static SentryAttribute CreateBoolean(object value)
	{
		return default;
	}

	internal static SentryAttribute CreateInteger(object value)
	{
		return default;
	}

	internal static SentryAttribute CreateDouble(object value)
	{
		return default;
	}

	public SentryAttribute(object value)
	{
	}

	public SentryAttribute(object value, string type)
	{
	}
}
