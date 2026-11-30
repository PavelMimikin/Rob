using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterDamageZone;
using Models.Models.CharacterController;
using Models.Models.EventModel;
using Models.Models.MoveSpeed;
using Models.Models.PhysicsDebug.Data.BattleCharacter;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.PrimitiveModel;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "character", "moveSpeedModel", "movementInertiaDisabledByCheat", "groundedEvent", "battleCharacterDamageZone" })]
	public class CharacterControllerInputVelocitySystem : System<ValueTuple<int, CharacterControllerModel, MoveSpeedModel, IPrimitiveModel<bool>, IEventModel, BattleCharacterDamageZoneModel>>
	{
		private readonly float _tickDeltaTime;

		private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

		private readonly IPhysicsDebugModel _physicsDebugModel;

		public CharacterControllerInputVelocitySystem(float tickDeltaTime, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private static void UpdateLastInputVelocity(CharacterControllerModel character, IEventModel groundedEvent, PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug)
		{
		}

		private static void UpdateDisabledMovementInputVelocity(CharacterControllerModel character, PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug)
		{
		}

		private static void UpdateGroundMovementWithoutInertiaInputVelocity(CharacterControllerModel character, MoveSpeedModel moveSpeedModel, float velocityModifier, PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug)
		{
		}

		private static void UpdateGroundMovementInputVelocity(CharacterControllerModel character, MoveSpeedModel moveSpeedModel, float velocityModifier, float dt, PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug)
		{
		}

		private static void UpdateSwimmingMovementWithoutInertiaInputVelocity(CharacterControllerModel character, MoveSpeedModel moveSpeedModel, float velocityModifier, PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug)
		{
		}

		private static void UpdateSwimmingMovementInputVelocity(CharacterControllerModel character, MoveSpeedModel moveSpeedModel, float velocityModifier, float dt, PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug)
		{
		}

		private static void UpdateAirMovementInputVelocity(CharacterControllerModel character, PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug)
		{
		}

		private static void UpdateBunnyHopMovementInputVelocity(CharacterControllerModel character, MoveSpeedModel moveSpeedModel, float velocityModifier, float dt, PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug)
		{
		}

		private static void CalculateGroundMovementInputVelocityBasis([In][IsReadOnly] ref Vector3 lookInput, [In][IsReadOnly] ref Vector3 groundNormal, out Vector3 velocityBasisX, out Vector3 velocityBasisY, out Vector3 velocityBasisZ)
		{
			velocityBasisX = default(Vector3);
			velocityBasisY = default(Vector3);
			velocityBasisZ = default(Vector3);
		}

		private static void CalculateFlatMovementInputVelocityBasis([In][IsReadOnly] ref Vector3 lookInput, out Vector3 velocityBasisX, out Vector3 velocityBasisY, out Vector3 velocityBasisZ)
		{
			velocityBasisX = default(Vector3);
			velocityBasisY = default(Vector3);
			velocityBasisZ = default(Vector3);
		}

		private static void CalculateDisabledMovementInputVelocity(out Vector3 velocityDirection, out float velocityMagnitude)
		{
			velocityDirection = default(Vector3);
			velocityMagnitude = default(float);
		}

		private static void CalculateInertiaMovementInputVelocity([In][IsReadOnly] ref Vector2 moveInput, MoveSpeedModel moveSpeedModel, float velocityModifier, [In][IsReadOnly] ref Vector3 lastVelocity, float velocityChangeMaxSpeedXPerTick, float velocityChangeMaxSpeedZPerTick, [In][IsReadOnly] ref Vector3 velocityBasisX, [In][IsReadOnly] ref Vector3 velocityBasisY, [In][IsReadOnly] ref Vector3 velocityBasisZ, PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug, out Vector3 velocityDirection, out float velocityMagnitude)
		{
			velocityDirection = default(Vector3);
			velocityMagnitude = default(float);
		}

		private static void CalculateSimpleMovementInputVelocity([In][IsReadOnly] ref Vector2 moveInput, MoveSpeedModel moveSpeedModel, float velocityModifier, [In][IsReadOnly] ref Vector3 velocityBasisX, [In][IsReadOnly] ref Vector3 velocityBasisZ, out Vector3 velocityDirection, out float velocityMagnitude)
		{
			velocityDirection = default(Vector3);
			velocityMagnitude = default(float);
		}

		private static void CalculateAirMovementInputVelocity([In][IsReadOnly] ref Vector2 moveInput, [In][IsReadOnly] ref Vector3 velocityBasisX, [In][IsReadOnly] ref Vector3 velocityBasisZ, out Vector3 velocityDirection, out float velocityMagnitude)
		{
			velocityDirection = default(Vector3);
			velocityMagnitude = default(float);
		}

		private static void WriteCharacterMovementStateToDebug(PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug, CharacterControllerModel character)
		{
		}

		private static void WriteLastInputVelocityUpdateToDebug(PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug, [In][IsReadOnly] ref Vector3 lastInputVelocityBeforeUpdate, [In][IsReadOnly] ref Vector3 lastInputVelocityAfterUpdate)
		{
		}

		private static void WriteVelocityBasisToDebug(PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug, [In][IsReadOnly] ref Vector3 velocityBasisX, [In][IsReadOnly] ref Vector3 velocityBasisY, [In][IsReadOnly] ref Vector3 velocityBasisZ)
		{
		}

		private static void WriteTargetVelocityDataToDebug(PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug, [In][IsReadOnly] ref Vector3 targetInputVelocityDirection, float targetInputVelocityMagnitude)
		{
		}

		private static void WriteVelocityDataToDebug(PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug, CharacterControllerModel character)
		{
		}
	}
}
