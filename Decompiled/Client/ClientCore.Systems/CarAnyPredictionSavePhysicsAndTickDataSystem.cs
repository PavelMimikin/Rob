using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarSteering;
using Models.Models.PhysicsEntitySubStepSnapshots;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Car;
using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Physics.PhysicsBodies;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace ClientCore.Systems;

public class CarAnyPredictionSavePhysicsAndTickDataSystem : System<(PhysicsBodyId bodyId, TimelineSnapshotsData<CarTimelineTickData> tickSnapshots, TimelineExtrapolationsData<CarTimelineTickData> tickExtrapolations, TimelineSnapshotsData<CarTimelineSubTickData> subTickSnapshots, TimelineExtrapolationsData<CarTimelineSubTickData> subTickExtrapolations, PhysicsEntitySubStepSnapshotsModel subStepSnapshots, CarStateTickDataModel stateTickData, CarBurnoutTickDataModel burnoutTickData, VehicleWaterTickDataModel waterTickData, CarSteeringModel steering, VehicleEngineTickDataModel engineTickData, (VehicleWheelSuspensionTickDataModel wheelSuspensionTickData, VehicleWheelGroundTickDataModel wheelGroundTickData, CarWheelFrictionTickDataModel wheelFrictionTickData)[] wheels)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	public CarAnyPredictionSavePhysicsAndTickDataSystem(PhysicsSceneModel physicsSceneModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static CarWheelTimelineTickData BuildWheelTimelineTickData((VehicleWheelSuspensionTickDataModel wheelSuspensionTickData, VehicleWheelGroundTickDataModel wheelGroundTickData, CarWheelFrictionTickDataModel wheelFrictionTickData) wheelTickData)
	{
		return default;
	}
}
