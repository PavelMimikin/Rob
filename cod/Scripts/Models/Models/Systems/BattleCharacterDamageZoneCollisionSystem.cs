using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterDamageZone;
using Models.Models.BattleSystemsAnalytics;
using Models.Models.BodyId;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.TransformModel;
using Models.Physics.PhysicsBodies;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "bodyId", "transform", "battleCharacterDamageZone" })]
	public class BattleCharacterDamageZoneCollisionSystem : System<ValueTuple<int, BodyIdModel, ITransformModel, BattleCharacterDamageZoneModel>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly IBattleSystemsAnalyticsModel _analytics;

		private readonly List<PhysicsBodyId> _touchingBodiesResult;

		public BattleCharacterDamageZoneCollisionSystem(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, IBattleSystemsAnalyticsModel analytics)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
