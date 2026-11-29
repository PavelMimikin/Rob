using System.Numerics;
using Framework.Replication.Enum;
using Models.References.Helicopter;

namespace Models.ReferencesProject.Descriptions.Helicopter;

public static class HelicopterPhysicsDescriptions
{
	private static readonly Enum<HelicopterPhysicsDescription> _enum;

	public static ReadOnlyEnum<HelicopterPhysicsDescription> Enum => null;

	public static HelicopterPhysicsDescription RomanovR22_1 { get; }

	public static HelicopterPhysicsDescription RomanovR8_1 { get; }

	private static HelicopterPhysicsDescription New(string id, float mass, Vector3 inertiaBoxShapeSize, float centerOfMassOffsetY, float gravity, float maxLinearVelocity)
	{
		return null;
	}
}
