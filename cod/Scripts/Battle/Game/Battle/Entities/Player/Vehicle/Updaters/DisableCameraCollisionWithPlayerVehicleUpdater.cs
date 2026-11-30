using System.Collections.Generic;
using Cinemachine;
using Core.Updater;
using Game.Battle.EntityModel.Vehicles.Views;
using Models.Models.InVehicle;

namespace Game.Battle.Entities.Player.Vehicle.Updaters
{
	public class DisableCameraCollisionWithPlayerVehicleUpdater : IUpdater
	{
		private readonly Dictionary<int, VehicleEntityView> _vehicleCollidersViews;

		private readonly InVehicleModel _inVehicleModel;

		private readonly CinemachineBrain _cinemachineBrain;

		private readonly float _blendDuration;

		private const string _armedVCam = "ArmedVCam";

		private const string _carVCam = "CarVCam";

		private bool _inVehicle;

		private int _vehicleId;

		private bool _switchingOnRequested;

		private float _switchingTimer;

		public DisableCameraCollisionWithPlayerVehicleUpdater(Dictionary<int, VehicleEntityView> vehicleCollidersViews, InVehicleModel inVehicleModel, CinemachineBrain cinemachineBrain)
		{
		}

		public void Update()
		{
		}
	}
}
