using Models.Models.ArrestTarget;
using Models.Models.CharacterHideObjectState;
using Models.Models.InVehicle;
using Models.Models.Knockout;
using Models.Models.PrimitiveModel;
using Models.References.Character;

namespace Models.Models.BattleCharacterStateModel
{
	public class BattleCharacterStateModel : IBattleCharacterStateModel
	{
		private readonly IPrimitiveModel<bool> _isDeadModel;

		private readonly InVehicleModel _inVehicleModel;

		private readonly ICharacterHiddenStateModel _characterHiddenStateModel;

		private readonly ArrestTargetModel _arrestTargetModel;

		private readonly KnockoutModel _knockoutModel;

		private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState;

		public BattleCharacterState Value
		{
			get
			{
				return BattleCharacterState.Idle;
			}
		}

		public BattleCharacterStateModel(IPrimitiveModel<bool> isDeadModel, InVehicleModel inVehicleModel, ICharacterHiddenStateModel characterHiddenStateModel, ArrestTargetModel arrestTargetModel, KnockoutModel knockoutModel, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState)
		{
		}
	}
}
