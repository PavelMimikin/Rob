using System.Collections.Generic;
using Models.Models.DescriptionModel;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.Plot;
using Models.Models.PlotContainer;
using Models.Models.WorldEntities;
using Models.References.Builder;
using Models.References.PlotContainers;

namespace Models.Models.DestroyMainBuilding
{
	public class DestroyMainBuildingModel
	{
		private readonly PlotModel _plotModel;

		private readonly DescriptionModel<LocationMainBuildingDescription> _descriptionModel;

		private readonly Dictionary<PlotContainerDescription, PlotContainerModel> _plotContainers;

		public DestroyMainBuildingModel(PlotModel plotModel, DescriptionModel<LocationMainBuildingDescription> descriptionModel, Dictionary<PlotContainerDescription, PlotContainerModel> plotContainers)
		{
		}

		public void Destroy(WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}
	}
}
