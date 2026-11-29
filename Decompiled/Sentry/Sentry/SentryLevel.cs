using System.Runtime.Serialization;

namespace Sentry;

public enum SentryLevel : short
{
	[EnumMember(Value = "debug")]
	Debug,
	[EnumMember(Value = "info")]
	Info,
	[EnumMember(Value = "warning")]
	Warning,
	[EnumMember(Value = "error")]
	Error,
	[EnumMember(Value = "fatal")]
	Fatal
}
