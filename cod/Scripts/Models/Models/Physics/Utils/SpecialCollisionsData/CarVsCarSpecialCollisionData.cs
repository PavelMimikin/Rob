using Models.Models.Car;

namespace Models.Physics.Utils.SpecialCollisionsData
{
	public struct CarVsCarSpecialCollisionData
	{
		public CarModel Car1;

		public CarModel Car2;

		public int BroadPhaseContactId;
	}
}
