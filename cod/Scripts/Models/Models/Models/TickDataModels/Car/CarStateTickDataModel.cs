namespace Models.Models.TickDataModels.Car
{
	public class CarStateTickDataModel
	{
		public bool IsStuckInSurface;

		public bool IsAvailableToFlip;

		public long ParkingOverTs;

		public float LinearVelocityAlongZRatioWithUpgrades;

		public float LinearVelocityAlongZRatioWithoutUpgrades;

		public float SignedLinearVelocityAlongZRatioWithUpgrades;

		public float SignedLinearVelocityAlongZRatioWithoutUpgrades;

		public float LinearVelocityAtBackwardAxleMagnitude;

		public float LinearVelocityAtBackwardAxleAlongBasisX;

		public bool IsDriftingToLeft;

		public bool IsDriftingToRight;
	}
}
