using Core;
using Core.Updater;
using Game.Targets;
using Models.Models.InVehicle;

namespace Game.Battle.Entities.Player.Vehicle.Updaters
{
	public class ToggleTargetInVehicleUpdater : IUpdater
	{
		private readonly InVehicleModel _inVehicleModel;

		private readonly TargetModel _targetModel;

		private readonly TargetModel _inVehicleTargetModel;

		private bool _isInVehicle;

		public ToggleTargetInVehicleUpdater(InVehicleModel inVehicleModel, TargetModel targetModel, TargetModel inVehicleTargetModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
