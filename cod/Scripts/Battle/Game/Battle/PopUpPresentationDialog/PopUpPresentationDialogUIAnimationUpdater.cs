using Core.Updater;
using Game.Global;

namespace Game.Battle.PopUpPresentationDialog
{
	public class PopUpPresentationDialogUIAnimationUpdater : IUpdater
	{
		private readonly ScopesLoadingModel _vehiclesLoadingModel;

		private readonly PopUpPresentationDialogModel _dialogModel;

		private readonly PopUpPresentationDialogView _dialogView;

		private readonly BattleScreenContent _battleScreenContent;

		private bool _isFadeToBlackPlaying;

		public PopUpPresentationDialogUIAnimationUpdater(ScopesLoadingModel vehiclesLoadingModel, PopUpPresentationDialogModel dialogModel, PopUpPresentationDialogView dialogView, BattleScreenContent battleScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}
