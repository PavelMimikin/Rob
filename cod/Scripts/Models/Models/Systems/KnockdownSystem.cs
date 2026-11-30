using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Knockdown;
using Models.Models.KnockdownLeaveState;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.WorldModel.SafeZoneWorld;
using Models.Models.WorldModel.TeleportWorld;
using Models.Physics.PhysicsBodies;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "bodyId", "knockdown", "knockdownLeaveState" })]
	public class KnockdownSystem : System<ValueTuple<PhysicsBodyId, KnockdownModel, KnockdownLeaveStateModel>>
	{
		private readonly TeleportWorldModel _teleport;

		private readonly SafeZoneWorldModel _safeZone;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly PhysicsSceneModel _physicsSceneModel;

		public KnockdownSystem(TeleportWorldModel teleport, SafeZoneWorldModel safeZone, PhysicsBodiesModel physicsBodiesModel, PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private void TeleportKnockedDownBattleCharacterToSafeZone(long now, PhysicsBodyId bodyId, bool canUseVerticalWarp)
		{
		}
	}
}
