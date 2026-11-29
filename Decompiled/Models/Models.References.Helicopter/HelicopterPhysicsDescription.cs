using System.Numerics;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Helicopter;

[BinarySerializable]
public class HelicopterPhysicsDescription : MyEnumItem
{
	public float Mass { get; }

	public float InvMass { get; }

	public Vector3 InertiaBoxShapeSize { get; }

	public Vector3 LocalInvInertiaTensorCol0 { get; }

	public Vector3 LocalInvInertiaTensorCol1 { get; }

	public Vector3 LocalInvInertiaTensorCol2 { get; }

	public float CenterOfMassOffsetY { get; }

	public float Gravity { get; }

	public Vector3 GravityForce { get; }

	public float MaxLinearVelocity { get; }

	public HelicopterPhysicsDescription(string id, int index, float mass, Vector3 inertiaBoxShapeSize, float centerOfMassOffsetY, float gravity, float maxLinearVelocity)
		: base(null, 0)
	{
	}
}
