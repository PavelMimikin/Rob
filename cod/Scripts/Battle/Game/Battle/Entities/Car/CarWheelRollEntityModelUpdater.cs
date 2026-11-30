using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Battle.Car;
using Game.Battle.Entities.Car.Models;
using Game.Battle.EntityModel.Car;
using Game.Battle.EntityModel.Car.Wheel;
using Models.Models.CarDriveInput;
using Models.Models.VehicleSuspensionSettings;
using Models.References.Car;

namespace Game.Battle.Entities.Car
{
	public class CarWheelRollEntityModelUpdater : LODUpdater
	{
		private readonly CarClientModel _clientModel;

		private readonly CarDescription _carDescription;

		private readonly VehicleSuspensionSettingsModel _suspensionSettings;

		private readonly CarViewDescription _viewDescription;

		public CarWheelRollEntityModelUpdater(CarClientModel clientModel, CarDescription carDescription, VehicleSuspensionSettingsModel suspensionSettings, CarViewDescription viewDescription)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}

		private void UpdateAxleRoll(CarWheelClientData leftWheelClientData, CarClientData clientData, CarAxleClientModel axleClientModel, [In][IsReadOnly] ref Vector3 carWorldLinearVelocity, float wheelRadius, bool isForward)
		{
		}

		private float CalculateAxleRollAngularVelocity(CarWheelClientData leftWheelClientData, CarDriveInputModel driveInput, CarAxleClientModel axleClientModel, [In][IsReadOnly] ref Vector3 carWorldLinearVelocity, float wheelRadius, bool isWarped, bool isForward)
		{
			return 0f;
		}
	}
}
