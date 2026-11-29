using System;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.Physics.Utils;

namespace ClientCore.Models.VehiclesCollisionsModel;

public interface IVehiclesCollisionsModel
{
	int VehiclesWithCollisionPointsCount { get; }

	bool TryGetVehicleCollisionPoints(PhysicsBodyId vehicleBodyId, out ReadOnlySpan<VehicleCollisionPointData> collisionPoints);

	void AddVehicleDefaultCollision(PhysicsBodyId vehicleBodyId, PhysicsBodyId anotherBodyId, in Vector3 vehicleCenterOfMassPosition, in Vector3 vehicleLinearVelocity, in Vector3 vehicleAngularVelocity, in ManifoldPoint manifoldPoint, bool inverse);

	void AddVehicleVehicleCollision(PhysicsBodyId vehicleBodyId1, in Vector3 vehicleCenterOfMassPosition1, in Vector3 vehicleLinearVelocity1, in Vector3 vehicleAngularVelocity1, PhysicsBodyId vehicleBodyId2, in Vector3 vehicleCenterOfMassPosition2, in Vector3 vehicleLinearVelocity2, in Vector3 vehicleAngularVelocity2, in ManifoldPoint manifoldPoint);

	void Clear();

	void ClearVehicleCollisionPoints(PhysicsBodyId vehicleBodyId);
}
