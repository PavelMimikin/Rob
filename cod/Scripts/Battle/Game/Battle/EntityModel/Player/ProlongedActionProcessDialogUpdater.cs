using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Player.ProlongedActions;
using Models.Models.BattleCharacter;
using Models.Models.PredictionExtraTime;

namespace Game.Battle.EntityModel.Player
{
	public class ProlongedActionProcessDialogUpdater : IUpdater
	{
		private readonly INow _now;

		private readonly ProlongedInteractionDialogModel _prolongedInteractionDialogModel;

		private readonly ProlongedActionProcessModel _prolongedActionProcessModel;

		private readonly PredictionExtraTimeModel _predictionExtraTimeModel;

		private readonly BattleCharacterModel _characterModel;

		public ProlongedActionProcessDialogUpdater(INow now, ProlongedInteractionDialogModel prolongedInteractionDialogModel, ProlongedActionProcessModel prolongedActionProcessModel, PredictionExtraTimeModel predictionExtraTimeModel, BattleCharacterModel characterModel)
		{
		}

		public void Update()
		{
		}

		private bool IsActionVisible()
		{
			return false;
		}
	}
}
