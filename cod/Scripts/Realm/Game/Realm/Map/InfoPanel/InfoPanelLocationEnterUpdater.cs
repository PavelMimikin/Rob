using Core.Updater;
using Game.Global;
using Game.Global.Party;
using Game.Shared;

namespace Game.Realm.Map.InfoPanel
{
	public class InfoPanelLocationEnterUpdater : IUpdater
	{
		private readonly NetworkStatusModel _networkStatusModel;

		private readonly PartyModel _partyModel;

		private readonly GlobalModel _globalModel;

		private readonly RealmInfoPanelDialogView _view;

		private readonly RealmModel _realmModel;

		private readonly RealmLocalizationKeys _localizationKeys;

		public InfoPanelLocationEnterUpdater(GlobalModel globalModel, RealmModel realmModel, NetworkStatusModel networkStatusModel, RealmInfoPanelDialogView view, RealmLocalizationKeys localizationKeys)
		{
		}

		public void Update()
		{
		}
	}
}
