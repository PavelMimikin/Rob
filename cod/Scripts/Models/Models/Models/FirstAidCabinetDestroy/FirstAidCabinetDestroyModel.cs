using System.Collections.Generic;
using Models.Models.FirstAidCabinet;
using Models.Models.PhysicsScene;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.Utils.Data.Colliders;

namespace Models.Models.FirstAidCabinetDestroy
{
	public class FirstAidCabinetDestroyModel
	{
		private readonly FirstAidCabinetModel _model;

		private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds;

		private readonly CollidersIdData _collidersIdData;

		public FirstAidCabinetDestroyModel(FirstAidCabinetModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData)
		{
		}

		public void Destroy(WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel)
		{
		}

		private void DestroyPhysics(PhysicsSceneModel physicsSceneModel)
		{
		}
	}
}
