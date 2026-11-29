using System.Numerics;
using Models.Physics.PhysicsBodies;

namespace Models.Models.ShotResultModel;

public readonly struct ShotResult
{
	public bool HasContact { get; } = false;

	public PhysicsBodyId ContactBodyId { get; } = default;

	public Vector3 ContactRigidBodyPosition { get; } = default;

	public Vector3 ContactPosition { get; } = default;

	public Vector3 ContactNormal { get; } = default;

	public Vector3 ShotDirection { get; } = default;

	public int HitType { get; } = 0;

	public byte SurfaceType { get; } = 0;

	public bool DistanceCheck { get; } = false;

	public ShotResult(bool hasContact, PhysicsBodyId contactBodyId, Vector3 contactPosition, Vector3 contactRigidBodyPosition, Vector3 contactNormal, Vector3 shotDirection, int hitType, byte surfaceType, bool distanceCheck)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
