using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Plot;
using Game.Battle.Markers.Markers3D;
using Game.Battle.Markers.Markers3D.Models;
using Models.Models.MoneyWorkbenchModel;
using Models.Models.SettlementHelperModel;
using UnityEngine;

namespace Game.Battle.Entities.Plot
{
	public class MoneyWorkbenchMarkerViewUpdater : UpdaterPoolItem, IUpdater
	{
		private BattleModel _battleModel;

		private Markers3DModel _markers3DModel;

		private ISettlementHelperModel _settlementHelperModel;

		private ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel;

		private IMoneyWorkbenchModel _moneyWorkbenchModel;

		private Marker3DModel _completeMarkerModel;

		private Marker3DModel _markerWorkbenchModel;

		private bool _isActive;

		public MoneyWorkbenchMarkerViewUpdater Init(BattleModel battleModel, PlotEntityModel plotEntityModel, IMoneyWorkbenchModel moneyWorkbenchModel, Transform parent, BattleScreenContent battleScreenContent)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private bool ShouldDrawCompletedMarker(long playerPublicId)
		{
			return false;
		}

		private void TryAddMarker(Marker3DModel marker3DModel)
		{
		}

		private void TryRemoveMarker(Marker3DModel marker3DModel)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
