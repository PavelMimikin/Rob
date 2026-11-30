using Models.Models.PrimitiveModel;
using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.VehicleWheelSlipAngle;
using Models.Models.VehicleWheelSlipRatio;
using Models.Models.VehicleWheelSpring;
using Models.References.Vehicle;

namespace Models.Models.CarWheelModel
{
	public interface ICarWheelModel
	{
		VehicleWheelDescription Description { get; }

		VehicleWheelSpringModel SpringLength { get; }

		IPrimitiveModel<bool> IsTouchGround { get; }

		IPrimitiveModel<byte> GroundSurfaceType { get; }

		VehicleWheelSlipRatioModel SlipRatio { get; }

		VehicleWheelSlipAngleModel SlipAngle { get; }

		CarWheelTickDataModel TickData { get; }
	}
}
