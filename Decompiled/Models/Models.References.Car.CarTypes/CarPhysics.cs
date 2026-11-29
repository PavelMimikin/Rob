using System.Numerics;
using Models.Physics.Shapes.Compound;
using Models.References.Character;
using Models.References.Colliders;
using Models.References.Vehicle;

namespace Models.References.Car.CarTypes;

public class CarPhysics
{
	public float WheelBaseLength { get; }

	public float WheelBaseWidth { get; }

	public float WheelBaseOffsetZ { get; }

	public Vector3 InertiaBoxShapeSize { get; }

	public float Mass { get; }

	public float Load { get; }

	public Vector3 GravityForce { get; }

	public float CenterOfMassBiasAlongZ { get; }

	public float CenterOfMassHeightOffset { get; }

	public float DownForceCoefficient { get; }

	public float InvMass { get; }

	public Vector3 LocalInvInertiaTensorCol0 { get; }

	public Vector3 LocalInvInertiaTensorCol1 { get; }

	public Vector3 LocalInvInertiaTensorCol2 { get; }

	public Vector3 CenterOfMassToPivotOffsetInLocalSpace { get; }

	public Vector3 PivotToCenterOfMassOffsetInLocalSpace { get; }

	public CompoundShape ColliderShapeRelativeToCenterOfMass { get; }

	public CompoundShape ColliderShapeRelativeToPivot { get; }

	public Vector3 BoundingBoxLocalPositionRelativeToCenterOfMass { get; }

	public Vector3 BoundingBoxLocalPositionRelativeToPivot { get; }

	public Vector3 BoundingBoxSize { get; }

	public float BoundingSphereRadius { get; }

	public TransformHitBoxDescription HitBox { get; }

	public CollidersDescription GarageSlotColliders { get; }

	public CarPhysics(CarWheelsBaseDescription wheelsBaseDescription, CarPhysicsDescription physicsDescription, VehicleCollidersDescription collidersDescription)
	{
	}

	private Vector3 CalculateCenterOfMassToPivotOffsetInLocalSpace()
	{
		return default;
	}
}
