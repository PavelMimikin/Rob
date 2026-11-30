using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.TaxPoint;
using Game.Battle.Markers;
using Models.Models.SettlementCash;

namespace Game.Battle.Entities.TaxPoint
{
	public class TaxCashLockProgressMarkerUpdater : IUpdater
	{
		private readonly SettlementCashModel _settlementCashModel;

		private readonly TaxPointView _view;

		private readonly MarkersModel _markersModel;

		private readonly INow _now;

		private readonly ProgressMarkerModel _markerModel;

		private bool _isVisible;

		public TaxCashLockProgressMarkerUpdater(SettlementCashModel settlementCashModel, TaxPointView view, MarkersModel markersModel, INow now, IRegisterDisposable registerDisposable)
		{
		}

		private float GetProgress()
		{
			return 0f;
		}

		public void Update()
		{
		}

		private void UpdateVisible(bool isVisible)
		{
		}
	}
}
