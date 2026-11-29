using System.Numerics;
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

namespace Models.Systems;

public class CharacterControllerInputVelocitySystem : System<(int id, CharacterControllerModel character, MoveSpeedModel moveSpeedModel, IPrimitiveModel<bool> movementInertiaDisabledByCheat, IEventModel groundedEvent, BattleCharacterDamageZoneModel battleCharacterDamageZone)>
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

	private static void CalculateGroundMovementInputVelocityBasis(in Vector3 lookInput, in Vector3 groundNormal, out Vector3 velocityBasisX, out Vector3 velocityBasisY, out Vector3 velocityBasisZ)
	{
		velocityBasisX = default;
		velocityBasisY = default;
		velocityBasisZ = default;
	}

	private static void CalculateFlatMovementInputVelocityBasis(in Vector3 lookInput, out Vector3 velocityBasisX, out Vector3 velocityBasisY, out Vector3 velocityBasisZ)
	{
		velocityBasisX = default;
		velocityBasisY = default;
		velocityBasisZ = default;
	}

	private static void CalculateDisabledMovementInputVelocity(out Vector3 velocityDirection, out float velocityMagnitude)
	{
		velocityDirection = default;
		velocityMagnitude = default;
	}

	private static void CalculateInertiaMovementInputVelocity(in Vector2 moveInput, MoveSpeedModel moveSpeedModel, float velocityModifier, in Vector3 lastVelocity, float velocityChangeMaxSpeedXPerTick, float velocityChangeMaxSpeedZPerTick, in Vector3 velocityBasisX, in Vector3 velocityBasisY, in Vector3 velocityBasisZ, PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug, out Vector3 velocityDirection, out float velocityMagnitude)
	{
		velocityDirection = default;
		velocityMagnitude = default;
	}

	private static void CalculateSimpleMovementInputVelocity(in Vector2 moveInput, MoveSpeedModel moveSpeedModel, float velocityModifier, in Vector3 velocityBasisX, in Vector3 velocityBasisZ, out Vector3 velocityDirection, out float velocityMagnitude)
	{
		velocityDirection = default;
		velocityMagnitude = default;
	}

	private static void CalculateAirMovementInputVelocity(in Vector2 moveInput, in Vector3 velocityBasisX, in Vector3 velocityBasisZ, out Vector3 velocityDirection, out float velocityMagnitude)
	{
		velocityDirection = default;
		velocityMagnitude = default;
	}

	private static void WriteCharacterMovementStateToDebug(PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug, CharacterControllerModel character)
	{
	}

	private static void WriteLastInputVelocityUpdateToDebug(PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug, in Vector3 lastInputVelocityBeforeUpdate, in Vector3 lastInputVelocityAfterUpdate)
	{
	}

	private static void WriteVelocityBasisToDebug(PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug, in Vector3 velocityBasisX, in Vector3 velocityBasisY, in Vector3 velocityBasisZ)
	{
	}

	private static void WriteTargetVelocityDataToDebug(PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug, in Vector3 targetInputVelocityDirection, float targetInputVelocityMagnitude)
	{
	}

	private static void WriteVelocityDataToDebug(PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug, CharacterControllerModel character)
	{
	}
}
