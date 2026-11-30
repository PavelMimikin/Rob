using Core.Updater;

namespace Game.Realm.Map.InfoPanel
{
	public class InfoPanelDialogPointerUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly RealmInfoPanelDialogView _view;

		private bool? _isEnterActive;

		private bool? _isSoloActive;

		private bool? _isPartyActive;

		public InfoPanelDialogPointerUpdater(RealmModel realmModel, RealmInfoPanelDialogView view)
		{
		}

		public void Update()
		{
		}
	}
}
