using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.CharacterValidation;
using Models.Models.QuickSlotSelectProgress;

namespace Models.Systems;

public class FinishQuickSlotSelectionSystem : System<(QuickSlotSelectProgressModel quickSlotSelectProgress, IBattleCharacterStateModel stateModel, CharacterValidationModel validationModel)>
{
	protected override void Tick(ITick tick)
	{
	}

	public FinishQuickSlotSelectionSystem()
		: base(0)
	{
	}
}
