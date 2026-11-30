using System.Numerics;
using Core;
using Core.Updater;
using Game.Global;
using Game.Global.Party;
using Models.Models.LocationPlotSpots;
using Models.Models.PlotSlot;
using Models.Models.RegionUserSettlement;
using Models.Models.Settlement;

namespace Game.Battle.Markers
{
	public class OwnPlotMarkerUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly RegionUserSettlementModel _regionUserSettlementModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly MarkersModel _markersModel;

		private readonly PartyModel _partyModel;

		private readonly SettlementModel _settlementModel;

		private readonly LocationPlotSpotsModel _locationPlotSpotsModel;

		private IMarkerModel _markerModel;

		private Vector3 _plotPosition;

		private bool _hasParty;

		private bool _wasSelfSettlement;

		public OwnPlotMarkerUpdater(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, MarkersModel markersModel, SettlementModel settlementModel, LocationPlotSpotsModel locationPlotSpotsModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private bool TryGetPlayerPlotSlotModel(out PlotSlotModel plotSlotModel)
		{
			plotSlotModel = null;
			return false;
		}

		private void Dispose()
		{
		}
	}
}
