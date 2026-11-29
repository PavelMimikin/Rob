using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.BattleStance;
using Models.Models.CharacterVelocity;
using Models.Models.Knockdown;
using Models.Models.LookDirection;
using Models.Models.TransformModel;
using Models.Models.Turning;
using Models.References.Character;

namespace Models.Systems;

public class TurningSystem : System<(TurningModel turningModel, CharacterVelocityModel velocityModel, ITransformModel transformModel, LookDirectionModel lookDirectionModel, BattleCharacterSkeletonDeformationConfig battleCharacterSkeletonDeformationDescription, BattleStanceModel battleStanceModel, IBattleCharacterStateModel stateModel, KnockdownModel knockdownModel)>
{
	private const float _eps = 1E-05f;

	protected override void Tick(ITick tick)
	{
	}

	public TurningSystem()
		: base(0)
	{
	}
}
