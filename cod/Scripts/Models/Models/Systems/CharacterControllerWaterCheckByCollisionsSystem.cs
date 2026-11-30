using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterController;
using Models.Models.PhysicsDebug.Data.BattleCharacter;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.PhysicsScene;
using Models.Models.WorldTickData;
using Models.Models.WorldWaterZonesModel;
using Models.Physics.PhysicsBodies;
using Models.References.Character;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "entityId", "character" })]
	public class CharacterControllerWaterCheckByCollisionsSystem : System<ValueTuple<int, CharacterControllerModel>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly IWorldWaterZonesModel _worldWaterZones;

		private readonly WorldTickData _worldTickData;

		private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

		private readonly IPhysicsDebugModel _physicsDebugModel;

		public CharacterControllerWaterCheckByCollisionsSystem(PhysicsSceneModel physicsSceneModel, IWorldWaterZonesModel worldWaterZones, WorldTickData worldTickData, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private static void WriteStateToDebug(PhysicsDebugBattleCharacterWaterCheckByCollisionsTickData physicsDebug, CharacterControllerStateDescription characterState, bool isWaterCheckState)
		{
		}

		private static void WritePhysicsStateToDebug(PhysicsDebugBattleCharacterWaterCheckByCollisionsTickData physicsDebug, PhysicsSceneModel physicsSceneModel, PhysicsBodyId bodyId)
		{
		}

		private static void WriteResultToDebug(PhysicsDebugBattleCharacterWaterCheckByCollisionsTickData physicsDebug, int waterEntityId, float waterSurfacePlaneDistance)
		{
		}
	}
}
