using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.MoveDirectionModel;
using Models.Models.TransformModel;
using Models.Models.VectorInput;
using Models.References.Character;

namespace Models.Systems;

public class MoveDirectionSystem : System<(BattleCharacterConfig battleCharacterDescription, VectorInputModel moveInputModel, IMoveDirectionModel moveDirectionInput, ITransformModel transform)>
{
	private const float _eps = 0.01f;

	protected override void Tick(ITick tick)
	{
	}

	public MoveDirectionSystem()
		: base(0)
	{
	}
}
