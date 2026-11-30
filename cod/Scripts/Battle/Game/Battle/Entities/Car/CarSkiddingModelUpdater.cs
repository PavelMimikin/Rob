using Game.Battle.ContactType;
using Game.Battle.Entities.Car.CarSkidding.WheelSkidding;
using Game.Battle.Entities.Car.Models;
using Game.Battle.Entities.Vehicles.Models;
using Game.Battle.EntityModel.Car;
using Game.Battle.EntityModel.Car.Wheel;
using Models.Models.CarTireFrictionSettings;
using Models.Models.VehicleSuspensionSettings;

namespace Game.Battle.Entities.Car
{
	public class CarSkiddingModelUpdater : LODUpdater
	{
		private const float SlipAngleSkiddingExitOffset = 2f;

		private const float SlipThreshold = -0.1f;

		private const float SkiddingByAxleVelocitiesThreshold = 2.5f;

		private readonly CarWheelsModel _carWheelsModel;

		private readonly VehicleSuspensionSettingsModel _suspensionSettings;

		private readonly CarTireFrictionSettingsModel _tireFrictionSettings;

		private readonly CarClientModel _clientModel;

		private readonly float _slipAngleThreshold;

		private readonly float _skidVelocityThresholdSqr;

		private readonly float _dustVelocityThresholdSqr;

		private readonly SurfaceTypeViewDescriptions _surfaceViewDescriptions;

		public CarSkiddingModelUpdater(CarWheelsModel carWheelsModel, VehicleSuspensionSettingsModel suspensionSettings, CarTireFrictionSettingsModel tireFrictionSettings, CarClientModel clientModel, float slipAngleThreshold, float skidVelocityThreshold, SurfaceTypeViewDescriptions surfaceViewDescriptions)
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

		private bool GetIsSlipRatioSkidding(float slipRatio)
		{
			return false;
		}

		private bool GetIsSlipAngleSkidding(float slipAngle, CarWheelSkiddingModel carWheelSkiddingModel)
		{
			return false;
		}

		private bool IsWheelSkiddingByAxleSpin(CarAxleClientModel axleClientModel, VehiclePhysicsDataModel physicsDataModel, float wheelRadius, bool isLeft)
		{
			return false;
		}
	}
}
