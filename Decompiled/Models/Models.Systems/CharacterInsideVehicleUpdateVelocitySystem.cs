using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.CharacterVelocity;

namespace Models.Systems;

public class CharacterInsideVehicleUpdateVelocitySystem : System<(CharacterVelocityModel velocityModel, IBattleCharacterStateModel stateModel)>
{
	private const float _eps = 1E-05f;

	protected override void Tick(ITick tick)
	{
	}

	public CharacterInsideVehicleUpdateVelocitySystem()
		: base(0)
	{
	}
}
