using Models.Models.TickDataModels.Vehicle;

namespace Models.Models.TickDataModels.Car
{
	public class CarTickDataModel
	{
		public readonly VehicleTransformTickDataModel TransformTickData;

		public readonly VehicleLinksTickDataModel LinksTickData;

		public readonly CarStateTickDataModel StateTickData;

		public readonly VehicleSleepTickDataModel SleepTickData;

		public readonly CarBurnoutTickDataModel BurnoutTickData;

		public readonly VehicleWaterTickDataModel WaterTickData;

		public readonly VehicleEngineTickDataModel EngineTickData;
	}
}
