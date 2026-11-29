using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.CharacterReplicatedTransform;
using Models.Models.Knockdown;
using Models.Models.LookDirection;
using Models.Models.TransformModel;
using Models.References.Character;

namespace Models.Systems;

public class RotationPitchSystem : System<(LookDirectionModel lookDirectionModel, BattleCharacterSkeletonDeformationConfig battleCharacterSkeletonDeformationDescription, ITransformModel transformModel, CharacterReplicatedTransformModel replicatedTransformModel, IBattleCharacterStateModel stateModel, KnockdownModel knockdownModel)>
{
	protected override void Tick(ITick tick)
	{
	}

	public RotationPitchSystem()
		: base(0)
	{
	}
}
