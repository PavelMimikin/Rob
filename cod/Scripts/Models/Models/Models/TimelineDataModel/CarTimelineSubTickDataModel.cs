using Models.Models.VehicleTransform;
using Models.Models.Velocity;
using Models.Timeline.Data.Entity;

namespace Models.Models.TimelineDataModel
{
	public class CarTimelineSubTickDataModel : ITimelineDataModel<CarTimelineSubTickData>
	{
		private readonly VehicleTransformModel _transform;

		private readonly VelocityModel _linearVelocity;

		private readonly VelocityModel _angularVelocity;

		public CarTimelineSubTickDataModel(VehicleTransformModel transform, VelocityModel linearVelocity, VelocityModel angularVelocity)
		{
		}

		public CarTimelineSubTickData Build()
		{
			return default(CarTimelineSubTickData);
		}
	}
}
