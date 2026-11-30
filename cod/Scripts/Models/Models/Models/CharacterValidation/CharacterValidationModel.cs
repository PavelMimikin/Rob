using Models.Models.BattleCharacterStateModel;
using Models.Models.Knockdown;
using Models.Models.Knockout;
using Models.Models.Revival;

namespace Models.Models.CharacterValidation
{
	public class CharacterValidationModel
	{
		private readonly IBattleCharacterStateModel _stateModel;

		private readonly KnockdownModel _knockdownModel;

		private readonly RevivalModel _revivalModel;

		private readonly KnockoutModel _knockoutModel;

		public CharacterValidationModel(IBattleCharacterStateModel stateModel, KnockdownModel knockdownModel, RevivalModel revivalModel, KnockoutModel knockoutModel)
		{
		}

		public bool CanPerformIdleActions()
		{
			return false;
		}

		public bool CanPerformKnockoutActions(long now)
		{
			return false;
		}

		public bool CanPerformInVehicleActions()
		{
			return false;
		}

		public bool CanPerformHiddenActions()
		{
			return false;
		}

		public bool CanPerformSwimmingActions()
		{
			return false;
		}

		private bool CanPerformActions()
		{
			return false;
		}
	}
}
