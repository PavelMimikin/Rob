using Core.Updater;
using Game.Common;
using Models.References.GlobalProgression;

namespace Game.Global.Reputation
{
	public class ReputationFinalRewardViewUpdater : IUpdater
	{
		private readonly ReputationViewModel _reputationViewModel;

		private readonly ReputationSceneModel _reputationSceneModel;

		private readonly ReputationDialogView _view;

		private readonly GlobalScreenContent _globalScreenContent;

		private ImprisonmentAwardItemDescription _finalDescription;

		private bool _isButtonVisible;

		public ReputationFinalRewardViewUpdater(ReputationViewModel reputationViewModel, ReputationSceneModel reputationSceneModel, ReputationDialogView view, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}

		private void ResetButtonSelection()
		{
		}
	}
}
