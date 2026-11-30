using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.CharacterController;
using Models.Models.BattleCharacterDamageZone;
using Models.Models.CharacterController;
using Models.Models.PhysicsDebug.Data.BattleCharacter;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.PhysicsScene;
using Models.Utils.Collections.EventsSet;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "character", "jumpStartVelocityY", "battleCharacterDamageZone" })]
	public class CharacterControllerExtraVerticalVelocitySystem : System<ValueTuple<int, CharacterControllerModel, float, BattleCharacterDamageZoneModel>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly float _tickDeltaTime;

		private readonly IEventsSet<CharacterControllerAirVelocityYChangedEvent> _airVelocityYChangeEvents;

		private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

		private readonly IPhysicsDebugModel _physicsDebugModel;

		public CharacterControllerExtraVerticalVelocitySystem(PhysicsSceneModel physicsSceneModel, float tickDeltaTime, IEventsSet<CharacterControllerAirVelocityYChangedEvent> airVelocityYChangeEvents, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private void UpdateDisabledMovementVerticalVelocity(CharacterControllerModel character, PhysicsDebugBattleCharacterTickData physicsDebug)
		{
		}

		private void UpdateGroundMovementVerticalVelocity(CharacterControllerModel character, PhysicsDebugBattleCharacterTickData physicsDebug)
		{
		}

		private void UpdateSwimmingMovementVerticalVelocity(CharacterControllerModel character, PhysicsDebugBattleCharacterTickData physicsDebug)
		{
		}

		private void UpdateAirMovementVerticalVelocity(CharacterControllerModel character, BattleCharacterDamageZoneModel battleCharacterDamageZone, PhysicsDebugBattleCharacterTickData physicsDebug)
		{
		}

		private void UpdateStartJumpMovementVerticalVelocity(CharacterControllerModel character, float jumpStartVelocityY, PhysicsDebugBattleCharacterTickData physicsDebug)
		{
		}

		private void RecalculateAirVelocityYByGravity(CharacterControllerModel character, float gravity, float oldAirVelocityY, out float newAirVelocityY, out float newAirIntegratedVelocityY)
		{
			newAirVelocityY = default(float);
			newAirIntegratedVelocityY = default(float);
		}

		private bool TryRecalculateAirVelocityYForWaterSoftCollision(CharacterControllerModel character, float gravity, float airVelocityY, float airIntegratedVelocityY, out float newAirVelocityY, out float newAirIntegratedVelocityY)
		{
			newAirVelocityY = default(float);
			newAirIntegratedVelocityY = default(float);
			return false;
		}

		private void RecalculateAirVelocityYByDamageZone(BattleCharacterDamageZoneModel battleCharacterDamageZone, float airVelocityY, float airIntegratedVelocityY, out float newAirVelocityY, out float newAirIntegratedVelocityY)
		{
			newAirVelocityY = default(float);
			newAirIntegratedVelocityY = default(float);
		}

		private void SetAirVelocityY(CharacterControllerModel character, float airVelocityY, float airIntegratedVelocityY, bool waterSoftCollisionCorrection, PhysicsDebugBattleCharacterTickData physicsDebug)
		{
		}

		private static void WriteVelocityDataToDebug(PhysicsDebugBattleCharacterTickData physicsDebug, CharacterMovementType movementType, float airVelocityY, float airIntegratedVelocityY)
		{
		}

		private static void WriteVerticalVelocityChangeEventDataToDebug(PhysicsDebugBattleCharacterTickData physicsDebug, ref CharacterControllerAirVelocityYChangedEvent eventData)
		{
		}
	}
}
