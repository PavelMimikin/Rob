using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.LastLookDirection;
using Models.Models.LookDirectionInput;

namespace Models.Systems;

public class ClearLookDirectionInputSystem : System<(LookDirectionInputModel lookDirectionInput, LastLookDirectionModel lastLookDirectionModel)>
{
	protected override void Tick(ITick tick)
	{
	}

	public ClearLookDirectionInputSystem()
		: base(0)
	{
	}
}
