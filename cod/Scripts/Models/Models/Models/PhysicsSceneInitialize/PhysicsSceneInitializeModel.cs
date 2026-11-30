using Models.Models.PhysicsScene;
using Models.Physics.Scene;
using Models.Physics.Utils.PhysicsSpatialStructSettings;
using Models.References.Physics;

namespace Models.Models.PhysicsSceneInitialize
{
	public class PhysicsSceneInitializeModel
	{
		public void Initialize(PhysicsSceneModel physicsSceneModel, IPhysicsSpatialStructSettings spatialStructSettings, PhysicsSceneSettingsDescription settings, float gameTickDeltaTime, int physicsTicksCountPerGameTick)
		{
		}

		public void Initialize(PhysicsSceneModel physicsSceneModel, PhysicsData preInitializedPhysicsData, PhysicsSceneSettingsDescription settings, float gameTickDeltaTime, int physicsTicksCountPerGameTick)
		{
		}

		public void Free(PhysicsSceneModel physicsSceneModel)
		{
		}

		private PhysicsSceneContext BuildPhysicsSceneContext(PhysicsSceneSettingsDescription settings, float gameTickDeltaTime, int physicsTicksCountPerGameTick)
		{
			return null;
		}

		private void InitPhysicsData(PhysicsData physicsData, PhysicsSceneContext context, IPhysicsSpatialStructSettings spatialStructSettings)
		{
		}
	}
}
