using Core;
using Core.Updater;
using Game.Battle.Map;
using Game.Battle.UiUpdater.EntityMarkerModel;
using Game.Global.Party;

namespace Game.Battle.UiUpdater
{
	public class CopVehicleEntityMarkerUpdater : IUpdater
	{
		private readonly CopVehicleEntityMarkerModel _markerModel;

		private readonly MapMarkersModel _mapMarkersModel;

		private readonly PartyModel _partyModel;

		private readonly MapMarkerType _mapMarkerType;

		private VehicleMapMarkerModel _mapMarkerModel;

		private bool _isVisible;

		private int _inVehiclePartyMembersCount;

		public CopVehicleEntityMarkerUpdater(CopVehicleEntityMarkerModel markerModel, MapMarkersModel mapMarkersModel, PartyModel partyModel, MapMarkerType mapMarkerType, IRegisterDisposable registerDisposable)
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
