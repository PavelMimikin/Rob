using Models.Models.HelicopterThrustInput;
using Models.Models.HelicopterWheels;
using Models.Models.VehicleEngine;
using Models.Models.VehicleSleep;
using Models.Models.VehicleTransform;
using Models.Models.VehicleWater;
using Models.Models.Velocity;
using Models.Timeline.Data.Entity;

namespace Models.Models.TimelineDataModel
{
	public class HelicopterTimelineDataModel : ITimelineDataModel<HelicopterTimelineData>
	{
		private readonly VehicleTransformModel _transform;

		private readonly VelocityModel _linearVelocity;

		private readonly VelocityModel _angularVelocity;

		private readonly VehicleEngineModel _engine;

		private readonly HelicopterThrustInputModel _thrustInput;

		private readonly HelicopterWheelsModel _wheels;

		private readonly VehicleSleepModel _sleep;

		private readonly VehicleWaterModel _water;

		public HelicopterTimelineDataModel(VehicleTransformModel transform, VelocityModel linearVelocity, VelocityModel angularVelocity, VehicleEngineModel engine, HelicopterThrustInputModel thrustInput, HelicopterWheelsModel wheels, VehicleSleepModel sleep, VehicleWaterModel water)
		{
		}

		public HelicopterTimelineData Build()
		{
			return default(HelicopterTimelineData);
		}
	}
}
