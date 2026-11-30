using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Localization;
using Game.Global.Sectors;
using Game.Global.Settings;
using Game.Shared.Models;
using Models.Models.PrimitiveModel;
using Models.Models.RegionUserBattleRoom;
using Models.Models.Settlement;
using Models.References.Realm;
using UI;

namespace Game.Battle.Ui.LocationName
{
	public class LocationNameUpdater : IUpdater
	{
		private readonly SettlementModel _settlementModel;

		private readonly LoadingModel _loadingModel;

		private readonly RegionUserBattleRoomModel _roomModel;

		private readonly LocationNameView _view;

		private readonly LocationNameViewDescriptions _locationNameViewDescriptions;

		private readonly SectorsViewDescription _sectorsViewDescription;

		private readonly IPrimitiveModel<SectorDescription> _conquestSectorModel;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly GameSettingsModel _gameSettings;

		private readonly GlobalLocalizationKeys _localizationKeys;

		private bool _showed;

		private readonly Text<string> _settlementName;

		public LocationNameUpdater(BattleModel battleModel, GlobalModel globalModel, LocationNameView view, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}
