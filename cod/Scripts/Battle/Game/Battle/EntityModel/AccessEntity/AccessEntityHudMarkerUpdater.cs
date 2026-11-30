using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Markers;
using Game.Locations.BuildingDifficulty;
using Models.MathUtils;
using Models.References.Building;

namespace Game.Battle.EntityModel.AccessEntity
{
	public class AccessEntityHudMarkerUpdater : IUpdater
	{
		private readonly MarkersModel _markersModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly HighlightedBuildingsModel _highlightedBuildingsModel;

		private readonly LocationBuildingDescription _building;

		private readonly MapBuildingView _mapBuildingView;

		private readonly AABB _buildingAABB;

		private readonly INow _now;

		private readonly long _theftMarkerFadeDuration;

		private IMarkerModel _defaultMarker;

		private TimerAlphaMarkerModel _fadingMarker;

		private bool _wasHighlighted;

		private long _fadingMarkerEndTs;

		public AccessEntityHudMarkerUpdater(BattleModel battleModel, LocationBuildingDescription building, MapBuildingView mapBuildingView, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void RemoveDefaultMarker()
		{
		}

		private void RemoveFadingMarker()
		{
		}
	}
}
