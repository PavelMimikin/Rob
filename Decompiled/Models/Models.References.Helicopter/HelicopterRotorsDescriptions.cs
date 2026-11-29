using System.Numerics;
using Framework.Replication.Enum;

namespace Models.References.Helicopter;

public static class HelicopterRotorsDescriptions
{
	private static readonly Enum<HelicopterRotorsDescription> _enum;

	public static ReadOnlyEnum<HelicopterRotorsDescription> Enum => null;

	public static HelicopterRotorsDescription RomanovR8_1 { get; }

	public static HelicopterRotorsDescription New(string id, in Vector3 mainRotorLocalPositionRelativeToPivot)
	{
		return null;
	}
}
