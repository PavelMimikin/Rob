using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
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

namespace ClientCore.Systems
{
	[TupleElementNames(new string[]
	{
		"bodyId", "tickSnapshots", "tickExtrapolations", "subTickSnapshots", "subTickExtrapolations", "stateTickData", "burnoutTickData", "waterTickData", "engineTickData", "wheels",
		null, null, null, "wheelSuspensionTickData", "wheelGroundTickData", "wheelFrictionTickData"
	})]
	public class CarAnyPredictionUpdatePhysicsAndTickDataSystem : System<ValueTuple<PhysicsBodyId, TimelineSnapshotsData<CarTimelineTickData>, TimelineExtrapolationsData<CarTimelineTickData>, TimelineSnapshotsData<CarTimelineSubTickData>, TimelineExtrapolationsData<CarTimelineSubTickData>, CarStateTickDataModel, CarBurnoutTickDataModel, ValueTuple<VehicleWaterTickDataModel, VehicleEngineTickDataModel, ValueTuple<VehicleWheelSuspensionTickDataModel, VehicleWheelGroundTickDataModel, CarWheelFrictionTickDataModel>[]>>>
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

		private void UpdatePhysicsScene([In][IsReadOnly] ref CarTimelineTickData timelineTickData, [In][IsReadOnly] ref CarTimelineSubTickData timelineSubTickData, PhysicsBodyId bodyId)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void UpdateWheel([In][IsReadOnly] ref CarWheelTimelineTickData timelineTickData, [TupleElementNames(new string[] { "wheelSuspensionTickData", "wheelGroundTickData", "wheelFrictionTickData" })] ValueTuple<VehicleWheelSuspensionTickDataModel, VehicleWheelGroundTickDataModel, CarWheelFrictionTickDataModel> wheelTickData)
		{
		}
	}
}
