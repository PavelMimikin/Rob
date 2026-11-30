using Core.Updater;

namespace Game.Global.Reputation
{
	public class ReputationCloseUpdater : IUpdater
	{
		private readonly ReputationDialogModel _dialogModel;

		private readonly GlobalModel _globalModel;

		private readonly ReputationViewModel _reputationViewModel;

		private bool _isTattooUnlockDialogOpened;

		public ReputationCloseUpdater(ReputationDialogModel dialogModel, GlobalModel globalModel, ReputationViewModel reputationViewModel)
		{
		}

		public void Update()
		{
		}
	}
}
