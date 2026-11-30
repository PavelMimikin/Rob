using Models.Models.BuilderDoor;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.WorldEntities;
using Models.References.Door;

namespace Models.Models.BuilderDoorInitialize
{
	public class BuilderDoorInitializeModel
	{
		private readonly BuilderDoorModel _model;

		public BuilderDoorInitializeModel(BuilderDoorModel model)
		{
		}

		public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, DoorStateDescription state, LocationBuilderDoorDescription description)
		{
		}
	}
}
