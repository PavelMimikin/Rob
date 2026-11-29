using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.Knockout;

namespace Models.Systems;

public class ClearAfterKnockoutDelaySystem : System<(IBattleCharacterStateModel stateModel, KnockoutModel knockoutModel)>
{
	protected override void Tick(ITick tick)
	{
	}

	public ClearAfterKnockoutDelaySystem()
		: base(0)
	{
	}
}
