using System.Runtime.Serialization;

namespace Sentry;

public enum BreadcrumbLevel
{
	[EnumMember(Value = "debug")]
	Debug = -1,
	[EnumMember(Value = "info")]
	Info,
	[EnumMember(Value = "warning")]
	Warning,
	[EnumMember(Value = "error")]
	Error,
	[EnumMember(Value = "fatal")]
	Fatal
}
