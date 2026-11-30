using Models.Models.PhysicsBodies;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.PhysicsScene;
using Models.Models.Triggers.TriggersEvents;

namespace Models.Systems
{
	public class HelicopterControllerWheelSuspensionSystem : VehicleControllerWheelSuspensionSystem
	{
		private readonly IPhysicsDebugModel _physicsDebugModel;

		public HelicopterControllerWheelSuspensionSystem(PhysicsSceneModel physicsSceneModel, float tickDeltaTime, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel, ITriggersEventsModel triggersEventsModel, PhysicsBodiesModel physicsBodiesModel)
			: base(null, null, 0f, null, null)
		{
		}

		protected override void DebugLogSuspension(int entityId, int wheelIndex, float springContactDepth, float springContactSpeed, float contactDepth, float contactSpeed, float stiffness, float damper, float linkVelocityAlongSuspensionDirection, float idleForce, float stiffnessForce, float damperForce, float suspensionTotalForce)
		{
		}

		protected override void DebugLogSpringLength(int entityId, int wheelIndex, float springLengthFromData, float springLengthCalculated)
		{
		}
	}
}
