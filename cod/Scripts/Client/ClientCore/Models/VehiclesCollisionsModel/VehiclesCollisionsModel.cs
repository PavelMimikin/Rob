using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Collections.Data;
using Models.Physics.PhysicsBodies;
using Models.Physics.Utils;

namespace ClientCore.Models.VehiclesCollisionsModel
{
	public class VehiclesCollisionsModel : IVehiclesCollisionsModel
	{
		private const float _lowVelocityBottomLimit = 5f;

		private const float _highVelocityBottomLimit = 15f;

		private const float _scratchSqrVelocityBottomLimit = 9f;

		private readonly Dictionary<PhysicsBodyId, int> _bodyIdToCollisionPointsIndex;

		private PhysicsListData<VehicleCollisionPointData>[] _collisionPoints;

		private const int _collisionPointsStartCapacity = 8;

		public int VehiclesWithCollisionPointsCount
		{
			get
			{
				return 0;
			}
		}

		public bool TryGetVehicleCollisionPoints(PhysicsBodyId vehicleBodyId, out ReadOnlySpan<VehicleCollisionPointData> collisionPoints)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			collisionPoints = default(ReadOnlySpan<VehicleCollisionPointData>);
			return false;
		}

		public void AddVehicleDefaultCollision(PhysicsBodyId vehicleBodyId, PhysicsBodyId anotherBodyId, [In][IsReadOnly] ref Vector3 vehicleCenterOfMassPosition, [In][IsReadOnly] ref Vector3 vehicleLinearVelocity, [In][IsReadOnly] ref Vector3 vehicleAngularVelocity, [In][IsReadOnly] ref ManifoldPoint manifoldPoint, bool inverse)
		{
		}

		public void AddVehicleVehicleCollision(PhysicsBodyId vehicleBodyId1, [In][IsReadOnly] ref Vector3 vehicleCenterOfMassPosition1, [In][IsReadOnly] ref Vector3 vehicleLinearVelocity1, [In][IsReadOnly] ref Vector3 vehicleAngularVelocity1, PhysicsBodyId vehicleBodyId2, [In][IsReadOnly] ref Vector3 vehicleCenterOfMassPosition2, [In][IsReadOnly] ref Vector3 vehicleLinearVelocity2, [In][IsReadOnly] ref Vector3 vehicleAngularVelocity2, [In][IsReadOnly] ref ManifoldPoint manifoldPoint)
		{
		}

		private void AddCollisionPoint(PhysicsBodyId vehicleBodyId, PhysicsBodyId anotherBodyId, float linearVelocityTowardsEachOther, float sqrLinearVelocitySideEachOther, [In][IsReadOnly] ref ManifoldPoint manifoldPoint, bool inverse)
		{
		}

		public void Clear()
		{
		}

		public void ClearVehicleCollisionPoints(PhysicsBodyId vehicleBodyId)
		{
		}

		void IVehiclesCollisionsModel.AddVehicleDefaultCollision(PhysicsBodyId vehicleBodyId, PhysicsBodyId anotherBodyId, [In][IsReadOnly] ref Vector3 vehicleCenterOfMassPosition, [In][IsReadOnly] ref Vector3 vehicleLinearVelocity, [In][IsReadOnly] ref Vector3 vehicleAngularVelocity, [In][IsReadOnly] ref ManifoldPoint manifoldPoint, bool inverse)
		{
		}

		void IVehiclesCollisionsModel.AddVehicleVehicleCollision(PhysicsBodyId vehicleBodyId1, [In][IsReadOnly] ref Vector3 vehicleCenterOfMassPosition1, [In][IsReadOnly] ref Vector3 vehicleLinearVelocity1, [In][IsReadOnly] ref Vector3 vehicleAngularVelocity1, PhysicsBodyId vehicleBodyId2, [In][IsReadOnly] ref Vector3 vehicleCenterOfMassPosition2, [In][IsReadOnly] ref Vector3 vehicleLinearVelocity2, [In][IsReadOnly] ref Vector3 vehicleAngularVelocity2, [In][IsReadOnly] ref ManifoldPoint manifoldPoint)
		{
		}
	}
}
