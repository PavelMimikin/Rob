using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Surrender.InputModel;
using Game.Shared.Models;
using Models.Models.CrouchStandUp;
using Models.Prediction.BattleInput;

namespace Game.Battle.Inputs.Updaters.Keyboard
{
	public class KeyboardSurrenderInputUpdater : IUpdater
	{
		private const float _stopCooldown = 0.65f;

		private readonly SurrenderInputModel.KeyboardInputModel _keyboardInput;

		private readonly BattleInputModel _battleInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly LocalizationKeys _localizationKeys;

		private readonly CrouchStandUpModel _crouchStandUpModel;

		private float _stopCooldownEndTs;

		public KeyboardSurrenderInputUpdater(SurrenderInputModel.KeyboardInputModel keyboardInput, BattleInputModel battleInputModel, IBattleEntitiesModel battleEntitiesModel, INow now, PersonalNotificationModel personalNotificationModel, LocalizationKeys localizationKeys, CrouchStandUpModel crouchStandUpModel)
		{
		}

		public void Update()
		{
		}

		private void SetSurrenderInputToStop()
		{
		}
	}
}
