using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Physics.PhysicsBodies;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace ClientCore.Systems;

public class HelicopterAnyPredictionUpdatePhysicsAndTickDataSystem : System<(PhysicsBodyId bodyId, TimelineSnapshotsData<HelicopterTimelineData> snapshots, TimelineExtrapolationsData<HelicopterTimelineData> extrapolations, VehicleEngineTickDataModel engineTickData, VehicleWaterTickDataModel waterTickData, VehicleWheelSuspensionTickDataModel[] wheels)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	private const float _eps = 1E-08f;

	public HelicopterAnyPredictionUpdatePhysicsAndTickDataSystem(PhysicsSceneModel physicsSceneModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private void UpdatePhysicsScene(in HelicopterTimelineData timelineData, PhysicsBodyId bodyId)
	{
	}
}
