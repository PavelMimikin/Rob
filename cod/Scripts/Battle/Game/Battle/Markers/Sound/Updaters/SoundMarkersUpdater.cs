using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Global.Settings;

namespace Game.Battle.Markers.Sound.Updaters
{
	public class SoundMarkersUpdater : IUpdater
	{
		private readonly SoundMarkersModel _soundMarkersModel;

		private readonly MarkersModel _markersModel;

		private readonly GameSettingsModel _gameSettingsModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly SoundMarkerViewDescriptions _soundMarkerViewDescriptions;

		private readonly HashSet<SoundMarkerModel> _activeMarkers;

		private readonly HashSet<SoundMarkerModel> _removingMarkers;

		private bool _canCreateMarkers;

		public SoundMarkersUpdater(SoundMarkersModel soundMarkersModel, MarkersModel markersModel, GameSettingsModel gameSettingsModel, IBattleEntitiesModel battleEntitiesModel, SoundMarkerViewDescriptions soundMarkerViewDescriptions, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateShowTimes()
		{
		}

		private bool IsHidden(SoundMarkerModel marker, bool isPlayerInVehicle)
		{
			return false;
		}

		private void RemoveMarkers(bool isPlayerInVehicle)
		{
		}

		private void CreateMarkers(bool isPlayerInVehicle)
		{
		}

		private void Dispose()
		{
		}
	}
}
