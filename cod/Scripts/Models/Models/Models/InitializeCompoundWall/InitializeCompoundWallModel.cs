using System.Collections.Generic;
using Models.Models.DescriptionModel;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.Plot;
using Models.Models.PrimitiveModel;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.References.Builder;
using Models.References.Plot;

namespace Models.Models.InitializeCompoundWall
{
	public class InitializeCompoundWallModel
	{
		private readonly PlotModel _plotModel;

		private readonly IPrimitiveModel<CompoundWallDescription> _slotModel;

		private readonly DescriptionModel<LocationCompoundWallDescription> _descriptionModel;

		public InitializeCompoundWallModel(PlotModel plotModel, IPrimitiveModel<CompoundWallDescription> slotModel, DescriptionModel<LocationCompoundWallDescription> descriptionModel)
		{
		}

		public void Initialize(WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, IReadOnlyDictionary<PlotKinematicObjectsControllerSlotDescription, HashSet<PhysicsBodyId>> kinematicsInteractIgnoreRigidBodies)
		{
		}
	}
}
