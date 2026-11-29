using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.ArrestTarget;
using Models.Models.CharacterValidation;

namespace Models.Systems;

public class FinishArrestGettingUpSystem : System<(CharacterValidationModel validationModel, ArrestTargetModel arrestTargetModel)>
{
	protected override void Tick(ITick tick)
	{
	}

	public FinishArrestGettingUpSystem()
		: base(0)
	{
	}
}
