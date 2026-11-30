using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.CharacterValidation;
using Models.Models.QuickSlotSelectProgress;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "quickSlotSelectProgress", "stateModel", "validationModel" })]
	public class FinishQuickSlotSelectionSystem : System<ValueTuple<QuickSlotSelectProgressModel, IBattleCharacterStateModel, CharacterValidationModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public FinishQuickSlotSelectionSystem()
			: base(0)
		{
		}
	}
}
