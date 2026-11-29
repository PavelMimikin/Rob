using System.Numerics;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterController;
using Models.Models.LookDirection;
using Models.Models.PhysicsDebug.Data.BattleCharacter;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.PrimitiveModel;
using Models.Models.VectorInput;

namespace Models.Systems;

public class CharacterControllerInputSystem : System<(int id, CharacterControllerModel character, VectorInputModel moveInput, LookDirectionModel lookDirectionInput, IPrimitiveModel<bool> hasMovementIntention)>
{
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

	private readonly IPhysicsDebugModel _physicsDebugModel;

	public CharacterControllerInputSystem(PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private static void WriteInputToDebug(PhysicsDebugBattleCharacterTickData physicsDebug, in Vector2 moveInput, in Vector3 lookInput)
	{
	}
}
