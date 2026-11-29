using System.Numerics;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car;

[BinarySerializable]
public class CarPhysicsDescription : MyEnumItem
{
	public Vector3 InertiaBoxShapeSize { get; }

	public float Mass { get; }

	public float Gravity { get; }

	public float CenterOfMassBiasAlongZ { get; }

	public float CenterOfMassHeightOffset { get; }

	public float DownForceCoefficient { get; }

	public float InvMass { get; }

	public float Load { get; }

	public Vector3 GravityForce { get; }

	public Vector3 LocalInvInertiaTensorCol0 { get; }

	public Vector3 LocalInvInertiaTensorCol1 { get; }

	public Vector3 LocalInvInertiaTensorCol2 { get; }

	public CarPhysicsDescription(string id, int index, Vector3 inertiaBoxShapeSize, float mass, float gravity, float centerOfMassBiasAlongZ, float centerOfMassHeightOffset, float downForceCoefficient)
		: base(null, 0)
	{
	}
}
