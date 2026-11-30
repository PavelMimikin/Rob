using Core;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Map;
using Game.Global;
using Game.Global.Party;
using Models.References.Vehicle;

namespace Game.Battle.Entities.Player.Vehicle.Updaters
{
	public class PlayerVehicleMapMarkerUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PartyModel _partyModel;

		private readonly MapMarkersModel _mapMarkersModel;

		private readonly VehicleOwnersModel _ownersModel;

		private VehicleMapMarkerModel _markerModel;

		private bool _canDrawMarker;

		private VehicleTypeDescription _vehicleType;

		public PlayerVehicleMapMarkerUpdater(GlobalModel globalModel, BattleModel battleModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private bool CanDrawMarker(PlayerEntityModel player)
		{
			return false;
		}

		private bool IsPlayerInside(PlayerEntityModel player)
		{
			return false;
		}

		private void Clear()
		{
		}
	}
}
