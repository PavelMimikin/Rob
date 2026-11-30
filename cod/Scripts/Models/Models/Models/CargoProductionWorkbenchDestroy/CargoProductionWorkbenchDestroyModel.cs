using System.Collections.Generic;
using Models.Models.CargoProductionWorkbench;
using Models.Models.PhysicsScene;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.Utils.Data.Colliders;

namespace Models.Models.CargoProductionWorkbenchDestroy
{
	public class CargoProductionWorkbenchDestroyModel
	{
		private readonly CargoProductionWorkbenchModel _model;

		private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds;

		private readonly CollidersIdData _collidersIdData;

		public CargoProductionWorkbenchDestroyModel(CargoProductionWorkbenchModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData)
		{
		}

		public void DestroyPlot(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel)
		{
		}

		private void DestroyPhysics(PhysicsSceneModel physicsSceneModel)
		{
		}
	}
}
