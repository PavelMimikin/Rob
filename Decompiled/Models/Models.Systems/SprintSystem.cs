using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterInterrupt;
using Models.Models.Request;
using Models.Models.Sprint;
using Models.Models.WorldInterruptModel;
using Models.References.Input;

namespace Models.Systems;

public class SprintSystem : System<(RequestModel<SprintInputDescription> sprintRequest, SprintModel sprintModel, CharacterInterruptModel interruptModel)>
{
	private readonly IWorldInterruptModel _worldInterruptModel;

	public SprintSystem(IWorldInterruptModel worldInterruptModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
