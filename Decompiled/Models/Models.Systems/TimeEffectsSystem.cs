using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.Health;
using Models.Models.TimeEffectsModel;

namespace Models.Systems;

public class TimeEffectsSystem : System<(ITimeEffectsModel effectsModel, IBattleCharacterStateModel stateModel, HealthModel healthModel)>
{
	protected override void Tick(ITick tick)
	{
	}

	public TimeEffectsSystem()
		: base(0)
	{
	}
}
