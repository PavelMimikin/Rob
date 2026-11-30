using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.References.Location.LocationVehiclesSpawnPoints;
using Models.References.Vehicle;
using Network.Connection;

namespace Game.Battle.EntityModel.VehicleSpawner
{
	public class PlayerVehicleSpawnersUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public PlayerVehicleSpawnersUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, BattleModel battleModel, BattleScreenContent battleScreenContent, InputActions inputActions, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, IRoomConnection battleRoomConnection, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private static void RegisterVehicleSpawner(int entityId, GlobalModel globalModel, GlobalScreenContent globalScreenContent, BattleModel battleModel, BattleScreenContent battleScreenContent, IRoomConnection battleRoomConnection, InputActions inputActions, ITargetSubsystem targetSubsystem, LocationVehicleSpawnPointDescription locationVehicle, VehicleTypeDescription vehicleTypeDescription, VehicleSpawnerView view, IRegisterDisposable registerDisposable)
		{
		}
	}
}
