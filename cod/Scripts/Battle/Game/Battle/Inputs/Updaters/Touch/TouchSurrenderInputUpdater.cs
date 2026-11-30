using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Surrender.InputModel;
using Game.Shared.Models;
using Models.Models.CrouchStandUp;
using Models.Prediction.BattleInput;

namespace Game.Battle.Inputs.Updaters.Touch
{
	public class TouchSurrenderInputUpdater : IUpdater
	{
		private readonly SurrenderInputModel.TouchInputModel _touchInput;

		private readonly BattleInputModel _battleInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly LocalizationKeys _localizationKeys;

		private readonly CrouchStandUpModel _crouchStandUpModel;

		public TouchSurrenderInputUpdater(SurrenderInputModel.TouchInputModel touchInput, BattleInputModel battleInputModel, IBattleEntitiesModel battleEntitiesModel, INow now, PersonalNotificationModel personalNotificationModel, LocalizationKeys localizationKeys, CrouchStandUpModel crouchStandUpModel)
		{
		}

		public void Update()
		{
		}
	}
}
