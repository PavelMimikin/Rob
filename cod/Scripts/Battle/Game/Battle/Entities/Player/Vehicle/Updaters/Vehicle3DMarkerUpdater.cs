using Core;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.EntityModel.Vehicles.Views;
using Game.Battle.Map;
using Game.Battle.Markers.Markers3D;
using Game.Battle.Markers.Markers3D.Models;
using Game.Global.Clan.Model;
using Game.Global.Party;
using Game.Global.Tutorial;
using Models.Models.BattleCharacter;
using Models.Models.VehicleOwner;

namespace Game.Battle.Entities.Player.Vehicle.Updaters
{
	public class Vehicle3DMarkerUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly Markers3DModel _markersModel;

		private readonly CharacterInVehiclesModel _charactersInVehiclesModel;

		private readonly int _vehicleId;

		private readonly PartyModel _partyModel;

		private readonly ClanModel _clanModel;

		private readonly TutorialModel _tutorialModel;

		private readonly VehicleOwnerModel _vehicleOwnerModel;

		private readonly VehicleMarkerRootView _markerView;

		private readonly Vehicle3DMarkerTypeSet _markerTypes;

		private Marker3DVehicleModel _markerModel;

		private bool _canDrawMarker;

		public Vehicle3DMarkerUpdater(BattleModel battleModel, PartyModel partyModel, ClanModel clanModel, TutorialModel tutorialModel, VehicleOwnerModel vehicleOwnerModel, int vehicleId, Vehicle3DMarkerTypeSet markerTypes, VehicleMarkerRootView markerView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private MapMarkerType GetMarkerType(PlayerEntityModel player, out int partyIndex, out bool isPartyMarker)
		{
			partyIndex = default(int);
			isPartyMarker = default(bool);
			return MapMarkerType.Player;
		}

		private bool IsVehicleOccupied()
		{
			return false;
		}

		private bool IsPartyMemberInside(BattleCharacterModel playerModel)
		{
			return false;
		}

		private void RemoveMarker()
		{
		}
	}
}
