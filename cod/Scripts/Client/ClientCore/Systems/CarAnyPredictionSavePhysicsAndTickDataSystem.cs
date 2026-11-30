using System;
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

namespace ClientCore.Systems
{
	[TupleElementNames(new string[]
	{
		"bodyId", "tickSnapshots", "tickExtrapolations", "subTickSnapshots", "subTickExtrapolations", "subStepSnapshots", "stateTickData", "burnoutTickData", "waterTickData", "steering",
		"engineTickData", "wheels", null, null, null, null, null, "wheelSuspensionTickData", "wheelGroundTickData", "wheelFrictionTickData"
	})]
	public class CarAnyPredictionSavePhysicsAndTickDataSystem : System<ValueTuple<PhysicsBodyId, TimelineSnapshotsData<CarTimelineTickData>, TimelineExtrapolationsData<CarTimelineTickData>, TimelineSnapshotsData<CarTimelineSubTickData>, TimelineExtrapolationsData<CarTimelineSubTickData>, PhysicsEntitySubStepSnapshotsModel, CarStateTickDataModel, ValueTuple<CarBurnoutTickDataModel, VehicleWaterTickDataModel, CarSteeringModel, VehicleEngineTickDataModel, ValueTuple<VehicleWheelSuspensionTickDataModel, VehicleWheelGroundTickDataModel, CarWheelFrictionTickDataModel>[]>>>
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
		private static CarWheelTimelineTickData BuildWheelTimelineTickData([TupleElementNames(new string[] { "wheelSuspensionTickData", "wheelGroundTickData", "wheelFrictionTickData" })] ValueTuple<VehicleWheelSuspensionTickDataModel, VehicleWheelGroundTickDataModel, CarWheelFrictionTickDataModel> wheelTickData)
		{
			return default(CarWheelTimelineTickData);
		}
	}
}
