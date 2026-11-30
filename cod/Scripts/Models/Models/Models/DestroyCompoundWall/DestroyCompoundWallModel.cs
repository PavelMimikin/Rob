using Models.Models.DescriptionModel;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.Plot;
using Models.Models.WorldEntities;
using Models.References.Builder;

namespace Models.Models.DestroyCompoundWall
{
	public class DestroyCompoundWallModel
	{
		private readonly PlotModel _plotModel;

		private readonly DescriptionModel<LocationCompoundWallDescription> _descriptionModel;

		public DestroyCompoundWallModel(PlotModel plotModel, DescriptionModel<LocationCompoundWallDescription> descriptionModel)
		{
		}

		public void Destroy(WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}
	}
}
