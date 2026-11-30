using Core.Updater;
using Game.Battle.EntityModel.Player;
using Models.Models.DesiredYaw;

namespace Game.Battle.Entities.Player.Rotation.Updaters
{
	public class PlayerDesiredYawInVehicleUpdater : IUpdater
	{
		private readonly DesiredYawModel _clientDesiredYawModel;

		private readonly DesiredYawModel _serverDesiredYawModel;

		private readonly PlayerRotationInputModel _playerRotationInputModel;

		public PlayerDesiredYawInVehicleUpdater(DesiredYawModel clientDesiredYawModel, DesiredYawModel serverDesiredYawModel, PlayerRotationInputModel playerRotationInputModel)
		{
		}

		public void Update()
		{
		}
	}
}
