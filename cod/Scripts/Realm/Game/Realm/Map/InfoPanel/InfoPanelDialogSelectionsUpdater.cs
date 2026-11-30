using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Realm.Map.Selection;
using Game.Shared;

namespace Game.Realm.Map.InfoPanel
{
	public class InfoPanelDialogSelectionsUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly RealmInfoPanelDialogView _view;

		private readonly IUpdater _updater;

		private RealmSelection _lastSelection;

		public InfoPanelDialogSelectionsUpdater(GlobalModel globalModel, RealmModel realmModel, NetworkStatusModel networkStatusModel, RealmInfoPanelDialogView view, GlobalScreenContent globalScreenContent, RealmScreenContent realmScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}
