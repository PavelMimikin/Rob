using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Battle.Car;
using Game.Battle.EntityModel.Car;
using Game.Battle.EntityModel.Car.Wheel;
using Models.Models.VehicleSuspensionSettings;

namespace Game.Battle.Entities.Car
{
	public class CarWheelSteeringOrientationEntityModelUpdater : LODUpdater
	{
		private readonly CarClientModel _clientModel;

		private readonly VehicleSuspensionSettingsModel _suspensionSettings;

		private readonly CarViewDescription _viewDescription;

		public CarWheelSteeringOrientationEntityModelUpdater(CarClientModel clientModel, VehicleSuspensionSettingsModel suspensionSettings, CarViewDescription viewDescription)
		{
		}

		protected override void InnerUpdate()
		{
		}

		private void UpdateSteering(float steeringAngle)
		{
		}

		private void UpdateCamber(float pitch, float yaw, float roll)
		{
		}

		private void UpdateAxleCamber(CarAxleClientModel axleClientModel, [In][IsReadOnly] ref Quaternion centerOfMassOrientation)
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}
	}
}
