using Models.Models.DescriptionModel;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.WaterZone;
using Models.Models.WorldEntities;
using Models.References.Water;

namespace Models.Models.WaterZoneDestroy
{
	public class WaterZoneDestroyModel
	{
		private readonly WaterZoneModel _model;

		private readonly DescriptionModel<WaterZoneEntityDescription> _descriptionModel;

		public WaterZoneDestroyModel(WaterZoneModel model, DescriptionModel<WaterZoneEntityDescription> descriptionModel)
		{
		}

		public void Destroy(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		private void DestroyPhysics(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		private void DestroyModel(WorldEntitiesModel worldEntitiesModel)
		{
		}
	}
}
