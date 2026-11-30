using System;
using System.Runtime.CompilerServices;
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

namespace ClientCore.Systems
{
	[TupleElementNames(new string[] { "bodyId", "snapshots", "extrapolations", "subStepSnapshots", "thrustInput", "engineTickData", "waterTickData", "wheels", null })]
	public class HelicopterAnyPredictionSavePhysicsAndTickDataSystem : System<ValueTuple<PhysicsBodyId, TimelineSnapshotsData<HelicopterTimelineData>, TimelineExtrapolationsData<HelicopterTimelineData>, PhysicsEntitySubStepSnapshotsModel, HelicopterThrustInputModel, VehicleEngineTickDataModel, VehicleWaterTickDataModel, ValueTuple<VehicleWheelSuspensionTickDataModel[]>>>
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
}
