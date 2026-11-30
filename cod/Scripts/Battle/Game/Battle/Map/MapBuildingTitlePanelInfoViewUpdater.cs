using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Sectors;
using Models.Models.Realm;
using Models.Models.Settlement;
using UnityEngine.Localization;

namespace Game.Battle.Map
{
	public class MapBuildingTitlePanelInfoViewUpdater : IUpdater
	{
		private readonly MapTitlePanelView _view;

		private readonly LocalizedString _title;

		private readonly string _suffix;

		private readonly SettlementModel _settlementModel;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly SectorsViewDescription _sectorsViewDescription;

		private readonly RealmBattleStateModel _realmBattleStateModel;

		private readonly string _settlementName;

		private readonly string _ownerName;

		private readonly RealmVersion _realmVersion;

		private string _ownerTag;

		public MapBuildingTitlePanelInfoViewUpdater(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, MapTitlePanelView view, LocalizedString title, string suffix)
		{
		}

		public void Update()
		{
		}
	}
}
