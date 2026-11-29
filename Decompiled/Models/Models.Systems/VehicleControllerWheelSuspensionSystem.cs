using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Models.Triggers.TriggersEvents;
using Models.Models.VehicleSuspensionSettings;
using Models.Models.VehicleWheelSpring;
using Models.Physics.PhysicsBodies;

namespace Models.Systems;

public abstract class VehicleControllerWheelSuspensionSystem : System<(int id, PhysicsBodyId bodyId, VehicleSuspensionSettingsModel suspensionSettings, VehicleLinksTickDataModel linksTickData, VehicleSleepTickDataModel sleepTickData, (VehicleWheelLoadTickDataModel wheelLoad, VehicleWheelLinkTickDataModel wheelLink, VehicleWheelGroundTickDataModel wheelGround, VehicleWheelSuspensionTickDataModel wheelSuspension, IPrimitiveModel<bool> primitive, VehicleWheelSpringModel wheelSpring)[] wheels, bool isPartialPrediction)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

	private readonly ITriggersEventsModel _triggersEventsModel;

	private readonly PhysicsBodiesModel _physicsBodiesModel;

	private readonly float _invDt;

	private readonly float _invSqrDt;

	private const float _possibleContactDepth = 0.01f;

	protected VehicleControllerWheelSuspensionSystem(PhysicsSceneModel physicsSceneModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, float tickDeltaTime, ITriggersEventsModel triggersEventsModel, PhysicsBodiesModel physicsBodiesModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	protected abstract void DebugLogSuspension(int entityId, int wheelIndex, float springContactDepth, float springContactSpeed, float contactDepth, float contactSpeed, float stiffness, float damper, float linkVelocityAlongSuspensionDirection, float idleForce, float stiffnessForce, float damperForce, float suspensionTotalForce);

	protected abstract void DebugLogSpringLength(int entityId, int wheelIndex, float springLengthFromData, float springLengthCalculated);
}
