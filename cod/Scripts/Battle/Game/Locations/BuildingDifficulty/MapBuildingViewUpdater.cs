using System;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle;
using Game.Battle.Map;
using JetBrains.Annotations;
using Models.References;
using Models.References.Building;

namespace Game.Locations.BuildingDifficulty
{
	public class MapBuildingViewUpdater : IUpdater
	{
		private readonly MapMarkersModel _mapMarkersModel;

		private readonly IBuildingMapMarkerModel _defaultMarker;

		[CanBeNull]
		private readonly IBuildingMapMarkerModel _raidedMarker;

		private readonly Func<bool> _isRaidFunc;

		private bool _isRaided;

		private bool _wasHighlighted;

		private long _raidedUntilTs;

		public MapBuildingViewUpdater(BattleModel battleModel, BattleModeDescription battleMode, MapBuildingView mapBuildingView, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateMarker(bool markerState)
		{
		}

		private void RemoveMarkers()
		{
		}

		private void AddMarkers()
		{
		}

		private bool IsRaided()
		{
			return false;
		}

		private bool IsHighlightedWithFadeGrace(HighlightedBuildingsModel highlightedBuildingsModel, LocationBuildingDescription buildingDescription, INow now, long fadeDuration)
		{
			return false;
		}
	}
}
