using System.Collections.Generic;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterDamageZone;
using Models.Models.BattleSystemsAnalytics;
using Models.Models.BodyId;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.TransformModel;
using Models.Physics.PhysicsBodies;

namespace Models.Systems;

public class BattleCharacterDamageZoneCollisionSystem : System<(int id, BodyIdModel bodyId, ITransformModel transform, BattleCharacterDamageZoneModel battleCharacterDamageZone)>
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
