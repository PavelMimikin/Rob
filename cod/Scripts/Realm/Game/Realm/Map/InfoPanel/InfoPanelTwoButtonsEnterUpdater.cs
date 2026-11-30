using Core.Updater;
using Game.Global;
using Game.Global.Party;
using Game.Shared;
using UI;

namespace Game.Realm.Map.InfoPanel
{
	public class InfoPanelTwoButtonsEnterUpdater : IUpdater
	{
		private readonly NetworkStatusModel _networkStatusModel;

		private readonly GlobalModel _globalModel;

		private readonly RealmInfoPanelDialogView _view;

		private readonly RealmModel _realmModel;

		private readonly RealmLocalizationKeys _localizationKeys;

		private readonly PartyModel _partyModel;

		private readonly RealmInfoModel _realmInfoModel;

		public InfoPanelTwoButtonsEnterUpdater(NetworkStatusModel networkStatusModel, GlobalModel globalModel, RealmInfoPanelDialogView view, RealmModel realmModel, RealmLocalizationKeys localizationKeys)
		{
		}

		public void Update()
		{
		}

		private void SetEnterButtonState(ClickableButtonWithLoadingView buttonView, bool isLoading)
		{
		}

		private bool HasAnyMemberInRealm()
		{
			return false;
		}
	}
}
