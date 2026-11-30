using Models.Models.PositionModel;

namespace Models.Models.VehicleTrunkPosition
{
	public class VehicleTrunkPositionModel : IPositionModel
	{
		public float X { get; private set; }

		public float Y { get; private set; }

		public float Z { get; private set; }

		public void Set(float x, float y, float z)
		{
		}
	}
}
