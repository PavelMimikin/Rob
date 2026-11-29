using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterController;
using Models.Models.LastPosition;
using Models.Models.TransformModel;

namespace Models.Systems;

public class CharacterControllerStuckInFallingSystem : System<(CharacterControllerModel character, ITransformModel transform, LastPositionModel lastPosition)>
{
	private const float _eps = 0.01f;

	protected override void Tick(ITick tick)
	{
	}

	public CharacterControllerStuckInFallingSystem()
		: base(0)
	{
	}
}
