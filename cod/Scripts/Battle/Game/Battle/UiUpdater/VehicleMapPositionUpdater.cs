using ClientCore.Time;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.EntityModel.Player;
using Game.Global.Character;
using Models.Models.PositionModel;

namespace Game.Battle.UiUpdater
{
	public class VehicleMapPositionUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TimeModel _time;

		private readonly VehicleOwnersModel _vehicleOwnersModel;

		private readonly MovementTimeline _movementTimeline;

		private long _tickIndex;

		public VehicleMapPositionUpdater(IBattleEntitiesModel battleEntitiesModel, TimeModel time, VehicleOwnersModel vehicleOwnersModel)
		{
		}

		public void Update()
		{
		}

		private bool TryGetSpawnedVehicleTransform(PlayerEntityModel player, out IPositionModel position, out IRotationModel rotation)
		{
			position = null;
			rotation = null;
			return false;
		}
	}
}
