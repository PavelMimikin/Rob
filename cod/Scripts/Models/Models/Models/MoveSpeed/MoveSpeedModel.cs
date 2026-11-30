using Models.Models.Aiming;
using Models.Models.CharacterSpeed;
using Models.Models.Crouch;
using Models.Models.MoveDirectionModel;
using Models.Models.PrimitiveModel;
using Models.Models.Surrender;
using Models.References.Character;

namespace Models.Models.MoveSpeed
{
	public class MoveSpeedModel
	{
		private readonly CharacterSpeedModel _characterSpeedModel;

		private readonly IPrimitiveModel<bool> _isSprintingModel;

		private readonly AimingModel _aimingModel;

		private readonly IMoveDirectionModel _moveDirectionModel;

		private readonly CrouchModel _crouchModel;

		private readonly BattleCharacterConfig _config;

		private readonly IPrimitiveModel<bool> _cheatSprintEnabled;

		private readonly SurrenderStateModel _surrenderStateModel;

		private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState;

		public MoveSpeedModel(CharacterSpeedModel characterSpeedModel, IPrimitiveModel<bool> isSprintingModel, AimingModel aimingModel, IMoveDirectionModel moveDirectionModel, CrouchModel crouchModel, BattleCharacterConfig config, IPrimitiveModel<bool> cheatSprintEnabled, SurrenderStateModel surrenderStateModel, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState)
		{
		}

		public float GetSpeed()
		{
			return 0f;
		}
	}
}
