using Models.References.Vehicle.Water;

namespace Models.Timeline.Data.Entity
{
	public struct CarTimelineTickData
	{
		public bool IsWarped;

		public float SteeringAngle;

		public CarWheelTimelineTickData FlWheel;

		public CarWheelTimelineTickData FrWheel;

		public CarWheelTimelineTickData BlWheel;

		public CarWheelTimelineTickData BrWheel;

		public bool EngineActive;

		public long EngineStateChangeOverTs;

		public long ParkingOverTs;

		public bool IsStuckInSurface;

		public bool IsAvailableToFlip;

		public bool IsBurnout;

		public VehicleWaterStateDescription WaterState;

		public int SleepCounter;
	}
}
