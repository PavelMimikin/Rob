using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Physics.PhysicsBodies;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace ClientCore.Systems
{
	[TupleElementNames(new string[] { "bodyId", "snapshots", "extrapolations", "engineTickData", "waterTickData", "wheels" })]
	public class HelicopterAnyPredictionUpdatePhysicsAndTickDataSystem : System<ValueTuple<PhysicsBodyId, TimelineSnapshotsData<HelicopterTimelineData>, TimelineExtrapolationsData<HelicopterTimelineData>, VehicleEngineTickDataModel, VehicleWaterTickDataModel, VehicleWheelSuspensionTickDataModel[]>>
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

		private void UpdatePhysicsScene([In][IsReadOnly] ref HelicopterTimelineData timelineData, PhysicsBodyId bodyId)
		{
		}
	}
}
