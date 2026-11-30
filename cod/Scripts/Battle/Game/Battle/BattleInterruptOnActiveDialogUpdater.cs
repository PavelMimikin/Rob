using Core.Updater;
using Game.Battle.Entities.Player.ProlongedActions;
using Models.Prediction.BattleInput;

namespace Game.Battle
{
	public class BattleInterruptOnActiveDialogUpdater : IUpdater
	{
		private readonly ProlongedActionProcessModel _prolongedActionProcessModel;

		private readonly BattleInputModel _battleInputModel;

		public BattleInterruptOnActiveDialogUpdater(BattleInputModel battleInputModel, ProlongedActionProcessModel prolongedActionProcessModel)
		{
		}

		public void Update()
		{
		}
	}
}
