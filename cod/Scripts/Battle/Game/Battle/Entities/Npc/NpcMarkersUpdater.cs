using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.VigilantNPC;
using Game.Battle.Map;
using Game.Battle.Markers.Markers3D;
using Game.Battle.Markers.Markers3D.Models;
using Game.Locations;

namespace Game.Battle.Entities.Npc
{
	public class NpcMarkersUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private IBattleEntitiesModel _battleEntitiesModel;

		private Markers3DModel _markers3DModel;

		private BattleNpcModel _npcModel;

		private NpcView _battleNpcView;

		private NpcViewDescriptions _npcViewDescriptions;

		private BattleScreenContent _battleScreenContent;

		private MapMarkerType _markerType;

		private Marker3DNpcModel _npcMarkerModel;

		private bool _isVisible;

		public NpcMarkersUpdater Init(BattleModel battleModel, BattleNpcModel npcModel, NpcView battleNpcView, NpcViewDescriptions npcViewDescriptions, BattleScreenContent battleScreenContent, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable)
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
