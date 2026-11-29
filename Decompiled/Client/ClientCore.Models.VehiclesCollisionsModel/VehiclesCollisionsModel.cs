using System;
using System.Collections.Generic;
using System.Numerics;
using Models.Physics.Collections.Data;
using Models.Physics.PhysicsBodies;
using Models.Physics.Utils;

namespace ClientCore.Models.VehiclesCollisionsModel;

public class VehiclesCollisionsModel : IVehiclesCollisionsModel
{
	private const float _lowVelocityBottomLimit = 5f;

	private const float _highVelocityBottomLimit = 15f;

	private const float _scratchSqrVelocityBottomLimit = 9f;

	private readonly Dictionary<PhysicsBodyId, int> _bodyIdToCollisionPointsIndex;

	private PhysicsListData<VehicleCollisionPointData>[] _collisionPoints;

	private const int _collisionPointsStartCapacity = 8;

	public int VehiclesWithCollisionPointsCount => 0;

	public bool TryGetVehicleCollisionPoints(PhysicsBodyId vehicleBodyId, out ReadOnlySpan<VehicleCollisionPointData> collisionPoints)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		collisionPoints = default;
		return false;
	}

	public void AddVehicleDefaultCollision(PhysicsBodyId vehicleBodyId, PhysicsBodyId anotherBodyId, in Vector3 vehicleCenterOfMassPosition, in Vector3 vehicleLinearVelocity, in Vector3 vehicleAngularVelocity, in ManifoldPoint manifoldPoint, bool inverse)
	{
	}

	public void AddVehicleVehicleCollision(PhysicsBodyId vehicleBodyId1, in Vector3 vehicleCenterOfMassPosition1, in Vector3 vehicleLinearVelocity1, in Vector3 vehicleAngularVelocity1, PhysicsBodyId vehicleBodyId2, in Vector3 vehicleCenterOfMassPosition2, in Vector3 vehicleLinearVelocity2, in Vector3 vehicleAngularVelocity2, in ManifoldPoint manifoldPoint)
	{
	}

	private void AddCollisionPoint(PhysicsBodyId vehicleBodyId, PhysicsBodyId anotherBodyId, float linearVelocityTowardsEachOther, float sqrLinearVelocitySideEachOther, in ManifoldPoint manifoldPoint, bool inverse)
	{
	}

	public void Clear()
	{
	}

	public void ClearVehicleCollisionPoints(PhysicsBodyId vehicleBodyId)
	{
	}

	void IVehiclesCollisionsModel.AddVehicleDefaultCollision(PhysicsBodyId vehicleBodyId, PhysicsBodyId anotherBodyId, in Vector3 vehicleCenterOfMassPosition, in Vector3 vehicleLinearVelocity, in Vector3 vehicleAngularVelocity, in ManifoldPoint manifoldPoint, bool inverse)
	{
	}

	void IVehiclesCollisionsModel.AddVehicleVehicleCollision(PhysicsBodyId vehicleBodyId1, in Vector3 vehicleCenterOfMassPosition1, in Vector3 vehicleLinearVelocity1, in Vector3 vehicleAngularVelocity1, PhysicsBodyId vehicleBodyId2, in Vector3 vehicleCenterOfMassPosition2, in Vector3 vehicleLinearVelocity2, in Vector3 vehicleAngularVelocity2, in ManifoldPoint manifoldPoint)
	{
	}
}
