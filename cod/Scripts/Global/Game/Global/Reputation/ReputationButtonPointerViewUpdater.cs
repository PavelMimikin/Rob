using Core;
using Core.Updater;
using Game.Global.SkinCenter;
using Game.Global.Tutorial;

namespace Game.Global.Reputation
{
	public class ReputationButtonPointerViewUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly ReputationViewModel _reputationViewModel;

		private readonly SkinCenterModel _skinCenterModel;

		private readonly ReputationDialogView _view;

		private bool? _isActive;

		public ReputationButtonPointerViewUpdater(TutorialModel tutorialModel, ReputationViewModel reputationViewModel, SkinCenterModel skinCenterModel, ReputationDialogView view, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
