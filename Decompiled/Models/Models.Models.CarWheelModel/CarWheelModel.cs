using Models.Data.Car;
using Models.Models.CarTireFrictionSettings;
using Models.Models.PrimitiveModel;
using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.VehicleSuspensionSettings;
using Models.Models.VehicleWheelSlipAngle;
using Models.Models.VehicleWheelSlipRatio;
using Models.Models.VehicleWheelSpring;
using Models.References.Vehicle;

namespace Models.Models.CarWheelModel;

public class CarWheelModel : ICarWheelModel
{
	public VehicleWheelDescription Description { get; }

	public VehicleWheelSpringModel SpringLength { get; }

	public IPrimitiveModel<bool> IsTouchGround { get; }

	public IPrimitiveModel<byte> GroundSurfaceType { get; }

	public VehicleWheelSlipRatioModel SlipRatio { get; }

	public VehicleWheelSlipAngleModel SlipAngle { get; }

	public CarWheelTickDataModel TickData { get; }

	public CarWheelModel(CarWheelData data, VehicleWheelDescription description, VehicleSuspensionSettingsModel suspensionSettingsModel, CarTireFrictionSettingsModel frictionSettingsModel)
	{
	}
}
