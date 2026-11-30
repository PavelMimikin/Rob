using System.Collections.Generic;
using Models.Models.CargoProductionWorkbench;
using Models.Models.PhysicsScene;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.References;
using Models.References.Builder;
using Models.Utils.Data.Colliders;

namespace Models.Models.CargoProductionWorkbenchInitialize
{
	public class CargoProductionWorkbenchInitializeModel
	{
		private readonly CargoProductionWorkbenchModel _model;

		private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds;

		private readonly CollidersIdData _collidersIdData;

		public CargoProductionWorkbenchInitializeModel(CargoProductionWorkbenchModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData)
		{
		}

		public void InitializePlot(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PlotSlotDescription plotSlot, OutbuildingSlotDescription outbuildingSlot)
		{
		}

		private void InitializePhysics(PhysicsSceneModel physicsSceneModel)
		{
		}
	}
}
