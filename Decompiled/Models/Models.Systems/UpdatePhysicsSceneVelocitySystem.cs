using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.CharacterVelocity;
using Models.Models.LastPosition;
using Models.Models.TransformModel;

namespace Models.Systems;

public class UpdatePhysicsSceneVelocitySystem : System<(ITransformModel transformModel, LastPositionModel lastPositionModel, CharacterVelocityModel velocityModel, IBattleCharacterStateModel stateModel)>
{
	private const float _eps = 1E-05f;

	protected override void Tick(ITick tick)
	{
	}

	public UpdatePhysicsSceneVelocitySystem()
		: base(0)
	{
	}
}
