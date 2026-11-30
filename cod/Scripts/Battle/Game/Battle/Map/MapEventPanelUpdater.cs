using Core.Updater;
using Framework.Core.Now;
using Game.Battle.LocationEvents;
using Game.Locations;
using Game.Locations.BuildingDifficulty;
using Models.References.Battle;
using Models.References.Building;

namespace Game.Battle.Map
{
	public class MapEventPanelUpdater : IUpdater
	{
		private readonly MapEventPanelView _mapEventPanelView;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly LocationEventModel _locationEventModel;

		private readonly LocationEventsViewDescription _locationEventsViewDescription;

		private readonly INow _time;

		private PlayerRoleDescription _currentRole;

		private bool _hasEvent;

		private bool _isPreparing;

		public MapEventPanelUpdater(MapEventPanelView mapEventPanelView, IBattleEntitiesModel battleEntitiesModel, LocationScreenViewModel locationScreenViewModel, LocationEventModel locationEventModel, LocationEventsViewDescription locationEventsViewDescription, INow time)
		{
		}

		public void Update()
		{
		}

		private void SetCustomEventParams()
		{
		}

		private bool TryGetMapBuildingDescription(LocationBuildingDescription description, out MapBuildingDescription mapBuildingDescription)
		{
			mapBuildingDescription = null;
			return false;
		}
	}
}
