using System.Collections.Generic;
using Models.Models.FirstAidCabinet;
using Models.Models.PhysicsScene;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.References.FirstAidCabinet;
using Models.References.Location;
using Models.Utils.Data.Colliders;

namespace Models.Models.FirstAidCabinetInitialize
{
	public class FirstAidCabinetInitializeModel
	{
		private readonly FirstAidCabinetModel _model;

		private readonly CollidersIdData _collidersIdData;

		private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds;

		public FirstAidCabinetInitializeModel(FirstAidCabinetModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData)
		{
		}

		public void Initialize(int entityId, WorldEntitiesModel worldEntitiesModel, FirstAidCabinetDescription description, OrientedPoint orientedPoint, PhysicsSceneModel physicsSceneModel)
		{
		}

		private void InitializePhysics(PhysicsSceneModel physicsSceneModel)
		{
		}
	}
}
