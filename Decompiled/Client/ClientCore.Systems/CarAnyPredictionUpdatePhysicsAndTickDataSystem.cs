using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Car;
using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Physics.PhysicsBodies;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace ClientCore.Systems;

public class CarAnyPredictionUpdatePhysicsAndTickDataSystem : System<(PhysicsBodyId bodyId, TimelineSnapshotsData<CarTimelineTickData> tickSnapshots, TimelineExtrapolationsData<CarTimelineTickData> tickExtrapolations, TimelineSnapshotsData<CarTimelineSubTickData> subTickSnapshots, TimelineExtrapolationsData<CarTimelineSubTickData> subTickExtrapolations, CarStateTickDataModel stateTickData, CarBurnoutTickDataModel burnoutTickData, VehicleWaterTickDataModel waterTickData, VehicleEngineTickDataModel engineTickData, (VehicleWheelSuspensionTickDataModel wheelSuspensionTickData, VehicleWheelGroundTickDataModel wheelGroundTickData, CarWheelFrictionTickDataModel wheelFrictionTickData)[] wheels)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	private const float _eps = 1E-08f;

	public CarAnyPredictionUpdatePhysicsAndTickDataSystem(PhysicsSceneModel physicsSceneModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private void UpdatePhysicsScene(in CarTimelineTickData timelineTickData, in CarTimelineSubTickData timelineSubTickData, PhysicsBodyId bodyId)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void UpdateWheel(in CarWheelTimelineTickData timelineTickData, (VehicleWheelSuspensionTickDataModel wheelSuspensionTickData, VehicleWheelGroundTickDataModel wheelGroundTickData, CarWheelFrictionTickDataModel wheelFrictionTickData) wheelTickData)
	{
	}
}
