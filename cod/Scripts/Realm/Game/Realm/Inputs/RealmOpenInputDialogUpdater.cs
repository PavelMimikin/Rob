using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Localization;
using Game.Global.UI.SideMenu.Dialog.Input.Rules;
using Game.Shared;

namespace Game.Realm.Inputs
{
	public class RealmOpenInputDialogUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly RealmModel _realmModel;

		private readonly RealmLeaveGameDialogRules _realmLeaveGameDialogRules;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		public RealmOpenInputDialogUpdater(GlobalModel globalModel, RealmModel realmModel, NetworkStatusModel networkStatusModel, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}

		private void OpenSideMenuOrClearSelection()
		{
		}

		private bool IsAnyClanShowdownActive()
		{
			return false;
		}
	}
}
