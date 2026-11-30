using Models.Models.CarParking;
using Models.Models.CarSteering;
using Models.Models.CarWheelModel;
using Models.Models.CarWheelsModel;
using Models.Models.PrimitiveModel;
using Models.Models.VehicleEngine;
using Models.Models.VehicleSleep;
using Models.Models.VehicleWater;
using Models.Timeline.Data.Entity;

namespace Models.Models.TimelineDataModel
{
	public class CarTimelineTickDataModel : ITimelineDataModel<CarTimelineTickData>
	{
		private readonly ICarWheelsModel _wheels;

		private readonly IPrimitiveModel<bool> _isStuckInSurface;

		private readonly IPrimitiveModel<bool> _isAvailableToFlip;

		private readonly IPrimitiveModel<bool> _burnout;

		private readonly VehicleSleepModel _sleep;

		private readonly CarParkingModel _parking;

		private readonly CarSteeringModel _steering;

		private readonly IPrimitiveModel<bool> _isWarped;

		private readonly VehicleWaterModel _water;

		private readonly VehicleEngineModel _engine;

		public CarTimelineTickDataModel(ICarWheelsModel wheels, IPrimitiveModel<bool> isStuckInSurface, IPrimitiveModel<bool> isAvailableToFlip, IPrimitiveModel<bool> burnout, VehicleSleepModel sleep, CarParkingModel parking, CarSteeringModel steering, IPrimitiveModel<bool> isWarped, VehicleWaterModel water, VehicleEngineModel engine)
		{
		}

		public CarTimelineTickData Build()
		{
			return default(CarTimelineTickData);
		}

		private static CarWheelTimelineTickData BuildWheel(ICarWheelModel wheel)
		{
			return default(CarWheelTimelineTickData);
		}
	}
}
