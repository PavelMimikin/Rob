using Core;
using Core.Updater;
using Game.Battle.Map;
using Game.Global.Party;
using Models.Data.Party;
using Models.Models.PublicId;
using Models.References.Party;
using Models.References.Vehicle;

namespace Game.Battle.UiUpdater.PartyMarkers
{
	public class PartyMemberVehicleMarkerUpdater : IUpdater
	{
		private readonly PartyMemberSlotDescription _partyMemberSlotDescription;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PublicIdModel _publicIdModel;

		private readonly MapMarkersModel _mapMarkersModel;

		private readonly PartyModel _partyModel;

		private VehicleMapMarkerModel _markerModel;

		private bool _canDrawMarker;

		private VehicleTypeDescription _vehicleType;

		public PartyMemberVehicleMarkerUpdater(PartyMemberSlotDescription partyMemberSlotDescription, IBattleEntitiesModel battleEntitiesModel, PublicIdModel publicIdModel, PartyModel partyModel, MapMarkersModel mapMarkersModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void CreateMarker(PartyMemberModel partyMemberModel, bool isPlayer, VehicleTypeDescription vehicleType)
		{
		}

		private bool TryGetPartyMember(out PartyMemberModel partyMemberModel, out bool isPlayer)
		{
			partyMemberModel = null;
			isPlayer = default(bool);
			return false;
		}

		private bool CanDrawMarker(PartyMemberModel partyMemberModel, PartyVehicleData partyVehicleData)
		{
			return false;
		}

		private void Clear()
		{
		}
	}
}
