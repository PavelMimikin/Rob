using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterController;
using Models.Models.Crouch;
using Models.Models.EventModel;
using Models.Models.Knockout;
using Models.Models.PhysicsDebug.Data.BattleCharacter;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.PhysicsScene;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "entityId", "character", "crouch", "knockout", "enteredDeepWaterEvent" })]
	public class CharacterControllerHeightAboveWaterSystem : System<ValueTuple<int, CharacterControllerModel, CrouchModel, KnockoutModel, IEventModel>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

		private readonly IPhysicsDebugModel _physicsDebugModel;

		public CharacterControllerHeightAboveWaterSystem(PhysicsSceneModel physicsSceneModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private static void WriteWaterFoundToDebug(PhysicsDebugBattleCharacterHeightAboveWaterTickData physicsDebug, CharacterControllerModel character)
		{
		}

		private static void WritePhysicsStateToDebug(PhysicsDebugBattleCharacterHeightAboveWaterTickData physicsDebug, PhysicsSceneModel physicsSceneModel, CharacterControllerModel character)
		{
		}

		private static void WriteCharacterCapsuleStateToDebug(PhysicsDebugBattleCharacterHeightAboveWaterTickData physicsDebug, CharacterControllerModel character)
		{
		}

		private static void WriteCharacterHeightAboveWaterToDebug(PhysicsDebugBattleCharacterHeightAboveWaterTickData physicsDebug, CharacterControllerModel character, float characterTopPointY, float characterHeightAboveWater)
		{
		}

		private static void WriteDeepWaterByCrouchToDebug(PhysicsDebugBattleCharacterHeightAboveWaterTickData physicsDebug, CharacterControllerModel character, float characterHeightAboveWater)
		{
		}

		private static void WriteDeepWaterByKnockoutToDebug(PhysicsDebugBattleCharacterHeightAboveWaterTickData physicsDebug)
		{
		}

		private static void WriteResultToDebug(PhysicsDebugBattleCharacterHeightAboveWaterTickData physicsDebug, CharacterControllerModel character)
		{
		}
	}
}
