using Models.Models.TickDataModels.Vehicle;

namespace Models.Models.TickDataModels.Helicopter
{
	public class HelicopterTickDataModel
	{
		public readonly VehicleTransformTickDataModel TransformTickData;

		public readonly VehicleLinksTickDataModel LinksTickData;

		public readonly VehicleEngineTickDataModel EngineTickData;

		public readonly HelicopterStateTickDataModel StateTickData;

		public readonly VehicleSleepTickDataModel SleepTickData;

		public readonly VehicleWaterTickDataModel WaterTickData;
	}
}
