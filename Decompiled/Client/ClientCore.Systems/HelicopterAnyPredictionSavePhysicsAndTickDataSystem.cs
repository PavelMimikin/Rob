using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.HelicopterThrustInput;
using Models.Models.PhysicsEntitySubStepSnapshots;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Physics.PhysicsBodies;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace ClientCore.Systems;

public class HelicopterAnyPredictionSavePhysicsAndTickDataSystem : System<(PhysicsBodyId bodyId, TimelineSnapshotsData<HelicopterTimelineData> snapshots, TimelineExtrapolationsData<HelicopterTimelineData> extrapolations, PhysicsEntitySubStepSnapshotsModel subStepSnapshots, HelicopterThrustInputModel thrustInput, VehicleEngineTickDataModel engineTickData, VehicleWaterTickDataModel waterTickData, VehicleWheelSuspensionTickDataModel[] wheels)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	public HelicopterAnyPredictionSavePhysicsAndTickDataSystem(PhysicsSceneModel physicsSceneModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
