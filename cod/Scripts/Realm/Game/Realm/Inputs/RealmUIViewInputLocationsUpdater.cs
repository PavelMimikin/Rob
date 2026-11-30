using Core.Updater;
using Game.Global;
using Game.Realm.Map;
using Game.Shared.Models;
using Models.Models.RegionUserSettlement;

namespace Game.Realm.Inputs
{
	public class RealmUIViewInputLocationsUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly RealmUiView _uiView;

		private readonly RealmLocalizationKeys _localizationKeys;

		private readonly RegionUserSettlementModel _settlementModel;

		private readonly GlobalUISoundModel _soundModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		public RealmUIViewInputLocationsUpdater(RealmModel realmModel, RealmUiView uiView, GlobalModel globalModel, RealmLocalizationKeys localizationKeys)
		{
		}

		public void Update()
		{
		}

		private void OnHomeLocation()
		{
		}

		private void OnTradeLocation()
		{
		}

		private void OnCityLocation()
		{
		}

		private void OnHubLocation()
		{
		}
	}
}
