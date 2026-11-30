using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.HitBox.Data;
using Models.HitBox.Interpolation.Collection;
using Models.Models.Aiming;
using Models.Models.EventModel;
using Models.Models.Fire;
using Models.Models.HitBoxes;
using Models.Models.LastSimulatedTickModel;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.Models.Random;
using Models.Models.Raycast;
using Models.Models.ShotArgs;
using Models.Models.ShotDebugInfoModel;
using Models.Models.ShotResultModel;
using Models.Physics.PhysicsBodies;
using Models.Physics.Utils;

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"bodyId", "shotResult", "shotEvent", "shotArgs", "random", "aiming", "shotDebugInfoModel", "indexRollback", "fireModel", null,
		null
	})]
	public class PredictShotSystem : System<ValueTuple<PhysicsBodyId, ShotResultModel, IEventModel, ShotArgsModel, RandomModel, AimingModel, IShotDebugInfoModel, ValueTuple<IPrimitiveModel<long>, FireModel>>>
	{
		private readonly PhysicsSceneModel _sceneModel;

		private readonly HitBoxesModel _hitBoxesModel;

		private readonly LastSimulatedTickModel _lastSimulatedTickModel;

		private readonly RaycastModel _raycastModel;

		private readonly IInterpolatedHitBoxes _interpolatedHitBoxes;

		private readonly RaycastResult _raycastResult;

		public PredictShotSystem(PhysicsSceneModel sceneModel, HitBoxesModel hitBoxesModel, LastSimulatedTickModel lastSimulatedTickModel, RaycastModel raycastModel, IInterpolatedHitBoxes interpolatedHitBoxes)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private HitBoxesData GetHitBoxesData(long simulatedTickIndex, long shotSimulatedTimeOffset, long tickPeriod)
		{
			return null;
		}
	}
}
