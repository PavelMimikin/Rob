using System.Numerics;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterController;
using Models.Models.LookDirection;
using Models.Models.Sprint;
using Models.Models.TransformModel;
using Models.References.Character;

namespace Models.Systems;

public class AdaptMoveInputToSprintSystem : System<(CharacterControllerModel characterController, SprintModel sprint, ITransformModel transform, LookDirectionModel lookDirection)>
{
	protected override void Tick(ITick tick)
	{
	}

	private static Vector2 RotateYawVectorTowardsMoveInput(Vector2 current, Vector2 target, PhysicsCharacterConfig config)
	{
		return default;
	}

	public AdaptMoveInputToSprintSystem()
		: base(0)
	{
	}
}
