using System;
using System.Collections.Generic;
using System.Numerics;
using Models.Models.DescriptionModel;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;
using Models.References.Door;

namespace Models.Models.DoorPhysics
{
	public class DoorPhysicsModel
	{
		private readonly DescriptionModel<LocationDoorBaseDescription> _description;

		private readonly Dictionary<DoorColliderDescription, PhysicsBodyId> _colliderToBody;

		private readonly Dictionary<DoorBreakableColliderDescription, PhysicsBodyId> _breakableColliderToBody;

		private readonly List<ValueTuple<PhysicsBodyId, Vector3, Quaternion>> _collidersData;

		public DoorPhysicsModel(DescriptionModel<LocationDoorBaseDescription> description, Dictionary<DoorColliderDescription, PhysicsBodyId> colliderToBody, Dictionary<DoorBreakableColliderDescription, PhysicsBodyId> breakableColliderToBody)
		{
		}

		public void SyncPhysicsWithState(PhysicsSceneModel physicsSceneModel, DoorStateDescription doorState)
		{
		}

		private void SetClosed(PhysicsSceneModel physicsSceneModel)
		{
		}

		private void SetOpened(PhysicsSceneModel physicsSceneModel, DoorStateDescription doorStateDescription)
		{
		}

		private void SetSlideDoorPartPositionAndRotation(PhysicsSceneModel physicsSceneModel, DoorPartDescription doorPartDescription, Vector3 localOffset)
		{
		}

		private void SetSwingDoorPartPositionAndRotation(PhysicsSceneModel physicsSceneModel, DoorPartDescription doorPartDescription, Quaternion targetLocalRotation)
		{
		}

		private void CollectDoorPartCollidersData(DoorPartDescription doorPartDescription)
		{
		}
	}
}
