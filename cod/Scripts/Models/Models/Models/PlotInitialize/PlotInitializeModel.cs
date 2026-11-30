using System.Collections.Generic;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.Plot;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.References.Plot;

namespace Models.Models.PlotInitialize
{
	public class PlotInitializeModel
	{
		private readonly PlotModel _plotModel;

		public PlotInitializeModel(PlotModel plotModel)
		{
		}

		public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, IReadOnlyDictionary<PlotKinematicObjectsControllerSlotDescription, HashSet<PhysicsBodyId>> kinematicsInteractIgnoreRigidBodies)
		{
		}

		private void InitializeModel(WorldEntitiesModel worldEntitiesModel)
		{
		}
	}
}
