using Core.Updater;
using Game.Battle.Entities.Player.ProlongedActions;
using Game.Shared.Models.Screens;
using Models.Prediction.BattleInput;

namespace Game.Battle.Unlock
{
	public class InterruptOnReconnectDialogUpdater : IUpdater
	{
		private readonly BattleInputModel _battleInputModel;

		private readonly IScreenModel[] _screensModel;

		private readonly IScreenModel _reconnectScreenModel;

		private readonly ProlongedActionProcessModel _prolongedActionProcessModel;

		public InterruptOnReconnectDialogUpdater(IScreenModel reconnectScreenModel, BattleInputModel battleInputModel, ProlongedActionProcessModel prolongedActionProcessModel)
		{
		}

		public void Update()
		{
		}
	}
}
