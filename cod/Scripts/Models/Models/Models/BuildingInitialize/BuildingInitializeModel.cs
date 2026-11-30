using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils;
using Models.Models.AccessEntity;
using Models.Models.Cameras;
using Models.Models.LootObjectModel.Random;
using Models.Models.LootObjectModel.Static;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.VigilantNpcs;
using Models.Physics.PhysicsBodies;
using Models.References.Building;
using Models.References.Physics;
using Models.Utils.Data.Colliders;
using Models.Utils.Pool;

namespace Models.Models.BuildingInitialize
{
	public class BuildingInitializeModel
	{
		private readonly LocationBuildingDescription _locationBuildingDescription;

		private readonly CamerasModel _camerasModel;

		private readonly List<PhysicsBodyId> _cameraBodies;

		private readonly VigilantNpcsModel _vigilantNpcsModel;

		private readonly List<PhysicsBodyId> _triggerZoneBodies;

		private readonly List<PhysicsBodyId> _vigilantNpcsBodies;

		private readonly IEnumerable<StaticLootObjectModel> _staticLootObjectModels;

		private readonly List<CollidersIdData> _staticLootCollidersIdData;

		private readonly IEnumerable<RandomLootObjectModel> _randomLootObjectModels;

		private readonly List<CollidersIdData> _randomLootCollidersIdData;

		private readonly Pool<CollidersIdData> _collidersIdDataPool;

		private readonly List<AccessEntityModel> _accessEntities;

		private readonly PhysicsMaterialConfig _physicsMaterialConfig;

		public BuildingInitializeModel(LocationBuildingDescription locationBuildingDescription, CamerasModel camerasModel, List<PhysicsBodyId> cameraBodies, List<PhysicsBodyId> vigilantNpcsBodies, VigilantNpcsModel vigilantNpcsModel, List<PhysicsBodyId> triggerZoneBodies, IEnumerable<StaticLootObjectModel> staticLootObjectModels, List<CollidersIdData> staticLootCollidersIdData, IEnumerable<RandomLootObjectModel> randomLootObjectModels, List<CollidersIdData> randomLootCollidersIdData, Pool<CollidersIdData> collidersIdDataPool, List<AccessEntityModel> accessEntities)
		{
		}

		public void Initialize(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		private void InitStaticLootObjects(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public void InitializeRandomLootObjects(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		private void InitVigilantNpcs(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		private void InitCameras(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		private PhysicsBodyId AddTrigger([In][IsReadOnly] ref OBB zoneObb, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
			return default(PhysicsBodyId);
		}

		private void InitAccessEntities(PhysicsBodiesModel physicsBodiesModel)
		{
		}
	}
}
