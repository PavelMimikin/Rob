using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.DescriptionModel;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.WaterZone;
using Models.Models.WorldEntities;
using Models.References.Water;

namespace Models.Models.WaterZoneInitialize
{
	public class WaterZoneInitializeModel
	{
		private readonly WaterZoneModel _model;

		private readonly DescriptionModel<WaterZoneEntityDescription> _descriptionModel;

		public WaterZoneInitializeModel(WaterZoneModel model, DescriptionModel<WaterZoneEntityDescription> descriptionModel)
		{
		}

		public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, WaterZoneEntityDescription description, [In][IsReadOnly] ref Vector3 parentPosition, [In][IsReadOnly] ref Quaternion parentOrientation)
		{
		}

		private void InitializePhysics(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, WaterZoneEntityDescription description, [In][IsReadOnly] ref Vector3 parentPosition, [In][IsReadOnly] ref Quaternion parentOrientation)
		{
		}

		private void InitializeModel(WorldEntitiesModel worldEntitiesModel)
		{
		}
	}
}
