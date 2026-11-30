using System.Collections.Generic;
using Models.Models.Outbuilding;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.Plot;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.References.Builder;
using Models.References.Plot;

namespace Models.Models.InitializeOutbuilding
{
	public class InitializeOutbuildingModel
	{
		private readonly OutbuildingModel _model;

		private readonly OutbuildingSlotDescription _outbuildingSlotDescription;

		private readonly PlotModel _plotModel;

		public InitializeOutbuildingModel(OutbuildingModel model, OutbuildingSlotDescription outbuildingSlotDescription, PlotModel plotModel)
		{
		}

		public void Initialize(WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, IReadOnlyDictionary<PlotKinematicObjectsControllerSlotDescription, HashSet<PhysicsBodyId>> kinematicsInteractIgnoreRigidBodies)
		{
		}
	}
}
