using System.Collections.Generic;
using Models.Data.Settlement.Builder;
using Models.Models.DescriptionModel;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.Plot;
using Models.Models.PlotContainer;
using Models.Models.PrimitiveModel;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.References.Builder;
using Models.References.Plot;
using Models.References.PlotContainers;

namespace Models.Models.InitializeMainBuilding
{
	public class InitializeMainBuildingModel
	{
		private readonly PlotModel _plotModel;

		private readonly IPrimitiveModel<MainBuildingDescription> _slotModel;

		private readonly DescriptionModel<LocationMainBuildingDescription> _descriptionModel;

		private readonly MainBuildingData _data;

		private readonly Dictionary<PlotContainerDescription, PlotContainerModel> _plotContainers;

		public InitializeMainBuildingModel(PlotModel plotModel, IPrimitiveModel<MainBuildingDescription> slotModel, DescriptionModel<LocationMainBuildingDescription> descriptionModel, MainBuildingData data, Dictionary<PlotContainerDescription, PlotContainerModel> plotContainers)
		{
		}

		public void Initialize(WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, IReadOnlyDictionary<PlotKinematicObjectsControllerSlotDescription, HashSet<PhysicsBodyId>> kinematicsInteractIgnoreRigidBodies)
		{
		}
	}
}
