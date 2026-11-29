using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterValidation;
using Models.Models.Fire;

namespace Models.Systems;

public class StopFireSystem : System<(FireModel fireModel, CharacterValidationModel validationModel)>
{
	protected override void Tick(ITick tick)
	{
	}

	public StopFireSystem()
		: base(0)
	{
	}
}
