using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.PhysicsBodies;
using Models.Physics.Utils;

namespace ClientCore.Models.VehiclesCollisionsModel
{
	public interface IVehiclesCollisionsModel
	{
		int VehiclesWithCollisionPointsCount { get; }

		bool TryGetVehicleCollisionPoints(PhysicsBodyId vehicleBodyId, out ReadOnlySpan<VehicleCollisionPointData> collisionPoints);

		void AddVehicleDefaultCollision(PhysicsBodyId vehicleBodyId, PhysicsBodyId anotherBodyId, [In][IsReadOnly] ref Vector3 vehicleCenterOfMassPosition, [In][IsReadOnly] ref Vector3 vehicleLinearVelocity, [In][IsReadOnly] ref Vector3 vehicleAngularVelocity, [In][IsReadOnly] ref ManifoldPoint manifoldPoint, bool inverse);

		void AddVehicleVehicleCollision(PhysicsBodyId vehicleBodyId1, [In][IsReadOnly] ref Vector3 vehicleCenterOfMassPosition1, [In][IsReadOnly] ref Vector3 vehicleLinearVelocity1, [In][IsReadOnly] ref Vector3 vehicleAngularVelocity1, PhysicsBodyId vehicleBodyId2, [In][IsReadOnly] ref Vector3 vehicleCenterOfMassPosition2, [In][IsReadOnly] ref Vector3 vehicleLinearVelocity2, [In][IsReadOnly] ref Vector3 vehicleAngularVelocity2, [In][IsReadOnly] ref ManifoldPoint manifoldPoint);

		void Clear();

		void ClearVehicleCollisionPoints(PhysicsBodyId vehicleBodyId);
	}
}
