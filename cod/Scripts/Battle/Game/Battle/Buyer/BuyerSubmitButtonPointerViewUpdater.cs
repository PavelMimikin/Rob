using Core.Pool;
using Core.Updater;
using Game.Global.Tutorial;

namespace Game.Battle.Buyer
{
	public class BuyerSubmitButtonPointerViewUpdater : UpdaterPoolItem, IUpdater
	{
		private BuyerDialogUpdaterView _view;

		private TutorialModel _tutorialModel;

		private bool? _isActive;

		public BuyerSubmitButtonPointerViewUpdater Init(TutorialModel tutorialModel, BuyerDialogUpdaterView view)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
