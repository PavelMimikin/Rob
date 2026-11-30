using Core;
using Core.Updater;
using Game.Battle.Map;
using Game.Battle.Markers;
using Game.Locations;

namespace Game.Battle.CopSalary
{
	public class CopSalaryIconUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly MarkersModel _markersModel;

		private readonly MapMarkersModel _mapMarkersModel;

		private readonly MapMarkerViewDescription _mapMarkerViewDescription;

		private StaticMapMarkerModel _staticMapMarkerModel;

		private DefaultMarkerModel _defaultMarkerModel;

		public CopSalaryIconUpdater(IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void RemoveMarkers()
		{
		}
	}
}
