using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.KinematicObject;
using Models.Models.KinematicObjectsController;
using Models.Models.PhysicsScene;
using Models.Physics.BroadPhase.Data;
using Models.Physics.Collections.Data;
using Models.Physics.PhysicsBodies;
using Models.Physics.Utils.SpecialCollisionsData;

namespace Models.Systems
{
	public class KinematicObjectObstacleSystem : IUpdateSystem
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PhysicsLinkedListData<KinematicVsCharacterSpecialCollisionData> _kinematicVsCharacterSpecialCollisions;

		private readonly PhysicsLinkedListData<KinematicVsVehicleSpecialCollisionData> _kinematicVsVehicleSpecialCollisions;

		public KinematicObjectObstacleSystem(PhysicsSceneModel physicsSceneModel, PhysicsLinkedListData<KinematicVsCharacterSpecialCollisionData> kinematicVsCharacterSpecialCollisions, PhysicsLinkedListData<KinematicVsVehicleSpecialCollisionData> kinematicVsVehicleSpecialCollisions)
		{
		}

		public void Update(ITick tick)
		{
		}

		private void HandleKinematicVsCharacterCollisions()
		{
		}

		private void HandleKinematicVsVehicleCollisions()
		{
		}

		private void HandleKinematicVsObstacleCollision(KinematicObjectsControllerModel kinematicObjectsController, KinematicObjectModel kinematicObject, PhysicsBodyId anotherBodyId, ref BroadPhaseContactData broadPhaseContact, bool inverted)
		{
		}
	}
}
