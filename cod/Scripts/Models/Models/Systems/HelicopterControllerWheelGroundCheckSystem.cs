using Models.Models.PhysicsBodies;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle.Wheel;

namespace Models.Systems
{
	public class HelicopterControllerWheelGroundCheckSystem : VehicleControllerWheelGroundCheckSystem
	{
		private readonly IPhysicsDebugModel _physicsDebugModel;

		public HelicopterControllerWheelGroundCheckSystem(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
			: base(null, null, null)
		{
		}

		protected override void DebugLogGroundFound(int entityId, int wheelIndex, VehicleWheelGroundTickDataModel wheelGroundTickData)
		{
		}

		protected override void DebugLogGroundNotFound(int entityId, int wheelIndex)
		{
		}
	}
}
