using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Markers;
using Models.Models.PlayerPingMark;

namespace Game.Battle.UiUpdater
{
	public class PingMarkerUpdater : IUpdater
	{
		private readonly PlayerPingMarkModel _playerPingMarkModel;

		private readonly MarkerViewDescriptions _markerViewDescriptions;

		private readonly MarkersModel _markersModel;

		private readonly INow _now;

		private IMarkerModel _markerModel;

		private bool _isVisible;

		private long _oldTs;

		public PingMarkerUpdater(PlayerPingMarkModel playerPingMarkModel, MarkerViewDescriptions markerViewDescriptions, MarkersModel markersModel, INow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Dispose()
		{
		}
	}
}
