using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.VigilantNPC;
using Game.Battle.Markers;
using Game.Battle.Markers.Spectator;
using Models.References.Location.LocationTraders;

namespace Game.Battle.Entities.Npc.VigilantNpc
{
	public class VigilantNpcDetectUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private static readonly long _alarmToCallIconAttentionDuration;

		private LocationNpcDescription _locationNpcDescription;

		private BattleNpcModel _battleNpc;

		private MarkersModel _markersModel;

		private NpcViewDescriptions _viewDescriptions;

		private VigilantNpcZoneTriggerModel _cameraZoneTriggerModel;

		private INow _now;

		private SpectatorMarkerModel _spectatorModel;

		private bool _isVisible;

		private long _callEndTs;

		public VigilantNpcDetectUpdater Init(BattleNpcModel battleNpc, MarkersModel markersModel, NpcViewDescriptions viewDescriptions, VigilantNpcZoneTriggerModel cameraZoneTriggerModel, INow now)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateVisible(bool isVisible)
		{
		}

		public void Stop()
		{
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
