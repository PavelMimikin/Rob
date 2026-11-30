using Core.Updater;

namespace Game.Global.LandOwnership
{
	public class LandOwnershipContentVisibleUpdater : IUpdater
	{
		private readonly LandOwnershipDialogView _view;

		private readonly TabData<LandOwnershipTabs> _dialogModelCurrentTab;

		public LandOwnershipContentVisibleUpdater(LandOwnershipDialogView view, TabData<LandOwnershipTabs> dialogModelCurrentTab)
		{
		}

		public void Update()
		{
		}
	}
}
