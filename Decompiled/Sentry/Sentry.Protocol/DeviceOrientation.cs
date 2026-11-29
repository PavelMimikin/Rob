using System.Runtime.Serialization;

namespace Sentry.Protocol;

public enum DeviceOrientation
{
	[EnumMember(Value = "portrait")]
	Portrait,
	[EnumMember(Value = "landscape")]
	Landscape
}
