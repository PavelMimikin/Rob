using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Input;
using Models.Models.Inputs;

namespace Models.Systems;

public class SetInputSystem : System<(InputsModel inputs, InputModel input, InputModel lastInput)>
{
	protected override void Tick(ITick tick)
	{
	}

	public SetInputSystem()
		: base(0)
	{
	}
}
