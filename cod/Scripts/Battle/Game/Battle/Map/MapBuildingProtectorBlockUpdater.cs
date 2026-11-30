using Core.Updater;
using Game.Battle.Map.MapObjectInfoPanelViews;
using Game.Global;

namespace Game.Battle.Map
{
	public class MapBuildingProtectorBlockUpdater : IUpdater
	{
		private static readonly float _profitPeriodsPerHour;

		private readonly MapObjectInfoPanelView _view;

		private readonly MapDialogModel _mapDialogModel;

		private readonly IRealmInfoSourceModel _realmInfoSourceModel;

		private readonly RealmInfoModel _realmInfoModel;

		private IBuildingMapMarkerModel _mapMarkerModel;

		public MapBuildingProtectorBlockUpdater(GlobalModel globalModel, MapObjectInfoPanelView view, MapDialogModel mapDialogModel)
		{
		}

		public void Update()
		{
		}
	}
}
