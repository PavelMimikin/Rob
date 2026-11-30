using Core;
using Core.Updater;
using Game.Battle.Map;
using Game.Battle.Markers;
using UnityEngine;

namespace Game.Battle.Entities.TaxPoint
{
	public class TaxPointMarkersUpdater : IUpdater
	{
		private readonly BattleModel _battleModel;

		private readonly TaxPointMarkerModel _taxPointModel;

		private readonly MapMarkersModel _mapMarkers;

		private readonly MarkersModel _hudMarkers;

		private readonly IMarkerModel _hudMarkerHasTaxPointMarkerModel;

		private readonly MapMarkerViewDescription _mapMarkerViewSettlementTaxPointNotificationDescription;

		private readonly StaticMapMarkerModel _mapMarkerHasTaxPointMarkerModel;

		private bool _hasActiveTaxes;

		private bool _isHudMarkerActive;

		private bool _isMapMarkerActive;

		public TaxPointMarkersUpdater(BattleModel battleModel, Transform viewMarkerRoot, BattleScreenContent battleScreenContent, IMarkerModel hudHasTaxMarkerModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
